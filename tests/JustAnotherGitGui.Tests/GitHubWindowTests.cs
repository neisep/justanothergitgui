using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    private static void OpenGitHub(MainWindow view, string action = "GitHubAction")
    {
        var more = view.FindControl<Button>("MoreButton")!;
        more.Flyout!.ShowAt(more);
        view.FindControl<Button>(action)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    private static async Task Answer(MainWindow view, string title, string action,
        Action<Window>? inspect = null)
    {
        var vm = (MainViewModel)view.DataContext!;
        await Until(() => view.OwnedWindows.Any(w => w.Title == title) || !vm.Busy);
        Assert.False(vm.Failed, vm.Message);
        var dialog = view.OwnedWindows.Single(w => w.Title == title);
        var controls = dialog.GetLogicalDescendants().ToArray();
        inspect?.Invoke(dialog);
        var button = controls.OfType<Button>().Single(b => Equals(b.Content, action));
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    [Theory]
    [InlineData("success")]
    [InlineData("cancel")]
    [InlineData("denied")]
    public async Task DeviceLoginClearsCodesAndSupportsSessionSignOut(string outcome)
    {
        using var sandbox = new Sandbox();
        var device = outcome == "cancel" ? GitHubTests.Device.Replace("interval\":0", "interval\":30") : GitHubTests.Device;
        var reply = outcome == "denied" ? """{"error":"access_denied"}""" : """{"access_token":"private-token"}""";
        using var http = new HttpClient(new GitHubTests.Mock(device, reply, """{"login":"test"}"""));
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var urls = new List<string>();
            var view = new MainWindow(new GitHub(http), urls.Add) { DataContext = vm };
            view.Show();
            await vm.Start(null);

            OpenGitHub(view);
            await Answer(view, "GitHub", "Sign in with device code", dialog =>
            {
                Assert.Equal(520, dialog.Width);
                var controls = dialog.GetLogicalDescendants().ToArray();
                Assert.Empty(controls.OfType<ListBox>());
                var first = controls.OfType<Button>().Single(b => Equals(b.Content, "Sign in with device code"));
                var saved = controls.OfType<Button>().Single(b => Equals(b.Content, "Load saved sign-in"));
                Assert.True(first.Focus());
                dialog.KeyPress(Key.Down, default, default, null);
                Assert.True(saved.IsFocused);
                dialog.KeyPress(Key.Up, default, default, null);
                Assert.True(first.IsFocused);
            });
            await Answer(view, "Open GitHub", "Open GitHub", dialog => Assert.Equal(400, dialog.Width));
            await Until(() => urls.Count > 0);
            Assert.Equal("https://github.com/login/device", Assert.Single(urls));
            if (outcome == "success")
            {
                // A session-only sign-in never accesses the developer's keyring.
                await Answer(view, "Remember sign-in", "Cancel");
                await Answer(view, "GitHub · test", "Sign out");
                await Idle(vm);
                OpenGitHub(view);
                await Answer(view, "GitHub", "Cancel");
                await Idle(vm);
            }
            else
            {
                if (outcome == "cancel")
                {
                    Assert.Contains("CODE", vm.Message);
                    view.KeyPress(Key.Escape, default, default, null);
                }
                await Until(() => !vm.Busy);
                Assert.True(vm.Failed);
                Assert.Contains(outcome == "cancel" ? "cancelled" : "denied", vm.Message);
            }
            Assert.DoesNotContain("CODE", vm.Message);
            Assert.DoesNotContain(vm.Log, entry => entry.Contains("CODE") || entry.Contains("private-token"));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public async Task PublishReviewsInitialCommitAndVisibility(bool hidden, bool changeAfterReview)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write(".gitignore", "excluded\n");
        sandbox.Write("excluded", "local only");
        sandbox.Write("readme", "reviewed");
        const string url = "https://github.com/test/repo.git";
        var remote = Path.Combine(sandbox.Folder, "bare.git").Replace('\\', '/');
        await sandbox.Git.Run("init", "--bare", "-b", "main", remote);
        // Only the disposable local transport is allowed. No GitHub network access.
        await sandbox.Git.Run("config", "protocol.allow", "never");
        await sandbox.Git.Run("config", "protocol.file.allow", "always");
        await sandbox.Git.Run("config", "protocol.https.allow", "never");
        var rewrite = $"url.{remote}.insteadOf";
        await sandbox.Git.Run("config", rewrite, url);
        Assert.Equal(remote, (await sandbox.Git.Run("ls-remote", "--get-url", url)).Trim());
        var mock = new GitHubTests.Mock(GitHubTests.Device, """{"access_token":"private-token"}""",
            """{"login":"test"}""", """{"clone_url":"https://github.com/test/repo.git"}""", """[{"number":42}]""", "[]");
        using var http = new HttpClient(mock);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var urls = new List<string>();
            var view = new MainWindow(new GitHub(http), urls.Add, _ => Task.FromResult<string?>(sandbox.Root)) { DataContext = vm };
            view.Show();
            await vm.Start(null);
            OpenGitHub(view);
            await Answer(view, "GitHub", "Sign in with device code");
            await Answer(view, "Open GitHub", "Open GitHub");
            await Answer(view, "Remember sign-in", "Cancel");
            await Answer(view, "GitHub · test", "Publish folder");
            await Answer(view, "Publish " + sandbox.Root, "Review", inspect: dialog =>
            {
                var privacy = Assert.Single(dialog.GetLogicalDescendants().OfType<CheckBox>());
                Assert.True(privacy.IsChecked);
                privacy.IsChecked = hidden;
            });
            var visibility = hidden ? "private" : "PUBLIC";
            await Answer(view, $"Publish test/repo · {visibility}", "Commit all and publish", inspect: dialog =>
            {
                Assert.Equal(800, dialog.Width);
                var files = Assert.Single(dialog.GetLogicalDescendants().OfType<ListBox>());
                Assert.Equal(new[] { ".gitignore", "readme" }, files.Items.Cast<string>().Order());
                if (changeAfterReview) sandbox.Write("readme", "late edit");
            });
            await Until(() => !vm.Busy);
            if (changeAfterReview)
            {
                Assert.True(vm.Failed);
                Assert.Contains("workspace changed", vm.Message);
                Assert.Equal("(initial)", (await sandbox.Repo.Status()).Head);
                Assert.False(await sandbox.Repo.HasOrigin());
                Assert.Equal(System.Text.Json.JsonValueKind.Undefined, mock.Created.ValueKind);
            }
            else
            {
                Assert.False(vm.Failed, vm.Message);
                Assert.Equal(hidden, mock.Created.GetProperty("private").GetBoolean());
                Assert.Equal("repo", mock.Created.GetProperty("name").GetString());
                Assert.Equal("Initial commit", Assert.Single(vm.History).Summary);
                var origin = new GitCli(remote);
                Assert.Equal("reviewed", await origin.Run("show", "main:readme"));
                Assert.DoesNotContain("excluded", await origin.Run("ls-tree", "--name-only", "main"));
                Assert.Equal("+0 -0", vm.Tracking);
                Assert.DoesNotContain("private-token", File.ReadAllText(Path.Combine(sandbox.Root, ".git/config")));
                await sandbox.Git.Run("config", "--unset", rewrite);
                await Idle(vm);
                OpenGitHub(view, "PullRequestAction");
                await Idle(vm);
                Assert.Equal("https://github.com/test/repo/pull/42", urls.Last());
                OpenGitHub(view, "PullRequestAction");
                await Idle(vm);
                Assert.Equal("https://github.com/test/repo/compare/main?expand=1", urls.Last());
            }
            Assert.DoesNotContain(vm.Log, entry => entry.Contains("private-token"));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }
}
