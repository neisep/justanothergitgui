using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    [Fact]
    public async Task CommitShortcutRejectsExternalCheckoutWithWarningOff()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        await box.Git.Run("switch", "-c", "feature");
        box.Write("included", "first");
        await box.Repo.Stage();
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                vm.Configure(new() { AutoRefreshOnFocus = false, WarnBeforeMainCommit = false });
                var before = vm.State.Head;
                vm.Summary = "feature only";
                vm.Body = "keep this draft";
                await box.Git.Run("switch", "main");
                box.Write("extra", "second");
                await box.Repo.Stage();
                Assert.Equal("feature", vm.Branch);
                Assert.Single(vm.Staged);
                view.KeyPress(Key.Enter, RawInputModifiers.Control, default, null);
                await Until(() => !vm.Busy);
                Assert.True(vm.Failed);
                Assert.Equal(before, (await box.Git.Run("rev-parse", "main")).Trim());
                Assert.Equal("main", vm.Branch);
                Assert.Equal(2, vm.Staged.Length);
                Assert.Equal("feature only", vm.Summary);
                Assert.Equal("keep this draft", vm.Body);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task UndoChecksTheConfirmedBranchEvenWhenTipsMatch()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        await box.Git.Run("commit", "--allow-empty", "-m", "tip");
        var expected = (await box.Repo.Status()).Head;
        await box.Git.Run("branch", "release");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                var more = view.FindControl<Button>("LastCommitButton")!;
                more.Flyout!.ShowAt(more);
                var menu = view.FindControl<StackPanel>("LastCommitActions")!;
                var undo = menu.GetLogicalDescendants().OfType<TextBlock>()
                    .Single(t => t.Text == "Undo last commit…").FindLogicalAncestorOfType<Button>()!;
                undo.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Until(() => view.OwnedWindows.Count > 0);
                Assert.Equal("main", vm.Branch);
                await box.Git.Run("switch", "release");
                await Answer(view, "Undo last commit", "Undo last commit");
                await Until(() => !vm.Busy);
                Assert.True(vm.Failed);
                Assert.Equal("release", vm.Branch);
                Assert.Equal(expected, (await box.Git.Run("rev-parse", "release")).Trim());
                Assert.Equal(expected, (await box.Git.Run("rev-parse", "main")).Trim());

                more.Flyout.ShowAt(more);
                undo.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Answer(view, "Undo last commit", "Undo last commit");
                await Idle(vm);
                Assert.Equal(expected, (await box.Git.Run("rev-parse", "ORIG_HEAD")).Trim());
                Assert.Equal(expected, (await box.Git.Run("rev-parse", "main")).Trim());
                Assert.Equal("base", Assert.Single(vm.History).Summary);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InterruptedRestoreAndInvalidStartFolderKeepSessionAndLoginPreference(bool cancel)
    {
        using var box = new Sandbox();
        using var other = new Sandbox();
        await box.Init();
        await other.Init();
        var expected = new Models.Session { OpenRepos = [box.Root, other.Root], ActiveRepo = other.Root, RememberGitHub = true };
        box.Storage.Write("session.json", expected);
        var accounts = new TestAccounts { Stored = new Account("synthetic", "test") };
        var vm = new MainViewModel(box.Storage, accounts);
        if (cancel) vm.Tabs.CollectionChanged += (_, _) => vm.Cancel();
        await vm.Start(cancel ? null : Path.Combine(box.Folder, "missing"));
        Assert.True(vm.Failed);
        Assert.Equal(cancel ? 1 : 2, vm.Tabs.Count);
        Assert.Equal(cancel ? 0 : 1, accounts.Reads);
        vm.Close();
        var saved = box.Storage.Read("session.json", new Models.Session());
        Assert.Equal(expected.OpenRepos, saved.OpenRepos);
        Assert.Equal(expected.ActiveRepo, saved.ActiveRepo);
        Assert.True(saved.RememberGitHub);
    }
}

