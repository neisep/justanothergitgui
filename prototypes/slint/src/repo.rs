use std::path::{Path, PathBuf};
use std::process::{Command, Stdio};

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct Change {
    pub path: String,
    pub code: char,
    pub staged: bool,
}

#[derive(Default)]
pub struct Snapshot {
    pub branch: String,
    pub head: String,
    pub files: Vec<Change>,
    pub history: Vec<(String, String, String, String)>,
}

fn git(dir: &Path, args: &[&str]) -> Result<Vec<u8>, String> {
    let mut cmd = Command::new("git");
    for key in [
        "GIT_DIR",
        "GIT_WORK_TREE",
        "GIT_INDEX_FILE",
        "GIT_COMMON_DIR",
        "GIT_OBJECT_DIRECTORY",
    ] {
        cmd.env_remove(key);
    }
    let out = cmd
        .current_dir(dir)
        .stdin(Stdio::null())
        .env("GIT_TERMINAL_PROMPT", "0")
        .args([
            "--no-optional-locks",
            "--literal-pathspecs",
            "--no-pager",
            "-c",
            "color.ui=false",
        ])
        .args(args)
        .output()
        .map_err(|e| format!("Cannot start Git: {e}"))?;
    if out.status.success() || (args.contains(&"--no-index") && out.status.code() == Some(1)) {
        return Ok(out.stdout);
    }
    let error = String::from_utf8_lossy(&out.stderr);
    Err(if error.trim().is_empty() {
        format!("Git exited with {}", out.status)
    } else {
        error.trim().to_owned()
    })
}

pub fn root(dir: &Path) -> Result<PathBuf, String> {
    let path = String::from_utf8(git(dir, &["rev-parse", "--show-toplevel"])?)
        .map_err(|_| "Repository path is not UTF-8")?;
    Ok(PathBuf::from(path.strip_suffix('\n').unwrap_or(&path)))
}

fn parse_status(raw: &str) -> Result<Snapshot, String> {
    let mut state = Snapshot::default();
    for entry in raw.split_terminator('\0') {
        if let Some(head) = entry.strip_prefix("# branch.oid ") {
            state.head = head.into();
        } else if let Some(branch) = entry.strip_prefix("# branch.head ") {
            state.branch = branch.into();
        } else if entry.starts_with('#') {
            continue;
        } else if let Some(path) = entry.strip_prefix("? ") {
            state.files.push(Change {
                path: path.into(),
                code: '?',
                staged: false,
            });
        } else if let Some(rest) = entry.strip_prefix("u ") {
            let path = rest
                .splitn(10, ' ')
                .nth(9)
                .ok_or("Malformed conflict record")?;
            state.files.push(Change {
                path: path.into(),
                code: 'U',
                staged: false,
            });
        } else if let Some(rest) = entry.strip_prefix("1 ") {
            let mut fields = rest.splitn(8, ' ');
            let xy = fields.next().unwrap_or_default().as_bytes();
            let [index, worktree] = *xy else {
                return Err("Malformed Git status".into());
            };
            let path = fields.nth(6).ok_or("Missing Git path")?;
            for (code, staged) in [(worktree, false), (index, true)] {
                if code != b'.' {
                    state.files.push(Change {
                        path: path.into(),
                        code: code.into(),
                        staged,
                    });
                }
            }
        } else {
            return Err("Unknown Git status record".into());
        }
    }
    Ok(state)
}

pub fn snapshot(dir: &Path) -> Result<Snapshot, String> {
    let raw = git(
        dir,
        &[
            "status",
            "--branch",
            "--porcelain=v2",
            "-z",
            "--no-renames",
            "-uall",
        ],
    )?;
    let mut state =
        parse_status(std::str::from_utf8(&raw).map_err(|_| "Cannot read a non-UTF-8 Git path")?)?;
    if state.head != "(initial)" {
        let log = git(
            dir,
            &[
                "log",
                "-100",
                "--no-show-signature",
                "--no-notes",
                "-z",
                "--format=%h%x00%s%x00%an%x00%as",
                &state.head,
                "--",
            ],
        )?;
        let log = String::from_utf8_lossy(&log);
        let mut fields = log.split_terminator('\0');
        while let Some(hash) = fields.next() {
            let mut next = || fields.next().map(str::to_owned).ok_or("Incomplete Git log");
            state.history.push((hash.into(), next()?, next()?, next()?));
        }
    }
    Ok(state)
}

