mod merge;
mod patch;
mod repo;

use repo::Change;
use slint::{ComponentHandle, ModelExt, ModelRc, VecModel};
use std::cell::RefCell;
use std::path::PathBuf;
use std::rc::Rc;
use std::sync::mpsc;
use std::thread;

slint::slint! {
    export { Workspace, FileItem, PatchRow, Commit } from "workspace.slint";
}

struct State {
    files: Rc<Vec<Change>>,
    requests: mpsc::Sender<(u64, Change)>,
    generation: u64,
    patch: String,
    refreshing: bool,
}

fn render(ui: &Workspace, text: &str) {
    let (rows, limited) = patch::preview(text, ui.get_split());
    ui.set_additions(rows.iter().filter(|r| r.added).count() as i32);
    ui.set_removals(rows.iter().filter(|r| r.removed).count() as i32);
    ui.set_notice(
        if limited {
            "Preview limited to 12,000 rows"
        } else if rows.is_empty() {
            "No textual difference"
        } else {
            ""
        }
        .into(),
    );
    ui.set_rows(ModelRc::new(VecModel::from(rows)));
    ui.invoke_reset_patch();
}

impl State {
    fn select(&mut self, ui: &Workspace, id: i32) {
        self.generation += 1;
        self.patch.clear();
        ui.set_selected(id);
        ui.set_conflict(
            self.files
                .get(id as usize)
                .is_some_and(|file| file.code == 'U'),
        );
        ui.set_rows(ModelRc::default());
        ui.set_additions(0);
        ui.set_removals(0);
        let Some(file) = self.files.get(id as usize) else {
            ui.set_path("Working tree".into());
            ui.set_notice(
                if self.files.is_empty() {
                    "Working tree clean"
                } else {
                    "No matching files"
                }
                .into(),
            );
            return;
        };
        let side = if file.staged { "Staged" } else { "Changes" };
        ui.set_path(format!("{side}   /   {}", file.path).into());
        ui.set_notice("Reading diff…".into());
        if self.requests.send((self.generation, file.clone())).is_err() {
            ui.set_notice("Diff worker stopped".into());
        }
    }

    fn model(&self, ids: Vec<usize>) -> ModelRc<FileItem> {
        let files = self.files.clone();
        ModelRc::new(VecModel::from(ids).map(move |id| {
            let file = &files[id];
            FileItem {
                id: id as i32,
                path: file.path.as_str().into(),
                badge: if file.code == '?' {
                    "A".into()
                } else {
                    file.code.to_string().into()
                },
            }
        }))
    }

    fn filter(&mut self, ui: &Workspace, query: &str, preferred: i32, reload: bool) {
        let query = query.to_lowercase();
        let mut pending = Vec::new();
        let mut staged = Vec::new();
        let mut keep = false;
        for (i, file) in self.files.iter().enumerate() {
            if !query.is_empty() && !file.path.to_lowercase().contains(&query) {
                continue;
            }
            keep |= i as i32 == preferred;
            if file.staged {
                staged.push(i);
            } else {
                pending.push(i);
            }
        }
        let next = if keep {
            preferred
        } else {
            pending
                .first()
                .or(staged.first())
                .map_or(-1, |id| *id as i32)
        };
        ui.set_pending(self.model(pending));
        ui.set_staged(self.model(staged));
        ui.invoke_reset_files();
        if reload || next != ui.get_selected() {
            self.select(ui, next);
        }
    }

    fn apply(&mut self, ui: &Workspace, snapshot: repo::Snapshot) {
        let selected = self.files.get(ui.get_selected() as usize);
        let preferred = snapshot
            .files
            .iter()
            .position(|f| Some(f) == selected)
            .or_else(|| {
                snapshot
                    .files
                    .iter()
                    .position(|f| Some(&f.path) == selected.map(|s| &s.path))
            })
            .map_or(-1, |i| i as i32);
        let staged = snapshot.files.iter().filter(|f| f.staged).count();
        ui.set_status(
            format!(
                "{} changed   ·   {staged} staged",
                snapshot.files.len() - staged
            )
            .into(),
        );
        ui.set_branch(snapshot.branch.into());
        ui.set_commits(ModelRc::new(VecModel::from(
            snapshot
                .history
                .into_iter()
                .map(|(hash, title, author, date)| Commit {
                    hash: hash.into(),
                    title: title.into(),
                    author: author.into(),
                    date: date.into(),
                })
                .collect::<Vec<_>>(),
        )));
        if *self.files == snapshot.files && !self.files.is_empty() {
            self.select(ui, ui.get_selected());
        } else {
            self.files = Rc::new(snapshot.files);
            self.filter(ui, &ui.get_query(), preferred, true);
        }
    }
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let mut args = std::env::args_os().skip(1);
    let first = args.next();
    match first.as_deref().and_then(|s| s.to_str()) {
        Some("--merge-demo") => merge::demo(false)?,
        Some("--merge-demo-large") => merge::demo(true)?,
        Some("--merge") => merge::preview(&PathBuf::from(
            args.next().ok_or("Pass a conflict file after --merge")?,
        ))?,
        _ => return workspace(first.map_or(std::env::current_dir()?, PathBuf::from)),
    }
    slint::run_event_loop()?;
    Ok(())
}

