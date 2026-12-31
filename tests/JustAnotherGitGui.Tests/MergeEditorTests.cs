using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Headless;
using Avalonia.VisualTree;
using AvaloniaEdit;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    private static CheckBox Block(MergeEditor editor, string name) =>
        editor.GetLogicalDescendants().OfType<CheckBox>().Single(b => b.Name == name);

    private static void Press(Control view, string name)
    {
        var button = view.FindControl<Button>(name)!;
        Assert.True(button.IsEffectivelyEnabled);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    private static async Task CreateConflicts(Sandbox sandbox, params string[] files)
    {
        await sandbox.Init();
        async Task WriteFiles(string value)
        {
            foreach (var name in files) sandbox.Write(name, $"start\n{value} {name}\nend\n");
            await sandbox.Repo.Stage();
            await sandbox.Repo.Commit(value, "", false);
        }
        await WriteFiles("base");
        await sandbox.Repo.Switch("topic", true);
        await WriteFiles("incoming");
        await sandbox.Repo.Switch("main", false);
        await WriteFiles("current");
        await Assert.ThrowsAsync<InvalidOperationException>(() => sandbox.Git.Run("merge", "topic"));
    }

    [Fact]
    public async Task RefreshKeepsAnUnresolvedDraftAndRetiresExternallyResolvedEditors()
    {
        using var sandbox = new Sandbox();
        await CreateConflicts(sandbox, "a.txt", "b.txt");
        sandbox.Write("extra.txt", "independent\n");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                vm.Summary = "Finish merge";
                vm.Filter = ".txt";
                Press(view, "StageVisible");
                await Idle(vm);
                Assert.Equal("extra.txt", Assert.Single(vm.Staged).Path);
                Assert.Equal(2, vm.Pending.Count(c => c.IsConflict));
                Assert.False(view.FindControl<Button>("StageVisible")!.IsEnabled);
                Assert.Contains("Resolve", vm.CommitHint);
                var host = view.FindControl<ContentControl>("MergeHost")!;
                vm.Selected = vm.Pending.Single(c => c.Path == "a.txt");
                Press(view, "ResolveButton");
                await Idle(vm);
                var editor = Assert.IsType<MergeEditor>(host.Content);
                Assert.Equal("1 unresolved", editor.FindControl<Button>("Progress")!.Content);
                Block(editor, "Incoming1").IsChecked = true;
                Assert.Equal("All resolved", editor.FindControl<Button>("Progress")!.Content);
                var draft = editor.Result;
                view.KeyPress(Key.F5, default, default, null);
                await Idle(vm);
                Assert.Same(editor, host.Content);
                Assert.Equal(draft, editor.Result);
                sandbox.Write("a.txt", "resolved by another tool\n");
                await sandbox.Git.Run("add", "--", "a.txt");
                await vm.Reload();
                Assert.Null(host.Content);
                Assert.False(host.IsVisible);
                Assert.Equal("resolved by another tool\n", await sandbox.Git.Run("show", ":a.txt"));
                vm.Selected = Assert.Single(vm.Pending);
                Press(view, "ResolveButton");
                await Idle(vm);
                Assert.True(host.IsVisible);
                await sandbox.Git.Run("rm", "-f", "--", "b.txt");
                await vm.Reload();
                Assert.Null(host.Content);
                Assert.False(host.IsVisible);
                Assert.False(File.Exists(Path.Combine(sandbox.Root, "b.txt")));
                Assert.Equal("Finish merge", vm.Summary);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(30));
    }

    [Fact]
    public async Task MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits()
    {
        using var sandbox = new Sandbox();
        const string first = "a.txt", second = "b.txt";
        await CreateConflicts(sandbox, first, second);
        var head = await sandbox.Git.Run("rev-parse", "HEAD");
        var secondPath = Path.Combine(sandbox.Root, second);
        var original = File.ReadAllText(secondPath);
        var secondStages = await sandbox.Repo.ConflictStages(second);

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                vm.Summary = "merge draft";
                Assert.Equal(2, vm.Pending.Count(c => c.IsConflict));
                vm.Filter = first;
                vm.Selected = Assert.Single(vm.Pending);
                var host = view.FindControl<ContentControl>("MergeHost")!;
                Press(view, "ResolveButton");
                await Idle(vm);
                var editor = Assert.IsType<MergeEditor>(host.Content);
                Assert.Equal("File 1 of 2", editor.FindControl<TextBlock>("FilePosition")!.Text);
                Assert.Equal("Save & Next", editor.FindControl<Button>("SaveButton")!.Content);
                Assert.False(editor.FindControl<Button>("SaveButton")!.IsEnabled);
                Block(editor, "Incoming1").IsChecked = true;
                var output = editor.FindControl<TextEditor>("Output")!;
                output.Document.Insert(0, "preface\n");
                output.Document.Insert(output.Text.IndexOf("incoming", StringComparison.Ordinal), "custom ");
                const string expected = "preface\nstart\ncustom incoming a.txt\nend\n";
                Assert.Equal(expected, editor.Result);
                Capture(view, "merge-next");

                var indexLock = sandbox.Write(".git/index.lock", "busy");
                Press(editor, "SaveButton");
                await Until(() => !vm.Busy);
                Assert.True(vm.Failed);
                Assert.Contains("Staging failed", vm.Message);
                Assert.Same(editor, host.Content);
                Assert.Equal(expected, editor.Result);
                Assert.Equal(2, vm.State.Changes.Count(c => c.IsConflict));
                Assert.Equal("busy", File.ReadAllText(indexLock));
                File.Delete(indexLock);

                Press(editor, "SaveButton");
                await Idle(vm);
                var last = Assert.IsType<MergeEditor>(host.Content);
                Assert.NotSame(editor, last);
                Assert.Equal(second, vm.Selected?.Path);
                Assert.Equal(second, last.FindControl<TextBlock>("PathLabel")!.Text);
                Assert.Equal("File 2 of 2", last.FindControl<TextBlock>("FilePosition")!.Text);
                Assert.Equal("Save and stage", last.FindControl<Button>("SaveButton")!.Content);
                Assert.False(last.FindControl<Button>("SaveButton")!.IsEnabled);
                Assert.Equal(expected, await sandbox.Git.Run("show", ":" + first));
                Assert.Equal(original, File.ReadAllText(secondPath));
                Assert.Equal(secondStages, await sandbox.Repo.ConflictStages(second));
                Assert.Equal(first, Assert.Single(vm.Staged).Path);
                Assert.False(vm.CanCommit);
                Assert.False(vm.CommitCommand.CanExecute(null));
                Assert.Equal(head, await sandbox.Git.Run("rev-parse", "HEAD"));
                Assert.Equal("merge draft", vm.Summary);

                // A manual resolution alone is valid. An empty line is still unresolved.
                var result = last.FindControl<TextEditor>("Output")!;
                Assert.Equal("start\n\nend\n", result.Text);
                result.Document.Insert(6, "  ");
                Assert.False(last.FindControl<Button>("SaveButton")!.IsEnabled);
                result.Document.Replace(6, 2, "manual replacement");
                Assert.True(last.FindControl<Button>("SaveButton")!.IsEnabled);
                Press(last, "SaveButton");
                await Idle(vm);
                Assert.False(host.IsVisible);
                Assert.True(view.FindControl<Grid>("Workspace")!.IsEffectivelyVisible);
                Assert.Equal("start\nmanual replacement\nend\n", await sandbox.Git.Run("show", ":" + second));
                Assert.Empty(await sandbox.Git.Run("ls-files", "-u"));
                Assert.Equal(2, vm.Staged.Length);
                Assert.True(vm.CanCommit);
                Assert.Equal(head, await sandbox.Git.Run("rev-parse", "HEAD"));
                Assert.True(File.Exists(Path.Combine(sandbox.Root, ".git", "MERGE_HEAD")));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(30));
    }

    [Theory]
    [InlineData("ours", "theirs", ConflictSide.Current, false, "ours")]
    [InlineData("ours\n", "theirs", ConflictSide.Incoming, false, "theirs")]
    [InlineData("ours", "theirs\n", ConflictSide.Incoming, false, "theirs\n")]
    [InlineData("ours", "theirs", ConflictSide.Current, true, "ours\n")]
    public async Task FinalConflictUsesTheSelectedBlobEndingUnlessEdited(string ours, string theirs,
        ConflictSide side, bool appendNewline, string expected)
    {
        using var box = new Sandbox();
        await box.Init();
        var file = box.Write("story", "initial\n");
        await box.Repo.Stage();
        await box.Repo.Commit("initial", "", false);
        await box.Repo.Switch("topic", true);
        box.Write("story", theirs);
        await box.Git.Run("commit", "-am", "topic");
        await box.Repo.Switch("main", false);
        box.Write("story", ours);
        await box.Git.Run("commit", "-am", "ours");
        await Assert.ThrowsAsync<InvalidOperationException>(() => box.Git.Run("merge", "topic"));
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                vm.Selected = Assert.Single(vm.Pending);
                Press(view, "ResolveButton");
                await Idle(vm);
                var editor = Assert.IsType<MergeEditor>(view.FindControl<ContentControl>("MergeHost")!.Content);
                Block(editor, side + "1").IsChecked = true;
                if (appendNewline)
                {
                    var output = editor.FindControl<TextEditor>("Output")!.Document;
                    output.Insert(output.TextLength, "\n");
                }
                Assert.Equal(expected, editor.Result);
                Press(editor, "SaveButton");
                await Idle(vm);
                Assert.False(vm.Failed, vm.Message);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
        Assert.Equal(expected, await File.ReadAllTextAsync(file));
        Assert.Equal(expected, await box.Git.Run("show", ":story"));
    }

    [Fact]
    public async Task MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences()
    {
        using var sandbox = new Sandbox();
        await CreateConflicts(sandbox, "same.txt");
        var head = await sandbox.Git.Run("rev-parse", "HEAD");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                vm.Summary = "Merge topic";
                Assert.False(vm.CanCommit);
                vm.Selected = Assert.Single(vm.Pending);
                Press(view, "ResolveButton");
                await Idle(vm);
                var editor = Assert.IsType<MergeEditor>(view.FindControl<ContentControl>("MergeHost")!.Content);
                Block(editor, "Current1").IsChecked = true;
                Press(editor, "SaveButton");
                await Idle(vm);
                Assert.Empty(vm.Pending);
                Assert.Empty(vm.Staged);
                Assert.Empty(await sandbox.Git.Run("ls-files", "-u"));
                Assert.Equal(head, await sandbox.Git.Run("rev-parse", "HEAD"));
                Assert.True(File.Exists(Path.Combine(sandbox.Root, ".git", "MERGE_HEAD")));
                Assert.True(vm.CommitCommand.CanExecute(null));
                await sandbox.Git.Run("merge", "--abort");
                await vm.Reload();
                Assert.False(vm.CommitCommand.CanExecute(null));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo()
    {
        using var sandbox = new Sandbox();
        const string text = "top\r\n<<<<<<< HEAD\r\nfirst\r\n=======\r\nother\r\n>>>>>>> topic\r\n" +
            "middle\r\n<<<<<<< HEAD\r\nlast\r\n=======\r\nnew\r\n>>>>>>> topic";
        var path = sandbox.Write("conflict", text);
        await Session.Value.Dispatch(async () =>
        {
            var editor = new MergeEditor("conflict", new Conflict(path));
            var view = new Window { Width = 1050, Height = 620, Content = editor };
            view.Show();
            try
            {
                var output = editor.FindControl<TextEditor>("Output")!;
                var save = editor.FindControl<Button>("SaveButton")!;
                var first = Block(editor, "Current1");
                var second = Block(editor, "Incoming2");
                Capture(view, "merge-blank");
                first.IsChecked = true;
                var before = editor.Result;
                output.TextArea.Focus();
                output.Select(0, output.Text.Length);
                view.KeyTextInput("replaced across both blocks");
                Assert.False(save.IsEnabled);
                Assert.False(first.IsEnabled);
                Assert.False(second.IsEnabled);
                view.KeyPress(Key.Z, RawInputModifiers.Control, default, null);
                Assert.Equal(before, editor.Result);
                Assert.True(first.IsEnabled);
                Assert.True(first.IsChecked);
                Assert.False(second.IsChecked);
                Assert.False(save.IsEnabled);
                second.IsChecked = true;
                Assert.True(save.IsEnabled);
                Assert.Equal("top\r\nfirst\r\nmiddle\r\nnew", editor.Result);
                output.Document.Insert(output.Document.TextLength, " tail");
                second.IsChecked = false;
                Assert.False(save.IsEnabled);
                Press(editor, "KeepEditButton");
                Assert.True(save.IsEnabled);
                Assert.EndsWith("new tail", editor.Result);
                output.Document.Insert(0, "<<<<<<<\nleft\n=======\nright\n>>>>>>>\n");
                Assert.False(save.IsEnabled);
                Assert.Equal(text, File.ReadAllText(path));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult()
    {
        using var sandbox = new Sandbox();
        var context = string.Concat(Enumerable.Range(1, 2450).Select(n => $"// {n}\n"));
        string Lines(string name) => string.Concat(Enumerable.Range(1, 80).Select(n => $"    {name}({n});\n"));
        string text = context + "<<<<<<< HEAD\n" + Lines("Current") + "=======\n" + Lines("Incoming")
            + ">>>>>>> topic\n" + context;
        var path = sandbox.Write("conflict", text);
        await Session.Value.Dispatch(async () =>
        {
            var editor = new MergeEditor("conflict", new Conflict(path));
            var view = new Window { Width = 1050, Height = 620, Content = editor };
            view.Show();
            try
            {
                var input = editor.FindControl<TextEditor>("IncomingText")!;
                var current = editor.FindControl<TextEditor>("CurrentText")!;
                var output = editor.FindControl<TextEditor>("Output")!;
                await Until(() => input.VerticalOffset > 10000);
                Assert.Equal(2, editor.GetLogicalDescendants().OfType<CheckBox>().Count());
                var left = Block(editor, "Incoming1");
                var right = Block(editor, "Current1");
                void Click(CheckBox box)
                {
                    // A scroll offset can change before the overlay's new bounds are arranged.
                    view.UpdateLayout();
                    Assert.True(box.IsVisible);
                    Assert.True(box.Bounds.Width > 0 && box.Bounds.Height > 0, box.Bounds.ToString());
                    var center = box.TranslatePoint(new Point(box.Bounds.Width / 2, box.Bounds.Height / 2), view)!.Value;
                    view.MouseMove(center);
                    Assert.True(box.IsPointerOver, $"No hit at {center} for {box.Name} ({box.Bounds})");
                    view.MouseDown(center, MouseButton.Left);
                    view.MouseUp(center, MouseButton.Left);
                }
                Click(left);
                Assert.Equal(context + Lines("Incoming") + context, editor.Result);
                var scroll = input.TextArea.TextView.GetVisualAncestors().OfType<ScrollViewer>().First();
                var start = input.VerticalOffset;
                scroll.Offset = new Vector(0, start + 450);
                await Until(() => current.VerticalOffset > start + 400 && output.VerticalOffset > start + 400);
                Capture(view, "merge-block-scroll");
                Assert.InRange(left.TranslatePoint(default, input)!.Value.Y, 0, 20);
                Click(right);
                Assert.Equal(context + Lines("Incoming") + Lines("Current") + context, editor.Result);
                Click(left);
                Assert.Equal(context + Lines("Current") + context, editor.Result);
                output.TextArea.Focus();
                output.Select(output.Text.IndexOf("Current(25)", StringComparison.Ordinal), 7);
                view.KeyTextInput("Custom");
                Assert.Contains("Custom(25)", editor.Result);
                Press(editor, "ClearButton");
                Assert.False(editor.FindControl<Button>("SaveButton")!.IsEnabled);
                Press(editor, "KeepEditButton");
                Assert.Contains("Custom(25)", editor.Result);
                Press(editor, "ClearButton");
                Press(editor, "ReplaceEditButton");
                Assert.False(right.IsChecked);
                Assert.False(editor.FindControl<Button>("SaveButton")!.IsEnabled);
                Press(editor, "UndoButton");
                Assert.True(right.IsChecked);
                Assert.Contains("Custom(25)", editor.Result);
                Assert.Equal(text, File.ReadAllText(path));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }
}
