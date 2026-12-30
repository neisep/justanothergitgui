using System.Text;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

// Git clone ignores the parent repository's config. Isolate its temporary
// process-wide Git environment from other tests and allow only local files.
[CollectionDefinition(nameof(GitHubCloneEnvironment), DisableParallelization = true)]
public sealed class GitHubCloneEnvironment;

public sealed partial class WindowTests
{
    [Collection(nameof(GitHubCloneEnvironment))]
    public sealed class GitHubCloneTests : IDisposable
    {
        private readonly Sandbox sandbox = new();
        private readonly string? previousConfig = Environment.GetEnvironmentVariable("GIT_CONFIG_GLOBAL");
        private readonly string? previousProtocols = Environment.GetEnvironmentVariable("GIT_ALLOW_PROTOCOL");
        private string Config => Path.Combine(sandbox.Folder, "gitconfig");
        private const string Url = "https://github.com/org/private.app.git";

        public GitHubCloneTests()
        {
            Environment.SetEnvironmentVariable("GIT_CONFIG_GLOBAL", Config);
            Environment.SetEnvironmentVariable("GIT_ALLOW_PROTOCOL", "file");
        }

        public void Dispose()
        {
            Environment.SetEnvironmentVariable("GIT_CONFIG_GLOBAL", previousConfig);
            Environment.SetEnvironmentVariable("GIT_ALLOW_PROTOCOL", previousProtocols);
            sandbox.Dispose();
        }

        [Fact]
        public async Task CloneRequiresANewDirectoryAndNeverFollowsDestinationLinks()
        {
            await sandbox.Init();
            await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
            var existing = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "empty")).FullName;
            await Assert.ThrowsAsync<InvalidOperationException>(() => Repository.Clone(sandbox.Root, existing, default));
            Assert.Empty(Directory.EnumerateFileSystemEntries(existing));
            if (OperatingSystem.IsWindows()) return;

