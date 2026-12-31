using Avalonia;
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
    private sealed class TestAccounts : IAccountStore
    {
        public Account? Stored { get; set; }
        public int Reads { get; private set; }
        public bool Locked { get; set; }

        public Task<Account?> Load(CancellationToken ct)
        {
            Reads++;
            if (Locked) throw new InvalidOperationException("Keyring locked.");
            return Task.FromResult(Stored);
        }

        public Task Save(Account account, CancellationToken ct)
        {
            if (Locked) throw new InvalidOperationException("Keyring locked.");
            Stored = account;
            return Task.CompletedTask;
        }

        public Task Delete(CancellationToken ct)
        {
            if (Locked) throw new InvalidOperationException("Keyring locked.");
            Stored = null;
            return Task.CompletedTask;
        }
    }

    private static void CheckSignInPrivacy(Sandbox sandbox, MainViewModel vm)
    {
        var files = Directory.EnumerateFiles(Path.Combine(sandbox.Folder, "config"), "*", SearchOption.AllDirectories);
        foreach (var text in vm.Log.Append(vm.Message).Concat(files.Select(File.ReadAllText)))
        {
            Assert.DoesNotContain("private-token", text);
            Assert.DoesNotContain("device-secret", text);
            Assert.DoesNotContain("CODE", text);
        }
    }

    private static void OpenGitHub(MainWindow view)
    {
        var more = view.FindControl<Button>("MoreButton")!;
        more.Flyout!.ShowAt(more);
        Press(view, "GitHubAction");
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
    [InlineData("select")]
    [InlineData("cancel")]
    [InlineData("manual")]
    [InlineData("empty")]
    [InlineData("error")]
    public async Task SignedInAddOriginOffersSearchAndManualUrls(string mode)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var mock = new GitHubTests.Mock(mode == "empty" ? "[]" :
            """[{"full_name":"me/project"},{"full_name":"team/Private.App"}]""")
        {
            Status = mode == "error" ? System.Net.HttpStatusCode.Forbidden : System.Net.HttpStatusCode.OK
        };
        using var http = new HttpClient(mock);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, new TestAccounts());
            var view = new MainWindow(new GitHub(http), _ => throw new InvalidOperationException())
                { DataContext = vm, Width = 960, Height = 620 };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                await vm.SignIn(new Account("private-token", "test"), false, default);
                Press(view, "OriginAction");
                await Until(() => view.OwnedWindows.Any(w => w.Title == "Choose origin"));
                var dialog = view.OwnedWindows.Single();
                var controls = dialog.GetLogicalDescendants().ToArray();
                var list = controls.OfType<ListBox>().Single();
                var add = controls.OfType<Button>().Single(b => Equals(b.Content, "Add origin"));
                Assert.False(add.IsEnabled);
                if (mode is "empty" or "error")
                {
                    var message = mode == "empty" ? "No GitHub repositories" : "Could not load";
                    await Until(() => controls.OfType<TextBlock>().Any(t => t.Text?.Contains(message) == true));
                    Assert.Empty(list.Items);
                }
                else
                {
                    await Until(() => list.ItemCount == 2);
                    var search = controls.OfType<TextBox>().Single();
                    list.SelectedIndex = 0;
                    Assert.True(add.IsEnabled);
                    search.Text = "missing";
                    await Until(() => list.ItemCount == 0);
                    Assert.False(add.IsEnabled);
                    search.Text = " TEAM/private ";
                    await Until(() => list.ItemCount == 1);
                    Assert.Equal("team/Private.App", list.Items[0]);
                    list.SelectedIndex = 0;
                    Assert.True(add.IsEnabled);
                    if (mode == "select") Capture(dialog, "github-add-origin");
                }
                Assert.False(await sandbox.Repo.HasOrigin());
                if (mode == "cancel") await Answer(view, "Choose origin", "Cancel");
                else if (mode == "select") await Answer(view, "Choose origin", "Add origin");
                else
                {
                    await Answer(view, "Choose origin", "Enter remote URL manually…");
                    await Answer(view, "Add origin", "Continue", w =>
                        w.GetLogicalDescendants().OfType<TextBox>().Single().Text = "git@example.org:team/other.git");
                }
                await Idle(vm);
                Assert.Single(mock.Paths);
                Assert.Equal(mode != "cancel", await sandbox.Repo.HasOrigin());
                if (mode != "cancel")
                {
                    Assert.Equal(mode == "select" ? "https://github.com/team/Private.App.git" : "git@example.org:team/other.git",
                        await sandbox.Repo.Origin());
                    Assert.DoesNotContain("private-token", File.ReadAllText(Path.Combine(sandbox.Root, ".git/config")));
                    Assert.True(view.FindControl<Button>("PushButton")!.IsEffectivelyVisible);
                }
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    // Exercise Git push and its SSH URL without making a network connection.
    private static async Task LocalGitHubPush(Sandbox sandbox)
    {
        await sandbox.Git.Run("init", "--bare", Path.Combine(sandbox.Folder, "pr.git"));
        await sandbox.Git.Run("config", "ssh.variant", "simple");
        await sandbox.Git.Run("config", "core.sshCommand", "git receive-pack ../pr.git #");
        await sandbox.Git.Run("config", "remote.origin.pushurl", "git@github.com:test/repo.git");
    }

    [Fact]
    public async Task PullRequestRequiresSuccessfulSignedInPushToCurrentGitHubTarget()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
        await sandbox.Repo.AddOrigin("https://github.com/other/source.git");
        await LocalGitHubPush(sandbox);
        const string release = """{"default_branch":"release"}""";
        var mock = new GitHubTests.Mock("""{"default_branch":"main"}""", "{}", release, release,
            """{"default_branch":"topic"}""", release, release);
        using var http = new HttpClient(mock);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, new TestAccounts());
            var view = new MainWindow(new GitHub(http), _ => throw new InvalidOperationException())
                { DataContext = vm, Width = 960, Height = 620 };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                var pr = view.FindControl<Button>("PullRequestAction")!;
                async Task Push(bool visible, bool fail = false)
                {
                    Press(view, "PushButton");
                    await Until(() => !vm.Busy);
                    view.UpdateLayout();
                    Assert.True(vm.Failed == fail, vm.Message);
                    Assert.Equal(visible, pr.IsEffectivelyVisible);
                }
                await Push(false);
                await vm.SignIn(new Account("private-token", "test"), false, default);
                Assert.False(pr.IsVisible);
                await sandbox.Git.Run("config", "core.sshCommand", "false");
                await Push(false, true);
                await sandbox.Git.Run("config", "core.sshCommand", "git receive-pack ../pr.git #");
                Assert.Empty(mock.Paths);
                await Push(false);
                Assert.Equal("/repos/test/repo", Assert.Single(mock.Paths));
                await Push(false);
                Assert.Contains("Push completed", vm.Message);
                Assert.Contains("default branch", vm.Message);
                await Push(true);
                Capture(view, "pull-request-after-push");
                var push = view.FindControl<Button>("PushButton")!;
                var more = view.FindControl<Button>("MoreButton")!;
                double Right(Control control) => control.TranslatePoint(default, view)!.Value.X + control.Bounds.Width;
                Assert.True(Right(push) <= pr.TranslatePoint(default, view)!.Value.X);
                Assert.True(Right(pr) <= more.TranslatePoint(default, view)!.Value.X);
                Assert.True(Right(more) <= view.ClientSize.Width);
                await sandbox.Git.Run("commit", "--allow-empty", "-m", "new local commit");
                await vm.Reload();
                Assert.False(pr.IsVisible);
                await Push(true);
                await sandbox.Git.Run("switch", "-c", "topic");
                await vm.Reload();
                Assert.False(pr.IsVisible);
                await Push(false);
                await Push(true);
                await sandbox.Git.Run("config", "remote.origin.pushurl", "git@github.com:other/repo.git");
                await vm.Reload();
                Assert.False(pr.IsVisible);
                await Push(true);
                await vm.SignOut(default);
                Assert.False(pr.IsVisible);
                await vm.SignIn(new Account("private-token", "test"), false, default);
                await sandbox.Git.Run("config", "remote.origin.pushurl", Path.Combine(sandbox.Folder, "pr.git"));
                await Push(false);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Theory]
    [InlineData("success")]
    [InlineData("cancel")]
    [InlineData("prompt-cancel")]
    [InlineData("denied")]
    public async Task DeviceLoginClearsCodesAndSupportsSessionSignOut(string outcome)
    {
        using var sandbox = new Sandbox();
        var original = new Account("other-token", "other");
        var accounts = new TestAccounts { Stored = original };
        var device = outcome == "cancel" ? GitHubTests.Device.Replace("interval\":0", "interval\":30") : GitHubTests.Device;
        var reply = outcome == "denied" ? """{"error":"access_denied"}""" : """{"access_token":"private-token"}""";
        using var http = new HttpClient(new GitHubTests.Mock(device, reply, """{"login":"test"}"""));
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, accounts);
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
            await Answer(view, "Open GitHub", outcome == "prompt-cancel" ? "Cancel" : "Open GitHub",
                dialog => Assert.Equal(400, dialog.Width));
            if (outcome == "prompt-cancel") Assert.Empty(urls);
            else
            {
                await Until(() => urls.Count > 0);
                Assert.Equal("https://github.com/login/device", Assert.Single(urls));
            }
            if (outcome == "success")
            {
                await Answer(view, "Remember sign-in", "This session only", dialog =>
                {
                    var buttons = dialog.GetLogicalDescendants().OfType<Button>().ToArray();
                    Assert.False(buttons.Single(b => Equals(b.Content, "Remember sign-in")).IsDefault);
                    Assert.True(buttons.Single(b => Equals(b.Content, "This session only")).IsCancel);
                });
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
                Assert.Contains(outcome == "denied" ? "denied" : "cancelled", vm.Message);
            }
            Assert.Null(vm.GitHubAccount);
            view.Close();
            CheckSignInPrivacy(sandbox, vm);
            var restart = new MainViewModel(sandbox.Storage, accounts);
            await restart.Start(null);
            Assert.Null(restart.GitHubAccount);
            Assert.Equal(0, accounts.Reads);
            Assert.Same(original, accounts.Stored);
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task RememberedGitHubSignInSurvivesRestartUntilSignOut()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var accounts = new TestAccounts();
        using var http = new HttpClient(new GitHubTests.Mock(GitHubTests.Device,
            """{"access_token":"private-token"}""", """{"login":"test"}"""));
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, accounts);
            var view = new MainWindow(new GitHub(http), _ => { }) { DataContext = vm };
            view.Show();
            await vm.Start(sandbox.Root);
            OpenGitHub(view);
            await Answer(view, "GitHub", "Sign in with device code");
            await Answer(view, "Open GitHub", "Open GitHub");
            await Answer(view, "Remember sign-in", "Remember sign-in");
            await Answer(view, "GitHub · test", "Cancel");
            await Idle(vm);
            Assert.Equal("private-token", accounts.Stored?.Token);
            view.Close();
            CheckSignInPrivacy(sandbox, vm);

            var restarted = new MainViewModel(sandbox.Storage, accounts);
            var next = new MainWindow(new GitHub(http), _ => throw new InvalidOperationException("Unexpected browser"))
                { DataContext = restarted };
            next.Show();
            await restarted.Start(null);
            Assert.False(restarted.Failed, restarted.Message);
            Assert.Equal(sandbox.Root, restarted.Root);
            Assert.Equal("private-token", restarted.GitHubAccount?.Token);
            OpenGitHub(next);
            await Answer(next, "GitHub · test", "Sign out");
            await Idle(restarted);
            Assert.Null(restarted.GitHubAccount);
            Assert.Null(accounts.Stored);
            next.Close();
            CheckSignInPrivacy(sandbox, restarted);

            var signedOut = new MainViewModel(sandbox.Storage, accounts);
            await signedOut.Start(null);
            Assert.False(signedOut.Failed, signedOut.Message);
            Assert.Null(signedOut.GitHubAccount);
            Assert.Equal(1, accounts.Reads);
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task LoadSavedGitHubSignInCanRetryAfterMissingCredential()
    {
        using var sandbox = new Sandbox();
        var accounts = new TestAccounts();
        using var http = new HttpClient(new GitHubTests.Mock());
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, accounts);
            var view = new MainWindow(new GitHub(http), _ => throw new InvalidOperationException("Unexpected browser"))
                { DataContext = vm };
            view.Show();
            await vm.Start(null);
            OpenGitHub(view);
            await Answer(view, "GitHub", "Load saved sign-in");
            await Until(() => !vm.Busy);
            Assert.True(vm.Failed);
            Assert.Contains("No saved GitHub sign-in", vm.Message);
            Assert.Null(vm.GitHubAccount);

            accounts.Stored = new Account("private-token", "test");
            OpenGitHub(view);
            await Answer(view, "GitHub", "Load saved sign-in");
            await Answer(view, "GitHub · test", "Cancel");
            await Idle(vm);
            Assert.Same(accounts.Stored, vm.GitHubAccount);
            view.Close();
            CheckSignInPrivacy(sandbox, vm);
            accounts.Stored = null;
            var restart = new MainViewModel(sandbox.Storage, accounts);
            await restart.Start(null);
            Assert.True(restart.Failed);
            Assert.Null(restart.GitHubAccount);
            restart.Save();
            var last = new MainViewModel(sandbox.Storage, accounts);
            await last.Start(null);
            Assert.False(last.Failed, last.Message);
            Assert.Equal(3, accounts.Reads);
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Fact]
    public async Task LockedKeyringAllowsLocalWorkAndRetry()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var accounts = new TestAccounts();
        var vm = new MainViewModel(sandbox.Storage, accounts);
        await vm.Start(sandbox.Root);
        var user = new Account("private-token", "test");
        await vm.SignIn(user, true, default);
        vm.Save();

        accounts.Locked = true;
        var restarted = new MainViewModel(sandbox.Storage, accounts);
        await restarted.Start(null);
        Assert.True(restarted.Failed);
        Assert.Contains("locked", restarted.Message);
        Assert.Null(restarted.GitHubAccount);
        Assert.Equal("main", restarted.Branch);
        Assert.Equal(sandbox.Root, restarted.Root);
        accounts.Locked = false;
        await restarted.LoadSignIn(default);
        Assert.Same(user, restarted.GitHubAccount);
        accounts.Locked = true;
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => restarted.SignOut(default));
        Assert.Contains("Signed out locally", failure.Message);
        Assert.Null(restarted.GitHubAccount);
        Assert.Same(user, accounts.Stored);
        restarted.Save();
        var signedOut = new MainViewModel(sandbox.Storage, accounts);
        await signedOut.Start(null);
        Assert.False(signedOut.Failed, signedOut.Message);
        Assert.Null(signedOut.GitHubAccount);
        accounts.Locked = false;
        await restarted.LoadSignIn(default);
        await restarted.SignOut(default);
        Assert.Null(accounts.Stored);

        accounts.Locked = true;
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => restarted.SignIn(user, true, default));
        Assert.Contains("this session only", error.Message);
        Assert.Same(user, restarted.GitHubAccount);
        Assert.Null(accounts.Stored);
        restarted.Save();
        CheckSignInPrivacy(sandbox, restarted);
        var last = new MainViewModel(sandbox.Storage, accounts);
        await last.Start(null);
        Assert.False(last.Failed, last.Message);
        Assert.Null(last.GitHubAccount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PullChecksTheDisplayedBranchAndCommit(bool switchBranch)
    {
        using var box = new Sandbox();
        await box.Init();
        var remote = Path.Combine(box.Folder, "remote.git");
        await box.Git.Run("init", "--bare", "-b", "main", remote);
        await box.Repo.AddOrigin(remote);
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        var first = (await box.Repo.Status()).Head;
        await box.Repo.Push();
        await box.Git.Run("switch", "-c", "topic");
        await box.Git.Run("commit", "--allow-empty", "-m", "next");
        await box.Repo.Push();
        await box.Git.Run("switch", "main");
        await box.Git.Run("branch", "-f", "topic", "main");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(box.Root);
                vm.Configure(vm.Settings with { AutoRefreshOnFocus = false });
                if (switchBranch) await box.Git.Run("switch", "topic");
                else await box.Git.Run("commit", "--allow-empty", "-m", "elsewhere");
                Assert.Equal("main", vm.Branch);
                Assert.Equal(first, vm.State.Head);
                Press(view, "PullButton");
                await Until(() => !vm.Busy);
                Assert.True(vm.Failed);
                Assert.Contains("changed", vm.Message);
                Assert.Equal(first, (await box.Git.Run("rev-parse", "topic")).Trim());
                Assert.Equal((await box.Repo.Status()).Head, vm.State.Head);
                Assert.Equal(switchBranch ? "topic" : "main", vm.Branch);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PullRequestDistinguishesDetachedHeadFromLiteralBranchName(bool detached)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
        await sandbox.Git.Run("switch", "-c", "(detached)");
        if (detached) await sandbox.Git.Run("switch", "--detach");
        await sandbox.Repo.AddOrigin("https://github.com/other/source.git");
        await LocalGitHubPush(sandbox);
        var mock = new GitHubTests.Mock("""{"default_branch":"main"}""", """[{"number":42}]""");
        using var http = new HttpClient(mock);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, new TestAccounts());
            var urls = new List<string>();
            var view = new MainWindow(new GitHub(http), urls.Add) { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                await vm.SignIn(new Account("private-token", "test"), false, default);
                Assert.Equal(detached, vm.State.IsDetached);
                Assert.False(vm.CanOpenPullRequest);
                if (!detached)
                {
                    Press(view, "PushButton");
                    await Idle(vm);
                }
                Assert.Equal(!detached, vm.CanOpenPullRequest);
                Press(view, "PullRequestAction");
                await Until(() => !vm.Busy);
                if (detached)
                {
                    Assert.True(vm.Failed);
                    Assert.Contains("local branch", vm.Message);
                    Assert.Empty(urls);
                    Assert.Empty(mock.Paths);
                }
                else
                {
                    Assert.False(vm.Failed, vm.Message);
                    Assert.Equal(2, mock.Paths.Count);
                    Assert.Equal("/repos/test/repo", mock.Paths[0]);
                    Assert.Contains("test%3A%28detached%29", mock.Paths[1]);
                    Assert.Equal("https://github.com/test/repo/pull/42", Assert.Single(urls));
                }
                return true;
            }
            finally { view.Close(); }
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Theory]
    [InlineData("  ", "initial", false, "repository name")]
    [InlineData("bad/../name", "initial", false, "repository name")]
    [InlineData("repo", "   ", false, "commit summary")]
    [InlineData("repo", "initial", true, "already has an origin")]
    public async Task PublishRejectsInvalidInputBeforeCreatingOrCommitting(string name, string summary, bool origin, string error)
    {
        using var sandbox = new Sandbox();
        if (origin)
        {
            await sandbox.Init();
            await sandbox.Repo.AddOrigin(Path.Combine(sandbox.Folder, "existing"));
        }
        sandbox.Write("readme", "unpublished");
        var mock = new GitHubTests.Mock();
        using var http = new HttpClient(mock);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, new TestAccounts());
            var view = new MainWindow(new GitHub(http), _ => throw new InvalidOperationException("Unexpected browser"),
                _ => Task.FromResult<string?>(sandbox.Root)) { DataContext = vm };
            view.Show();
            await vm.Start(null);
            await vm.SignIn(new Account("private-token", "test"), false, default);
            OpenGitHub(view);
            await Answer(view, "GitHub · test", "Publish folder");
            await Answer(view, "Publish " + sandbox.Root, "Review", dialog =>
            {
                var inputs = dialog.GetLogicalDescendants().OfType<TextBox>().ToArray();
                inputs[0].Text = name;
                inputs[1].Text = summary;
            });
            await Until(() => !vm.Busy);
            Assert.True(vm.Failed);
            Assert.Contains(error, vm.Message);
            Assert.Empty(mock.Paths);
            if (origin)
            {
                Assert.Equal("(initial)", (await sandbox.Repo.Status()).Head);
                Assert.Equal(Path.Combine(sandbox.Folder, "existing"), await sandbox.Repo.Origin());
            }
            else Assert.False(Path.Exists(Path.Combine(sandbox.Root, ".git")));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    public async Task PublishReviewsInitialCommitAndVisibility(bool hidden, bool changeAfterReview, bool cleanHead)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write(".gitignore", "excluded\n");
        sandbox.Write("excluded", "local only");
        sandbox.Write("readme", "reviewed");
        if (cleanHead)
        {
            await sandbox.Repo.Stage();
            await sandbox.Repo.Commit("Existing history", "", false);
        }
        const string url = "https://github.com/test/repo.git";
        var remote = Path.Combine(sandbox.Folder, "bare.git").Replace('\\', '/');
        await sandbox.Git.Run("init", "--bare", "-b", "main", remote);
        // Only the disposable local transport is allowed. No GitHub network access.
        await sandbox.Git.Run("config", "protocol.allow", "never");
        await sandbox.Git.Run("config", "protocol.file.allow", "always");
        await sandbox.Git.Run("config", "protocol.https.allow", "never");
        var mock = new GitHubTests.Mock(GitHubTests.Device, """{"access_token":"private-token"}""",
            """{"login":"test"}""", System.Text.Json.JsonSerializer.Serialize(new { clone_url = url, @private = hidden }),
            """{"default_branch":"release"}""", """[{"number":42}]""", "[]", """{"default_branch":"release"}""");
        using var http = new HttpClient(mock);
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage, new TestAccounts());
            var urls = new List<string>();
            var view = new MainWindow(LocalPublisher(http, url, remote), urls.Add, _ => Task.FromResult<string?>(sandbox.Root)) { DataContext = vm };
            view.Show();
            await vm.Start(null);
            OpenGitHub(view);
            await Answer(view, "GitHub", "Sign in with device code");
            await Answer(view, "Open GitHub", "Open GitHub");
            await Answer(view, "Remember sign-in", "This session only");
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
                if (cleanHead) Assert.Empty(files.Items);
                else Assert.Equal(new[] { ".gitignore", "readme" }, files.Items.Cast<string>().Order());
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
                Assert.Equal(cleanHead ? "Existing history" : "Initial commit", Assert.Single(vm.History).Summary);
                var origin = new GitCli(remote);
                Assert.Equal("reviewed", await origin.Run("show", "main:readme"));
                Assert.DoesNotContain("excluded", await origin.Run("ls-tree", "--name-only", "main"));
                Assert.Equal("+0 -0", vm.Tracking);
                Assert.DoesNotContain("private-token", File.ReadAllText(Path.Combine(sandbox.Root, ".git/config")));
                Assert.Equal(url, await sandbox.Repo.Origin());
                Assert.Equal("origin/main", vm.State.Upstream);
                Assert.Equal(vm.State.Head, (await origin.Run("rev-parse", "refs/heads/main")).Trim());
                await Idle(vm);
                Assert.False(vm.CanOpenPullRequest);
                await LocalGitHubPush(sandbox);
                await sandbox.Git.Run("config", "protocol.ssh.allow", "always");
                Press(view, "PushButton");
                await Idle(vm);
                Assert.True(vm.CanOpenPullRequest);
                Press(view, "PullRequestAction");
                await Idle(vm);
                Assert.Equal("https://github.com/test/repo/pull/42", urls.Last());
                Press(view, "PullRequestAction");
                await Idle(vm);
                Assert.Equal("https://github.com/test/repo/compare/release...main?quick_pull=1", urls.Last());
            }
            Assert.DoesNotContain(vm.Log, entry => entry.Contains("private-token"));
            view.Close();
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }
}