pub fn diff(dir: &Path, file: &Change) -> Result<String, String> {
    if file.path.ends_with('/') {
        return Ok("Nested repository".into());
    }
    let mut args = vec!["diff", "--no-ext-diff", "--no-textconv", "--no-renames"];
    let path = format!("./{}", file.path);
    match file.code {
        '?' => args.extend(["--no-index", "--", "/dev/null", &path]),
        'U' => args.extend(["HEAD", "--", &path]),
        _ if file.staged => args.extend(["--cached", "--", &path]),
        _ => args.extend(["--", &path]),
    }
    let bytes = git(dir, &args)?;
    Ok(String::from_utf8(bytes)
        .unwrap_or_else(|e| String::from_utf8_lossy(e.as_bytes()).into_owned()))
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::fs;

    #[test]
    fn previews_both_sides_of_the_index_without_writing() {
        let temp = tempfile::tempdir().unwrap();
        let dir = temp.path();
        git(dir, &["init", "-q", "--template=", "-b", "main"]).unwrap();
        let nested = dir.join("sub");
        fs::create_dir(&nested).unwrap();
        assert_eq!(root(&nested).unwrap(), dir.canonicalize().unwrap());
        let empty = snapshot(dir).unwrap();
        assert!(empty.files.is_empty() && empty.history.is_empty());

        let path = dir.join("odd [a].txt");
        fs::write(&path, "original\n").unwrap();
        git(dir, &["add", "--", "odd [a].txt"]).unwrap();
        git(
            dir,
            &[
                "-c",
                "user.name=Test",
                "-c",
                "user.email=test@example.org",
                "-c",
                "core.hooksPath=/dev/null",
                "commit",
                "--no-gpg-sign",
                "-qm",
                "base",
            ],
        )
        .unwrap();
        fs::write(&path, "staged\n").unwrap();
        git(dir, &["add", "--", "odd [a].txt"]).unwrap();
        fs::write(&path, "local\n").unwrap();
        fs::write(dir.join("-new.txt"), "untracked\n").unwrap();
        fs::write(dir.join("binary"), [0, 1, 2]).unwrap();

        let index = dir.join(".git/index");
        let before = fs::read(&index).unwrap();
        let state = snapshot(dir).unwrap();
        assert_eq!(state.history[0].1, "base");
        assert_eq!(state.files.len(), 4);
        for file in state.files {
            let text = diff(dir, &file).unwrap();
            match file.path.as_str() {
                "odd [a].txt" if file.staged => assert!(text.contains("-original\n+staged")),
                "odd [a].txt" => assert!(text.contains("-staged\n+local")),
                "-new.txt" => assert!(text.contains("+untracked")),
                "binary" => assert!(!text.is_empty() && !text.contains("@@ ")),
                _ => panic!("unexpected file"),
            }
        }
        assert_eq!(fs::read(index).unwrap(), before);
        assert_eq!(fs::read_to_string(path).unwrap(), "local\n");
    }

    #[test]
    fn mixed_conflict_and_literal_paths() {
        let s = parse_status(concat!(
            "# branch.head main\0",
            "1 MM N... 1 2 3 a b a b\0",
            "u UU N... 1 2 3 4 a b c conflict\0",
            "?  :*\nfile\0"
        ))
        .unwrap();
        assert_eq!(s.branch, "main");
        assert_eq!(s.files.len(), 4);
        assert_eq!(s.files[0].path, "a b");
        assert!(s.files[1].staged);
        assert_eq!(s.files[2].path, "conflict");
        assert_eq!(s.files[3].path, " :*\nfile");
        assert!(parse_status("1 M. truncated\0").is_err());
    }
}