            var parent = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "copies")).FullName;
            var destination = Path.Combine(parent, "repo");
            Directory.CreateSymbolicLink(destination, existing);
            await Assert.ThrowsAsync<InvalidOperationException>(() => Repository.Clone(sandbox.Root, destination, default));
            Assert.Empty(Directory.EnumerateFileSystemEntries(existing));
            Directory.Delete(existing);
            await Assert.ThrowsAsync<InvalidOperationException>(() => Repository.Clone(sandbox.Root, destination, default));
            Assert.False(Directory.Exists(existing));
        }

        [Fact]
        public async Task GitAuthorizationHeaderOnlyMatchesGitHubHttps()
        {
            await sandbox.Init();
            const string token = "private-token";
            var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes("x-access-token:" + token));
            Task<string> Header(string url, string? auth) => sandbox.Git.Execute(
                ["config", "--get-urlmatch", "http.extraHeader", url], differenceAllowed: true, githubToken: auth);
            Assert.Equal("Authorization: Basic " + basic, (await Header(Url, token)).Trim());
            Assert.DoesNotContain(basic, await Header("https://github.com.evil.example/test/private.git", token));
            Assert.DoesNotContain(basic, await Header("http://github.com/test/private.git", token));
            Assert.DoesNotContain(basic, await Header(Url, null));
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, false)]
        [InlineData(true, true)]
        public async Task PublishNewFolderRequiresExplicitConfirmation(bool confirm, bool conventional)
        {
            sandbox.Write("readme", "private content");
            var remote = Path.Combine(sandbox.Folder, "remote.git").Replace('\\', '/');
            await sandbox.Git.Run("init", "--bare", "-b", "main", remote);
            await sandbox.Git.Run("config", "--file", Config, "user.name", "Integration Test");
            await sandbox.Git.Run("config", "--file", Config, "user.email", "test@example.invalid");
            var mock = new GitHubTests.Mock("""{"clone_url":"https://github.com/org/private.app.git","private":true}""");
            using var http = new HttpClient(mock);
            await Session.Value.Dispatch(async () =>
            {
                var vm = new MainViewModel(sandbox.Storage, new TestAccounts());
                var view = new MainWindow(LocalPublisher(http, Url, remote), _ => throw new InvalidOperationException("Unexpected browser"),
                    _ => Task.FromResult<string?>(sandbox.Root)) { DataContext = vm };
                view.Show();
                await vm.Start(null);
                if (conventional) vm.Configure(vm.Settings with { CommitMessageRuleset = "conventional_commits" });
                await vm.SignIn(new Account("private-token", "test"), false, default);
                OpenGitHub(view);
                await Answer(view, "GitHub · test", "Publish folder");
                await Answer(view, "Publish " + sandbox.Root, "Review", dialog =>
                {
                    var fields = dialog.GetLogicalDescendants().OfType<TextBox>().ToArray();
                    fields[0].Text = "org/private.app";
                    Assert.Equal(conventional ? "chore: initial commit" : "Initial commit", fields[1].Text);
                    if (!conventional) fields[1].Text = "First release";
                });
                await Answer(view, "Publish org/private.app · private", confirm ? "Commit all and publish" : "Cancel",
                    dialog => Assert.DoesNotContain(dialog.GetLogicalDescendants().OfType<Button>(), b => b.IsDefault));
                await Idle(vm);
                if (confirm)
                {
                    Assert.Equal("/orgs/org/repos", Assert.Single(mock.Paths));
                    Assert.Equal("private.app", mock.Created.GetProperty("name").GetString());
                    Assert.True(mock.Created.GetProperty("private").GetBoolean());
                    Assert.Equal(conventional ? "chore: initial commit" : "First release", Assert.Single(vm.History).Summary);
                    Assert.Equal("private content", await new GitCli(remote).Run("show", "main:readme"));
                    Assert.Equal(Url, (await sandbox.Git.Run("config", "--get", "remote.origin.url")).Trim());
                    Assert.Equal("origin/main", vm.State.Upstream);
                }
                else
                {
                    Assert.Equal("Publish cancelled", vm.Message);
                    Assert.Empty(mock.Paths);
                    Assert.False(await sandbox.Repo.HasOrigin());
                    Assert.Equal("(initial)", (await sandbox.Repo.Status()).Head);
                    Assert.Equal("private content", File.ReadAllText(Path.Combine(sandbox.Root, "readme")));
                }
                view.Close();
                CheckSignInPrivacy(sandbox, vm);
                return true;
            }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("../outside")]
        [InlineData(@"..\outside")]
        public async Task PrivateCloneOpensOnlyTheSelectedRepository(string? invalidName)
        {
            await sandbox.Init();
            sandbox.Write("readme", "private content");
            await sandbox.Repo.Stage();
            await sandbox.Repo.Commit("private initial", "", false);
            var parent = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "copies")).FullName;
            var source = sandbox.Root.Replace('\\', '/');
            await sandbox.Git.Run("config", "--file", Config, $"url.{source}.insteadOf", Url);
            using var http = new HttpClient(new GitHubTests.Mock(
                """[{"full_name":"a/b","private":false},{"full_name":"org/private.app","private":true}]"""));
            await Session.Value.Dispatch(async () =>
            {
                var vm = new MainViewModel(sandbox.Storage, new TestAccounts());
                var view = new MainWindow(new GitHub(http), _ => throw new InvalidOperationException("Unexpected browser"),
                    _ => Task.FromResult<string?>(parent)) { DataContext = vm };
                view.Show();
                await vm.Start(null);
                await vm.SignIn(new Account("private-token", "test"), false, default);
                OpenGitHub(view);
                await Answer(view, "GitHub · test", "Clone a repository");
                await Answer(view, "Repositories", "Select", dialog =>
                {
                    var list = Assert.Single(dialog.GetLogicalDescendants().OfType<ListBox>());
                    Assert.Equal("org/private.app", list.Items[1]);
                    list.SelectedIndex = 1;
                });
                await Answer(view, "Clone into " + parent, "Continue", dialog =>
                {
                    var input = Assert.Single(dialog.GetLogicalDescendants().OfType<TextBox>());
                    Assert.Equal("private.app", input.Text);
                    if (invalidName != null) input.Text = invalidName;
                });
                await Until(() => !vm.Busy);
                if (invalidName == null)
                {
                    Assert.False(vm.Failed, vm.Message);
                    Assert.Equal(Path.Combine(parent, "private.app"), vm.Root);
                    Assert.Equal("private initial", Assert.Single(vm.History).Summary);
                    Assert.Equal("private content", File.ReadAllText(Path.Combine(vm.Root, "readme")));
                    var git = new GitCli(vm.Root);
                    Assert.Equal(Url, (await git.Run("config", "--get", "remote.origin.url")).Trim());
                    Assert.DoesNotContain("private-token", File.ReadAllText(Path.Combine(vm.Root, ".git/config")));
                }
                else
                {
                    Assert.True(vm.Failed);
                    Assert.Contains("directory name", vm.Message);
                    Assert.False(vm.HasRepo);
                    Assert.Empty(Directory.EnumerateFileSystemEntries(parent));
                    Assert.False(Directory.Exists(Path.Combine(sandbox.Folder, "outside")));
                }
                view.Close();
                CheckSignInPrivacy(sandbox, vm);
                return true;
            }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
        }
    }
}
