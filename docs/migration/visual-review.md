# Workspace review

The [approved desktop screenshot](../design/workspace.png) and the [interactive reference](../design/index.html) were checked at 1440 × 900. A fresh Firefox capture of the reference matched the approved PNG byte for byte. The images below show the Linux Native AOT application operating on a disposable Git repository. The sizes refer to the client area.

## Desktop · 1440 × 900

![Live workspace with an outgoing commit and a split diff of StatusReader.cs](workspace.png)

The repository and branch selectors stay on the left of the toolbar. The 302 px file pane keeps the commit form at the bottom. The split diff uses the remaining width, with aligned line numbers, green additions and red deletions. Recent commits occupies the bottom of the right pane. There is no separate commit column or vertical navigation rail.

The live client has a few extra controls and indicators compared with the reference.

- Refresh reads local state. Fetch updates the remote-tracking branches. The **1** on Push matches the one commit between `origin/feature/status` and `HEAD`.
- More actions contains GitHub, worktrees, review and settings. These features use dialogs and leave the workspace layout intact.
- The file pane switches between a list and a tree. The diff header displays the repository-relative path, line counts and a menu for wrapping and patch metadata.

## Compact · 1050 × 620

With `StatusReader.cs` selected, Ctrl+L focused the summary. After entering a draft, staging the file with Ctrl+S increased the staged count from two to three. Switching to Unified and opening All history preserved the draft and staging.

![History at compact size, with the working draft and three staged paths still visible](history.png)

**Back to diff** returned to the staged file. Filtering for `status` left one of the three staged paths visible. The form showed **3 staged · 2 hidden**, the empty Changes group disabled its bulk action and the commit button remained reachable. The diff and file list scroll independently of the form.

![Compact unified diff with a filter, two hidden staged files and the original draft](filtered.png)

## Small screens

The original minimum width of 1050 px prevented a 1024 × 768 desktop from fitting the whole window. The minimum client width is now 960 px. Both the client and the demo request maximization when their default size would fill or exceed the available work area.

The extracted Linux package opened with the title bar, Push count, commit button and status bar in view on 1024 × 768 and 1280 × 720 desktops. At 1920 × 1080 it kept the default 1440 × 900 client area. Both demo modes also opened at 1024 × 768 without writing a session. A headless window test checks the action positions at 960 × 620 with long repository and branch names.

On the 1024 × 768 Linux desktop, the client staged and committed a change with Ctrl+S, Ctrl+L and Ctrl+Enter. The [clean working tree showed 1 on Push](push-count.png). After clicking Push against a disposable local remote, the [badge disappeared](push-complete.png). Git confirmed that the local branch, its remote-tracking ref and the remote branch pointed to the same commit.

The self-contained Windows 10 client opened maximized at 1024 × 768, leaving the taskbar visible. The Push count rose from 1 to 2 after committing only the staged file. Pushing to a local bare repository left the other file untracked. After staging and committing that last file, the [clean Windows workspace showed 1 on Push](windows-push-count.png). The count survived F5, Ctrl+R and an application restart. The [next push cleared the count](windows-push-complete.png), and Git confirmed the same commit on both sides.

## Windows setup and title bar

The [Windows installer](windows-setup.png) uses the application icon and installs a per-user Start menu shortcut. Opening the installed client from that shortcut restored the demo repository. After reinstalling, the app still showed the outgoing commit and the session file was unchanged.

On Windows 10 build 19044 with the light Windows theme, the original client displayed a white native title bar above the dark toolbar. The [workspace and Settings window](windows-titlebar.png) now both use dark native frames. Windows still handles the caption buttons. On a 1024 × 768 desktop, Restore used to move the title above the screen. The [restored window](windows-restored.png) now fits between the top of the desktop and the taskbar. Maximizing it again kept all four corners visible.

## Recheck

Use the [Avalonia review steps](../design/README.md#avalonia-review) with a disposable repository. Set the upstream one commit behind the current branch to exercise the Push count. Compare the working file, draft and `git diff --cached --name-only` before and after the round trip through history. The [regression inventory](regressions.md) records differences from the older Rust client.
