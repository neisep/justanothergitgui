using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class FileTreeTests
{
    [Fact]
    public void CompactsCountsAndRestoresAfterFiltering()
    {
        Change[] files = [new("src/app/A/name.cs", 'M', false), new("README", 'M', false),
            new("src/app/B/name.cs", '?', false), new("src/app/A/other.cs", '?', false)];
        var tree = new FileTree();
        tree.Update(files, true);
        Assert.Equal(["src/app", "A", "name.cs", "other.cs", "B", "name.cs", "README"], tree.Rows.Select(r => r.Name));
        Assert.Equal("3", tree.Rows[0].DisplayCode);
        Assert.Equal("2", tree.Rows[1].DisplayCode);
        Assert.Equal(2, tree.Rows[2].Depth);
        tree.Toggle(tree.Rows[1]);
        Assert.Equal(5, tree.Rows.Length);
        Assert.Equal([files[0], files[3]], tree.Rows[1].Files);
        tree.Update([files[0], files[2]], true, "name");
        Assert.Equal(5, tree.Rows.Length);
        tree.ExpandAll(false);
        Assert.Equal("2", Assert.Single(tree.Rows).DisplayCode);
        tree.Update(files, true);
        Assert.False(tree.Rows[1].Expanded);
        tree.Update(files, false);
        Assert.Same(files, tree.Rows);
        Assert.Equal("name.cs", tree.Rows[0].Name);
        Assert.Equal(Path.Combine("src", "app", "A"), tree.Rows[0].File!.Folder);
        Assert.Equal("README", tree.Rows[1].Name);
        Assert.Empty(tree.Rows[1].File!.Folder);
        tree.Update([files[0], files[3]], true);
        Assert.Equal("src/app/A", Assert.Single(tree.Rows).Name);
        tree.ExpandAll(true);
        Assert.Equal(3, tree.Rows.Length);
        tree.Update([], true);
        Assert.Empty(tree.Rows);
    }

    [Fact]
    public async Task FolderSkipsConflictsAndNestedRepositoriesAndReportsGitErrors()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("dir/conflict", "base\n");
        await box.Repo.Stage();
        await box.Repo.Commit("initial", "", false);
        await box.Repo.Switch("topic", true);
        box.Write("dir/conflict", "topic\n");
        await box.Repo.Stage();
        await box.Repo.Commit("topic", "", false);
        await box.Repo.Switch("main", false);
        box.Write("dir/conflict", "main\n");
        await box.Repo.Stage();
        await box.Repo.Commit("main", "", false);
        await Assert.ThrowsAnyAsync<InvalidOperationException>(() => box.Git.Run("merge", "topic"));
        var conflicts = await box.Git.Run("ls-files", "-u");
        Assert.NotEmpty(conflicts);
        await box.Git.Run("init", "dir/nested");
        box.Write("dir/[literal]", "ok");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        var tree = new FileTree();
        tree.Update(vm.Pending, true);
        Assert.Contains(tree.Rows[0].Files, f => !f.CanToggle);
        var lockFile = box.Write(".git/index.lock", "");
        await vm.Toggle(tree.Rows[0].Files);
        Assert.True(vm.Failed);
        Assert.Contains("index.lock", vm.Message);
        File.Delete(lockFile);
        await vm.Toggle(tree.Rows[0].Files);
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal("dir/[literal]", Assert.Single(vm.Staged).Path);
        Assert.Equal(conflicts, await box.Git.Run("ls-files", "-u"));
    }
}

