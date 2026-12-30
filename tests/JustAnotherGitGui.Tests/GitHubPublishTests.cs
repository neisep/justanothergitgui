using Avalonia.Controls;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    private const string PublishUrl = "https://github.com/test/repo.git";
    private const string CreatedRepo = """{"clone_url":"https://github.com/test/repo.git","private":true}""";

    // Keep the real origin through destination validation. Redirect only the final
    // push to a disposable bare repository, with every network protocol disabled.
    private static GitHub LocalPublisher(HttpClient http, string expected, string remote) =>
        new(http, async (git, args, token) =>
        {
            Assert.Equal("private-token", token);
            Assert.Equal(expected, (await git.Run("remote", "get-url", "--push", "--all", "origin")).Trim());
            var branch = (await git.Run("symbolic-ref", "HEAD")).Trim();
            var head = (await git.Run("rev-parse", "HEAD")).Trim();
            Assert.Equal("origin", args[^2]);
            Assert.Equal($"{head}:{branch}", args[^1]);
            var route = $"url.{remote.Replace('\\', '/')}.insteadOf={expected}";
            Assert.Equal(remote.Replace('\\', '/'), (await git.Run("-c", route, "remote", "get-url", "--push", "--all", "origin")).Trim());
            await git.Execute(["-c", "protocol.allow=never", "-c", "protocol.https.allow=never",
                "-c", "protocol.file.allow=always", "-c", route, .. args], githubToken: token);
        });

    private static async Task<MainViewModel> PublishFromMenu(Sandbox box, GitHub github)
    {
        return await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(box.Storage, new TestAccounts());
            var view = new MainWindow(github, _ => throw new InvalidOperationException("Unexpected browser"),
                _ => Task.FromResult<string?>(box.Root)) { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(null);
                await vm.SignIn(new Account("private-token", "test"), false, default);
                OpenGitHub(view);
                await Answer(view, "GitHub · test", "Publish folder");
                await Answer(view, "Publish " + box.Root, "Review");
                const string title = "Publish test/repo · private";
                await Until(() => view.OwnedWindows.Any(w => w.Title == title) || !vm.Busy);
                if (vm.Busy) await Answer(view, title, "Commit all and publish");
                await Until(() => !vm.Busy);
                return vm;
            }
            finally { view.Close(); }
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PublishHandlesStagedDeletionAndExcludesAnnotatedTags(bool unstaged)
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("deleted", "old");
        await box.Repo.Stage();
        await box.Repo.Commit("base", "", false);
        await box.Git.Run("tag", "-a", "internal", "-m", "unlisted");
        await box.Git.Run("config", "push.followTags", "true");
        await box.Git.Run("rm", "deleted");
        if (unstaged) box.Write("new", "included");
        var remote = Path.Combine(box.Folder, "destination.git");
        await box.Git.Run("init", "--bare", "-b", "main", remote);
        using var http = new HttpClient(new GitHubTests.Mock(CreatedRepo));
        var vm = await PublishFromMenu(box, LocalPublisher(http, PublishUrl, remote));
        Assert.False(vm.Failed, vm.Message);
        var origin = new GitCli(remote);
        Assert.Empty(await origin.Run("tag"));
        Assert.Equal("internal", (await box.Git.Run("tag")).Trim());
        Assert.Equal(unstaged ? "new" : "", (await origin.Run("ls-tree", "--name-only", "main")).Trim());
        Assert.Equal(vm.State.Head, (await origin.Run("rev-parse", "main")).Trim());
        Assert.Equal("origin/main", vm.State.Upstream);
    }

    [Theory]
    [InlineData("pushInsteadOf")]
    [InlineData("insteadOf")]
    [InlineData("extra destination")]
    [InlineData("later commit")]
    [InlineData("later merge")]
    [InlineData("replaced checkout")]
    public async Task PublishStopsWhenDestinationOrHeadChanges(string change)
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "reviewed");
        var reviewed = (await box.Git.Run("rev-parse", "HEAD")).Trim();
        await box.Git.Run("update-ref", "refs/remotes/origin/kept", reviewed);
        var remote = Path.Combine(box.Folder, "mirror.git").Replace('\\', '/');
        await box.Git.Run("init", "--bare", "-b", "main", remote);
        await box.Git.Run("config", "protocol.https.allow", "never");
        if (change == "later merge")
        {
            await box.Git.Run("switch", "-c", "experiment");
            await box.Git.Run("commit", "--allow-empty", "-m", "experiment");
            await box.Git.Run("switch", "main");
        }
        async Task DuringCreate()
        {
            if (change == "later commit") await box.Git.Run("commit", "--allow-empty", "-m", "unreviewed");
            else if (change == "later merge") await box.Git.Run("merge", "--no-ff", "--no-commit", "experiment");
            else if (change == "replaced checkout")
            {
                var previous = Path.Combine(box.Folder, "previous");
                Directory.Move(box.Root, previous);
                await new GitCli(previous).Run("worktree", "add", "--force", box.Root, "main");
            }
            else if (change == "extra destination")
            {
                // This Git config applies only after the new origin is added.
                var config = Path.Combine(box.Folder, "push").Replace('\\', '/');
                await box.Git.Run("config", "--file", config, "--add", "remote.origin.pushurl", PublishUrl);
                await box.Git.Run("config", "--file", config, "--add", "remote.origin.pushurl", remote);
                await box.Git.Run("config", $"includeIf.hasconfig:remote.*.url:{PublishUrl}.path", config);
            }
            else await box.Git.Run("config", $"url.{remote}.{change}", PublishUrl);
        }
        var mock = new GitHubTests.Mock(CreatedRepo) { DuringCreate = DuringCreate };
        using var http = new HttpClient(mock);
        var vm = await PublishFromMenu(box, new GitHub(http));
        Assert.True(vm.Failed);
        Assert.Equal("/user/repos", Assert.Single(mock.Paths));
        Assert.False(await box.Repo.HasOrigin());
        Assert.Equal(reviewed, (await box.Git.Run("rev-parse", "refs/remotes/origin/kept")).Trim());
        var blocked = await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.Push());
        Assert.Contains("Add origin", blocked.Message);
        Assert.Empty(await new GitCli(remote).Run("for-each-ref"));
        if (change == "replaced checkout") Assert.Contains("Git directory changed", vm.Message);
        else if (change is not ("later commit" or "later merge"))
            Assert.Contains("destination", vm.Message);
    }

    [Fact]
    public async Task PublishLeavesPendingMergeUncommitted()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        await box.Git.Run("switch", "-c", "experiment");
        box.Write("readme", "unpublished");
        await box.Repo.Stage();
        await box.Repo.Commit("experiment", "", false);
        await box.Git.Run("switch", "main");
        await box.Git.Run("merge", "--no-ff", "--no-commit", "experiment");
        var before = await box.Repo.Status();
        Assert.True(before.MergeInProgress);
        var mock = new GitHubTests.Mock();
        using var http = new HttpClient(mock);
        var vm = await PublishFromMenu(box, new GitHub(http));
        Assert.True(vm.Failed);
        Assert.Contains("merge", vm.Message);
        Assert.Empty(mock.Paths);
        var after = await box.Repo.Status();
        Assert.True(after.MergeInProgress);
        Assert.Equal(before.Head, after.Head);
        Assert.Equal(before.MergeHead, after.MergeHead);
        Assert.Equal(before.Changes, after.Changes);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PublishRefusesNestedCheckoutBeforeStaging(bool staged)
    {
        using var box = new Sandbox();
        await box.Init();
        var folder = Directory.CreateDirectory(Path.Combine(box.Root, "nested")).FullName;
        var nested = new GitCli(folder);
        await nested.Run("init", "-b", "main");
        await Sandbox.Identity(nested);
        await nested.Run("commit", "--allow-empty", "-m", "inner");
        if (staged) await box.Git.Run("add", "--", "nested");
        var index = await box.Git.Run("ls-files", "--stage");
        if (staged) Assert.StartsWith("160000 ", index);
        else Assert.Empty(index);
        var mock = new GitHubTests.Mock();
        using var http = new HttpClient(mock);
        var vm = await PublishFromMenu(box, new GitHub(http));
        Assert.True(vm.Failed);
        Assert.Contains("nested", vm.Message);
        Assert.Empty(mock.Paths);
        Assert.Equal(index, await box.Git.Run("ls-files", "--stage"));
    }

    [Fact]
    public async Task PublishRefusesAnUnexpectedTreeCreatedByACommitHook()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("reviewed", "yes");
        var hook = box.Write(".git/hooks/pre-commit", "#!/bin/sh\necho local > extra\ngit add extra\n");
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        var mock = new GitHubTests.Mock();
        using var http = new HttpClient(mock);
        var vm = await PublishFromMenu(box, new GitHub(http));
        Assert.True(vm.Failed);
        Assert.Contains("differs from the review", vm.Message);
        Assert.Empty(mock.Paths);
        Assert.False(await box.Repo.HasOrigin());
        Assert.Equal("local", (await box.Git.Run("show", "HEAD:extra")).Trim());
    }
}
