using Avalonia.Controls;
using Avalonia.Headless;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class TagSuggestionTests
{
    [Fact]
    public async Task SuggestionDefaultsToFirstReleaseAndOrdersNumericVersions()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var repo = sandbox.Repo;
        var git = sandbox.Git;
        Assert.Equal("v1.0.0", await repo.SuggestVersion());
        await git.Run("commit", "--allow-empty", "-m", "initial");
        foreach (var tag in new[] { "release-5", "v2.0", "v2.0.0.1.1", "v2.0.0-rc.1", "2.0.0+build" })
            await git.Run("tag", tag);
        Assert.Equal("v1.0.0", await repo.SuggestVersion());
        await git.Run("tag", "v1.2.9");
        await git.Run("tag", "v1.2.10");
        Assert.Equal("v1.2.11", await repo.SuggestVersion());
        await git.Run("tag", "3.4.5");
        Assert.Equal("3.4.6", await repo.SuggestVersion());
        await git.Run("tag", "v3.4.5.10");
        Assert.Equal("v3.4.6", await repo.SuggestVersion());
        await git.Run("tag", "3.5.0");
        Assert.Equal("3.5.1", await repo.SuggestVersion());
        Assert.False(Repository.IsVersion("v3.4.5.11"));
        Assert.True(Repository.IsVersion("v3.4.6-rc.1+build.2"));
    }

    [Fact]
    public async Task SuggestionUsesLatestTaggedCommitAndSkipsExistingNames()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var git = sandbox.Git;
        var tree = (await git.Run("write-tree")).Trim();
        async Task<string> MakeCommit(long timestamp)
        {
            var identity = $"Test <test@example.invalid> {timestamp} +0000";
            var content = $"tree {tree}\nauthor {identity}\ncommitter {identity}\n\nrelease\n";
            return (await git.Execute(["hash-object", "-t", "commit", "-w", "--stdin"], input: content)).Trim();
        }

        var older = await MakeCommit(1700000000);
        var newer = await MakeCommit(1700000001);
        await git.Run("tag", "v0.1.1", newer);
        await git.Run("tag", "-a", "v9.0.0", "-m", "older commit", older);
        Assert.Equal("v0.1.2", await sandbox.Repo.SuggestVersion());
        await git.Run("tag", "-a", "v0.1.2", "-m", "newer commit", newer);
        await git.Run("tag", "v0.1.3", older);
        Assert.Equal("v0.1.4", await sandbox.Repo.SuggestVersion());
    }
}

public sealed partial class WindowTests
{
    [Fact]
    public async Task TagRequiresTheCommitShownInTheForm()
    {
        using var box = new Sandbox();
        await box.Init();
        var remote = Path.Combine(box.Folder, "remote.git");
        await box.Git.Run("init", "--bare", "-b", "main", remote);
        await box.Repo.AddOrigin(remote);
        await box.Git.Run("commit", "--allow-empty", "-m", "main tip");
        await box.Git.Run("switch", "-c", "master");
        await box.Git.Run("commit", "--allow-empty", "-m", "master tip");
        await box.Git.Run("switch", "main");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                vm.Configure(vm.Settings with { AutoRefreshOnFocus = false });
                var more = view.FindControl<Button>("MoreButton")!;
                more.Flyout!.ShowAt(more);
                Press(view, "TagAction");
                view.FindControl<TextBox>("ActionInput")!.Text = "v2.0.0";
                await Until(() => view.FindControl<Button>("ApplyAction")!.IsEnabled);
                await box.Git.Run("switch", "master");
                Assert.Contains("on main", view.FindControl<TextBlock>("ActionHint")!.Text);
                Press(view, "ApplyAction");
                await Until(() => !vm.Busy);
                Assert.Empty(await new GitCli(remote).Run("tag", "--list"));
                Assert.Empty(await box.Git.Run("tag", "--list"));
                Assert.True(vm.Failed);
                Assert.Equal("master", vm.Branch);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task TagSuggestionRequiresExplicitSelectionAndConfirmation()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "initial");
        await sandbox.Git.Run("tag", "v1.2.3");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                var more = view.FindControl<Button>("MoreButton")!;
                var input = view.FindControl<TextBox>("ActionInput")!;
                var suggestion = view.FindControl<Button>("UseSuggestion")!;
                var apply = view.FindControl<Button>("ApplyAction")!;
                more.Flyout!.ShowAt(more);
                Press(view, "TagAction");
                Press(view, "ActionBack");
                more.Flyout.Hide();
                Assert.True(view.FindControl<Button>("OriginAction")!.IsEffectivelyVisible);
                Press(view, "OriginAction");
                await Task.Delay(100);
                Assert.False(suggestion.IsVisible);
                Assert.True(string.IsNullOrEmpty(input.Text));
                await Answer(view, "Add origin", "Cancel");
                await Idle(vm);
                Assert.False(await sandbox.Repo.HasOrigin());
                more.Flyout.ShowAt(more);
                Press(view, "TagAction");
                input.Text = "v2.0.0-rc.1";
                await Until(() => suggestion.IsVisible);
                Assert.Equal("v2.0.0-rc.1", input.Text);
                Assert.Equal("v1.2.4", view.FindControl<TextBlock>("SuggestedVersion")!.Text);
                Press(view, "UseSuggestion");
                await Until(() => apply.IsEnabled);
                Assert.Equal("v1.2.4", input.Text);
                Assert.Equal("v1.2.3", (await sandbox.Git.Run("tag")).Trim());
                Press(view, "ApplyAction");
                await Idle(vm);
                Assert.Equal("v1.2.3\nv1.2.4", (await sandbox.Git.Run("tag")).Trim());
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }
}