public sealed class WorkspaceSafetyTests
{
    [Fact]
    public async Task CommitProtectsTheDisplayedParentEvenWhenTheIndexIsUnchanged()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        box.Write("entry", "staged");
        await box.Repo.Stage();
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Summary = "reviewed parent";
        var next = (await box.Git.Run("commit-tree", "HEAD^{tree}", "-p", "HEAD", "-m", "external")).Trim();
        await box.Git.Run("update-ref", "refs/heads/main", next, vm.State.Head);
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Equal(next, vm.State.Head);
        Assert.Equal("external", vm.History[0].Summary);
        Assert.Equal("reviewed parent", vm.Summary);
        Assert.Equal("staged", await box.Git.Run("show", ":entry"));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public async Task CommitDetectsRestagedContentsAndModesBeforeConfirmation(bool warn, bool modeOnly)
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        box.Write("entry", "reviewed\n");
        await box.Repo.Stage();
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Configure(new() { AutoRefreshOnFocus = false, WarnBeforeMainCommit = warn });
        var prompts = 0;
        vm.ConfirmMainCommit = _ =>
        {
            prompts++;
            return Task.FromResult<(bool, string?)>((true, null));
        };
        var before = vm.State.Head;
        var files = vm.Staged;
        vm.Summary = "reviewed change";
        vm.Body = "description";
        if (modeOnly)
        {
            await box.Git.Run("config", "core.filemode", "false");
            await box.Git.Run("update-index", "--chmod=+x", "entry");
        }
        else
        {
            box.Write("entry", "not reviewed\n");
            await box.Repo.Stage();
        }
        Assert.Contains(vm.Rows, row => row.Right == "+reviewed");
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Contains("index changed", vm.Message);
        Assert.Equal(0, prompts);
        Assert.Equal(before, (await box.Git.Run("rev-parse", "main")).Trim());
        Assert.Equal("reviewed change", vm.Summary);
        Assert.Equal("description", vm.Body);
        Assert.Same(files, vm.Staged);
        if (!modeOnly) Assert.Contains(vm.Rows, row => row.Right == "+not reviewed");
        await vm.Commit();
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal(warn ? 1 : 0, prompts);
        Assert.Empty(vm.Summary);
        Assert.Empty(vm.Body);
        Assert.NotEqual(before, vm.State.Head);
    }

    [Fact]
    public async Task CommitAndUndoProtectAResolvedMergeAndItsParent()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        var parent = (await box.Repo.Status()).Head;
        await box.Git.Run("switch", "-c", "topic");
        await box.Git.Run("commit", "--allow-empty", "-m", "incoming");
        await box.Git.Run("switch", "main");
        await box.Git.Run("merge", "--no-ff", "--no-commit", "topic");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        Assert.True(vm.State.MergeInProgress);
        Assert.Empty(vm.State.Changes);
        await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.Undo(parent, "main"));
        Assert.Equal(parent, (await box.Repo.Status()).Head);
        vm.Summary = "finish merge";
        box.Write(".git/MERGE_HEAD", parent + "\n");
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Equal(parent, (await box.Repo.Status()).Head);
        Assert.True(vm.State.MergeInProgress);
        Assert.Equal("finish merge", vm.Summary);
    }

    [Fact]
    public async Task RestoreRequiresCheckoutRootsButExplicitOpenAllowsSubfolders()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        var nested = Directory.CreateDirectory(Path.Combine(box.Root, "nested")).FullName;
        await new GitCli(nested).Run("init", "-b", "main");
        var linked = Path.Combine(box.Folder, "linked");
        await box.Git.Run("worktree", "add", "-b", "feature", "--", linked);
        box.Storage.Write("session.json", new Session { OpenRepos = [nested, linked], ActiveRepo = linked });
        Directory.Move(Path.Combine(nested, ".git"), Path.Combine(box.Folder, "removed"));
        var vm = new MainViewModel(box.Storage);
        await vm.Start(null);
        Assert.True(vm.Failed);
        Assert.Contains(nested, vm.Message);
        Assert.Equal(linked, Assert.Single(vm.Tabs).Path);
        Assert.Equal("feature", vm.Branch);
        await vm.Run("Open", ct => vm.Open(nested, ct));
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal(box.Root, vm.Root);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RefreshCancellationInterruptsRunningDiffAndAllowsRetry(bool afterStage)
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("file", "base\n");
        await box.Repo.Stage();
        await box.Repo.Commit("initial", "", false);
        box.Write("file", "changed\n");
        box.Write("other", "separate");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Summary = "keep";
        Assert.Contains(vm.Rows, row => row.Right == "+changed");
        // A different file size makes status cheap. Git runs the clean filter when reading the diff.
        box.Write(".git/info/attributes", "file filter=delayed\n");
        await box.Git.Run("config", "filter.delayed.clean", """
            touch .git/started
            i=0
            while test "$i" -lt 200 && ! test -f .git/release; do
                sleep 0.05
                i=$((i + 1))
            done
            cat
            """.ReplaceLineEndings("\n"));
        box.Write("file", "updated again\n");
        var operation = afterStage ? vm.Toggle(vm.Pending.Where(c => c.Path == "other")) : vm.Reload();
        try
        {
            await HistoryTests.WaitUntil(() => File.Exists(Path.Combine(box.Root, ".git/started")));
            vm.Cancel();
            await operation.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.False(vm.Busy);
            Assert.True(vm.Failed);
            Assert.Equal("Operation cancelled", vm.Message);
            Assert.Empty(vm.Rows);
            Assert.Equal("keep", vm.Summary);
            if (afterStage) Assert.Equal("other", Assert.Single(vm.Staged).Path);
        }
        finally
        {
            box.Write(".git/release", "");
            await operation;
        }
        await vm.Reload();
        Assert.False(vm.Failed, vm.Message);
        Assert.Contains(vm.Rows, row => row.Right == "+updated again");
    }

    [Fact]
    public async Task HistoryKeepsTheSelectedCommitAndFileAcrossAPageBoundary()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("a", "first\n");
        box.Write("b", "selected\n");
        await box.Repo.Stage();
        await box.Repo.Commit("root", "", false);
        var target = (await box.Repo.Status()).Head;
        var tree = (await box.Git.Run("write-tree")).Trim();
        var parent = target;
        for (int i = 1; i < 100; i++)
            parent = (await box.Git.Run("commit-tree", tree, "-p", parent, "-m", $"commit {i}")).Trim();
        await box.Git.Run("update-ref", "refs/heads/main", parent);
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.ExpandHistory();
        var graph = vm.Graph;
        await HistoryTests.WaitUntil(() => graph.SelectedCommit != null);
        Assert.Equal(100, graph.Commits.Count);
        graph.SelectedCommit = graph.Commits[^1];
        await HistoryTests.WaitUntil(() => graph.Files.Length == 2);
        graph.SelectedFile = graph.Files[1];
        await HistoryTests.WaitUntil(() => graph.Rows.Any(r => r.Left == "+selected"));
        await box.Git.Run("commit", "--allow-empty", "-m", "new");
        await vm.RefreshOnFocus();
        await HistoryTests.WaitUntil(() => graph.SelectedCommit != null);
        Assert.Equal(target, graph.SelectedCommit!.Commit.Info.Hash);
        Assert.Equal(101, graph.Commits.Count);
        await HistoryTests.WaitUntil(() => graph.Rows.Any(r => r.Left == "+selected"));
        Assert.Equal("b", graph.SelectedFile!.Path);
        vm.Close();
    }

    [Fact]
    public async Task HistoryDoesNotSubstituteANewCommitAfterAmend()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "selected");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        var old = vm.History[0].Hash;
        await box.Git.Run("commit", "--allow-empty", "--amend", "-m", "replacement");
        vm.Inspect(old);
        await HistoryTests.WaitUntil(() => vm.Graph.Message != "Loading history…");
        Assert.Null(vm.Graph.SelectedCommit);
        Assert.Empty(vm.Graph.Rows);
        Assert.Contains("no longer in history", vm.Graph.Message);
        vm.Graph.SelectedCommit = Assert.Single(vm.Graph.Commits);
        Assert.Empty(vm.Graph.Message);
        await HistoryTests.WaitUntil(() => vm.Graph.DetailMessage == "No files changed in this commit");
        vm.Close();
    }
}
