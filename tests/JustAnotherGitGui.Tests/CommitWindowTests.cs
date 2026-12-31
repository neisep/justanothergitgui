using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    [Theory]
    [InlineData("master", false)]
    [InlineData("main", true)]
    public async Task CommitWarningSupportsCancellationAndBothDestinations(string branch, bool direct)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        if (branch != "main") await sandbox.Git.Run("branch", "-m", branch);
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
        var parent = (await sandbox.Repo.Status()).Head;
        sandbox.Write("file", "staged");
        await sandbox.Repo.Stage();
        var file = sandbox.Write("file", "unstaged");

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                Assert.False(vm.Settings.WarnBeforeMainCommit);
                var more = view.FindControl<Button>("MoreButton")!;
                more.Flyout!.ShowAt(more);
                Press(view, "SettingsAction");
                await Answer(view, "Settings", "Save", inspect: dialog =>
                {
                    var option = dialog.GetLogicalDescendants().OfType<CheckBox>()
                        .Single(c => Equals(c.Content, "Warn before committing to main or master"));
                    option.IsChecked = true;
                });
                await Until(() => vm.Settings.WarnBeforeMainCommit);
                Assert.True(sandbox.Storage.Read("settings.json", new Preferences()).WarnBeforeMainCommit);
                vm.Summary = "Fix the repository picker";
                vm.Body = "Keep the draft details";
                var title = $"Commit to {branch}?";
                view.KeyPress(Key.Enter, RawInputModifiers.Control, default, null);
                await Answer(view, title, "Cancel");
                await Idle(vm);
                Assert.Equal("Commit cancelled", vm.Message);
                Assert.Equal(parent, vm.State.Head);
                Assert.Equal("Fix the repository picker", vm.Summary);
                Assert.Equal("Keep the draft details", vm.Body);
                Assert.Single(vm.Staged);

                view.UpdateLayout();
                var commit = view.GetVisualDescendants().OfType<Button>().Single(b => b.Command == vm.CommitCommand);
                var point = commit.TranslatePoint(new Point(42, 16), view)!.Value;
                view.MouseMove(point);
                view.MouseDown(point, MouseButton.Left);
                view.MouseUp(point, MouseButton.Left);
                await Until(() => view.OwnedWindows.Count > 0);
                var warning = Assert.Single(view.OwnedWindows);
                Assert.Equal(title, warning.Title);
                var controls = warning.GetLogicalDescendants().ToArray();
                var create = controls.OfType<Button>().Single(b => Equals(b.Content, "Create branch & commit"));
                var anyway = controls.OfType<Button>().Single(b => Equals(b.Content, "Commit anyway"));
                Assert.False(create.IsEnabled);
                Assert.False(anyway.IsDefault);
                if (!direct)
                {
                    Assert.Single(controls.OfType<TextBox>()).Text = "feature/picker";
                    await Until(() => create.IsEnabled);
                }
                Capture(warning, direct ? "commit-warning" : "branch-and-commit");
                (direct ? anyway : create).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Idle(vm);
                Assert.Equal(direct ? branch : "feature/picker", vm.Branch);
                Assert.NotEqual(parent, vm.State.Head);
                Assert.Equal(direct ? vm.State.Head : parent, (await sandbox.Git.Run("rev-parse", branch)).Trim());
                Assert.Equal("Fix the repository picker", vm.History[0].Summary);
                Assert.Equal("Keep the draft details", vm.History[0].Body.Trim());
                Assert.Equal("staged", await sandbox.Git.Run("show", "HEAD:file"));
                Assert.Equal("unstaged", File.ReadAllText(file));
                Assert.Empty(vm.Staged);
                Assert.Empty(vm.Summary);
                Assert.Empty(vm.Body);
                if (!direct)
                {
                    await vm.Toggle(vm.Pending);
                    vm.Summary = "next commit";
                    await vm.Commit();
                    Assert.False(vm.Failed, vm.Message);
                    Assert.Empty(view.OwnedWindows);
                    Assert.Equal("next commit", vm.History[0].Summary);
                }
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task CommitWarningKeepsAPendingMergeOnItsOwnBranch()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
        await sandbox.Git.Run("switch", "-c", "feature");
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "feature");
        await sandbox.Git.Run("switch", "main");
        await sandbox.Git.Run("merge", "--no-ff", "--no-commit", "feature");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                vm.Configure(new() { WarnBeforeMainCommit = true });
                Assert.True(vm.State.MergeInProgress);
                vm.Summary = "finish merge";
                var operation = vm.Commit();
                await Answer(view, "Commit to main?", "Commit anyway", inspect: dialog =>
                {
                    var controls = dialog.GetLogicalDescendants().ToArray();
                    Assert.Empty(controls.OfType<TextBox>());
                    Assert.DoesNotContain(controls.OfType<Button>(), b => b.IsDefault);
                });
                await operation;
                Assert.False(vm.Failed, vm.Message);
                Assert.False(vm.State.MergeInProgress);
                Assert.Equal("main", vm.Branch);
                Assert.Equal(2, (await sandbox.Repo.History())[0].Parents.Length);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MoveFromHistoryKeepsTheDraftAndRefreshesBothBranches(bool graph)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
        var parent = (await sandbox.Repo.Status()).Head;
        sandbox.Write("file", "committed");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("Fix the repository picker", "", false);
        var head = (await sandbox.Repo.Status()).Head;
        sandbox.Write("file", "more work");
        await sandbox.Repo.Stage();

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                vm.Summary = "next commit";
                vm.Body = "draft details";
                var last = view.FindControl<Button>("LastCommitButton")!;
                Assert.True(last.IsEffectivelyVisible);
                last.Flyout!.ShowAt(last);
                Press(view, "MoveAction");
                await Answer(view, "Move commit to new branch", "Cancel");
                await Idle(vm);
                Assert.Equal("Move cancelled", vm.Message);
                Assert.Equal("main", vm.Branch);
                Assert.Equal(head, vm.State.Head);

                if (graph)
                {
                    vm.ExpandHistory();
                    await Until(() => vm.Graph.Commits.Count == 2);
                }
                MenuItem RightClick(string hash)
                {
                    view.UpdateLayout();
                    var row = view.GetVisualDescendants().OfType<ListBoxItem>().Single(r => r.IsEffectivelyVisible &&
                        (graph ? r.DataContext is GraphRow g && g.Commit.Info.Hash == hash
                            : r.DataContext is CommitInfo info && info.Hash == hash));
                    var point = row.TranslatePoint(new Point(130, row.Bounds.Height / 2), view)!.Value;
                    view.MouseMove(point);
                    view.MouseDown(point, MouseButton.Right);
                    view.MouseUp(point, MouseButton.Right);
                    var menu = Assert.IsType<ContextMenu>(row.ContextMenu);
                    Assert.True(menu.IsOpen);
                    Assert.Equal(2, menu.Items.Count);
                    var undo = Assert.IsType<MenuItem>(menu.Items[1]);
                    Assert.Equal("Undo last commit…", undo.Header);
                    Assert.Equal(hash == head, undo.IsEnabled);
                    return Assert.IsType<MenuItem>(menu.Items[0]);
                }

                var older = RightClick(parent);
                Assert.False(older.IsEnabled);
                ((ContextMenu)older.Parent!).Close();
                var actions = (ContextMenu)RightClick(head).Parent!;
                var undoItem = Assert.IsType<MenuItem>(actions.Items[1]);
                undoItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                await Answer(view, "Undo last commit", "Cancel");
                await Idle(vm);
                Assert.Equal(head, vm.State.Head);
                actions.Close();
                if (graph) await Until(() => vm.Graph.Commits.Count == 2);
                var move = RightClick(head);
                Assert.True(move.IsEffectivelyEnabled);
                Assert.Equal("Move commit to new branch…", move.Header);
                move.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                await Until(() => view.OwnedWindows.Count > 0);
                var dialog = Assert.Single(view.OwnedWindows);
                var controls = dialog.GetLogicalDescendants().ToArray();
                var ok = controls.OfType<Button>().Single(b => Equals(b.Content, "Move commit"));
                Assert.False(ok.IsEnabled);
                Assert.Contains(controls.OfType<TextBlock>(), b => b.Text?.Contains(head[..7]) == true);
                Assert.Contains(controls.OfType<TextBlock>(), b => b.Text?.Contains(parent[..7]) == true);
                Assert.Single(controls.OfType<TextBox>()).Text = "feature/picker";
                await Until(() => ok.IsEnabled);
                Capture(dialog, "move-commit");
                ok.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Idle(vm);

                Assert.Equal("feature/picker", vm.Branch);
                Assert.Equal(head, vm.History[0].Hash);
                Assert.Equal(parent, (await sandbox.Git.Run("rev-parse", "main")).Trim());
                Assert.Equal("file", Assert.Single(vm.Staged).Path);
                Assert.Equal("next commit", vm.Summary);
                Assert.Equal("draft details", vm.Body);
                Assert.Equal(graph, vm.FullHistory);
                if (graph)
                {
                    await Until(() => vm.Graph.Commits.Any(r => r.Commit.Info.Hash == head &&
                        r.Commit.Refs.Any(reference => reference.Name == "HEAD → feature/picker")));
                    Assert.Contains(vm.Graph.Commits, r => r.Commit.Info.Hash == parent &&
                        r.Commit.Refs.Any(reference => reference.Name == "main"));
                }
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }
}
