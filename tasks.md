# Just Another Git GUI · migration

Use the [approved workspace](docs/design/README.md) for layout and interaction. Use the archived application and its tests for Git behavior. Check a box only after running the stated check. Tasks follow the order below unless their dependencies allow parallel verification. The first usable milestone ends at T09.

## Current priority

Build the basic desktop workflow first. Start with the dark two-column workspace, file selection, split and unified diffs, inline commit and collapsible history. Follow with branch selection and fetch, pull and push. Keep the remaining migration inventory for later. Agents and worktrees are deferred and need no controls or reserved space in this layout.

## Verification notes

- [Avalonia performance](benchmarks/README.md) covers the native Release build, launch time, memory and click-to-diff latency in two large repositories.
- The archived Linux baseline is 323 passing tests. T08 covers exact-path previews, binary files and type changes. T09 covers staging, undo and cleanup. Full comparison of the remaining baseline belongs to T16.
- Linux workspace checks cover real temporary repositories, an initial commit, a mixed index, switching and per-repository drafts, missing folders, multiple hunks, a 13,000-line file and history paging. Headless window tests verify refresh on activation with the preference on and off, plus cancellation and recovery during a slow pre-commit hook.
- Compared the populated live window on Xephyr with the reference. The live toolbar separates local refresh from fetch and keeps secondary actions in a menu. The X11 dark title bar uses experimental Avalonia support.
- Checked the [start page](docs/design/welcome.png) at 1440 × 900 and 1050 × 620. Headless tests cover opening, keyboard cloning, GitHub cancellation, drag feedback, rejected drops and recovery. Dragged a real folder into the client on Xephyr and checked that a successful open restores the workspace.
- Checked the dark repository picker and More actions menu on Xephyr. Headless tests cover filtering same-name repositories by path, retaining drafts, cancelling tag entry, restricting tags to release branches, creating a local tag and adding origin.
- Discard tests cover cancellation, staged and unstaged restores, new files, changes during confirmation, binary data, literal names, symlinks, ignored files and nested repositories.
- Branch tests cover creating a branch with local changes, blocked checkout and cancellation. Cleanup only offers merged branches with missing remote upstreams, excluding main, master and branches checked out in any worktree.
- [Moving a misplaced commit](docs/design/README.md#committed-on-the-wrong-branch) was checked on Xephyr and in temporary repos. Tests cover both history views, mixed staging, remote-tracking refs, competing updates and the optional main/master warning through the commit button and Ctrl+Enter.
- Disposable local remotes cover clone, upstream setup, fetch, pull, push, SemVer tag publication and rollback. Headless toolbar tests verify recovery after push rejection and a pull blocked by local edits.
- New branches stay local until Push publishes the same name on origin and sets its upstream. Tests cover inherited tracking settings, single-branch clones, rejected pushes and recreating a deleted remote branch before and after Fetch prunes it.
- The [All history demo](docs/design/README.md#all-history-demo) and live client share the graph and diff controls. Verified the live view on Xephyr with two merges, local and remote-tracking branches and tags. Tests cover an empty repository, first-parent merge diffs, root commits, literal paths, rapid selection, draft and index retention, and paging past 100 commits.
- The [merge editor](docs/design/README.md#resolve-conflicts) uses the approved block checkboxes and editable Result. Verified Save & Next on Xephyr with three files, including an 80-line block in a 5,000-line file. Tests cover a real merge, mixed lines, cancellation, undo and redo, retry after an index lock, filtered files and resolving every block with Current.
- The Push badge counts commits ahead of the same branch on origin. Before first push it excludes history already on origin. Toolbar tests cover a rejected push, successful push and reset. Reset tests cover cancellation, optional cleanup, stale previews, ignored paths, symlinks and nested repositories.
- [GitHub sign-in](docs/design/README.md#sign-in-to-github) uses simulated GitHub responses for success, denial, expiry and cancellation. Separate headless app processes shared a disposable GNOME keyring to check save, restart, sign-out and a signed-out restart. Checked the activity log and configuration for codes and tokens. A Native AOT probe exercised the Linux credential store. The win-x64 build passed. Windows Credential Manager still needs a Windows run.

## Foundation

- [x] T01a · Map the Rust actions, dialogs, shortcuts, settings and service behavior to T03–T15 before moving files. Compare against shared/actions.rs, app, ui, core and README.
- [x] T01b · Run the original test suite, record the baseline and group the regressions under T08, T09 and T16.
- [x] T02a · After T01a, preserve source, tests, Cargo config and lock, workflow, docs, screenshots, old TASKS and index under archive/. Compare tracked paths and content against Git.
- [x] T02b · Build and test from archive/ without changing the original suite.
- [x] T03 · After T02, build the .NET 10 solution and run the test project on Linux.
- [x] T04a · Select and save the interactive design and screenshot. B with A’s commit form and bottom history was approved.
- [x] T04b · Run the [isolated Avalonia example](docs/design/README.md#run-the-avalonia-demo). WindowTests.LocalDemo checks staging, history, draft retention and a simulated commit at desktop and compact sizes.
- [x] T04 · After T03, match the dark reference in Avalonia. Compare toolbar, typography, colors, icons, spacing and visual emphasis at 1440 × 900.
- [x] T05a · After T04, use a repository selector and branch menu above two panes. Pin the commit form below the scrolling file list. Check the empty and populated window at 1050 × 620 and 1440 × 900.
- [x] T05b · Review the populated Avalonia window alongside the approved screenshot. Verify the diff gets the full right pane without a vertical icon bar or separate commit column.
- [x] T05c · Toggle Recent commits below the diff, expand All history and return to the diff. Preserve the active file, staged files and draft throughout.
- [x] T06a · After T03, test Git CLI arguments, literal filenames, missing Git, failed commands and cancellation.
- [x] T06b · Exercise a slow operation in the window, confirm responsiveness and correct recovery on failure.

## Local workflow

- [x] T07a · After T06, open subfolders, empty, clean and dirty repositories. Verify root, branch, ahead/behind, staged, unstaged, untracked and conflicts.
- [x] T07b · After T05 and T07a, test repository switching, draft isolation, refresh on focus and missing folders.
- [x] T08a · After T07, verify exact-path staged and unstaged diffs, new, deleted, binary, type changes, dangling links and unusual paths.
- [x] T08b · Check filtering, wrapping, syntax highlighting, side-by-side by default, unified view, aligned line numbers and large patches with long paths.
- [x] T09a · After T08, verify single, multiple and all stage/unstage including unborn HEAD and mixed changes without modifying working contents.
- [x] T09b · Verify summary, body, Conventional Commits validation, prefix and scope suggestions, commit and undo of unpublished commits. Check index and log.
- [x] T09c · Confirm discard, restore staged files and delete untracked files with cancel and stale-state checks. Preserve ignored files and nested repos.
- [x] T09d · Walk through a real multi-file commit with long names and partially staged changes in the app.
- [x] T09e · Check recent commits on the current HEAD, paging across a concurrent HEAD change and history updates after a commit.

## Remaining workflows

- [x] T10a · After T09, create and switch branches, confirm changes and clean stale branches.
- [x] T10c · Browse the live graph across refs, inspect changed files and diffs inline, and return to the working file without losing the draft.
- [x] T10b · Verify SemVer tags only from main/master, push when origin exists and roll back on rejected push.
- [x] T11a · After T06, exercise clone, origin, fetch, pull, push, upstream and failures against disposable local remotes.
- [x] T11b · Verify the outgoing commit count on Push and confirmed reset to remote on a diverged branch with and without untracked cleanup.
- [x] T12 · After T08 and T11, resolve a real conflict line by line, inspect preview and verify staged output and cancellation.
- [x] T14a · After T11, check GitHub device sign-in, refusal, cancellation, secure storage, restart and sign-out.
- [ ] T14b · Test listing/cloning private repos, publishing a folder with visibility and initial commit, authenticated sync and opening existing/new PRs.
- [ ] T15a · After T07, import preferences, scopes, tabs, active repo and legacy metadata without overwriting original files. Verify restart and malformed JSON recovery.
- [ ] T15b · Exercise log viewer, Ctrl+S, Ctrl+Enter, Ctrl+R, F5 and Ctrl+L.
- [ ] T16 · Compare implemented flows with Rust and account for archived regression tests, identifying deferred cases separately. Review screenshots and record differences.
- [ ] T17a · Document requirements, usage, recovery, shortcuts and build. Test a Linux publish.
- [ ] T17b · After T16, validate CI artifacts and startup on Linux and Windows before releasing. Verify remembered sign-in and sign-out in Windows Credential Manager with an isolated account.

## Deferred · outside the current workspace

- [ ] T13a · After T10, list, add, open and remove linked worktrees. Protect dirty, locked and main worktrees.
- [ ] T13b · Verify Agents and Review, task, agent, notes, base, start, review/test state, clear metadata and per-file review across checkouts.

## Constraints throughout

- K01 · Compare Avalonia with the [approved screenshot](docs/design/workspace.png) and interactive reference at T04, T05 and T16.
- K02 · Keep Git independent of Avalonia. Run integration tests without a window.
- K03 · Use asynchronous processes with argument lists, cancellation and no shell. Verify at T06.
- K04 · Confirm destructive actions and verify the index, ignored entries, links and nested repositories at T09–T13.
- K05 · Retain Linux and Windows support. Verify both jobs at T17.
- K06 · Leave existing settings and credentials intact. Check logs and persisted files for secrets at T14–T15.
- K07 · Keep a single app and test project. Review each package against a concrete need.
