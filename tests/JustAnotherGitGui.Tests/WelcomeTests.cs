using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    [Fact]
    public async Task WelcomeOffersLocalCloneAndGitHubActionsOnlyBeforeOpening()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var picks = 0;
            var view = new MainWindow(new GitHub(), _ => throw new InvalidOperationException("Unexpected browser"),
                _ => Task.FromResult(++picks == 1 ? null : sandbox.Root)) { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(null);
                var welcome = view.FindControl<Grid>("Welcome")!;
                var status = view.FindControl<TextBlock>("StatusMessage")!;
                Assert.True(welcome.IsEffectivelyVisible);
                Assert.True(status.IsEffectivelyVisible);
                Assert.Equal("Ready", status.Text);
                foreach (var (width, height) in new[] { (1440, 900), (1050, 620) })
                {
                    view.Width = width;
                    view.Height = height;
                    view.UpdateLayout();
                    foreach (var name in new[] { "WelcomeOpen", "WelcomeClone", "WelcomeGitHub" })
                    {
                        var button = view.FindControl<Button>(name)!;
                        var pos = button.TranslatePoint(default, welcome)!.Value;
                        Assert.True(button.IsEffectivelyVisible && button.IsEffectivelyEnabled);
                        Assert.InRange(pos.X, 0, welcome.Bounds.Width - button.Bounds.Width);
                        Assert.InRange(pos.Y, 0, welcome.Bounds.Height - button.Bounds.Height);
                    }
                }

                Assert.DoesNotContain(view.GetVisualDescendants().OfType<TextBlock>(),
                    label => label.IsEffectivelyVisible && label.Text?.TrimEnd('…') == "Settings");
                var more = view.FindControl<Button>("MoreButton")!;
                more.Flyout!.ShowAt(more);
                Press(view, "SettingsAction");
                await Answer(view, "Settings", "Cancel");

                Press(view, "WelcomeOpen");
                await Idle(vm);
                Assert.Equal("Open cancelled", vm.Message);
                Press(view, "WelcomeGitHub");
                await Answer(view, "GitHub", "Cancel");
                await Idle(vm);
                Assert.Equal("GitHub cancelled", vm.Message);
                Press(view, "WelcomeClone");
                await Answer(view, "Clone", "Cancel");
                await Idle(vm);
                Assert.Equal("Clone cancelled", vm.Message);

                const RawInputModifiers clone = RawInputModifiers.Control | RawInputModifiers.Shift;
                view.KeyPress(Key.O, clone, default, null);
                await Answer(view, "Clone", "Cancel");
                await Idle(vm);
                view.KeyPress(Key.O, RawInputModifiers.Control, default, null);
                await Idle(vm);
                Assert.Equal(sandbox.Root, vm.Root);
                Assert.False(welcome.IsEffectivelyVisible);
                vm.Report("Failed to fetch", true);
                Assert.True(status.IsEffectivelyVisible);
                Assert.Equal(vm.Message, status.Text);
                view.KeyPress(Key.O, clone, default, null);
                view.KeyPress(Key.O, RawInputModifiers.Control, default, null);
                Assert.Empty(view.OwnedWindows);
                Assert.Equal(2, picks);
                Assert.False(vm.Busy);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Fact]
    public async Task WelcomeClonesALocalRepositoryUsingTheKeyboard()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("readme", "from source");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        var target = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "clones")).FullName;
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow(new GitHub(), _ => throw new InvalidOperationException("Unexpected browser"),
                _ => Task.FromResult<string?>(target)) { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(null);
                view.KeyPress(Key.O, RawInputModifiers.Control | RawInputModifiers.Shift, default, null);
                async Task Enter(string title, string text)
                {
                    await Until(() => view.OwnedWindows.Any(w => w.Title == title));
                    var dialog = view.OwnedWindows.Single(w => w.Title == title);
                    var input = Assert.Single(dialog.GetLogicalDescendants().OfType<TextBox>());
                    await Until(() => input.IsLoaded && input.IsFocused);
                    Assert.Equal(input.Text?.Length ?? 0, Math.Abs(input.SelectionEnd - input.SelectionStart));
                    dialog.KeyTextInput(text);
                    Assert.Equal(text, input.Text);
                    dialog.KeyPress(Key.Enter, default, default, null);
                }

                await Enter("Clone", sandbox.Root);
                await Enter("Clone into " + target, "new copy");
                await Idle(vm);
                Assert.Equal(Path.Combine(target, "new copy"), vm.Root);
                Assert.Equal("from source", File.ReadAllText(Path.Combine(vm.Root, "readme")));
                Assert.False(view.FindControl<Grid>("Welcome")!.IsEffectivelyVisible);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Fact]
    public async Task WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var path = sandbox.Write("sub folder/file", "local");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(null);
                var welcome = view.FindControl<Grid>("Welcome")!;
                var frame = view.FindControl<Border>("DropFrame")!;
                var error = view.FindControl<TextBlock>("WelcomeError")!;
                var notRepo = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "other folder"));
                using var outside = await view.StorageProvider.TryGetFolderFromPathAsync(notRepo.FullName);
                using var folder = await view.StorageProvider.TryGetFolderFromPathAsync(Path.GetDirectoryName(path)!);
                using var file = await view.StorageProvider.TryGetFileFromPathAsync(path);
                Assert.NotNull(outside);
                Assert.NotNull(folder);
                Assert.NotNull(file);

                DragDropEffects Drag(RoutedEvent<DragEventArgs> type, params IStorageItem[] items)
                {
                    using var data = new DataTransfer();
                    foreach (var item in items) data.Add(DataTransferItem.CreateFile(item));
                    var args = new DragEventArgs(type, data, welcome, default, KeyModifiers.None)
                        { DragEffects = DragDropEffects.Copy | DragDropEffects.Move };
                    welcome.RaiseEvent(args);
                    return args.DragEffects;
                }

                Assert.Equal(DragDropEffects.None, Drag(DragDrop.DragOverEvent));
                Assert.False(frame.IsVisible);
                Assert.Equal(DragDropEffects.Copy, Drag(DragDrop.DragEnterEvent, folder));
                Assert.True(frame.IsVisible);
                Drag(DragDrop.DragLeaveEvent, folder);
                Assert.False(frame.IsVisible);
                Assert.Equal(DragDropEffects.None, Drag(DragDrop.DropEvent, file));
                Assert.Equal(DragDropEffects.None, Drag(DragDrop.DropEvent, folder, file));
                Assert.Empty(vm.Tabs);
                Assert.True(vm.Failed);
                Assert.True(error.IsEffectivelyVisible);
                Assert.False(view.FindControl<TextBlock>("StatusMessage")!.IsEffectivelyVisible);
                Assert.Contains("one local repository folder", error.Text);
                Drag(DragDrop.DropEvent, outside);
                await Until(() => !vm.Busy);
                Assert.True(vm.Failed);
                Assert.Contains("other folder", error.Text);
                Assert.Empty(vm.Tabs);
                view.Width = 1050;
                view.Height = 620;
                Capture(view, "welcome-error");

                Assert.Equal(DragDropEffects.Copy, Drag(DragDrop.DropEvent, folder));
                await Idle(vm);
                Assert.Equal(sandbox.Root, vm.Root);
                Assert.False(frame.IsVisible);
                Assert.False(welcome.IsEffectivelyVisible);
                Assert.Equal("sub folder/file", Assert.Single(vm.Pending).Path);
                Assert.Equal("local", File.ReadAllText(path));
                Assert.Empty(vm.Staged);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }
}
