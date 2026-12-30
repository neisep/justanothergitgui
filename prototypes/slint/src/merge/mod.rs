mod demo;
mod draft;
mod page;
mod rows;
#[cfg(test)]
mod tests;

use demo::Demo;
use draft::{CURRENT, Draft, INCOMING, Pick};
use page::Page;
use rows::color;
use slint::{ComponentHandle, Model, ModelRc, VecModel};
use std::cell::RefCell;
use std::path::Path;
use std::rc::Rc;

slint::slint! {
    export { MergeWindow, Decision, Token, CodeRow, Operation } from "editor.slint";
}

struct Editor {
    draft: Draft,
    demo: Option<Demo>,
    page: Page,
    output: Rc<VecModel<rows::Line>>,
}

fn source_label(lines: usize, picked: bool) -> slint::SharedString {
    let count = match lines {
        0 => "Deletion".to_string(),
        1 => "1 line".to_string(),
        n => format!("{n} lines"),
    };
    if picked {
        format!("Selected  ·  {count}").into()
    } else {
        count.into()
    }
}

impl Editor {
    fn refresh(&self, ui: &MergeWindow) {
        let draft = &self.draft;
        let doc = &draft.doc;
        let i = doc.active;
        let block = &draft.blocks[i];
        let active = &doc.spans[i];
        let remaining = doc.spans.iter().filter(|s| !s.resolved).count();
        let decisions: Vec<Decision> = doc
            .spans
            .iter()
            .enumerate()
            .map(|(index, span)| {
                let mask = span.pick.mask();
                let tint = if !span.resolved {
                    0xe9bb80
                } else if span.edited {
                    0xc8a6ff
                } else {
                    match mask {
                        INCOMING => 0x79b2ff,
                        CURRENT => 0x61d6a0,
                        _ => 0xc8a6ff,
                    }
                };
                Decision {
                    incoming: mask & INCOMING != 0,
                    current: mask & CURRENT != 0,
                    locked: span.crossed || ui.get_finished(),
                    tint: color(tint),
                    hint: if !span.resolved
                        && !span.crossed
                        && doc.text[span.range.clone()].trim().is_empty()
                    {
                        format!("Block {}  ·  Choose a side or type here", index + 1).into()
                    } else {
                        "".into()
                    },
                }
            })
            .collect();
        ui.set_incoming_state(source_label(block.incoming.len(), decisions[i].incoming));
        ui.set_current_state(source_label(block.current.len(), decisions[i].current));
        if !ui.get_decisions().iter().eq(decisions.iter().cloned()) {
            ui.set_decisions(ModelRc::new(VecModel::from(decisions)));
        }
        ui.set_active(i as i32);
        ui.set_remaining(remaining as i32);
        let ready = draft.ready();
        ui.set_ready(ready);
        ui.set_empty(doc.text.is_empty());
        ui.set_block_height(block.height() as i32);
        ui.set_result_height(doc.text[active.range.clone()].lines().count().max(1) as i32);
        ui.set_follow_side(!active.edited && matches!(active.pick, Pick::Current | Pick::Incoming));
        ui.set_hint_color(color(
            if draft.pending.is_some() || !active.resolved || (remaining == 0 && !ready) {
                0xe9bb80
            } else if active.edited {
                0xc8a6ff
            } else {
                0xa4b8cd
            },
        ));
        ui.set_confirming(draft.pending.is_some());
        ui.set_can_clear((active.resolved || active.edited) && !active.crossed);
        ui.set_can_omit((active.pick != Pick::Neither || active.edited) && !active.crossed);
        ui.set_can_undo(draft.can_undo());
        ui.set_can_redo(draft.can_redo());
        ui.set_hint(
            if draft.pending.is_some() {
                format!("Replace your edits in block {}?", i + 1)
            } else if remaining == 0 && !ready {
                "Remove conflict markers to continue".into()
            } else {
                let extra = if active.resolved && !active.edited && !ui.get_finished() {
                    "  ·  Editable"
                } else {
                    ""
                };
                format!("Block {}  ·  {}{}", i + 1, active.description(), extra)
            }
            .into(),
        );
    }

