using System.Net;
using System.Text.Json;
using JustAnotherGitGui.Services;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class GitHubTests
{
    internal sealed class Mock(params string[] replies) : HttpMessageHandler
    {
        private int index;
        public JsonElement Created { get; private set; }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Assert.Equal("https", request.RequestUri!.Scheme);
            Assert.DoesNotContain("private-token", request.RequestUri.ToString());
            if (request.RequestUri.Host == "api.github.com") Assert.Equal("private-token", request.Headers.Authorization?.Parameter);
            if (request.RequestUri.AbsolutePath == "/user/repos" && request.Method == HttpMethod.Post)
                Created = JsonSerializer.Deserialize<JsonElement>(await request.Content!.ReadAsStringAsync(token));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(replies[index++]) };
        }
    }

    internal const string Device = """{"interval":0,"user_code":"CODE","expires_in":60,"device_code":"test"}""";
    [Fact]
    public async Task DeviceAndPullRequests()
    {
        var github = new GitHub(new HttpClient(new Mock(Device, """{"error":"authorization_pending"}""",
            """{"access_token":"private-token"}""", """{"login":"test"}""", """[{"full_name":"a/b"}]""",
            """{"clone_url":"https://github.com/a/b.git"}""", """[{"number":42}]""", "[]")));
        var user = await github.SignIn(code => { Assert.Equal("CODE", code); return Task.CompletedTask; }, default);
        Assert.Equal("test", user.Login);
        Assert.DoesNotContain(user.Token, user.ToString()!);
        Assert.Equal("a/b", Assert.Single(await github.Repos(user, default)));
        var url = await github.Create(user, "b", true, default);
        Assert.True(GitHub.IsHttps(url));
        Assert.False(GitHub.IsHttps("https://github.com.evil.example/a/b"));
        Assert.Equal("https://github.com/a/b/pull/42", await github.PullRequest(user, url, "topic", default));
        Assert.EndsWith("/compare/feat%2Fui?expand=1", await github.PullRequest(user, url, "feat/ui", default));
    }

    [Fact]
    public async Task PrivateListingAndSyncKeepCredentialsOutOfRepositoryConfig()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var remote = Path.Combine(sandbox.Folder, "private.git");
        await sandbox.Git.Run("init", "--bare", "-b", "main", remote);
        await sandbox.Repo.AddOrigin(remote);
        sandbox.Write("file", "base");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("base", "", false);
        await sandbox.Repo.Push();

        using var http = new HttpClient(new Mock("""[{"full_name":"test/private","private":true}]"""));
        var user = new Account("private-token", "test");
        var name = Assert.Single(await new GitHub(http).Repos(user, default));
        Assert.Equal("test/private", name);
        var clone = Path.Combine(sandbox.Folder, Path.GetFileName(name));
        // Exercise the authenticated command path against a local transport.
        await Repository.Clone(remote, clone, default, user.Token);
        var repo = new Repository(clone);
        var git = new GitCli(clone);
        await Sandbox.Identity(git);
        sandbox.Write("file", "incoming");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("incoming", "", false);
        await sandbox.Repo.Push();
        await repo.Fetch(user.Token);
        Assert.Equal("+0 -1", (await repo.Status()).Tracking);
        await repo.Pull(user.Token);
        Assert.Equal("incoming", File.ReadAllText(Path.Combine(clone, "file")));
        File.WriteAllText(Path.Combine(clone, "file"), "outgoing");
        await repo.Stage();
        await repo.Commit("outgoing", "", false);
        await repo.Push(user.Token);
        Assert.Equal("outgoing", await new GitCli(remote).Run("show", "main:file"));
        var config = File.ReadAllText(Path.Combine(clone, ".git/config"));
        Assert.DoesNotContain(user.Token, config);
        Assert.DoesNotContain("extraHeader", config);
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => sandbox.Repo.Push(user.Token));
        Assert.DoesNotContain(user.Token, failure.Message);
        Assert.Contains("Authenticated Git operation failed", failure.Message);
    }

    [Fact]
    public async Task DeviceDenial()
    {
        var github = new GitHub(new HttpClient(new Mock(Device, """{"error":"access_denied"}""")));
        await Assert.ThrowsAsync<InvalidOperationException>(() => github.SignIn(_ => Task.CompletedTask, default));
    }

    [Fact]
    public async Task DevicePollingStopsOnCancellation()
    {
        using var cts = new CancellationTokenSource();
        var github = new GitHub(new HttpClient(new Mock(Device)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => github.SignIn(_ =>
        {
            cts.Cancel();
            return Task.CompletedTask;
        }, cts.Token));
    }
}
