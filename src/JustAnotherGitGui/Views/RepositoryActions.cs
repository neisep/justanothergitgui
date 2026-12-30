using Avalonia.Controls;
using Avalonia.Interactivity;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

public partial class MainWindow
{
    private async void Clone(object? sender, RoutedEventArgs e) => await VM.Run("Clone", async ct =>
    {
        if (await Ask("Clone", "Repository URL") is { } url) await CloneInto(url, ct);
        else VM.Report("Clone cancelled");
    });

    private async Task CloneInto(string url, CancellationToken token)
    {
        if (await chooseFolder("Choose parent directory") is not { } parent)
        { VM.Report("Clone cancelled"); return; }
        var proposed = Path.GetFileNameWithoutExtension(url.TrimEnd('/'));
        if (await Ask("Clone into " + parent, "New directory name", proposed) is not { } name)
        { VM.Report("Clone cancelled"); return; }
        if (name != Path.GetFileName(name) || name is "." or "..") throw new ArgumentException("Expected a directory name.");
        var path = Path.Combine(parent, name);
        await Repository.Clone(url, path, token, GitHub.IsHttps(url) ? VM.GitHubAccount?.Token : null);
        await VM.Open(path, token);
    }

    private async Task<string?> Auth(Repository repo) =>
        VM.GitHubAccount is { } account && await repo.HasOrigin() && GitHub.IsHttps(await repo.Origin()) ? account.Token : null;
    private async void Fetch(object? sender, RoutedEventArgs e) => await VM.Use("Fetch", async repo => await repo.Fetch(await Auth(repo)));
    private async void Push(object? sender, RoutedEventArgs e) => await VM.Use("Push", async repo => await repo.Push(await Auth(repo), VM.Branch));
    private async void Pull(object? sender, RoutedEventArgs e) => await VM.Use("Pull", async repo => await repo.Pull(await Auth(repo)));

    private async void ResetRemote(object? sender, RoutedEventArgs e) => await VM.Use("Reset", async repo =>
    {
        var reset = await repo.PrepareReset(VM.Branch, await Auth(repo));
        var clean = new CheckBox { Content = $"Also delete untracked files ({reset.UntrackedCount})",
            IsChecked = false, IsEnabled = reset.UntrackedCount > 0 };
        if (await Dialog("Reset to origin", "Reset permanently", DialogSize.Medium, DialogAction.Destructive,
            Label($"Reset {reset.Branch} to origin/{reset.Branch} at {reset.Target[..8]}?"),
            Label($"Local commits to remove: {reset.LocalCommits}\nTracked files with changes to discard: {reset.TrackedFiles}"),
            clean, Label("Ignored files and nested repositories are kept.")))
            await repo.ResetToRemote(reset, clean.IsChecked == true);
        else VM.Report("Reset cancelled");
    });

    private async void Worktrees(object? sender, RoutedEventArgs e) => await VM.Run("Worktrees", async ct =>
    {
        var repo = new Repository(VM.Root, ct);
        var trees = await repo.Worktrees(VM.Storage);
        var list = new ListBox { ItemsSource = trees, SelectedIndex = 0, MaxHeight = 360 };
        var action = new ComboBox { ItemsSource = new[] { "Open", "Review", "Task & agent", "Clear metadata", "Add worktree", "Remove" }, SelectedIndex = 0 };
        if (!await Dialog("Worktrees & agents", "Continue", DialogSize.Large, list, action) || list.SelectedItem is not Checkout tree) return;
        if (tree.Key == "") throw new InvalidOperationException(tree.State);
        switch (action.SelectedIndex)
        {
            case 0: await VM.Open(tree.Path, ct); break;
            case 1:
                var other = new Repository(tree.Path, ct);
                var start = await other.ReviewBase(tree);
                var files = await other.ReviewFiles(start);
                while (await Choose("Review since " + start[..8], files) is { } file)
                    await Display(file, await other.ReviewDiff(start, file));
                break;
            case 2:
                var info = tree.Info;
                var task = Input("Task", info.Task);
                var agent = Input("Agent", info.Agent);
                var notes = Input("Notes", info.Notes);
                task.MaxLength = 512;
                agent.MaxLength = 128;
                notes.MaxLength = 2048;
                notes.AcceptsReturn = true;
                notes.Height = 120;
                var review = new ComboBox { ItemsSource = new[] { "unreviewed", "needs_review", "changes_requested", "approved" }, SelectedItem = info.Review };
                var tests = new ComboBox { ItemsSource = new[] { "unknown", "passing", "failing" }, SelectedItem = info.Test };
                if (await Dialog(tree.Branch, "Save", DialogSize.Medium, Label(tree.Path), task, agent, notes, Label("Review"), review,
                    Label("Tests"), tests, Label(info.Started > 0 ? $"Started {DateTimeOffset.FromUnixTimeSeconds(info.Started):g} · {info.BaseCommit}" : "External checkout")))
                {
                    info.Agent = agent.Text ?? "";
                    info.Task = task.Text ?? "";
                    info.Notes = notes.Text ?? "";
                    info.Test = tests.SelectedItem?.ToString() ?? info.Test;
                    info.Review = review.SelectedItem?.ToString() ?? info.Review;
                    VM.Storage.SaveInfo(tree.Root, tree.Key, info);
                }
                break;
            case 3:
                if (await Confirm("Clear metadata", tree.Path, DialogAction.Destructive)) VM.Storage.SaveInfo(tree.Root, tree.Key, null);
                break;
            case 4:
                if (await chooseFolder("Choose parent folder") is { } parent && await Ask("New worktree", "New branch name") is { } branch)
                    await repo.AddWorktree(Path.Combine(parent, branch.Replace('/', '-')), branch, VM.Storage);
                break;
            case 5:
                if (VM.Tabs.Any(t => t.Path == tree.Path)) throw new InvalidOperationException("Close this tab before removal.");
                if (await Confirm("Remove checkout", "Remove " + tree.Path + " and its metadata?", DialogAction.Destructive)) await repo.RemoveWorktree(tree, VM.Storage);
                break;
        }
    });
}