    fn viewport(&mut self, ui: &MergeWindow, full: bool) {
        let top = ui.get_top() as usize;
        let visible = ui.get_visible_lines() as usize;
        let cursor = self.page.bytes.start + ui.get_caret().max(0) as usize;
        if ui.get_editing() && self.draft.move_cursor(cursor) {
            self.refresh(ui);
            ui.invoke_scroll_sources(self.draft.blocks[self.draft.doc.active].row as i32);
        }
        let text = &self.draft.doc.text;
        if !full && !self.page.needs_update(text.len(), top, visible) {
            return;
        }
        let anchor = self.page.bytes.start + ui.get_anchor().max(0) as usize;
        let selection = if full {
            Some(0..text.len())
        } else {
            ui.get_editing()
                .then_some(cursor.min(anchor)..cursor.max(anchor))
        };
        let page = Page::around(text, top, visible, selection);
        if self.page.bytes != page.bytes {
            self.page = page;
            self.load_page(ui, anchor, cursor);
        }
    }

    fn load_page(&self, ui: &MergeWindow, anchor: usize, cursor: usize) {
        let range = &self.page.bytes;
        let relative = |at: usize| (at.clamp(range.start, range.end) - range.start) as i32;
        ui.set_page_lines(self.page.lines.len() as i32);
        ui.invoke_set_page(
            self.draft.doc.text[range.clone()].into(),
            self.page.lines.start as i32,
            relative(anchor),
            relative(cursor),
        );
    }

    fn edit(&mut self, ui: &MergeWindow, input: &str, cursor: usize) {
        ui.set_status("".into());
        let value = self.page.replace(&self.draft.doc.text, input);
        ui.set_page_lines(self.page.lines.len() as i32);
        if self.draft.edit(value, self.page.bytes.start + cursor) {
            rows::update_line(&self.output, &self.draft);
        } else {
            rows::update(&self.output, &self.draft);
        }
        self.refresh(ui);
    }

    fn indent(&mut self, ui: &MergeWindow) {
        let mut input = self.draft.doc.text[self.page.bytes.clone()].to_owned();
        let cursor = ui.get_caret().max(0) as usize;
        let anchor = ui.get_anchor().max(0) as usize;
        let start = cursor.min(anchor);
        let column = input[..start].rsplit('\n').next().unwrap().chars().count();
        let spaces = 4 - column % 4;
        input.replace_range(start..cursor.max(anchor), &"    "[..spaces]);
        self.edit(ui, &input, start + spaces);
        self.load_page(ui, self.draft.doc.cursor, self.draft.doc.cursor);
    }

    fn show(&mut self, ui: &MergeWindow, sync: bool) {
        self.refresh(ui);
        let doc = &self.draft.doc;
        rows::update(&self.output, &self.draft);
        let line = doc.text[..doc.cursor]
            .bytes()
            .filter(|c| *c == b'\n')
            .count();
        self.page = Page::around(&doc.text, line, ui.get_visible_lines() as usize, None);
        self.load_page(ui, doc.cursor, doc.cursor);
        ui.invoke_show_location(self.draft.blocks[doc.active].row as i32, line as i32, sync);
    }