public sealed partial class WindowTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FileTreeSelectionAndDoubleClick(bool tree)
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("a/file", "one");
        box.Write("b/file", "two");
        box.Write("root", "three");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            vm.Configure(new() { FileTreeView = tree });
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                var list = view.FindControl<FileList>("Changes")!;
                void Click(string path, RawInputModifiers modifiers = default)
                {
                    view.UpdateLayout();
                    var row = list.GetRealizedContainers().Single(c => c.DataContext is IFileRow r && r.Path == path);
                    var point = row.TranslatePoint(new Point(80, 16), view)!.Value;
                    view.MouseMove(point);
                    view.MouseDown(point, MouseButton.Left, modifiers);
                    view.MouseUp(point, MouseButton.Left, modifiers);
                }
                Click("a/file");
                Click("b/file", RawInputModifiers.Control);
                Assert.Equal(2, list.SelectedItems!.Count);
                view.KeyPress(Key.S, RawInputModifiers.Control, default, null);
                view.KeyRelease(Key.S, RawInputModifiers.Control, default, null);
                await Idle(vm);
                Assert.Equal("root", Assert.Single(vm.Pending).Path);
                Click("root");
                Click("root");
                await Idle(vm);
                Assert.Equal(3, vm.Staged.Length);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(15));
    }

    [Fact]
    public async Task CompactListsLeaveBothSectionsAndCommitControlsAccessible()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("staged", "ready");
        await box.Repo.Stage();
        box.Write("a", "first");
        box.Write("b", "second");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm, Width = 1050, Height = 620 };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                var pending = view.FindControl<FileList>("Changes")!;
                var staged = view.FindControl<FileList>("Index")!;
                var commit = view.FindControl<Button>("CommitButton")!;
                void CheckLayout(int visiblePending)
                {
                    view.UpdateLayout();
                    Assert.True(pending.Bounds.Height >= 33 * visiblePending, pending.Bounds.ToString());
                    Assert.True(staged.Bounds.Height >= 33, staged.Bounds.ToString());
                    var end = staged.TranslatePoint(new Point(0, staged.Bounds.Height), view)!.Value.Y;
                    var button = commit.TranslatePoint(default, view)!.Value;
                    Assert.InRange(button.Y, end, view.Height - commit.Bounds.Height);
                }
                CheckLayout(2);
                vm.Summary = "Keep this draft";
                vm.Sidebar = false;
                view.KeyPress(Key.Enter, RawInputModifiers.Control, default, null);
                await Idle(vm);
                Assert.True(vm.NoHistory);
                Assert.Equal("Keep this draft", vm.Summary);
                view.KeyPress(Key.L, RawInputModifiers.Control, default, null);
                Assert.True(vm.Sidebar);
                for (var i = 0; i < 80; i++) box.Write($"file-{i}", "pending");
                await vm.Reload();
                CheckLayout(2);
                vm.Configure(vm.Settings with { CommitMessageRuleset = "conventional_commits" });
                await vm.Toggle(vm.Pending.Take(40));
                CheckLayout(1);
                Assert.Equal(41, vm.Staged.Length);
                Assert.Equal(42, vm.Pending.Length);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task FileTreeWorkspaceAndHistory()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("app/core/views/one/RepeatedNameWithAVeryLongSuffix.cs", "one\n");
        box.Write("app/core/views/two/RepeatedNameWithAVeryLongSuffix.cs", "two\n");
        box.Write("app/core/service.cs", "hidden\n");
        box.Write("app/main.cs", "main\n");
        for (int i = 0; i < 400; i++) box.Write($"tests/group{i / 10:D2}/file{i}.cs", "test\n");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm, Width = 1050 };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                var pending = view.FindControl<FileList>("Changes")!;
                var staged = view.FindControl<FileList>("Index")!;
                void Click(Control control, double x)
                {
                    view.UpdateLayout();
                    var point = control.TranslatePoint(new Point(x, 16), view)!.Value;
                    view.MouseMove(point);
                    view.MouseDown(point, MouseButton.Left);
                    view.MouseUp(point, MouseButton.Left);
                    view.UpdateLayout();
                }
                var toggle = view.FindControl<Button>("FolderToggle")!;
                Assert.True(toggle.IsEffectivelyVisible);
                Assert.Equal("Collapse all folders", ToolTip.GetTip(toggle));
                Capture(view, "tree-many");
                Assert.True(pending.ItemCount > 400);
                Assert.InRange(pending.GetRealizedContainers().Count(), 1, 50);
                Click(pending, 60);
                Assert.False(((IFileRow)pending.Items[0]!).Expanded);
                Assert.Equal("Expand all folders", ToolTip.GetTip(toggle));
                Assert.Empty(vm.Staged);
                view.KeyPress(Key.Right, default, default, null);
                view.KeyRelease(Key.Right, default, default, null);
                Assert.True(((IFileRow)pending.Items[0]!).Expanded);
                view.KeyPress(Key.Left, default, default, null);
                view.KeyRelease(Key.Left, default, default, null);
                Assert.False(((IFileRow)pending.Items[0]!).Expanded);
                await vm.Reload();
                Assert.False(((IFileRow)pending.Items[0]!).Expanded);
                vm.Filter = "repeated";
                Assert.Equal(5, pending.ItemCount);
                Capture(view, "tree-filter");
                Click(pending, 60);
                Capture(view, "tree-click");
                Assert.Equal(1, pending.ItemCount);
                Click(pending, pending.Bounds.Width - 16);
                await Idle(vm);
                Assert.Equal(2, vm.Staged.Length);
                Assert.All(vm.Staged, f => Assert.Contains("Repeated", f.Path));
                vm.Filter = "";
                Assert.False(((IFileRow)pending.Items[0]!).Expanded);
                await vm.Toggle(vm.Pending.Where(f => f.Path == "app/core/service.cs"));
                vm.Filter = "repeated";
                Click(staged, staged.Bounds.Width - 16);
                await Idle(vm);
                vm.Filter = "";
                Assert.Equal("app/core/service.cs", Assert.Single(vm.Staged).Path);
                Click(toggle, 12);
                Assert.True(pending.ItemCount > 400);
                Assert.Equal(2, staged.ItemCount);
                Assert.Equal("Collapse all folders", ToolTip.GetTip(toggle));
                Click(toggle, 12);
                Assert.Equal(2, pending.ItemCount);
                Assert.Equal(1, staged.ItemCount);
                Assert.Equal("Expand all folders", ToolTip.GetTip(toggle));
                Click(toggle, 12);
                Assert.Equal(2, staged.ItemCount);
                await vm.Toggle(vm.Staged);
                Assert.Empty(vm.Staged);
                Assert.Equal(404, vm.Pending.Length);
                Click(view.FindControl<Button>("ListMode")!, 12);
                Assert.Equal(404, pending.ItemCount);
                Assert.False(toggle.IsVisible);
                var reopened = new MainViewModel(box.Storage);
                await reopened.Start(box.Root);
                Assert.False(reopened.TreeView);
                Click(view.FindControl<Button>("TreeMode")!, 12);
                Assert.True(toggle.IsVisible);
                vm.Filter = "no-matching-file";
                Assert.False(toggle.IsVisible);
                vm.Filter = "";
                await box.Repo.Stage();
                await box.Repo.Commit("all files", "", false);
                await vm.Reload();
                vm.Inspect(vm.State.Head);
                var history = view.FindControl<HistoryView>("HistoryPreview")!.FindControl<FileList>("FileRows")!;
                await Until(() => history.ItemCount > 400);
                history.SelectedIndex = history.Items.Cast<IFileRow>().ToList().FindIndex(r => r.File?.Path.Contains("/two/") == true);
                await Until(() => vm.Graph.Rows.Any(r => r.Left == "+two"));
                Capture(view, "tree-history");
                var historyToggle = view.FindControl<HistoryView>("HistoryPreview")!.FindControl<Button>("FolderToggle")!;
                Assert.True(historyToggle.IsEffectivelyVisible);
                Assert.Equal("Collapse all folders", ToolTip.GetTip(historyToggle));
                Click(historyToggle, 10);
                Assert.Equal(2, history.ItemCount);
                Assert.Equal("Expand all folders", ToolTip.GetTip(historyToggle));
                Click(historyToggle, 10);
                Assert.True(history.ItemCount > 400);
                view.UpdateLayout();
                Assert.DoesNotContain(history.GetVisualDescendants().OfType<Button>(), b => b.IsEffectivelyVisible && b.Classes.Contains("fileAction"));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(30));
    }
}
