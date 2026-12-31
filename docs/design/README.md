# Just Another Git GUI · Approved workspace

Open [the interactive reference](index.html) locally in a browser. It opens directly in the chosen dark layout. The sample data lives in memory and reloading resets it. Open [the comparison study](index.html#study) separately to revisit alternatives.

![Dark workspace with a file list above an inline commit form and a split diff above recent commits](workspace.png)

## Layout decisions

- Use layout B with the inline commit form from A. Keep the toolbar compact, with repository and branch selectors on the left and fetch, pull and push on the right.
- Keep the left pane for filtering, Changes and Staged. The file list scrolls above a pinned summary, optional description, staged count and branch-specific commit button.
- Give the right pane to the diff. Start in Split, align old and new lines, highlight syntax and changes, and offer Unified and focus modes.
- Put Recent commits below the diff. Collapse it to its heading or use All history to fill the right pane. Keep the file selection and draft available when returning.
- Omit the vertical icon rail and separate right-hand commit column. Keep worktrees and agent details in [dialogs under Repositories](../guide.md#worktrees-and-review). The comparison bar and Local demo label belong only to the prototype.

## Run the Git client

With .NET 10 and Git on PATH, run `dotnet run --project src/JustAnotherGitGui`. To start with a specific repository, append `-- /path/to/repository`. The top-left selector opens folders and switches between repositories. Each open repository keeps its own draft in memory.

The client restores your last session. When no repository is open, the [start page](welcome.png) offers **Open repository** (Ctrl+O), **Clone repository** (Ctrl+Shift+O) and **GitHub**. You can also drop a single local repository folder or one of its subfolders onto the page. These shortcuts apply only on the start page.

Use the plus and minus buttons to stage and unstage files. The filter narrows bulk staging actions. Commit always includes the entire index, including staged files hidden by a filter. The preview displays up to 12,000 rows with basic keyword and string highlighting.

New and deleted files fill the entire diff pane with one set of line numbers. Select a modified file to return to your previous **Split** or **Unified** view. The same rule applies in **All history**.

**Recent commits** follows the current HEAD. Click a commit to inspect it in **All history**, or open the graph directly from the panel header. The graph includes local branches, remote-tracking branches and tags. Hover over a row to see its references, full hash and commit message. **Load older commits** adds up to 100 rows. Refresh if the page boundary changes.

Select a changed file below the graph to view its diff. Merge commits are compared with their first parent. Drag the divider to resize the panes. **Back to diff** restores the working view with its file selection and draft.

## Sign in to GitHub

Choose **GitHub** on the start page or **More actions → GitHub…** in a repository. Select **Sign in with device code**, then **Open GitHub**. Enter the displayed code at `github.com/login/device` and review the requested repository and workflow access. The code stays in the status bar while you wait. Press **Esc** to stop waiting. If GitHub denies the request or the code expires, start again with a new code.

- **This session only** keeps the sign-in in memory until you sign out or close the client.
- **Remember sign-in** saves the credential in Windows Credential Manager or a Linux Secret Service keyring via `libsecret`. The client restores it on the next launch without contacting GitHub. The session file stores only the preference for this feature.
- **Load saved sign-in** retries after unlocking the keyring or loads a sign-in saved by an earlier .NET build. The Rust client has a separate credential.

Choose **GitHub → Sign out** to end the session and remove its remembered credential. If removal fails, the client signs out locally. Unlock the keyring, load the saved sign-in and sign out again. If GitHub rejects an old token, sign out and request a new device code.

## Committed on the wrong branch?

Right-click the latest commit on your current branch in **Recent commits** or **All history** and choose **Move commit to new branch…**. You can also use **Last commit → Move last commit…** beside the history heading. Check the two commit IDs in the [move dialog](move-commit.png), enter the new branch name and choose **Move commit**.

For example, if `master` has A → B → C, moving C to `feature/picker` leaves `master` at B and switches to `feature/picker` at C. The commit keeps its original ID, message and author. Staged, unstaged and untracked files stay with you. **Undo last commit…** is still available when you want the changes back in the index.

Move requires one parent and checks your local remote-tracking branches. Use **Fetch** first if someone may have pushed the commit from another computer. Moving never pushes. If a branch changes during checkout, Git can leave the new branch in place and stop before moving the original branch back.

To catch mistakes before committing, enable **More actions → Settings… → Warn before committing to main or master**. The [warning](commit-warning.png) is off by default. Both the commit button and Ctrl+Enter offer **Create branch & commit**, **Commit anyway** and **Cancel**. A pending merge must finish on its current branch. If a commit hook rejects the commit, the draft and staged changes remain available on the selected branch.

## Resolve conflicts

Double-click a conflicted text file or select it and choose **Resolve…**. The editor fills the workspace with **Incoming** on the left, **Current** on the right and an editable **Result** below. Use the arrows to move between blocks. The unresolved count jumps to the next block that needs a decision.

![Merge editor with block checkboxes in both sources and an editable result](merge-editor.png)

- Check either side to include the whole block. Check both to combine them in the order you chose, keeping shared lines once.
- Type directly in **Result** to refine a choice or write a resolution. Changing another block preserves your edits. Replacing a manual edit asks for confirmation.
- **Clear** reopens the current block. **Keep neither** removes both versions and marks it resolved. **Undo** and **Redo** cover both typing and block choices.
- **Save & Next** saves and stages the current file once every block is resolved, then opens the next conflict. The count includes files hidden by the workspace filter. **Save and stage** returns to the workspace after the last file.

If staging fails, the editor stays open for a retry. **Cancel** discards the current draft. Files already staged stay staged. Review the result and commit separately after resolving every file.

## Run the Avalonia demo

From the repository root with .NET 10 installed, run `dotnet run --project src/JustAnotherGitGui -- --demo`. The demo starts with sample files, two staged changes and recent commits. Try Ctrl+S to toggle staging, Ctrl+L to focus the summary and Ctrl+Enter to create a simulated commit. Restart to reset the sample.

The repository and branch selectors change labels. Fetch, pull and push are simulated. The demo never opens a Git repository or saves session data. Launching without a demo flag opens the live Git workspace.

## All history demo

Run `dotnet run --project src/JustAnotherGitGui -- --demo-history` or select **All history** in the demo. The [preview](history-preview.png) uses the same graph and diff controls as the live client with in-memory commits.

## Avalonia review

Compare the populated window to the 1440 × 900 screenshot, then check 1050 × 620. Stage one file, enter a draft, toggle the diff and history views and return. Confirm the draft and staging survive, the commit button stays reachable, and scrolling a long file list leaves the form in place. Use a disposable repository to check the actual commit.

The [migration checklist](../../tasks.md) tracks implementation and verification separately from design approval.