    fn operate(&mut self, ui: &MergeWindow, op: Operation, index: usize) {
        use Operation::*;
        let draft = &mut self.draft;
        if index >= draft.blocks.len()
            || (ui.get_finished() && !matches!(op, Previous | Next | Navigate))
        {
            return;
        }
        let n = draft.blocks.len();
        if !ui.get_finished() {
            ui.set_status("".into());
        }
        match op {
            Incoming | Current => {
                let side = if op == Incoming { INCOMING } else { CURRENT };
                draft.choose(index, draft.doc.spans[index].pick.toggle(side), false);
            }
            Previous => draft.navigate((index + n - 1) % n),
            Next => draft.navigate((index + 1) % n),
            Navigate => draft.navigate(index),
            Unresolved => {
                if let Some(next) = (1..=n)
                    .map(|j| (index + j) % n)
                    .find(|j| !draft.doc.spans[*j].resolved)
                {
                    draft.navigate(next)
                } else {
                    return;
                }
            }
            Neither => draft.choose(index, Pick::Neither, false),
            Clear => draft.choose(index, Pick::Unset, false),
            Keep => draft.pending = None,
            Replace => {
                if let Some(pick) = draft.pending {
                    draft.choose(index, pick, true);
                }
            }
            Undo | Redo => draft.history(op == Redo),
            Finish => {
                let Ok(result) = draft.result() else {
                    return;
                };
                if let Some(demo) = &mut self.demo {
                    match demo.stage(&result) {
                        Ok(()) => {
                            ui.set_finished(true);
                            ui.set_status("Verified in the temporary Git index  ·  Your repository is unchanged".into());
                        }
                        Err(e) => ui.set_status(e.into()),
                    }
                } else if !result.is_empty() {
                    ui.invoke_copy_result(result.into());
                    ui.set_status(
                        "Copied to clipboard  ·  Your file and index are unchanged".into(),
                    );
                }
                self.refresh(ui);
                return;
            }
            Indent => return self.indent(ui),
        }
        self.show(ui, matches!(op, Previous | Next | Unresolved | Undo | Redo));
    }
}

fn window(name: &str, draft: Draft, demo: Option<Demo>) -> Result<(), String> {
    let ui = MergeWindow::new().map_err(|e| e.to_string())?;
    ui.set_file(name.into());
    ui.set_incoming_ref(draft.incoming_ref.as_str().into());
    ui.set_current_ref(draft.current_ref.as_str().into());
    let (left, l) = rows::source(&draft, true);
    let (right, r) = rows::source(&draft, false);
    ui.set_columns(l.max(r));
    ui.set_incoming_lines(left);
    ui.set_current_lines(right);
    ui.set_demo(demo.is_some());
    let output = Rc::new(VecModel::default());
    ui.set_output_lines(rows::model(output.clone()));
    let editor = Rc::new(RefCell::new(Editor {
        draft,
        demo,
        page: Page::default(),
        output,
    }));
    // The initial scroll range is only known after the window has its actual size.
    ui.show().map_err(|e| e.to_string())?;
    editor.borrow_mut().show(&ui, true);
    let weak = ui.as_weak();
    let state = editor.clone();
    ui.on_viewport(move |full| {
        state.borrow_mut().viewport(&weak.unwrap(), full);
    });
    let weak = ui.as_weak();
    let state = editor.clone();
    ui.on_operation(move |op, index| {
        state
            .borrow_mut()
            .operate(&weak.unwrap(), op, index as usize);
    });
    let weak = ui.as_weak();
    ui.on_edited(move |text, cursor| {
        editor
            .borrow_mut()
            .edit(&weak.unwrap(), &text, cursor.max(0) as usize);
    });
    let weak = ui.as_weak();
    ui.on_close_editor(move || {
        if let Err(e) = weak.unwrap().hide() {
            eprintln!("{e}");
        }
    });
    // show() keeps the Slint component, editor and demo alive until the window closes.
    Ok(())
}

pub fn preview(path: &Path) -> Result<(), String> {
    let meta = path.symlink_metadata().map_err(|e| e.to_string())?;
    if !meta.is_file() {
        return Err("Only regular text files can be previewed".into());
    }
    let text = std::fs::read_to_string(path).map_err(|e| e.to_string())?;
    window(&path.to_string_lossy(), Draft::parse(&text)?, None)
}

pub fn demo(large: bool) -> Result<(), String> {
    let demo = Demo::new(large)?;
    let draft = Draft::parse(demo.contents())?;
    let name = demo.name().to_owned();
    window(&name, draft, Some(demo))
}
