use std::fs;
use std::path::Path;
use std::process::Command;

use tempfile::TempDir;

const FILE: &str = "src/Services/StatusReader.cs";
const BASE: &str = r#"using System.Threading;

namespace GitClient.Services;

public sealed class StatusReader
{
    private readonly GitClient git;

    public StatusReader(GitClient client)
    {
        git = client;
    }

    public string ReadStatus()
    {
        var args = "status";
        return git.Run(args);
    }

    public bool HasChanges(string status)
    {
        return status.Length > 0;
    }
}
"#;

// Only this module owns a writable repository. Never accept a path from the workspace.
pub struct Demo {
    folder: TempDir,
    original: String,
    stages: Vec<u8>,
}

fn git(folder: &TempDir, args: &[&str]) -> Result<Vec<u8>, String> {
    let mut cmd = Command::new("git");
    for (name, _) in std::env::vars_os() {
        if name.to_string_lossy().starts_with("GIT_") {
            cmd.env_remove(name);
        }
    }
    let output = cmd
        .current_dir(folder.path())
        .env("GIT_CONFIG_GLOBAL", folder.path().join("no-global-config"))
        .env("GIT_CONFIG_NOSYSTEM", "1")
        .args([
            "-c",
            "user.name=Slint Demo",
            "-c",
            "user.email=demo@example.org",
        ])
        .args(args)
        .output()
        .map_err(|e| e.to_string())?;
    if !(output.status.success() || args[0] == "merge" && output.status.code() == Some(1)) {
        return Err(format!(
            "git {}: {}",
            args[0],
            String::from_utf8_lossy(&output.stderr)
        ));
    }
    Ok(output.stdout)
}

fn read(path: &Path) -> Result<String, String> {
    fs::read_to_string(path).map_err(|e| e.to_string())
}

impl Demo {
    pub fn new(large: bool) -> Result<Self, String> {
        let folder = tempfile::Builder::new()
            .prefix("jagg-merge-")
            .tempdir()
            .map_err(|e| e.to_string())?;
        let path = folder.path().join(FILE);
        fs::create_dir_all(path.parent().unwrap()).map_err(|e| e.to_string())?;
        git(&folder, &["init", "-q", "--template=", "-b", "main"])?;
        let commit = |text: &str, subject: &str| -> Result<(), String> {
            fs::write(&path, text).map_err(|e| e.to_string())?;
            git(&folder, &["add", "--", FILE])?;
            git(&folder, &["commit", "-qm", subject])?;
            Ok(())
        };
        let mut base = BASE.to_owned();
        if large {
            let context: String = (0..5000)
                .map(|i| format!("    // Context line {i}\n"))
                .collect();
            base = base.replace("    public bool", &(context + "    public bool"));
        }
        commit(&base, "Read status")?;
        git(&folder, &["checkout", "-qb", "feature/async-status"])?;
        let mut incoming = base
            .replace(
                "string ReadStatus()",
                "async Task<string> ReadStatusAsync(CancellationToken token)",
            )
            .replace("\"status\"", "\"status --branch\"")
            .replace("git.Run(args)", "await git.RunAsync(args, token)")
            .replace("status.Length > 0", "!string.IsNullOrWhiteSpace(status)");
        if large {
            let extra: String = (1..=80)
                .map(|i| format!("        // Incoming line {i}\n"))
                .collect();
            incoming = incoming.replace("        var args", &(extra + "        var args"));
        }
        commit(&incoming, "Use async status")?;
        git(&folder, &["checkout", "-q", "main"])?;
        let current = base
            .replace(
                "string ReadStatus()",
                "string ReadStatus(bool includeIgnored)",
            )
            .replace(
                "\"status\"",
                "includeIgnored ? \"status --ignored\" : \"status\"",
            )
            .replace("status.Length", "status.Trim().Length");
        commit(&current, "Include ignored files")?;
        git(&folder, &["merge", "--no-edit", "feature/async-status"])?;
        let original = read(&path)?;
        let stages = git(&folder, &["ls-files", "-u", "-z", "--", FILE])?;
        if stages.is_empty() {
            return Err("Demo merge did not produce a conflict".into());
        }
        Ok(Self {
            folder,
            original,
            stages,
        })
    }

    pub fn contents(&self) -> &str {
        &self.original
    }
    pub fn name(&self) -> &str {
        FILE
    }

    pub fn stage(&mut self, text: &str) -> Result<(), String> {
        let path = self.folder.path().join(FILE);
        if git(&self.folder, &["ls-files", "-u", "-z", "--", FILE])? != self.stages
            || read(&path)? != self.original
        {
            return Err("The temporary conflict changed. Restart the demo.".into());
        }
        fs::write(&path, text).map_err(|e| e.to_string())?;
        self.original = text.to_owned();
        git(&self.folder, &["add", "--", FILE])?;
        if git(&self.folder, &["show", &format!(":{FILE}")])? != text.as_bytes() {
            return Err("Staged content differs from the preview".into());
        }
        Ok(())
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::merge::{Draft, Pick};

    #[test]
    fn stages_only_the_resolved_demo_and_removes_the_repository_on_close() {
        let mut demo = Demo::new(false).unwrap();
        let dir = demo.folder.path().to_owned();
        let mut draft = Draft::parse(demo.contents()).unwrap();
        assert_eq!(draft.blocks.len(), 2);
        draft.choose(0, Pick::Incoming, false);
        draft.choose(1, Pick::Current, false);
        let result = draft.result().unwrap();
        assert!(result.contains("ReadStatusAsync"));
        assert!(result.contains("status.Trim().Length"));
        demo.stage(&result).unwrap();
        assert_eq!(fs::read_to_string(dir.join(FILE)).unwrap(), result);
        assert!(git(&demo.folder, &["ls-files", "-u"]).unwrap().is_empty());
        assert_eq!(
            git(&demo.folder, &["show", &format!(":{FILE}")]).unwrap(),
            result.as_bytes()
        );
        drop(demo);
        assert!(!dir.exists());
    }

    #[test]
    fn refuses_external_edits_and_index_changes_before_writing() {
        let mut demo = Demo::new(false).unwrap();
        let path = demo.folder.path().join(FILE);
        fs::write(&path, "outside change").unwrap();
        assert!(demo.stage("replacement").is_err());
        assert_eq!(read(&path).unwrap(), "outside change");
        git(&demo.folder, &["add", "--", FILE]).unwrap();
        fs::write(&path, demo.contents()).unwrap();
        assert!(demo.stage("replacement").is_err());
        assert_eq!(read(&path).unwrap(), demo.contents());
    }

    #[test]
    fn failed_git_add_can_be_retried_without_losing_the_resolution() {
        let mut demo = Demo::new(false).unwrap();
        let lock = demo.folder.path().join(".git/index.lock");
        fs::write(&lock, "").unwrap();
        assert!(demo.stage("saved\n").is_err());
        assert_eq!(read(&demo.folder.path().join(FILE)).unwrap(), "saved\n");
        fs::remove_file(lock).unwrap();
        demo.stage("saved\n").unwrap();
    }
}
