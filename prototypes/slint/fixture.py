"""Create disposable local Git data for the two clients. Never reuse an existing folder."""
import argparse
import os
from pathlib import Path
import subprocess

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("folder", type=Path)
parser.add_argument("--files", type=int, default=24)
parser.add_argument("--lines", type=int, default=20)
args = parser.parse_args()
if args.files < 3 or args.lines < 1:
    parser.error("Use at least three files and one line.")
root = args.folder.resolve()
root.mkdir()
env = {k: v for k, v in os.environ.items() if not k.startswith("GIT_")}
env.update(GIT_CONFIG_GLOBAL=os.devnull, GIT_CONFIG_NOSYSTEM="1")


def git(*command):
    subprocess.run(["git", "-c", "user.name=Alex", "-c", "user.email=alex@example.org",
                    *command], cwd=root, env=env, check=True)


git("init", "-q", "-b", "feature/status")
for title in ["Initialize workspace", "Read branch name", "Show staged changes", "Add file filter"]:
    git("commit", "-q", "--allow-empty", "-m", title)
(root / "001-StatusReader.cs").write_text("public class StatusReader\n{\n    public string ReadStatus()\n    {\n        return RunGit(\"status\");\n    }\n}\n")
(root / "README.md").write_text("# Git client\n")
git("add", "-A")
git("commit", "-qm", "Read working tree status")
(root / "README.md").write_text("# Git client\n\nRun the client from a repository.\n")
git("add", "README.md")
with (root / "001-StatusReader.cs").open("w") as file:
    file.write("public class StatusReader\n{\n    public async Task<string> ReadStatusAsync()\n    {\n")
    for i in range(args.lines):
        file.write(f"        // Read status for change {i:06d}\n")
    file.write('        return await RunGitAsync("status", "--branch");\n    }\n}\n')
for i in range(2, args.files):
    (root / f"{i:06d}-Change.txt").write_text((f"New file {i}\n") * (1 + i % 8))
print(root)
