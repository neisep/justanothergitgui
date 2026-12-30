using System.Net;
using System.Text;
using System.Text.Json;
using JustAnotherGitGui.Services;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class GitHubTests
{
    [Fact]
    public async Task WindowsCredentialManagerRestoresAndRemovesAnIsolatedSignIn()
    {
        if (!OperatingSystem.IsWindows()) return;
        using var sandbox = new Sandbox();
        var key = "justanothergitgui-test-" + Guid.NewGuid().ToString("N");
        var store = new AccountStore(key);
        Assert.Null(await store.Load());
        try
        {
            var original = new ViewModels.MainViewModel(sandbox.Storage, store);
            await original.Start(null);
            await original.SignIn(new Account("synthetic-token", "test-user"), true, default);
            original.Save();
            var session = File.ReadAllText(Path.Combine(sandbox.Folder, "config", "dotnet", "session.json"));
            Assert.DoesNotContain("synthetic-token", session);
            Assert.DoesNotContain("test-user", session);

            var restarted = new ViewModels.MainViewModel(sandbox.Storage, new AccountStore(key));
            await restarted.Start(null);
            Assert.False(restarted.Failed, restarted.Message);
            Assert.Equal("test-user", restarted.GitHubAccount?.Login);
            Assert.Equal("synthetic-token", restarted.GitHubAccount?.Token);
            await restarted.SignOut(default);
            Assert.Null(await store.Load());
        }
        finally { await store.Delete(); }
    }

    internal sealed class Mock(params string[] replies) : HttpMessageHandler
    {
        private int index;
        public JsonElement Created { get; private set; }
        public List<string> Paths { get; } = [];
        public HttpStatusCode Status { get; init; } = HttpStatusCode.OK;
        public Func<Task>? DuringCreate { get; init; }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Assert.Equal("https", request.RequestUri!.Scheme);
            Assert.DoesNotContain("private-token", request.RequestUri.ToString());
            Assert.DoesNotContain("device-secret", request.RequestUri.ToString());
            if (request.RequestUri.Host == "github.com")
            {
                Assert.Null(request.Headers.Authorization);
                Assert.Equal(HttpMethod.Post, request.Method);
                var form = await request.Content!.ReadAsStringAsync(token);
                Assert.Contains("client_id=", form);
                if (request.RequestUri.AbsolutePath == "/login/device/code")
                    Assert.Contains("scope=repo+workflow", form);
                else
                {
                    Assert.Equal("/login/oauth/access_token", request.RequestUri.AbsolutePath);
                    Assert.Contains("device_code=device-secret", form);
                    Assert.Contains("grant_type=urn:ietf:params:oauth:grant-type:device_code", Uri.UnescapeDataString(form));
                }
            }
            if (request.RequestUri.Host == "api.github.com")
            {
                Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
                Assert.Equal("private-token", request.Headers.Authorization?.Parameter);
                Paths.Add(request.RequestUri.PathAndQuery);
            }
            if (request.RequestUri.AbsolutePath.EndsWith("/repos", StringComparison.Ordinal) && request.Method == HttpMethod.Post)
            {
                Created = JsonSerializer.Deserialize<JsonElement>(await request.Content!.ReadAsStringAsync(token));
                if (DuringCreate != null) await DuringCreate();
            }
            return new HttpResponseMessage(Status) { Content = new StringContent(replies[index++]) };
        }
    }

    internal const string Device = """{"interval":0,"user_code":"CODE","expires_in":60,"device_code":"device-secret"}""";
    [Fact]
    public async Task DeviceAndPullRequests()
    {
        var mock = new Mock(Device, """{"error":"authorization_pending"}""",
            """{"access_token":"private-token"}""", """{"login":"test"}""", """[{"full_name":"a/b"}]""",
            """{"clone_url":"https://github.com/a/b.git","private":true}""", """[{"number":42}]""", "[]",
            """{"default_branch":"stable/latest"}""");
        using var http = new HttpClient(mock);
        var github = new GitHub(http);
        var user = await github.SignIn(code => { Assert.Equal("CODE", code); return Task.CompletedTask; }, default);
        Assert.Equal("test", user.Login);
        Assert.DoesNotContain(user.Token, user.ToString()!);
        Assert.Equal("a/b", Assert.Single(await github.Repos(user, default)));
        var url = await github.Create(user, "a/b", true, default);
        Assert.Equal("/orgs/a/repos", mock.Paths.Last());
        Assert.Equal("b", mock.Created.GetProperty("name").GetString());
        Assert.True(GitHub.IsHttps(url));
        Assert.False(GitHub.IsHttps("https://github.com.evil.example/a/b"));
        Assert.Equal("https://github.com/a/b/pull/42", await github.PullRequest(user, url, "topic", default));
        Assert.Equal("/repos/a/b/pulls?state=open&head=a%3Atopic", mock.Paths.Last());
        Assert.Equal("https://github.com/a/b/compare/stable%2Flatest...feat%2Fui?quick_pull=1",
            await github.PullRequest(user, url, "feat/ui", default));
        Assert.Equal("/repos/a/b/pulls?state=open&head=a%3Afeat%2Fui", mock.Paths[^2]);
        Assert.Equal("/repos/a/b", mock.Paths.Last());
    }

    [Fact]
    public async Task PrivateRepositoriesOnLaterPagesRemainSelectable()
    {
        var first = JsonSerializer.Serialize(Enumerable.Range(1, 100).Select(i => new { full_name = $"public/project-{i}" }));
        var mock = new Mock(first, """[{"full_name":"org/private.app","private":true}]""");
        using var http = new HttpClient(mock);
        var names = await new GitHub(http).Repos(new Account("private-token", "test"), default);
        Assert.Equal(101, names.Length);
        Assert.Equal("org/private.app", names.Last());
        Assert.Equal(new[] { "/user/repos?sort=updated&per_page=100&page=1",
            "/user/repos?sort=updated&per_page=100&page=2" }, mock.Paths);
    }

    [Theory]
    [InlineData("git@github.com:org/demo.git")]
    [InlineData("ssh://git@github.com/org/demo.git")]
    [InlineData("http://github.com/org/demo/")]
    public async Task PullRequestRecognizesOriginsWithoutEnablingGitHubHttpAuth(string origin)
    {
        Assert.False(GitHub.IsHttps(origin));
        var mock = new Mock("""[{"number":99}]""");
        using var http = new HttpClient(mock);
        var link = await new GitHub(http).PullRequest(new Account("private-token", "test"), origin, "feat/a+b", default);
        Assert.Equal("/repos/org/demo/pulls?state=open&head=org%3Afeat%2Fa%2Bb", Assert.Single(mock.Paths));
        Assert.Equal("https://github.com/org/demo/pull/99", link);
    }

    [Theory]
    [InlineData("""{"clone_url":"https://github.com/test/repo.git","private":false}""")]
    [InlineData("""{"clone_url":"https://github.com/other/repo.git","private":true}""")]
    [InlineData("""{"clone_url":"https://github.com.evil.example/test/repo.git","private":true}""")]
    public async Task PublishRejectsMismatchedVisibilityOrDestination(string reply)
    {
        var mock = new Mock(reply);
        using var http = new HttpClient(mock);
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            new GitHub(http).Create(new Account("private-token", "test"), "repo", true, default));
        Assert.Equal("/user/repos", Assert.Single(mock.Paths));
    }

    [Fact]
    public async Task PushUsesItsOwnAddressAndGitHubCredentials()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var account = new Account("private-token", "test");
        const string ssh = "git@github.com:test/repo.git";
        const string https = "https://github.com/test/repo.git";
        await sandbox.Repo.AddOrigin(ssh);
        await sandbox.Git.Run("remote", "set-url", "--push", "origin", https);
        Assert.Null(await GitHub.GitToken(sandbox.Repo, account));
        Assert.Equal(account.Token, await GitHub.GitToken(sandbox.Repo, account, push: true));

        var destination = Path.Combine(sandbox.Folder, "write.git");
        await sandbox.Git.Run("init", "--bare", "-b", "main", destination);
        await sandbox.Git.Run("remote", "set-url", "origin", https);
        await sandbox.Git.Run("remote", "set-url", "--push", "origin", destination);
        Assert.Equal(account.Token, await GitHub.GitToken(sandbox.Repo, account));
        Assert.Null(await GitHub.GitToken(sandbox.Repo, account, push: true));
        await sandbox.Git.Run("config", "protocol.https.allow", "never");
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "outgoing");
        await sandbox.Repo.Push(expectedBranch: "main");
        Assert.Equal((await sandbox.Repo.Status()).Head, (await new GitCli(destination).Run("rev-parse", "main")).Trim());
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
        var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes("x-access-token:" + user.Token));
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
        await repo.Tag("v1.2.3", user.Token);
        Assert.Equal("outgoing", await new GitCli(remote).Run("show", "v1.2.3:file"));
        var preview = await repo.PrepareReset("main", user.Token);
        Assert.Equal((await repo.Status()).Head, preview.Target);
        var config = File.ReadAllText(Path.Combine(clone, ".git/config"));
        Assert.DoesNotContain(user.Token, config);
        Assert.DoesNotContain(basic, config);
        Assert.DoesNotContain("extraHeader", config);
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => sandbox.Repo.Push(user.Token));
        Assert.DoesNotContain(user.Token, failure.Message);
        Assert.DoesNotContain(basic, failure.Message);
        Assert.Contains("Authenticated Git operation failed", failure.Message);
    }

    [Fact]
    public async Task DeviceDenial()
    {
        var github = new GitHub(new HttpClient(new Mock(Device, """{"error":"access_denied"}""")));
        await Assert.ThrowsAsync<InvalidOperationException>(() => github.SignIn(_ => Task.CompletedTask, default));
    }

    [Fact]
    public async Task RejectedAccountSuggestsReconnectingWithoutDisclosingResponse()
    {
        using var http = new HttpClient(new Mock("private-token") { Status = HttpStatusCode.Unauthorized });
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new GitHub(http).Repos(new Account("private-token", "test"), default));
        Assert.Contains("new device code", error.Message);
        Assert.DoesNotContain("private-token", error.ToString());
    }

    [Theory]
    [InlineData("""{"error":"device_flow_disabled","error_description":"private-token"}""", "configuration")]
    [InlineData("""{"device_code":"device-secret","user_code":"CODE","expires_in":0}""", "expired")]
    [InlineData("""{"device_code":null,"user_code":"CODE","expires_in":60}""", "Invalid")]
    [InlineData("""{"device_code":"device-secret","user_code":"CODE","expires_in":60,"interval":-1}""", "Invalid")]
    [InlineData("private-token", "Invalid")]
    public async Task DeviceErrorsDoNotPromptOrDiscloseResponse(string response, string expected)
    {
        using var http = new HttpClient(new Mock(response));
        var error = await Record.ExceptionAsync(() => new GitHub(http).SignIn(
            _ => throw new InvalidOperationException("Unexpected prompt"), default));
        Assert.NotNull(error);
        Assert.Contains(expected, error.Message);
        Assert.DoesNotContain("private-token", error.ToString());
        Assert.DoesNotContain("device-secret", error.ToString());
        Assert.DoesNotContain("CODE", error.ToString());
    }

    [Theory]
    [InlineData("""{"error":"expired_token"}""")]
    [InlineData("""{"error":"slow_down","interval":90}""")]
    public async Task DevicePollingStopsBeforeExpiredRequest(string response)
    {
        using var http = new HttpClient(new Mock(Device, response));
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var error = await Assert.ThrowsAsync<TimeoutException>(() => new GitHub(http)
            .SignIn(_ => Task.CompletedTask, limit.Token));
        Assert.Contains("expired", error.Message);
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