fn workspace(folder: PathBuf) -> Result<(), Box<dyn std::error::Error>> {
    let root = repo::root(&folder)?;
    let ui = Workspace::new()?;
    ui.set_repository(
        root.file_name()
            .unwrap_or(root.as_os_str())
            .to_string_lossy()
            .as_ref()
            .into(),
    );
    let (tx, rx) = mpsc::channel();
    let state = Rc::new(RefCell::new(State {
        files: Rc::default(),
        requests: tx,
        generation: 0,
        patch: String::new(),
        refreshing: false,
    }));

    let weak = ui.as_weak();
    let data = state.clone();
    ui.on_choose(move |id| data.borrow_mut().select(&weak.unwrap(), id));

    let weak = ui.as_weak();
    let data = state.clone();
    let dir = root.clone();
    ui.on_merge(move |demo| {
        let ui = weak.unwrap();
        let result = if demo {
            merge::demo(false)
        } else {
            let data = data.borrow();
            let Some(file) = data
                .files
                .get(ui.get_selected() as usize)
                .filter(|f| f.code == 'U')
            else {
                return;
            };
            merge::preview(&dir.join(&file.path))
        };
        if let Err(message) = result {
            ui.set_notice(message.into());
        }
    });

    let weak = ui.as_weak();
    let data = state.clone();
    ui.on_filter(move |query| {
        let ui = weak.unwrap();
        data.borrow_mut()
            .filter(&ui, &query, ui.get_selected(), false);
    });

    let weak = ui.as_weak();
    let data = state.clone();
    ui.on_toggle(move || {
        let ui = weak.unwrap();
        ui.set_split(!ui.get_split());
        if !data.borrow().patch.is_empty() {
            render(&ui, &data.borrow().patch);
        }
    });

    enum Event {
        Loaded(Result<repo::Snapshot, String>),
        Preview(u64, Result<String, String>),
    }
    let (events, results) = async_channel::unbounded();
    let weak = ui.as_weak();
    let data = state.clone();
    let dir = root.clone();
    let sender = events.clone();
    ui.on_refresh(move || {
        if data.borrow().refreshing {
            return;
        }
        data.borrow_mut().refreshing = true;
        weak.unwrap().set_status("Reading repository…".into());
        let sender = sender.clone();
        let dir = dir.clone();
        thread::spawn(move || {
            let _ = sender.send_blocking(Event::Loaded(repo::snapshot(&dir)));
        });
    });

    thread::spawn(move || {
        while let Ok(request) = rx.recv() {
            // Coalesce rapid clicks and discard late results on the UI thread.
            let (generation, file) = rx.try_iter().last().unwrap_or(request);
            let diff = repo::diff(&root, &file);
            if events
                .send_blocking(Event::Preview(generation, diff))
                .is_err()
            {
                break;
            }
        }
    });
    let weak = ui.as_weak();
    slint::spawn_local(async move {
        while let Ok(event) = results.recv().await {
            let Some(ui) = weak.upgrade() else {
                break;
            };
            let mut data = state.borrow_mut();
            match event {
                Event::Loaded(result) => {
                    data.refreshing = false;
                    match result {
                        Ok(snapshot) => data.apply(&ui, snapshot),
                        Err(error) => {
                            ui.set_status("Refresh failed".into());
                            ui.set_notice(error.into());
                        }
                    }
                }
                Event::Preview(generation, result) => {
                    if generation != data.generation {
                        continue;
                    }
                    match result {
                        Ok(text) => {
                            data.patch = text;
                            render(&ui, &data.patch);
                        }
                        Err(error) => ui.set_notice(error.into()),
                    }
                }
            }
        }
    })?;
    ui.invoke_refresh();
    ui.run()?;
    Ok(())
}
