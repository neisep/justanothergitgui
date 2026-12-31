using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Styling;
using Avalonia.VisualTree;
using AvaloniaEdit;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    private static readonly Lazy<HeadlessUnitTestSession> Session = new(() => HeadlessUnitTestSession.StartNew(typeof(WindowTests)));

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
        .ConfigureFonts(fonts => fonts.AddFontCollection(new Icons()));

    [Fact]
    public async Task MenuActionsFollowTheActiveBranchAndOrigin()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                bool Visible(string name) => view.FindControl<Button>(name)!.IsVisible;
                var more = view.FindControl<Button>("MoreButton")!;
                more.Flyout!.ShowAt(more);
                var actions = view.FindControl<StackPanel>("MoreActions")!;
                Assert.Equal(3, actions.Children.OfType<Button>().Count(b => b.IsVisible));
                Assert.False(Visible("LastCommitButton"));
                more.Flyout.Hide();

                await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
                await vm.Reload();
                Assert.True(vm.CanCreateTag);
                Assert.True(vm.CanAddOrigin);
                Assert.True(Visible("LastCommitButton"));
                Assert.False(vm.CanMoveTip);
                await sandbox.Repo.AddOrigin("git@github.com:example/repo.git");
                await sandbox.Git.Run("switch", "-c", "feature");
                await vm.Reload();
                Assert.False(vm.CanCreateTag);
                Assert.False(vm.CanAddOrigin);
                Assert.True(vm.CanReset);
                Assert.False(vm.CanOpenPullRequest);

                await sandbox.Git.Run("switch", "--detach");
                await vm.Reload();
                Assert.False(Visible("LastCommitButton"));
                Assert.False(vm.CanOpenPullRequest);
                Assert.False(vm.CanReset);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task Workspace()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("src/Services/GitService.cs", "public class GitService\n{\n    public string Name => \"Git\";\n}\n");
        sandbox.Write("README.md", "# Just Another Git GUI\n");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        sandbox.Write("src/Services/GitService.cs", "public class GitService\n{\n    public string Name => \"Git CLI\";\n    public bool CanCommit => true;\n}\n");
        sandbox.Write("docs/review/long-file-name-without-ambiguous-truncation.md", "Details");
        sandbox.Write("README.md", "# Git client\n");
        await sandbox.Repo.Stage("README.md");
        sandbox.Write("README.md", "# Git client\nMore changes\n");
        var session = Session.Value;
        await session.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            Capture(view, "welcome");
            view.Width = 1050;
            view.Height = 620;
            Capture(view, "welcome-compact");
            view.Width = 1440;
            view.Height = 900;
            await vm.Start(sandbox.Root);
            Assert.False(vm.Failed, vm.Message);
            Assert.Equal(3, vm.Pending.Count());
            Assert.Single(vm.Staged);
            Assert.Equal("initial", Assert.Single(vm.History).Summary);
            Assert.True(vm.Split);
            vm.Summary = "feat: support Git CLI";
            vm.Selected = vm.Pending.Single(c => c.Name == "GitService.cs");
            for (var i = 0; vm.Rows.Length == 0 && i < 100; i++) await Task.Delay(20);
            Assert.NotEmpty(vm.Rows);
            view.RequestedThemeVariant = ThemeVariant.Dark;
            Capture(view, "dark");
            view.RequestedThemeVariant = ThemeVariant.Light;
            view.Width = 1050;
            view.Height = 620;
            vm.Split = vm.Wrap = true;
            Capture(view, "light");
            Assert.True(view.FindControl<ListBox>("Changes")!.Bounds.Width > 0);
            view.KeyPress(Key.L, RawInputModifiers.Control, default, null);
            Assert.True(view.FindControl<TextBox>("Subject")!.IsFocused);
            view.KeyPress(Key.S, RawInputModifiers.Control, default, null);
            await Idle(vm);
            Assert.Equal(2, vm.Staged.Count());
            view.KeyPress(Key.Enter, RawInputModifiers.Control, default, null);
            await Idle(vm);
            Assert.Empty(vm.Staged);
            Assert.Equal("feat: support Git CLI", vm.History[0].Summary);
            Assert.Equal("# Git client\n", await sandbox.Git.Run("show", "HEAD:README.md"));
            Assert.Contains("More changes", File.ReadAllText(Path.Combine(sandbox.Root, "README.md")));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task SmallDesktopKeepsPushCountAndCommitButtonInView()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "Unpublished");
        await sandbox.Repo.AddOrigin(Path.Combine(sandbox.Folder, "remote.git"));
        await sandbox.Git.Run("switch", "-c", "feature/keep-long-branch-names-out-of-the-toolbar-actions");
        sandbox.Write("file.txt", "ready");
        await sandbox.Repo.Stage();
        var path = Path.Combine(sandbox.Folder, "a-long-repository-name-that-must-fit-in-the-toolbar");
        Directory.Move(sandbox.Root, path);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm, Width = 960, Height = 620 };
            view.Show();
            try
            {
                await vm.Start(path);
                vm.Summary = "Keep the commit form accessible";
                Capture(view, "small-desktop");
                Assert.Equal(960, view.ClientSize.Width);
                var badge = view.FindControl<Border>("PushBadge")!;
                Assert.Equal("1", Assert.IsType<TextBlock>(badge.Child).Text);
                foreach (var control in new Control[] { badge, view.FindControl<Button>("MoreButton")!,
                             view.FindControl<Button>("CommitButton")! })
                {
                    Assert.True(control.IsEffectivelyVisible && control.IsEffectivelyEnabled);
                    var top = control.TranslatePoint(default, view)!.Value;
                    Assert.InRange(top.X, 0, view.ClientSize.Width - control.Bounds.Width);
                    Assert.InRange(top.Y, 0, view.ClientSize.Height - control.Bounds.Height);
                }
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task SplitDiffKeepsColumnsAlignedWithLongLines(bool existing, bool replacement)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var paragraph = new string('x', 240);
        if (existing)
        {
            // Filling an existing empty file is still a modification, even with only '+' lines.
            sandbox.Write("README.md", replacement ? $"# Before\n{paragraph}A\nshort\n" : "");
            await sandbox.Repo.Stage();
        }
        sandbox.Write("README.md", $"# After\nshort text\n{paragraph}B\n");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm, Width = 1050, Height = 620 };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                await Until(() => vm.Rows.Length > 0);
                var patch = view.FindControl<ListBox>("Patch")!;
                IEnumerable<TextBlock> Labels(int row) => patch.ContainerFromIndex(row)!.GetVisualDescendants().OfType<TextBlock>();
                TextBlock Label(int row, string text) => Labels(row).Single(t => t.Text == text);
                Point Position(TextBlock label) => label.TranslatePoint(default, patch)!.Value;

                var sampleName = replacement ? "replacement" : existing ? "insertions" : "new";
                Capture(view, $"diff-split-{sampleName}");
                var scroll = patch.GetVisualDescendants().OfType<ScrollViewer>().Single();
                void CheckColumns()
                {
                    var newColumn = existing ? scroll.Viewport.Width / 2 : 0;
                    for (var i = 1; i <= 3; i++)
                    {
                        var numbers = Labels(i).Where(t => t.Text == i.ToString()).ToArray();
                        Assert.Equal(replacement ? 2 : 1, numbers.Length);
                        Assert.InRange(Position(numbers[^1]).X, newColumn - 1, newColumn + 1);
                        if (replacement) Assert.InRange(Position(numbers[0]).X, 0, 1);
                    }
                }
                CheckColumns();
                Assert.True(scroll.Extent.Width > scroll.Viewport.Width);
                scroll.Offset = new Vector(scroll.Extent.Width - scroll.Viewport.Width, 0);
                Capture(view, $"diff-scrolled-{sampleName}");
                using var frame = view.GetLastRenderedFrame()!;
                using var pixels = frame.Lock();
                Assert.Equal(32, pixels.Format.BitsPerPixel);
                var stride = pixels.RowBytes / sizeof(int);
                var colors = new int[stride * pixels.Size.Height];
                System.Runtime.InteropServices.Marshal.Copy(pixels.Address, colors, 0, colors.Length);
                void CheckEnd(TextBlock text, double edge)
                {
                    Assert.InRange(Position(text).X + text.DesiredSize.Width, edge - 2, edge + 1);
                    // A stale clip can hide a correctly positioned line. Look for glyphs
                    // near the end without relying on a particular font or theme color.
                    var end = text.TranslatePoint(new Point(text.DesiredSize.Width, 0), view)!.Value;
                    var pixel = PixelPoint.FromPoint(end, view.RenderScaling);
                    var sample = Enumerable.Range(pixel.Y, (int)(text.Bounds.Height * view.RenderScaling))
                        .SelectMany(y => new ArraySegment<int>(colors, y * stride + pixel.X - 30, 20));
                    Assert.Equal(2, sample.Distinct().Take(2).Count());
                }
                CheckEnd(Label(3, paragraph + "B"), scroll.Viewport.Width);
                if (replacement) CheckEnd(Label(2, paragraph + "A"), scroll.Viewport.Width / 2);

                vm.Wrap = true;
                view.Width = 1440;
                Capture(view, $"diff-wrap-{sampleName}");
                CheckColumns();
                Assert.Equal(0, scroll.Offset.X);
                Assert.True(scroll.Extent.Width <= scroll.Viewport.Width);
                var wrapped = Label(3, paragraph + "B");
                Assert.True(wrapped.Bounds.Height > Label(1, "# After").Bounds.Height);
                Assert.Equal(Position(wrapped).Y, Position(Label(3, "+")).Y);
                Assert.All(Labels(3).Where(t => t.Text == "3"), n => Assert.Equal(Position(wrapped).Y, Position(n).Y));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Fact]
    public async Task AddedAndDeletedFilesUseFullWidthAndKeepTheComparisonMode()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("removed.md", "removed\n");
        sandbox.Write("gone.md", "gone\n");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("Initial files", "", false);
        File.Delete(Path.Combine(sandbox.Root, "removed.md"));
        File.Delete(Path.Combine(sandbox.Root, "gone.md"));
        sandbox.Write("README.md", "staged\n");
        await sandbox.Repo.Stage("README.md", "gone.md");
        sandbox.Write("README.md", "working\n");
        sandbox.Write("fresh.md", "fresh\n");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                var patch = view.FindControl<ListBox>("Patch")!;
                var mode = view.GetVisualDescendants().OfType<Button>().Single(b => b.Command == vm.ToggleSplitCommand);
                var modified = vm.Pending.Single(f => f.Path == "README.md");
                var files = new[]
                {
                    (vm.Pending.Single(f => f.Code == '?'), "+", "fresh"),
                    (vm.Staged.Single(f => f.Code == 'A'), "+", "staged"),
                    (vm.Pending.Single(f => f.Code == 'D'), "-", "removed"),
                    (vm.Staged.Single(f => f.Code == 'D'), "-", "gone")
                };
                foreach (var split in new[] { true, false })
                {
                    if (vm.Split != split) vm.ToggleSplitCommand.Execute(null);
                    foreach (var (file, marker, content) in files)
                    {
                        vm.Selected = file;
                        await Until(() => vm.Rows.Any(r => r.Left == marker + content || r.Right == marker + content));
                        Capture(view, $"diff-{file.Status}-{file.Staged}-{split}");
                        Assert.False(mode.IsVisible);
                        Assert.Equal(split, vm.Split);
                        CheckFullWidthLine(patch, marker, content);
                    }

                    vm.Selected = modified;
                    await Until(() => vm.Rows.Any(r => r.Added));
                    view.UpdateLayout();
                    Assert.True(mode.IsVisible);
                    Assert.Equal(split, vm.Split);
                    Assert.Equal(split ? 2 : 3, vm.Rows.Length);
                }
                vm.Selected = null;
                view.UpdateLayout();
                Assert.False(mode.IsVisible);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    private static void CheckFullWidthLine(ListBox patch, string marker, string content)
    {
        var labels = patch.ContainerFromIndex(1)!.GetVisualDescendants().OfType<TextBlock>().ToArray();
        var number = Assert.Single(labels, t => t.Text == "1");
        Assert.InRange(number.TranslatePoint(default, patch)!.Value.X, 0, 1);
        Assert.Contains(labels, t => t.Text == marker);
        var text = Assert.Single(labels, t => t.Text == content);
        var end = text.TranslatePoint(new Point(text.Bounds.Width, 0), patch)!.Value.X;
        Assert.InRange(end, patch.Bounds.Width - 1, patch.Bounds.Width + 1);
    }

    [Fact]
    public async Task DiffOptionsRevealPatchMetadataWithoutChangingTheSelection()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("file.txt", "before\n");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("Initial file", "", false);
        sandbox.Write("file.txt", "after\n");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                await Until(() => vm.Rows.Length > 0);
                var selected = vm.Selected;
                var collapsed = vm.Rows;
                Assert.StartsWith("@@ ", collapsed[0].Left);
                var options = view.FindControl<Button>("DiffOptions")!;
                var popup = Assert.IsType<Flyout>(options.Flyout);
                popup.ShowAt(options);
                var toggle = Assert.IsType<StackPanel>(popup.Content).Children.OfType<CheckBox>()
                    .Single(c => Equals(c.Content, "Show patch metadata"));
                Assert.False(toggle.IsChecked);
                toggle.IsChecked = true;
                Assert.StartsWith("diff --git a/file.txt b/file.txt", vm.Rows[0].Left);
                Assert.Contains(vm.Rows, row => row.Left == "--- a/file.txt");
                Assert.Contains(vm.Rows, row => row.Left == "+++ b/file.txt");
                Assert.Equal(collapsed, vm.Rows.TakeLast(collapsed.Length));
                toggle.IsChecked = false;
                Assert.Equal(collapsed, vm.Rows);
                Assert.Same(selected, vm.Selected);
                popup.Hide();
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task FilteredActionsExplainHiddenFilesAndCommitRequirements()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("src/Example.cs", "example");
        sandbox.Write("hidden.txt", "hidden");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm, Width = 1050, Height = 620 };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                var stage = view.FindControl<Button>("StageVisible")!;
                var unstage = view.FindControl<Button>("UnstageVisible")!;
                var commit = view.FindControl<Button>("CommitButton")!;
                Assert.False(commit.IsEffectivelyEnabled);
                Assert.True(ToolTip.GetShowOnDisabled(commit));
                Assert.Equal("Stage files to include in this commit.", ToolTip.GetTip(commit));
                vm.Filter = "SRC/";
                Assert.True(stage.IsEffectivelyEnabled);
                Assert.Equal("1/2", vm.PendingCount);
                Assert.Contains("Hidden files", Assert.IsType<string>(ToolTip.GetTip(stage)));
                stage.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Idle(vm);
                Assert.Equal("src/Example.cs", Assert.Single(vm.Staged).Path);
                Assert.False(stage.IsEffectivelyEnabled);
                Assert.True(unstage.IsEffectivelyEnabled);
                Assert.Equal("Enter a commit summary.", ToolTip.GetTip(commit));
                var form = commit.GetVisualAncestors().OfType<StackPanel>().First();
                var labels = form.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToArray();
                Assert.Contains("1 staged", labels);
                Assert.DoesNotContain("Example.cs", labels);
                Assert.DoesNotContain("hidden.txt", labels);
                vm.Filter = "missing";
                Assert.False(stage.IsEffectivelyEnabled);
                Assert.False(unstage.IsEffectivelyEnabled);
                Assert.Equal("0/1", vm.IndexCount);
                Assert.Equal("1 staged · 1 hidden", vm.CommitCount);
                vm.Summary = "Add example";
                Assert.True(commit.IsEffectivelyEnabled);
                Assert.Contains("hidden by the filter", Assert.IsType<string>(ToolTip.GetTip(commit)));
                Capture(view, "filtered-compact");
                var point = commit.TranslatePoint(new Point(commit.Bounds.Width / 2, commit.Bounds.Height / 2), view)!.Value;
                view.MouseMove(point);
                view.MouseDown(point, MouseButton.Left);
                view.MouseUp(point, MouseButton.Left);
                await Idle(vm);
                Assert.Equal("Add example", Assert.Single(vm.History).Summary);
                Assert.Equal("example", await sandbox.Git.Run("show", "HEAD:src/Example.cs"));
                Assert.Equal("hidden.txt", Assert.Single((await sandbox.Repo.Status()).Changes).Path);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task FileListFollowsRapidMouseAndKeyboardSelectionAndStagesOnlySelectedPaths()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        foreach (var name in new[] { "a", "b", "c" }) sandbox.Write(name, name + "\n");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                view.UpdateLayout();
                var list = view.FindControl<ListBox>("Changes")!;
                void Click(int index, RawInputModifiers modifiers = default)
                {
                    var row = list.ContainerFromIndex(index)!;
                    var point = row.TranslatePoint(new Point(80, row.Bounds.Height / 2), view)!.Value;
                    view.MouseMove(point);
                    view.MouseDown(point, MouseButton.Left, modifiers);
                    view.MouseUp(point, MouseButton.Left, modifiers);
                }

                Click(1);
                Assert.Equal("b", vm.Selected?.Path);
                view.KeyPress(Key.Down, default, default, null);
                view.KeyRelease(Key.Down, default, default, null);
                await HistoryTests.WaitUntil(() => vm.Rows.Any(row => row.Right == "+c"));
                Assert.Equal("c", vm.Selected?.Path);
                Click(0, RawInputModifiers.Control);
                Assert.Equal(2, list.SelectedItems!.Count);
                view.KeyPress(Key.S, RawInputModifiers.Control, default, null);
                await Idle(vm);
                Assert.Equal("b", Assert.Single(vm.Pending).Path);
                Assert.Equal(new[] { "a", "c" }, vm.Staged.Select(file => file.Path));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(15));
    }

    [Fact]
    public async Task WorkspaceButtons()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("file.txt", "original");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            Capture(view, "first-commit");
            Assert.True(vm.NoHistory);

            async Task ClickRow(string list)
            {
                var files = view.FindControl<ListBox>(list)!;
                var point = files.TranslatePoint(new Point(files.Bounds.Width - 16, 16), view)!.Value;
                view.MouseMove(point);
                view.MouseDown(point, MouseButton.Left);
                view.MouseUp(point, MouseButton.Left);
                await Idle(vm);
                view.UpdateLayout();
            }

            await ClickRow("Changes");
            Assert.True(Assert.Single((await sandbox.Repo.Status()).Changes).Staged);
            await ClickRow("Index");
            Assert.False(Assert.Single((await sandbox.Repo.Status()).Changes).Staged);
            await ClickRow("Changes");
            vm.Summary = "first";
            var selected = vm.Selected;
            vm.ExpandHistory();
            Capture(view, "expanded");
            Assert.True(view.FindControl<Border>("LogPanel")!.Bounds.Height > 700);
            vm.ExpandHistory();
            vm.ToggleHistory();
            Capture(view, "collapsed");
            Assert.Equal(42, view.FindControl<Border>("LogPanel")!.Bounds.Height);
            Assert.Equal("first", vm.Summary);
            Assert.Equal(selected, vm.Selected);
            Assert.Equal(selected, Assert.Single(vm.Staged));
            vm.ToggleHistory();
            await vm.Commit();
            Capture(view, "clean");
            Assert.False(vm.NoHistory);
            Assert.Empty(vm.Rows);
            Assert.False(vm.HasSelection);
            Assert.Equal("first", Assert.Single(vm.History).Summary);
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task RepositoryPickerDistinguishesIdenticalNames()
    {
        using var first = new Sandbox();
        using var second = new Sandbox();
        await first.Init();
        await second.Init();
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(first.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(first.Root);
            vm.Summary = "First draft";
            await vm.Run("Open", ct => vm.Open(second.Root, ct));
            vm.Summary = "Second draft";
            var picker = view.FindControl<Button>("Repositories")!;
            var rows = view.FindControl<ItemsControl>("RepoRows")!;
            var search = view.FindControl<TextBox>("RepoSearch")!;
            picker.Flyout!.ShowAt(picker);
            await Task.Delay(50);
            Assert.False(vm.Busy);
            Assert.Equal(2, rows.ItemCount);
            Assert.True(Assert.IsType<RepositoryOption[]>(rows.ItemsSource)[0].Current);
            search.Text = "missing-repo";
            await Task.Delay(50);
            Assert.True(view.FindControl<TextBlock>("NoRepositories")!.IsVisible);
            search.Text = Path.GetFileName(first.Folder).ToUpperInvariant();
            await Task.Delay(50);
            Assert.Equal(1, rows.ItemCount);
            search.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            await Idle(vm);
            Assert.False(picker.Flyout.IsOpen);
            Assert.Equal(first.Root, vm.Root);
            Assert.Equal("First draft", vm.Summary);
            Assert.Equal("Second draft", vm.Tabs.Single(tab => tab.Path == second.Root).Summary);
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task ToolbarFormsOnlyApplyOnConfirmation()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("file.txt", "original");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            var more = view.FindControl<Button>("MoreButton")!;
            var input = view.FindControl<TextBox>("ActionInput")!;
            var apply = view.FindControl<Button>("ApplyAction")!;
            void Click(string name) => view.FindControl<Button>(name)!.RaiseEvent(
                new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));

            more.Flyout!.ShowAt(more);
            Click("TagAction");
            Assert.True(more.Flyout.IsOpen);
            Assert.False(vm.Busy);
            input.Text = "invalid";
            await Task.Delay(50);
            Assert.False(apply.IsEnabled);
            Assert.True(view.FindControl<TextBlock>("VersionHint")!.IsVisible);
            input.Text = "v1.2.3";
            await Task.Delay(50);
            Assert.True(apply.IsEnabled);
            more.Flyout.Hide();
            Assert.Empty(await sandbox.Git.Run("tag"));

            more.Flyout.ShowAt(more);
            Click("TagAction");
            Assert.True(string.IsNullOrEmpty(input.Text));
            input.Text = "v1.2.3";
            await Task.Delay(50);
            Click("ApplyAction");
            await Idle(vm);
            Assert.False(more.Flyout.IsOpen);
            Assert.Equal("v1.2.3", (await sandbox.Git.Run("tag")).Trim());

            await vm.Use("Switch", repo => repo.Switch("topic", true));
            more.Flyout.ShowAt(more);
            Assert.False(view.FindControl<Button>("TagAction")!.IsVisible);
            more.Flyout.Hide();
            void CheckRemoteActions(bool connected)
            {
                Assert.Equal(!connected, view.FindControl<Button>("OriginAction")!.IsEffectivelyVisible);
                foreach (var name in new[] { "FetchButton", "PullButton", "PushButton" })
                    Assert.Equal(connected, view.FindControl<Button>(name)!.IsEffectivelyVisible);
            }
            CheckRemoteActions(false);
            Click("OriginAction");
            await Until(() => view.OwnedWindows.Count > 0);
            Assert.False(await sandbox.Repo.HasOrigin());
            await Answer(view, "Add origin", "Continue", dialog =>
                dialog.GetLogicalDescendants().OfType<TextBox>().Single().Text = Path.Combine(sandbox.Folder, "remote.git"));
            await Idle(vm);
            CheckRemoteActions(true);
            Assert.False(vm.CanAddOrigin);
            Assert.True(vm.CanReset);
            Assert.False(vm.CanOpenPullRequest);
            Assert.Equal(Path.Combine(sandbox.Folder, "remote.git"), await sandbox.Repo.Origin());
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task RefreshShortcutsAndActivityLogKeepTheDraft()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "draft";
            sandbox.Write("file", "first");
            view.KeyPress(Key.F5, default, default, null);
            await Idle(vm);
            Assert.Equal("file", Assert.Single(vm.Pending).Path);
            await sandbox.Repo.Stage("file");
            view.KeyPress(Key.R, RawInputModifiers.Control, default, null);
            await Idle(vm);
            Assert.Equal("file", Assert.Single(vm.Staged).Path);
            Assert.Empty(vm.Pending);
            var more = view.FindControl<Button>("MoreButton")!;
            more.Flyout!.ShowAt(more);
            view.FindControl<Button>("ActivityAction")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            await Until(() => view.OwnedWindows.Count > 0);
            var log = Assert.Single(view.OwnedWindows);
            Assert.Equal("Activity log", log.Title);
            var controls = log.GetLogicalDescendants().ToArray();
            var text = Assert.Single(controls.OfType<TextBox>());
            Assert.True(text.IsReadOnly);
            Assert.Equal(string.Join("\n", vm.Log), text.Text);
            Assert.Equal(2, vm.Log.Count(entry => entry.EndsWith("Refresh completed")));
            controls.OfType<Button>().Single(b => Equals(b.Content, "Done"))
                .RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            await Idle(vm);
            Assert.Equal("draft", vm.Summary);
            Assert.Equal("first", await sandbox.Git.Run("show", ":file"));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task SyncButtonsRecoverFromRejectedPushAndBlockedPull()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var path = sandbox.Write("file", "base");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        var remote = Path.Combine(sandbox.Folder, "remote.git");
        await sandbox.Git.Run("init", "--bare", "-b", "main", remote);
        await sandbox.Repo.AddOrigin(remote);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "draft";
            async Task Sync(string action, bool fails = false)
            {
                view.FindControl<Button>(action + "Button")!.RaiseEvent(
                    new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Until(() => !vm.Busy);
                Assert.True(vm.Failed == fails, vm.Message);
                Assert.Equal("draft", vm.Summary);
            }

            var badge = view.FindControl<Border>("PushBadge")!;
            Assert.True(badge.IsVisible);
            Assert.Equal("1", ((TextBlock)badge.Child!).Text);
            await Sync("Push");
            Assert.False(badge.IsVisible);
            Assert.Equal("origin/main", (await sandbox.Git.Run("rev-parse", "--abbrev-ref", "@{upstream}")).Trim());
            var clone = Path.Combine(sandbox.Folder, "second clone");
            await Repository.Clone(remote, clone, default);
            await Sandbox.Identity(new(clone));
            var other = new Repository(clone);
            File.WriteAllText(Path.Combine(clone, "file"), "remote");
            await other.Stage();
            await other.Commit("incoming", "", false);
            await other.Push();
            await vm.Use("Commit", async repo =>
            {
                await sandbox.Git.Run("commit", "--allow-empty", "-m", "one");
                await sandbox.Git.Run("commit", "--allow-empty", "-m", "two");
            });
            Assert.True(badge.IsVisible);
            Assert.Equal("2", ((TextBlock)badge.Child!).Text);
            await Sync("Push", fails: true);
            Assert.True(badge.IsVisible);
            Assert.Equal("2", ((TextBlock)badge.Child!).Text);
            await vm.Use("Undo", async repo =>
            {
                await repo.Undo((await repo.Status()).Head);
                await repo.Undo((await repo.Status()).Head);
            });
            await Sync("Fetch");
            Assert.Equal("+0 -1", vm.Tracking);
            Assert.False(badge.IsVisible);
            Assert.Equal("base", File.ReadAllText(path));
            sandbox.Write("file", "keep");
            await Sync("Pull", fails: true);
            Assert.Equal("keep", File.ReadAllText(path));
            Assert.Equal("base", await sandbox.Git.Run("show", ":file"));
            Assert.Equal("file", Assert.Single(vm.Pending).Path);
            await sandbox.Git.Run("restore", "--", "file");
            await Sync("Pull");
            Assert.Equal("+0 -0", vm.Tracking);
            Assert.Equal("incoming", vm.History[0].Summary);
            Assert.Equal("remote", File.ReadAllText(path));
            Assert.Empty(vm.Pending);
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task BranchPickerConfirmsDirtyCreationAndMergedCleanup()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var path = sandbox.Write("file", "base");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        var remote = Path.Combine(sandbox.Folder, "bare");
        await sandbox.Git.Run("init", "--bare", "-b", "main", remote);
        await sandbox.Repo.AddOrigin(remote);
        sandbox.Write("file", "staged");
        await sandbox.Repo.Stage();
        sandbox.Write("file", "local");
        sandbox.Write("extra", "untracked");

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "keep draft";
            var picker = view.FindControl<Button>("BranchButton")!;
            var search = view.FindControl<TextBox>("BranchSearch")!;
            var confirm = view.FindControl<Button>("ConfirmBranch")!;
            var message = view.FindControl<TextBlock>("BranchMessage")!;
            var rows = view.FindControl<ItemsControl>("BranchRows")!;
            void Click(string name) => view.FindControl<Button>(name)!.RaiseEvent(
                new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));

            async Task ReviewCreation()
            {
                picker.Flyout!.ShowAt(picker);
                await Until(() => rows.ItemCount == 1);
                Click("CreateBranchAction");
                search.Text = "feature/local";
                await Until(() => confirm.IsEnabled);
                Click("ConfirmBranch");
                Assert.Contains("1 staged, 1 unstaged, 1 untracked", message.Text);
                Assert.Equal("main", (await sandbox.Repo.Status()).Branch);
            }

            await ReviewCreation();
            picker.Flyout!.Hide();
            Assert.Equal("main", Assert.Single(await sandbox.Repo.Branches()));
            await ReviewCreation();
            Click("ConfirmBranch");
            await Idle(vm);
            Assert.Equal("feature/local", vm.Branch);
            Assert.Equal("keep draft", vm.Summary);
            Assert.Equal("staged", await sandbox.Git.Run("show", ":file"));
            Assert.Equal("local", File.ReadAllText(path));
            var origin = new GitCli(remote);
            Assert.Empty(await origin.Run("for-each-ref", "refs/heads/feature/local"));
            Click("PushButton");
            await Idle(vm);
            Assert.Equal("+0 -0", vm.Tracking);
            Assert.Equal("origin/feature/local", (await sandbox.Git.Run("rev-parse", "--abbrev-ref", "@{upstream}")).Trim());
            await origin.Run("update-ref", "-d", "refs/heads/feature/local");
            Click("FetchButton");
            await Idle(vm);
            Assert.Empty(vm.Tracking);
            Click("PushButton");
            await Idle(vm);
            Assert.Equal("+0 -0", vm.Tracking);
            Assert.Equal(vm.State.Head, (await origin.Run("rev-parse", "refs/heads/feature/local")).Trim());
            await vm.Use("Switch", repo => repo.Switch("main", false));
            await origin.Run("update-ref", "-d", "refs/heads/feature/local");
            await sandbox.Repo.Fetch();

            async Task ReviewCleanup()
            {
                picker.Flyout!.ShowAt(picker);
                await Until(() => rows.ItemCount == 2);
                Click("CleanupAction");
                await Until(() => rows.ItemCount == 1);
                search.Focus();
                search.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
                Assert.Contains("feature/local", message.Text);
                Assert.Equal("Delete merged branch", confirm.Content);
            }

            await ReviewCleanup();
            picker.Flyout.Hide();
            Assert.Contains("feature/local", await sandbox.Repo.Branches());
            await ReviewCleanup();
            Click("ConfirmBranch");
            await Idle(vm);
            Assert.Equal("main", Assert.Single(await sandbox.Repo.Branches()));
            Assert.Equal("keep draft", vm.Summary);
            Assert.Equal("staged", await sandbox.Git.Run("show", ":file"));
            Assert.Equal("local", File.ReadAllText(path));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task BranchPickerKeepsWorkspaceActive()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("file.txt", "original");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        await sandbox.Git.Run("branch", "+topic");
        sandbox.Write("file.txt", "local edit");

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "Keep my draft";
            var picker = view.FindControl<Button>("BranchButton")!;
            var rows = view.FindControl<ItemsControl>("BranchRows")!;
            var search = view.FindControl<TextBox>("BranchSearch")!;

            async Task Open()
            {
                picker.Flyout!.ShowAt(picker);
                for (int i = 0; i < 100 && rows.ItemCount != 2; i++) await Task.Delay(20);
                Assert.True(picker.Flyout.IsOpen);
                Assert.False(vm.Busy);
                Assert.True(view.FindControl<Border>("Sidebar")!.IsEffectivelyEnabled);
                Assert.Equal(2, rows.ItemCount);
                var options = Assert.IsType<BranchOption[]>(rows.ItemsSource);
                Assert.Equal("main", Assert.Single(options, option => option.Current).Name);
            }

            await Open();
            search.Text = "not-a-branch";
            await Task.Delay(50);
            Assert.Equal(0, rows.ItemCount);
            picker.Flyout!.Hide();
            Assert.Equal("main", vm.Branch);
            Assert.Equal("Keep my draft", vm.Summary);

            await Open();
            search.Text = "TOPIC";
            await Task.Delay(50);
            Assert.Equal(1, rows.ItemCount);
            search.RaiseEvent(new Avalonia.Input.KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
            await Idle(vm);
            Assert.False(picker.Flyout.IsOpen);
            Assert.Equal("+topic", vm.Branch);
            Assert.Equal("+topic", (await sandbox.Repo.Status()).Branch);
            Assert.Equal("Keep my draft", vm.Summary);
            Assert.Equal("local edit", File.ReadAllText(Path.Combine(sandbox.Root, "file.txt")));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task LiveHistoryKeepsWorkspaceAndLoadsSelectedPatch()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("a.txt", "initial\n");
        await box.Repo.Stage();
        await box.Repo.Commit("initial", "", false);
        var first = (await box.Repo.Status()).Head;
        box.Write("a.txt", "committed\n");
        box.Write("b.txt", "second file\n");
        await box.Repo.Stage();
        await box.Repo.Commit("two files", "", false);
        box.Write("a.txt", "index\n");
        await box.Repo.Stage();
        box.Write("a.txt", "working\n");

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(box.Root);
            vm.Summary = "Keep this draft";
            var selected = vm.Selected;
            var preview = view.FindControl<HistoryView>("HistoryPreview")!;
            var commits = preview.FindControl<ListBox>("CommitRows")!;
            var files = preview.FindControl<ListBox>("FileRows")!;
            vm.Inspect(first);
            var graph = vm.Graph;
            await HistoryTests.WaitUntil(() => graph.Rows.Any(r => r.Left == "+initial"));
            Capture(view, "live-history");
            Assert.True(preview.IsEffectivelyVisible);
            Assert.Equal(1, commits.SelectedIndex);
            var mode = preview.FindControl<Button>("DiffMode")!;
            var patch = preview.FindControl<ListBox>("FilePreview")!;
            Assert.False(mode.IsVisible);
            CheckFullWidthLine(patch, "+", "initial");
            graph.Split = true;
            Capture(view, "history-added");
            CheckFullWidthLine(patch, "+", "initial");
            commits.SelectedIndex = 0;
            await HistoryTests.WaitUntil(() => files.ItemCount == 2);
            await HistoryTests.WaitUntil(() => graph.Rows.Any(r => r.Right == "+committed"));
            Assert.True(mode.IsVisible);
            Assert.True(graph.Split);
            graph.ToggleModeCommand.Execute(null);
            files.SelectedIndex = 1;
            files.SelectedIndex = 0;
            files.SelectedIndex = 1;
            await HistoryTests.WaitUntil(() => graph.Rows.Any(r => r.Left == "+second file"));
            await vm.Reload();
            await HistoryTests.WaitUntil(() => graph.Rows.Any(r => r.Left == "+second file"));
            Assert.Equal("b.txt", graph.SelectedFile?.Name);
            Assert.Equal(1, files.SelectedIndex);
            Assert.False(vm.Busy);
            vm.ExpandHistory();
            Assert.False(graph.Open);
            Assert.Empty(graph.Rows);
            Assert.Equal("Keep this draft", vm.Summary);
            Assert.Same(selected, vm.Selected);
            Assert.Single(vm.Staged);
            Assert.Equal("index\n", await box.Git.Run("show", ":a.txt"));
            Assert.Equal("working\n", File.ReadAllText(Path.Combine(box.Root, "a.txt")));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public Task HistoryPreview() => Session.Value.Dispatch(() =>
    {
        var vm = new DemoViewModel { FullHistory = true };
        var view = new DemoWindow { DataContext = vm };
        view.Show();
        Capture(view, "history-preview");
        var preview = view.FindControl<HistoryView>("HistoryPreview")!;
        var commits = preview.FindControl<ListBox>("CommitRows")!;
        var files = preview.FindControl<ListBox>("FileRows")!;
        var diff = preview.FindControl<ListBox>("FilePreview")!;
        var mode = preview.FindControl<Button>("DiffMode")!;
        Assert.Equal(0, commits.SelectedIndex);
        Assert.Equal(3, files.ItemCount);
        Assert.NotNull(diff.ItemsSource);
        var first = diff.ItemsSource;
        files.SelectedIndex = 1;
        Assert.NotSame(first, diff.ItemsSource);
        var second = diff.ItemsSource;
        var point = mode.TranslatePoint(new Point(10, 10), view)!.Value;
        view.MouseMove(point);
        view.MouseDown(point, MouseButton.Left);
        view.MouseUp(point, MouseButton.Left);
        Assert.NotSame(second, diff.ItemsSource);
        Assert.Equal("Unified", mode.Content);
        var selected = vm.Selected;
        vm.Summary = "Keep this draft";
        view.Width = 1050;
        view.Height = 620;
        commits.SelectedIndex = 1;
        Capture(view, "history-compact");
        Assert.Equal(2, files.ItemCount);
        Assert.Equal(0, files.SelectedIndex);
        Assert.Equal(vm.History[1].Files[0].Path, vm.Graph.SelectedFile?.Path);
        Assert.Same(vm.Graph.SelectedFile, files.SelectedItem);
        Assert.True(diff.Bounds.Height > 100);
        Assert.True(commits.Bounds.Height > 160);
        vm.ExpandHistory();
        Assert.Same(selected, vm.Selected);
        Assert.Equal("Keep this draft", vm.Summary);
        Assert.Equal(2, vm.Staged.Length);
        vm.Commit();
        vm.ExpandHistory();
        commits.SelectedIndex = 0;
        Assert.Equal(2, files.ItemCount);
        Assert.Equal("Keep this draft", vm.History[0].Summary);
        view.Close();
    }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));

    [Fact]
    public Task LocalDemo() => Session.Value.Dispatch(() =>
    {
        var vm = new DemoViewModel();
        var view = new DemoWindow { DataContext = vm };
        view.Show();
        var sidebar = view.FindControl<Border>("Sidebar")!;
        var history = view.FindControl<Border>("LogPanel")!;
        var diff = view.FindControl<ScrollViewer>("Diff")!;
        var summary = view.FindControl<TextBox>("Subject")!;
        Capture(view, "demo");
        var noFiles = view.FindControl<TextBlock>("NoFiles")!;
        Assert.False(noFiles.IsEffectivelyVisible);
        Assert.Equal(3, vm.Pending.Length);
        Assert.Equal(2, vm.Staged.Length);
        Assert.InRange(sidebar.Bounds.Width, 300, 305);
        Assert.True(diff.Bounds.Width > 1100);
        Assert.Equal(184, history.Bounds.Height);

        var mode = view.GetVisualDescendants().OfType<Button>().Single(b => b.Command == vm.ToggleSplitCommand);
        var original = vm.Selected!;
        vm.Select(vm.Pending.Single(i => i.File.IsNew).File);
        Capture(view, "demo-added");
        Assert.False(mode.IsVisible);
        var number = diff.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "1");
        Assert.InRange(number.TranslatePoint(default, diff)!.Value.X, 0, 1);
        vm.Select(original);
        Assert.True(mode.IsVisible);
        Assert.True(vm.Split);

        vm.Summary = "feat: read status asynchronously";
        vm.Description = "Keep the workspace responsive.";
        var selected = vm.Selected;
        view.KeyPress(Key.S, RawInputModifiers.Control, default, null);
        Assert.Equal(3, vm.Staged.Length);
        vm.ToggleSplitCommand.Execute(null);
        vm.ExpandHistory();
        Capture(view, "demo-history");
        Assert.True(history.Bounds.Height > 700);
        Assert.Equal(vm.Summary, summary.Text);
        vm.ExpandHistory();
        vm.ToggleHistory();
        view.Width = 1050;
        view.Height = 620;
        Capture(view, "demo-compact");
        Assert.Equal(42, history.Bounds.Height);
        Assert.True(diff.Bounds.Height > 400);
        Assert.True(summary.IsEffectivelyVisible);
        Assert.Same(selected, vm.Selected);
        Assert.Equal("Keep the workspace responsive.", vm.Description);
        vm.ToggleHistory();
        view.KeyPress(Key.Enter, RawInputModifiers.Control, default, null);
        Assert.Equal("feat: read status asynchronously", vm.History.First().Summary);
        Assert.Empty(vm.Staged);
        Assert.Equal(2, vm.Pending.Length);
        vm.Filter = "BranchInfo";
        vm.StageAllCommand.Execute(null);
        Assert.Equal("BranchInfo.cs", Assert.Single(vm.Staged).File.Name);
        vm.Filter = "";
        Assert.Single(vm.Pending);
        vm.Filter = "nothing-to-show";
        Capture(view, "demo-empty");
        Assert.True(noFiles.IsEffectivelyVisible);
        Assert.False(diff.IsEffectivelyVisible);
        vm.Filter = "";
        Assert.False(noFiles.IsEffectivelyVisible);
        view.Close();
    }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ResetDialogConfirmsDivergenceAndOptionalCleanup(bool clean)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var remote = Path.Combine(sandbox.Folder, "remote.git");
        await sandbox.Git.Run("init", "--bare", "-b", "main", remote);
        await sandbox.Repo.AddOrigin(remote);
        var path = sandbox.Write("file", "base");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        await sandbox.Repo.Push();
        await sandbox.Repo.Switch("incoming", true);
        sandbox.Write("file", "remote");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("incoming", "", false);
        var target = (await sandbox.Repo.Status()).Head;
        await sandbox.Git.Run("push", "origin", "HEAD:main");
        await sandbox.Repo.Switch("main", false);
        sandbox.Write("file", "local");
        sandbox.Write(".gitignore", "*.ignore\n");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("local", "", false);
        var local = (await sandbox.Repo.Status()).Head;
        sandbox.Write("file", "staged");
        await sandbox.Repo.Stage();
        sandbox.Write("file", "working");
        var extra = sandbox.Write("dir/[a].txt", "untracked");
        var ignored = sandbox.Write("dir/save.ignore", "ignored");
        var nested = Directory.CreateDirectory(Path.Combine(sandbox.Root, "inner")).FullName;
        await new GitCli(nested).Run("init");
        var child = sandbox.Write("inner/child", "safe");

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "draft";
            Assert.Equal("+1 -1", vm.Tracking);
            var badge = view.FindControl<Border>("PushBadge")!;
            Assert.True(badge.IsVisible);
            Assert.Equal("1", ((TextBlock)badge.Child!).Text);
            async Task Answer(string action)
            {
                await Idle(vm);
                var more = view.FindControl<Button>("MoreButton")!;
                more.Flyout!.ShowAt(more);
                view.FindControl<Button>("ResetAction")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Until(() => view.OwnedWindows.Count > 0 || !vm.Busy);
                Assert.False(vm.Failed, vm.Message);
                var dialog = Assert.Single(view.OwnedWindows);
                var controls = dialog.GetLogicalDescendants().ToArray();
                var labels = controls.OfType<TextBlock>().Select(t => t.Text);
                Assert.Contains(labels, t => t?.Contains(target[..8]) == true);
                Assert.Contains(labels, t => t?.Contains("Local commits to remove: 1") == true);
                var checkbox = Assert.Single(controls.OfType<CheckBox>());
                Assert.False(checkbox.IsChecked);
                Assert.Contains("(1)", checkbox.Content?.ToString());
                checkbox.IsChecked = clean;
                Capture(dialog, "reset-preview");
                var button = controls.OfType<Button>().Single(b => Equals(b.Content, action));
                Assert.False(button.IsDefault);
                button.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Idle(vm);
            }

            await Answer("Cancel");
            Assert.Equal("Reset cancelled", vm.Message);
            Assert.Equal(local, vm.State.Head);
            Assert.Equal("working", File.ReadAllText(path));
            Assert.Equal("staged", await sandbox.Git.Run("show", ":file"));
            Assert.True(File.Exists(extra));
            await Answer("Reset permanently");
            Assert.Equal(target, vm.State.Head);
            Assert.False(badge.IsVisible);
            Assert.Equal("+0 -0", vm.Tracking);
            Assert.Equal("incoming", vm.History[0].Summary);
            Assert.Equal("draft", vm.Summary);
            Assert.Empty(vm.Staged);
            Assert.Equal("remote", File.ReadAllText(path));
            Assert.Equal("remote", await sandbox.Git.Run("show", ":file"));
            Assert.Equal(!clean, File.Exists(extra));
            Assert.Equal("ignored", File.ReadAllText(ignored));
            Assert.Equal("safe", File.ReadAllText(child));
            Assert.True(Directory.Exists(Path.Combine(nested, ".git")));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ResolveMultipleConflictsPreviewsAndStagesOnlyChosenLines(bool manual)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("config", "merge.conflictStyle", "diff3");
        const string name = "[story].txt";
        const string common = "first\nsecond\nthird\nfourth\nfifth\nsixth\nseventh\n";
        string Story(string side) => $"begin\n{side} A\n{side} B\n{common}{side} C\nend";
        var path = sandbox.Write(name, Story("base"));
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        await sandbox.Repo.Switch("topic", true);
        sandbox.Write(name, Story("incoming"));
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("topic", "", false);
        await sandbox.Repo.Switch("main", false);
        sandbox.Write(name, Story("local"));
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("main", "", false);
        await Assert.ThrowsAsync<InvalidOperationException>(() => sandbox.Git.Run("merge", "topic"));
        var original = File.ReadAllText(path);
        var stages = await sandbox.Git.Run("ls-files", "-u");
        Assert.Contains("||||||| ", original);
        sandbox.Write("s.txt", "keep unstaged");

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "merge draft";
            vm.Selected = vm.Pending.Single(c => c.Code == 'U');
            await Until(() => vm.Rows.Any(row => row.Added && row.Right.Contains("<<<<<<< HEAD")));
            Assert.Contains(vm.Rows, row => row.New.Length > 0 && row.Right.Contains("incoming A"));
            vm.Split = false;
            Assert.Contains(vm.Rows, row => row.Added && row.Left.Contains("incoming A"));
            vm.Split = true;
            var resolve = view.FindControl<Button>("ResolveButton")!;
            const string expected = "begin\nlocal A\nincoming B\n" + common + "incoming C\nend";
            var result = manual ? expected.Replace("incoming C", "custom C") : expected;

            async Task Answer(bool cancel)
            {
                Assert.True(resolve.IsVisible);
                resolve.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Idle(vm);
                Assert.Empty(view.OwnedWindows);
                var host = view.FindControl<ContentControl>("MergeHost")!;
                var workspace = view.FindControl<Grid>("Workspace")!;
                Assert.True(host.IsVisible);
                Assert.False(workspace.IsEffectivelyVisible);
                Assert.False(view.FindControl<Border>("Sidebar")!.IsEffectivelyVisible);
                Assert.False(view.FindControl<Border>("MainToolbar")!.IsEffectivelyVisible);
                var editor = Assert.IsType<MergeEditor>(host.Content);
                var controls = editor.GetLogicalDescendants().ToArray();
                var boxes = controls.OfType<CheckBox>().ToArray();
                var save = editor.FindControl<Button>("SaveButton")!;
                var output = editor.FindControl<TextEditor>("Output")!;
                var incoming = editor.FindControl<TextEditor>("IncomingText")!;
                var current = editor.FindControl<TextEditor>("CurrentText")!;
                CheckBox Pick(string name) => boxes.Single(b => b.Name == name);
                void Click(string name) => editor.FindControl<Button>(name)!
                    .RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));

                Assert.False(save.IsEnabled);
                Assert.False(save.IsDefault);
                Assert.Equal("Save and stage", save.Content);
                Assert.Equal(4, boxes.Length);
                Assert.All(boxes, box => Assert.False(box.IsChecked));
                Assert.Equal(3, controls.OfType<TextEditor>().Count());
                Assert.True(incoming.IsReadOnly);
                Assert.True(current.IsReadOnly);
                Assert.False(output.IsReadOnly);
                Assert.True(output.IsVisible);
                Assert.DoesNotContain("base A", incoming.Text + current.Text);
                Assert.Contains("incoming A\nincoming B\n" + common, incoming.Text);
                Assert.Contains("local A\nlocal B\n" + common, current.Text);
                Assert.DoesNotContain("<<<<<<<", output.Text);
                Capture(view, "conflict-start");
                Assert.True(Pick("Incoming1").TranslatePoint(default, view)!.Value.X <
                    Pick("Current1").TranslatePoint(default, view)!.Value.X);
                var left = editor.FindControl<Grid>("IncomingPane")!;
                var right = editor.FindControl<Grid>("CurrentPane")!;
                var bottom = editor.FindControl<Grid>("ResultPane")!;
                Assert.Equal(view.Bounds.Width, bottom.Bounds.Width);
                Assert.Equal(left.Bounds.Width, right.Bounds.Width, 1);
                Assert.Equal(left.Bounds.Height, right.Bounds.Height);
                Assert.True(left.Bounds.Width + right.Bounds.Width >= bottom.Bounds.Width - 5);
                Assert.True(bottom.Bounds.Y >= editor.FindControl<Grid>("Sources")!.Bounds.Bottom);
                foreach (var element in new Control[] { left, right, bottom, save, editor.FindControl<Button>("Progress")!,
                    editor.FindControl<TextBlock>("Position")! })
                {
                    var origin = element.TranslatePoint(default, view)!.Value;
                    Assert.True(element.IsEffectivelyVisible && element.Bounds.Width > 0 && element.Bounds.Height > 0);
                    Assert.InRange(origin.X, 0, view.Bounds.Width - element.Bounds.Width);
                    Assert.InRange(origin.Y, 0, view.Bounds.Height - element.Bounds.Height);
                }

                Pick("Current1").IsChecked = true;
                Assert.Contains("local A\nlocal B\n", editor.Result);
                Assert.DoesNotContain("incoming A", editor.Result);
                Pick("Incoming1").IsChecked = true;
                Assert.Contains("local A\nlocal B\nincoming A\nincoming B\n", editor.Result);
                Pick("Current1").IsChecked = false;
                Assert.DoesNotContain("local A", editor.Result);
                Assert.Contains("incoming A\nincoming B\n", editor.Result);
                Pick("Current1").IsChecked = true;
                Assert.Contains("incoming A\nincoming B\nlocal A\nlocal B\n", editor.Result);
                Click("ClearButton");
                Assert.False(Pick("Current1").IsChecked);
                Assert.False(Pick("Incoming1").IsChecked);

                // Recreate a mixed block in the editable result, preserving the lines in both sources.
                Pick("Current1").IsChecked = true;
                output.Document.Replace(output.Text.IndexOf("local B", StringComparison.Ordinal), 7, "incoming B");
                Assert.Equal("begin\nlocal A\nincoming B\n" + common + "\nend", editor.Result);
                Assert.False(save.IsEnabled);
                Click("SaveButton");
                Assert.True(host.IsVisible);
                Assert.Equal(original, File.ReadAllText(path));
                Click("Progress");
                Click("OmitButton");
                Assert.True(save.IsEnabled);
                Assert.DoesNotContain("incoming C", editor.Result);
                Click("ClearButton");
                Assert.False(save.IsEnabled);
                Pick("Incoming2").IsChecked = true;
                Assert.True(save.IsEnabled);
                Assert.Equal(expected, editor.Result);
                Capture(view, "conflict-preview");

                vm.Selected = vm.Pending.Single(c => c.Code == '?');
                Assert.False(host.IsVisible);
                Assert.True(workspace.IsEffectivelyVisible);
                vm.Selected = vm.Pending.Single(c => c.Code == 'U');
                await vm.Reload();
                Assert.Same(editor, host.Content);
                Assert.Equal(expected, editor.Result);
                Assert.Equal("merge draft", vm.Summary);

                output.Document.Replace(output.Text.IndexOf("incoming C", StringComparison.Ordinal), 10, "temporary");
                Pick("Current2").IsChecked = true;
                Assert.True(editor.FindControl<StackPanel>("ConfirmControls")!.IsVisible);
                Assert.False(save.IsEnabled);
                Assert.Contains("temporary", editor.Result);
                Click("KeepEditButton");
                Assert.Contains("temporary", editor.Result);
                Pick("Current2").IsChecked = true;
                Click("ReplaceEditButton");
                Assert.Contains("incoming C\nlocal C", editor.Result);
                Click("UndoButton");
                Assert.Contains("temporary", editor.Result);
                Assert.False(Pick("Current2").IsChecked);
                Click("RedoButton");
                Assert.True(Pick("Current2").IsChecked);
                Click("UndoButton");
                Click("UndoButton");
                Assert.Equal(expected, editor.Result);
                Assert.True(save.IsEnabled);
                Assert.Equal(original, File.ReadAllText(path));
                if (manual)
                {
                    output.Document.Replace(output.Text.IndexOf("incoming C", StringComparison.Ordinal), 10, "custom C");
                    Assert.Equal(result, editor.Result);
                    output.Document.Insert(0, "<<<<<<< HEAD\n");
                    Assert.False(save.IsEnabled);
                    Click("UndoButton");
                    Assert.True(save.IsEnabled);
                    Assert.Equal(result, editor.Result);
                }
                Click(cancel ? "CancelButton" : "SaveButton");
                await Idle(vm);
                Assert.False(host.IsVisible);
                Assert.True(workspace.IsEffectivelyVisible);
                Assert.True(view.FindControl<Border>("Sidebar")!.IsEffectivelyVisible);
                Assert.True(view.FindControl<Border>("MainToolbar")!.IsEffectivelyVisible);
                Assert.True(vm.HistoryOpen);
            }

            await Answer(true);
            Assert.Equal("Resolution cancelled", vm.Message);
            Assert.Equal(original, File.ReadAllText(path));
            Assert.Equal(stages, await sandbox.Git.Run("ls-files", "-u"));
            await Answer(false);
            Assert.Equal(result, File.ReadAllText(path));
            Assert.Equal(result, await sandbox.Git.Run("show", ":" + name));
            Assert.Empty(await sandbox.Git.Run("ls-files", "-u"));
            Assert.Equal(name, Assert.Single(vm.Staged).Path);
            Assert.Equal("s.txt", Assert.Single(vm.Pending).Path);
            Assert.Equal("merge draft", vm.Summary);
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task MergeEditorScrollsUnequalSidesTogetherAndKeepsResultInView()
    {
        using var sandbox = new Sandbox();
        var between = string.Concat(Enumerable.Range(1, 80).Select(n => $"// line {n}\n"));
        var text = "begin\n<<<<<<< HEAD\nours\nshared\nthird\nfourth\n=======\ntheirs\nshared\n>>>>>>> topic\n"
            + between + "<<<<<<< HEAD\nlast\n=======\n>>>>>>> topic\n" + between;
        var path = sandbox.Write("conflict", text);
        await Session.Value.Dispatch(async () =>
        {
            var editor = new MergeEditor("conflict", new Conflict(path));
            var view = new Window { Width = 1050, Height = 620, Content = editor };
            view.Show();
            try
            {
                Capture(view, "merge-unequal");
                var incoming = editor.FindControl<TextEditor>("IncomingText")!;
                var current = editor.FindControl<TextEditor>("CurrentText")!;
                var output = editor.FindControl<TextEditor>("Output")!;
                ScrollViewer View(TextEditor area) => area.TextArea.TextView.GetVisualAncestors().OfType<ScrollViewer>().First();
                var left = View(incoming);
                var right = View(current);
                var result = View(output);
                var boxes = editor.GetLogicalDescendants().OfType<CheckBox>().ToArray();
                Assert.Equal(4, boxes.Length);
                CheckBox Pick(string name) => boxes.Single(b => b.Name == name);
                Pick("Incoming1").IsChecked = true;
                Pick("Current1").IsChecked = true;
                Assert.Equal("begin\ntheirs\nours\nshared\nthird\nfourth\n" + between + "\n" + between, editor.Result);
                Assert.Equal(left.Extent.Height, right.Extent.Height);
                editor.FindControl<Button>("Next")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Until(() => left.Offset.Y > 1000 && right.Offset.Y == left.Offset.Y && result.Offset.Y > 1000);
                Capture(view, "merge-second");
                var last = Pick("Current2");
                Assert.True(last.IsVisible);
                Assert.InRange(last.TranslatePoint(default, current)!.Value.Y, 0, right.Viewport.Height);
                Pick("Incoming2").IsChecked = true;
                Assert.True(editor.FindControl<Button>("SaveButton")!.IsEnabled);
                Assert.Equal("begin\ntheirs\nours\nshared\nthird\nfourth\n" + between + between, editor.Result);
                right.Offset = new Vector(0, 750);
                await Until(() => left.Offset.Y == 750);
                left.Offset = new Vector(0, 400);
                await Until(() => right.Offset.Y == 400);
                editor.FindControl<Button>("Previous")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Until(() => left.Offset.Y == 0 && right.Offset.Y == 0 && result.Offset.Y == 0);
                Assert.Equal(text, File.ReadAllText(path));
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task DiscardDialogRequiresConfirmationAndRejectsLateEdits()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var path = sandbox.Write("file", "base");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        sandbox.Write("file", "staged");
        await sandbox.Repo.Stage();
        sandbox.Write("file", "local");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Selected = Assert.Single(vm.Staged);
            var menu = view.FindControl<Button>("DiffOptions")!;
            async Task Answer(string action, Action? before = null)
            {
                menu.Flyout!.ShowAt(menu);
                var file = vm.Selected!;
                var discard = view.FindControl<Button>("DiscardFile")!;
                Assert.Equal(file.Code is '?' or 'A' ? "Delete file…" : "Discard changes…", discard.Content);
                discard.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Until(() => view.OwnedWindows.Count > 0);
                Assert.False(menu.Flyout.IsOpen);
                var dialog = Assert.Single(view.OwnedWindows);
                if (file.IsNew)
                {
                    var message = dialog.GetLogicalDescendants().OfType<TextBlock>()
                        .Single(t => t.Text?.Contains(file.Path) == true).Text!;
                    Assert.Contains("from disk", message);
                    Assert.Equal(file.Staged, message.Contains("remove its staged copy"));
                }
                var button = dialog.GetLogicalDescendants().OfType<Button>().Single(b => Equals(b.Content, action));
                Assert.False(button.IsDefault);
                before?.Invoke();
                button.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                await Until(() => !vm.Busy);
            }

            await Answer("Cancel");
            Assert.Equal("Discard cancelled", vm.Message);
            Assert.DoesNotContain(vm.Log, entry => entry.Contains("Discard completed"));
            Assert.Equal("local", File.ReadAllText(path));
            Assert.Equal("staged", await sandbox.Git.Run("show", ":file"));
            await Answer("Discard", () => sandbox.Write("file", "late edit"));
            Assert.True(vm.Failed);
            Assert.Contains("File changed", vm.Message);
            Assert.Equal("late edit", File.ReadAllText(path));
            Assert.Equal("staged", await sandbox.Git.Run("show", ":file"));
            await Answer("Discard");
            Assert.False(vm.Failed, vm.Message);
            Assert.Equal("base", File.ReadAllText(path));
            Assert.Empty(vm.State.Changes);

            var extra = sandbox.Write("extra", "temporary");
            var staged = sandbox.Write("new-staged", "keep until confirmed");
            await sandbox.Repo.Stage("new-staged");
            await vm.Reload();
            vm.Selected = Assert.Single(vm.Pending);
            await Answer("Cancel");
            Assert.True(File.Exists(extra));
            await Answer("Delete");
            Assert.False(vm.Failed, vm.Message);
            Assert.False(File.Exists(extra));
            vm.Selected = Assert.Single(vm.Staged);
            await Answer("Cancel");
            Assert.Equal("keep until confirmed", await sandbox.Git.Run("show", ":new-staged"));
            await Answer("Delete");
            Assert.False(vm.Failed, vm.Message);
            Assert.False(File.Exists(staged));
            Assert.Empty(vm.State.Changes);
            await Until(() => view.IsActive);
            Assert.Equal(1, vm.Log.Count(l => l.EndsWith("Refresh…", StringComparison.Ordinal)));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SlowCommitKeepsWindowResponsive(bool cancel)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("file", "staged");
        await sandbox.Repo.Stage();
        await sandbox.Git.Run("config", "core.hooksPath", ".git/hooks");
        var hook = sandbox.Write(".git/hooks/pre-commit", """
            #!/bin/sh
            touch .git/started
            i=0
            while test "$i" -lt 200; do
                i=$((i + 1))
                test -f .git/release && break
                sleep 0.05
            done
            echo 'hook rejected' >&2
            exit 1
            """.ReplaceLineEndings("\n"));
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserExecute);

        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "draft";
            var operation = vm.Commit();
            try
            {
                await Until(() => File.Exists(Path.Combine(sandbox.Root, ".git/started")));
                Assert.True(vm.Busy);
                Assert.False(vm.CanCommit);
                Capture(view, "busy");
                view.KeyPress(Key.S, RawInputModifiers.Control, default, null);
                Assert.Equal("Commit…", vm.Message);
                sandbox.Write("external", "new");
                if (cancel) view.KeyPress(Key.Escape, default, default, null);
                else sandbox.Write(".git/release", "");
                await operation.WaitAsync(TimeSpan.FromSeconds(5));
                Assert.False(vm.Busy);
                Assert.True(vm.Failed);
                Assert.Contains(cancel ? "cancelled" : "hook rejected", vm.Message);
                Assert.Equal("external", Assert.Single(vm.Pending).Path);
                Assert.Equal("file", Assert.Single(vm.Staged).Path);
                Assert.Equal("draft", vm.Summary);
                Assert.True(vm.CanCommit);
                await vm.Toggle(vm.Staged);
                Assert.False(vm.Failed, vm.Message);
                Assert.Empty(vm.Staged);
            }
            finally
            {
                sandbox.Write(".git/release", "");
                await operation;
                view.Close();
            }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task ReturningToWorkspaceHonorsRefreshPreference()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("file", "original");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            vm.Summary = "draft";
            var other = new Window();
            var activated = false;
            view.Activated += (_, _) => activated = true;

            async Task ReturnToWorkspace()
            {
                // Headless Activate queues the event even when IsActive is still true.
                activated = false;
                view.Activate();
                await Until(() => activated);
                await Idle(vm);
            }

            try
            {
                other.Show();
                await Until(() => other.IsActive);
                sandbox.Write("external", "added");
                await ReturnToWorkspace();
                Assert.Equal(2, vm.Pending.Length);
                Assert.Equal("file", vm.Selected?.Path);
                Assert.Equal("draft", vm.Summary);
                vm.Configure(new() { AutoRefreshOnFocus = false });
                other.Activate();
                await sandbox.Repo.Stage("file");
                await ReturnToWorkspace();
                Assert.Empty(vm.Staged);
                await vm.Reload();
                Assert.Equal("file", Assert.Single(vm.Staged).Path);
            }
            finally
            {
                other.Close();
                view.Close();
            }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    private static async Task Until(Func<bool> condition)
    {
        for (var i = 0; i < 500 && !condition(); i++) await Task.Delay(10);
        Assert.True(condition());
    }

    private static async Task Idle(MainViewModel vm)
    {
        for (var i = 0; vm.Busy && i < 500; i++) await Task.Delay(10);
        Assert.False(vm.Busy);
        Assert.False(vm.Failed, vm.Message);
    }

    private static void Capture(Window view, string name)
    {
        using var image = view.CaptureRenderedFrame();
        Assert.NotNull(image);
        if (Environment.GetEnvironmentVariable("JAGG_SCREENSHOTS") is { } folder)
            image.Save(Path.Combine(folder, name + ".png"), new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
    }
}
