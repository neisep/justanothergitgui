using Avalonia.Controls;
using Avalonia.LogicalTree;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class FailureLogTests
{
    [Fact]
    public void FailureFilesAreStableSeparateAndSafeToClear()
    {
        using var sandbox = new Sandbox();
        var storage = sandbox.Storage;
        var first = Path.Combine(sandbox.Folder, "a", "project @#$");
        var second = Path.Combine(sandbox.Folder, "b", "project @#$");
        var a = storage.Failures(first);
        var b = storage.Failures(second);
        Assert.Empty(a.Read());
        a.Record("Fetch");
        b.Record("Push");
        Assert.EndsWith("Fetch failed", Assert.Single(sandbox.Storage.Failures(first + Path.DirectorySeparatorChar).Read()));
        Assert.EndsWith("Push failed", Assert.Single(b.Read()));
        var files = Directory.GetFiles(sandbox.Folder, "*.log", SearchOption.AllDirectories);
        Assert.Equal(2, files.Length);
        Assert.All(files, file => Assert.Matches("^[A-F0-9]{64}\\.log$", Path.GetFileName(file)));
        a.Clear();
        Assert.False(a.Exists);
        Assert.True(b.Exists);
        File.WriteAllText(files.Single(File.Exists), "");
        Assert.Empty(b.Read());
    }

    [Fact]
    public async Task FailureHistoryRequiresOptInAndNeverWritesCommandOutput()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var vm = new MainViewModel(sandbox.Storage);
        await vm.Start(sandbox.Root);
        var log = sandbox.Storage.Failures(vm.Root);
        Task Fail() => vm.Run("Push", _ => throw new InvalidOperationException(
            """fatal: https://user:fake-secret@host/repo Bearer fake-token {"password":"fake-password"} token=fake-key"""), false);
        await Fail();
        Assert.True(vm.Failed);
        Assert.False(log.Exists);
        vm.Configure(vm.Settings with { RememberFailures = true });
        await Fail();
        Assert.DoesNotContain(vm.Log.Append(vm.Message), line => line.Contains("fake-"));
        Assert.Contains("fatal", vm.Message);
        var entry = Assert.Single(log.Read());
        Assert.EndsWith("Push failed", entry);
        Assert.DoesNotContain("fatal", entry);
        Assert.DoesNotContain("fake-", entry);
        await vm.Run("Commit", _ => throw new OperationCanceledException(), false);
        Assert.Single(log.Read());
        vm.Configure(vm.Settings with { RememberFailures = false });
        await Fail();
        Assert.Single(log.Read());
    }

    [Fact]
    public async Task UnavailableLogKeepsTheOriginalFailureInMemory()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var vm = new MainViewModel(sandbox.Storage);
        await vm.Start(sandbox.Root);
        vm.Configure(vm.Settings with { RememberFailures = true });
        File.WriteAllText(Path.Combine(sandbox.Folder, "config", "dotnet", "failures"), "occupied");
        await vm.Run("Commit", _ => throw new InvalidOperationException("Hook rejected the commit"), false);
        Assert.True(vm.Failed);
        Assert.Contains("Hook rejected the commit", vm.Log[0]);
        Assert.Contains("Could not save failure history", vm.Log[0]);
    }
}

public sealed partial class WindowTests
{
    [Fact]
    public async Task SavedFailuresSurviveRestartAndClearOnlyAfterConfirmation()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var before = new MainViewModel(sandbox.Storage);
        await before.Start(sandbox.Root);
        before.Configure(before.Settings with { RememberFailures = true });
        await before.Run("Fetch", _ => throw new InvalidOperationException("offline"), false);
        before.Close();
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(null);
                Assert.True(vm.Settings.RememberFailures);
                var failures = vm.Storage.Failures(vm.Root);
                foreach (var confirm in new[] { false, true })
                {
                    var more = view.FindControl<Button>("MoreButton")!;
                    more.Flyout!.ShowAt(more);
                    Press(view, "ActivityAction");
                    await Until(() => view.OwnedWindows.Any(w => w.Title == "Activity log"));
                    await Answer(view, "Activity log", "Saved failures…");
                    await Until(() => view.OwnedWindows.Any(w => w.Title == "Saved failures"));
                    await Answer(view, "Saved failures", "Clear history…", dialog =>
                    {
                        var text = dialog.GetLogicalDescendants().OfType<TextBox>().Single();
                        Assert.True(text.IsReadOnly);
                        Assert.Contains("Fetch failed", text.Text);
                        Assert.DoesNotContain("offline", text.Text);
                    });
                    await Until(() => view.OwnedWindows.Any(w => w.Title == "Clear saved failures"));
                    await Answer(view, "Clear saved failures", confirm ? "Clear saved failures" : "Cancel");
                    await Until(() => !view.OwnedWindows.Any() && failures.Exists != confirm);
                }
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }
}
