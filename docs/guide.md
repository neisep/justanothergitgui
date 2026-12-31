# Just Another Git GUI guide

## Get started

Install **Git** on your PATH and configure your Git author name and email. The client uses the installed Git executable for repository operations, including your configured hooks, filters and authentication helpers. Open repositories you trust.

| Platform | Package | How to start |
|---|---|---|
| Linux x64 | `JustAnotherGitGui-linux-x64.tar.gz` | Extract the archive and run `./JustAnotherGitGui`. |
| Windows x64 | `JustAnotherGitGui-win-x64-Setup.exe` | Run Setup, then open **Just Another Git GUI** from Start. |
| Windows x64, portable | `JustAnotherGitGui-win-x64.zip` | Extract the entire ZIP and run `JustAnotherGitGui.exe`. |

All packages include the runtime. Keep the libraries beside the executable. On Linux use an X11 or XWayland desktop with Fontconfig, X11/XCB and keyboard libraries. Remembering a GitHub sign-in on Linux also requires `libsecret` and an unlocked Secret Service keyring. Git 2.43 on Linux and Git for Windows 2.56 were used for local verification.

[Windows Setup](migration/windows-setup.png) installs to `%LOCALAPPDATA%\Programs\JustAnotherGitGui` for the current user without requiring administrator rights. Close the app before running a newer installer. To remove it, choose **Just Another Git GUI** under **Settings → Apps**. Removal keeps repositories, settings, session history and saved sign-ins. Sign out in the client first if you also want to remove its saved GitHub credential. Local builds are unsigned.

Pass a repository path as the first argument, or choose **Open repository** on the start page. A subfolder works too. Drag a single local folder onto the start page to open it. Use the repository picker to open another folder, clone a URL or switch between open tabs. Each tab keeps its own draft in memory.

To try the interface with sample data, launch with `--demo` or `--demo-history`. The demo never runs Git or saves a session.

## Everyday workflow

1. Select a file in **Changes** or **Staged**. Switch between Split and Unified. The diff menu offers line wrapping and Git patch metadata. The preview is limited to 12,000 rows.
2. Use **+** and **−** to stage and unstage. Select multiple rows or a folder to work on a group. A filter limits bulk actions to matching files. **Commit includes the entire index**, even staged paths hidden by the filter.
3. Enter a one-line summary and an optional description. **More actions → Settings** offers Conventional Commits, custom scopes, refresh on focus and a warning before committing to main or master.
4. Choose **Commit**. If the branch, latest commit, merge or staged contents changed since the last refresh, review the updated files and try again. A failed check or rejected commit keeps your draft.
5. Expand **Recent commits** or **All history** to inspect changes across branches and tags. **Back to diff** restores the working selection.

Use the branch picker to create or switch branches and review stale local branches. New branches stay local until pushed. **Fetch** updates and prunes remote-tracking refs from origin. **Pull** uses Git's merge workflow. **Push** publishes the current branch under the same name on origin and sets its upstream. When origin is missing, **Add origin…** replaces Fetch, Pull and Push in the toolbar.

If signed in to GitHub, search by owner or repository name, select a repository and choose **Add origin**. Choose **Enter remote URL manually…** for another host or an SSH URL. When signed out, enter the URL directly. Adding origin only configures the remote. It does not fetch or push.

The number on **Push** counts commits ahead of the same branch on origin. With origin configured but no matching remote branch, it counts commits missing from all known remote-tracking branches. Fetch first if another computer may have changed the remote.

**Create tag** accepts SemVer tags such as `v1.2.3` on main or master. Select the suggested version or type one. Creating a tag also pushes it when origin exists. If Git confirms a failed push, the client can remove the tag it just created. After cancellation or a lost connection, check origin. To retry a tag kept locally, enter the same version on the same commit and confirm the push.

## Worktrees and review

Open **Repositories → Worktrees & agents**. Add a separate checkout on a new branch or reuse an available local branch. Open it in its own tab. **Task & agent** records a task, assignee, notes, review status and test status. A new checkout also records its starting commit and time. The agent field is a label for coordination.

**Review** compares the checkout to its recorded base or, when unavailable, the common ancestor with the main worktree. Inspect individual files and request line counts as needed. Clearing metadata removes the recorded base and start time as well. Removing a checkout requires confirmation and leaves its branch intact. Close its tab first. Finish or abort pending Git operations and preserve local files, ignored files and nested repositories elsewhere. Even a missing checkout may still hold staged work in its index.

## GitHub

