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
        var proposed = Path.GetFileName(url.TrimEnd('/'));
        if (proposed.EndsWith(".git", StringComparison.Ordinal)) proposed = proposed[..^4];
        if (await Ask("Clone into " + parent, "New directory name", proposed) is not { } name)
        { VM.Report("Clone cancelled"); return; }
        if (name != Path.GetFileName(name) || name is "." or ".." || name.Contains('\\'))
            throw new ArgumentException("Expected a directory name.");
        var path = Path.Combine(parent, name);
        await Repository.Clone(url, path, token, GitHub.IsHttps(url) ? VM.GitHubAccount?.Token : null);
        await VM.Open(path, token);
    }

    private Task<string?> Auth(Repository repo, bool push = false) => GitHub.GitToken(repo, VM.GitHubAccount, push);
    private async void Fetch(object? sender, RoutedEventArgs e) => await VM.Use("Fetch", async repo => await repo.Fetch(await Auth(repo)));
    private async void Push(object? sender, RoutedEventArgs e) => await VM.Use("Push", async repo => await repo.Push(await Auth(repo, push: true), VM.Branch));
    private async void Pull(object? sender, RoutedEventArgs e) => await VM.Use("Pull", async repo =>
    {
        var displayed = VM.State;
        await repo.Pull(await Auth(repo), displayed);
    });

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

    private async void Worktrees(object? sender, RoutedEventArgs e) =>
        await VM.Run("Worktrees", ManageWorktrees);
}