Use **GitHub** on the start page or in **More actions**. The [device sign-in guide](design/README.md#sign-in-to-github) explains repository and workflow access, session-only use, remembered accounts and sign-out.

- **Clone a repository** lists repositories available to your account, including private ones.
- **Publish folder** defaults to private. Enter a repository name or `organization/name`. Review the destination, visibility, existing history and files for secrets before confirming. Review may initialize a local Git repository. Finish or abort any pending merge first. Publishing commits the listed changes, creates the remote and sends the confirmed commit to one branch without extra tags. It stops if Git redirects the push or adds other destinations. A failure can leave a local commit or an empty GitHub repository. Check both before retrying.
- After a successful **Push** to a single GitHub repository while signed in, **Open pull request** appears beside **Push** for the current branch and commit if GitHub confirms the branch differs from its default. It opens an existing PR or a comparison against the default branch in your browser. Review and submit a new PR there.

GitHub HTTPS operations can use your signed-in account. SSH uses your system Git setup. Use URLs without embedded credentials. Git terminal prompts are disabled.

## Shortcuts

| Keys | Action |
|---|---|
| Ctrl+O / Ctrl+Shift+O | Open / clone from the start page |
| Ctrl+S | Stage or unstage the selected working files |
| Ctrl+L | Show the file pane and focus the summary |
| Ctrl+Enter | Commit when the commit form is visible and ready |
| F5 / Ctrl+R | Refresh the active repository |
| Esc | Request cancellation of the running operation |

## Recovery and local data

- **Moved repositories** — if the Git directory changes under an open tab, save your draft elsewhere, close the tab and reopen the correct folder. An open tab will not switch to a parent repository.
- **File and folder with the same name** — replacing a file with a folder can make Git stage or unstage its children too. Clear the filter and select all affected paths together after reviewing them.
- **Wrong branch** — Open **Last commit** beside the history heading or right-click the branch tip. [Move last commit](design/README.md#committed-on-the-wrong-branch) moves an unpublished, single-parent tip to a new branch. **Undo last commit** keeps the changes staged. Fetch before relying on local publication checks.
- **Conflicts** — use [Resolve](design/README.md#resolve-conflicts) on a conflicted text file. Review Incoming and Current, edit Result, save and stage each file, then commit the merge separately. If another tool changed the file or index, cancel and reopen the editor. For unsupported conflicts, resolve with Git and refresh.
- **Discard or reset** — read the confirmation first. Discarding a staged file can also erase unstaged edits. Deleting a new file removes it from disk. **Reset to origin** fetches and previews the target, local commits and affected paths. Untracked cleanup is a separate choice. Back up work before confirming.
- **Failed commands** — inspect **More actions → Activity log**. The last 250 session messages stay in memory. To retain a per-repository history, enable **Remember failed operations** in Settings. Only the time and operation name are saved for up to 250 failures. Use **Saved failures → Clear history** to remove them. Cancelling an operation cannot undo Git steps that already completed. Check `git status` before retrying.

Configuration lives under `$XDG_CONFIG_HOME/justanothergitgui/dotnet` (usually `~/.config/justanothergitgui/dotnet`) on Linux and `%APPDATA%\justanothergitgui\dotnet` on Windows. The client reads `settings.json`, `session.json` and `worktree-metadata.json` from the parent directory when their .NET copies are absent. It leaves the original Rust files and credential intact. The session restores repository paths and the active tab. Drafts last until you close their tab or quit.

If a file is unreadable or malformed, close the client, back up the file named in the error, repair it or move it aside, then restart. Moving a .NET file aside allows import from the parent again. The session stores only a preference for remembered GitHub sign-in. Credentials use Windows Credential Manager or the Linux keyring. Unlock the store and retry **Load saved sign-in** if necessary.

## Build and test

Install the .NET 10 SDK and Git. Run these commands from the repository root.

```sh
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/JustAnotherGitGui -- /path/to/repository
```

For Linux Native AOT install a C toolchain and zlib development headers, for example `clang` and `zlib1g-dev` on Ubuntu. Publish for the desired platform.

```sh
dotnet publish src/JustAnotherGitGui -c Release -r linux-x64 -p:PublishAot=true
dotnet publish src/JustAnotherGitGui -c Release -r win-x64 --self-contained true -p:DebugType=none
```

Look in `src/JustAnotherGitGui/bin/Release/net10.0/<rid>/publish/`. Pushing a tag matching `v*` starts the [desktop workflow](../.github/workflows/build.yml). It tests, packages, downloads and starts both clients. The Windows job also installs, updates and removes the app in a clean profile.

Once both jobs pass, a separate job creates a GitHub Release for the tag with generated release notes, the Linux archive, the portable Windows ZIP and the Windows installer. Only this job has write access to repository contents.

### Build Windows Setup

Install [NSIS](https://nsis.sourceforge.io/Download) and put `makensis` on PATH. From the repository root, use the self-contained Windows ZIP from the workflow or build it in PowerShell on Windows.

```powershell
dotnet publish src/JustAnotherGitGui -c Release -r win-x64 --self-contained true -p:DebugType=none -o artifacts/publish
$items = Get-ChildItem artifacts/publish -Name
tar.exe -a -cf artifacts/JustAnotherGitGui-win-x64.zip '--exclude=*.pdb' -C artifacts/publish $items
dotnet run --file packaging/windows/BuildInstaller.cs -- artifacts/JustAnotherGitGui-win-x64.zip
```

The last command also works on Linux with NSIS installed. It takes the version from the client and writes `JustAnotherGitGui-win-x64-Setup.exe` next to the ZIP. Both Setup and `Uninstall.exe` accept `/S` for silent operation. Use a fresh publish directory to avoid packaging files from earlier builds.

Setup unpacks the new files in a temporary directory before removing the previous build. If the final copy is interrupted, close the app and run Setup again to repair the installation.

See the [workspace guide](design/README.md), [visual review](migration/visual-review.md), [Rust regression comparison](migration/regressions.md), [benchmarks](../benchmarks/README.md) and [migration checklist](../tasks.md). The previous Rust implementation is in [archive](../archive/).
