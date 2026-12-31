using System.Diagnostics;
using System.Text;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class GitSafetyTests : IDisposable
{
    private readonly Sandbox box = new();
    public void Dispose() => box.Dispose();

    private async Task<string> Start(string name = "guide", string contents = "base\n")
    {
        await box.Init();
        var file = box.Write(name, contents);
        await box.Repo.Stage();
        await box.Repo.Commit("base", "", false);
        return file;
    }

    private async Task<GitCli> AddRemote()
    {
        var path = Path.Combine(box.Folder, "remote.git");
        await box.Git.Run("init", "--bare", "-b", "main", path);
        await box.Repo.AddOrigin(path);
        return new GitCli(path);
    }

    [Fact]
    public async Task OnlyOpeningAFolderMayDiscoverAParentRepository()
    {
        await Start();
        var remote = await AddRemote();
        var inner = Directory.CreateDirectory(Path.Combine(box.Root, "inner")).FullName;
        Assert.Equal(box.Root, await Repository.FindRoot(inner));
        var git = new GitCli(inner);
        await git.Run("init", "-b", "main");
        await Sandbox.Identity(git);
        await git.Run("commit", "--allow-empty", "-m", "inner");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(inner);
        Assert.Equal(inner, vm.Root);
        var original = vm.State.Head;
        var marker = Path.Combine(inner, ".git");
        Directory.Move(marker, Path.Combine(box.Folder, "old-metadata"));
        await vm.Reload();
        Assert.True(vm.Failed);
        Assert.Equal(original, vm.State.Head);
        await vm.Use("Push", r => r.Push(expectedBranch: vm.Branch));
        Assert.True(vm.Failed);
        Assert.Empty(await remote.Run("for-each-ref"));

        // An empty .git directory alone does not stop Git walking up to the parent.
        Directory.CreateDirectory(marker);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new Repository(inner + Path.DirectorySeparatorChar).Stage());
        Assert.Empty(await box.Git.Run("diff", "--cached"));
    }

    [Fact]
    public async Task RepointingALinkedCheckoutDoesNotRedirectItsTab()
    {
        await Start();
        var remote = await AddRemote();
        var linked = Path.Combine(box.Folder, "linked");
        await box.Repo.AddWorktree(linked, "topic", box.Storage);
        var vm = new MainViewModel(box.Storage);
        await vm.Start(linked);
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal("topic", vm.Branch);
        await vm.Use("Test", repo => repo.Status());
        Assert.False(vm.Failed, vm.Message);
        var link = Path.Combine(linked, ".git");
        var original = Path.Combine(box.Folder, "original.gitfile");
        File.Move(link, original);
        File.WriteAllText(link, $"gitdir: {Path.Combine(box.Root, ".git").Replace('\\', '/')}\n");
        await vm.Use("Push", repo => repo.Push());
        Assert.True(vm.Failed);
        Assert.Equal("topic", vm.Branch);
        Assert.Empty(await remote.Run("for-each-ref"));
        File.Move(original, link, overwrite: true);
        await vm.Reload();
        Assert.False(vm.Failed, vm.Message);
    }

    [Fact]
    public async Task StageAndUnstageRespectBothSidesOfAFileToDirectoryChange()
    {
        File.Delete(await Start());
        const string child = "guide/private.txt";
        box.Write(child, "private\n");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Filter = "private";
        await vm.Toggle([Assert.Single(vm.Pending)]);
        Assert.True(vm.Failed);
        vm.Filter = "";
        await vm.Toggle([vm.Pending.Single(c => c.Path == "guide")]);
        Assert.True(vm.Failed);
        Assert.Empty(await box.Git.Run("diff", "--cached"));

        await vm.Toggle(vm.Pending.ToArray());
        Assert.False(vm.Failed, vm.Message);
        var deleted = vm.Staged.Single(c => c.Path == "guide");
        var patch = await box.Repo.Diff(deleted);
        Assert.Contains("-base", patch);
        Assert.DoesNotContain("private", patch);
        box.Write(child, "working copy\n");
        await vm.Toggle([deleted]);
        Assert.True(vm.Failed);
        Assert.Equal("private\n", await box.Git.Run("show", ":" + child));
        await box.Repo.Commit("replace file", "", false);
        var id = (await box.Repo.Status()).Head;
        var history = await box.Repo.ShowCommit(id, "guide");
        Assert.Contains("-base", history);
        Assert.DoesNotContain("private", history);
        Assert.Contains("+private", await box.Repo.ShowCommit(id, child));
    }

    [Fact]
    public async Task ReplacingDirectoryCannotSilentlyRemoveStagedChild()
    {
        var path = await Start("guide/child");
        box.Write("guide/child", "staged\n");
        await box.Repo.Stage("guide/child");
        File.Delete(path);
        Directory.Delete(Path.GetDirectoryName(path)!);
        box.Write("guide", "now a file\n");
        await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.Stage("guide"));
        Assert.Equal("staged\n", await box.Git.Run("show", ":guide/child"));
        await box.Repo.Stage();
        await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.Unstage("guide/child"));
        Assert.Equal("now a file\n", await box.Git.Run("show", ":guide"));
        await box.Repo.Unstage("guide", "guide/child");
        Assert.Empty(await box.Git.Run("diff", "--cached"));
    }

    [Fact]
    public async Task LongLiteralSelectionsWorkOnAnUnbornBranch()
    {
        await box.Init();
        var selected = Enumerable.Range(0, 420).Select(i => $"[{i}]-{new string('x', 80)}").ToArray();
        foreach (var name in selected) box.Write(name, "value");
        box.Write("untouched", "other");
        await Assert.ThrowsAsync<ArgumentException>(() => box.Repo.Stage(selected[0] + "\0untouched"));
        Assert.Empty(await box.Git.Run("ls-files"));
        await box.Repo.Stage(selected);
        Assert.Equal(selected.Length, (await box.Git.Run("ls-files", "-z")).Count(c => c == '\0'));
        Assert.Equal("?? untouched\n", await box.Git.Run("status", "--short", "--", "untouched"));
        await box.Repo.Unstage(selected);
        Assert.Empty(await box.Git.Run("ls-files"));
    }

    [Fact]
    public async Task BranchNamedDetachedIsDifferentFromADetachedHead()
    {
        await Start();
        await box.Repo.Switch("(detached)", true);
        await box.Git.Run("commit", "--allow-empty", "-m", "topic");
        var branch = await box.Repo.Status();
        Assert.False(branch.IsDetached);
        Assert.Equal(2, branch.Outgoing);
        await box.Repo.MoveCommitToNewBranch(branch, "moved");
        Assert.Equal(branch.Head, (await box.Git.Run("rev-parse", "moved")).Trim());
        await box.Git.Run("switch", "--detach");
        var detached = await box.Repo.Status();
        Assert.True(detached.IsDetached);
        Assert.Equal(0, detached.Outgoing);
        Assert.Single(await box.Repo.Branches(), b => b == "(detached)");
        await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.MoveParent(detached));
    }

    [Fact]
    public async Task MalformedRefCannotSelectTheValidReplacementCharacterBranch()
    {
        if (!OperatingSystem.IsLinux()) return; // Windows uses Unicode filenames.
        await Start();
        await box.Git.Run("commit", "--allow-empty", "-m", "top");
        const string valid = "feature-\uFFFD";
        await box.Repo.Switch(valid, true);
        var expected = await box.Repo.Status();
        var headFile = Path.Combine(box.Root, ".git", "HEAD");
        var original = await File.ReadAllBytesAsync(headFile);
        byte[] raw = [.. "refs/heads/feature-"u8, 0xFE];
        async Task Update(string command)
        {
            using var process = Process.Start(new ProcessStartInfo("git", "update-ref --stdin")
            {
                WorkingDirectory = box.Root, RedirectStandardInput = true, UseShellExecute = false
            })!;
            var input = process.StandardInput.BaseStream;
            await input.WriteAsync(Encoding.ASCII.GetBytes(command + " "));
            await input.WriteAsync(raw);
            await input.WriteAsync(Encoding.ASCII.GetBytes(" " + expected.Head + "\n"));
            process.StandardInput.Close();
            await process.WaitForExitAsync();
            Assert.Equal(0, process.ExitCode);
        }

        await Update("create");
        try
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.Branches());
            await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.StaleBranches());
            await File.WriteAllBytesAsync(headFile, [.. "ref: "u8, .. raw, (byte)'\n']);
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.Status());
            Assert.Contains("UTF-8", error.Message);
            await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.MoveCommitToNewBranch(expected, "moved"));
            Assert.Equal(expected.Head, (await box.Git.Run("rev-parse", "refs/heads/" + valid)).Trim());
        }
        finally
        {
            await File.WriteAllBytesAsync(headFile, original);
            await Update("delete");
        }
    }

    [Fact]
    public async Task NonUtf8ContentIsReadableInTrackedPreviewsAndHistory()
    {
        await box.Init();
        await File.WriteAllBytesAsync(Path.Combine(box.Root, "text"), [97, 255, 98, 10]);
        await box.Repo.Stage("text");
        var file = Assert.Single((await box.Repo.Status()).Changes);
        Assert.Contains("+a\uFFFDb", await box.Repo.Diff(file, preview: true));
        await box.Repo.Commit("legacy text", "", false);
        var head = (await box.Repo.Status()).Head;
        Assert.Contains("+a\uFFFDb", await box.Repo.ShowCommit(head, "text"));
    }

    [Fact]
    public async Task UnreachableTagDestinationPreservesLocalTagAndRejectsRetryOnANewerCommit()
    {
        await Start();
        var remote = await AddRemote();
        var target = (await box.Repo.Status()).Head;
        var offline = Path.Combine(box.Folder, "disconnected");
        Directory.Move(remote.DirectoryPath, offline);
        const string name = "v2.0.0";
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => box.Repo.Tag(name));
        Assert.Contains("locally", error.Message);
        Directory.Move(offline, remote.DirectoryPath);
        await box.Git.Run("commit", "--allow-empty", "-m", "newer");
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            box.Repo.Tag(name, confirmRetry: () => Task.FromResult(true)));
        Assert.Equal(target, (await box.Git.Run("rev-parse", "refs/tags/" + name)).Trim());
        Assert.Empty(await remote.Run("tag", "--list"));
    }

    [Fact]
    public async Task CancelledTagCanBeRetriedOnlyAfterConfirmationAtTheSameCommit()
    {
        await Start();
        var remote = await AddRemote();
        var marker = Path.Combine(box.Root, "tag-started");
        var hook = box.Write(".git/hooks/pre-push", "#!/bin/sh\n: > tag-started\nsleep 30\n");
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        const string name = "v1.0.0";
        var tagging = vm.Use("Tag", r => r.Tag(name));
        for (int n = 0; n < 300 && !File.Exists(marker); n++) await Task.Delay(20);
        vm.Cancel();
        await tagging.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(File.Exists(marker));
        Assert.True(vm.Failed);
        Assert.Contains("locally", vm.Message);
        Assert.Equal(name, (await box.Git.Run("tag", "--list")).Trim());
        Assert.Empty(await remote.Run("tag", "--list"));
        File.Delete(hook);
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            box.Repo.Tag(name, confirmRetry: () => Task.FromResult(false)));
        Assert.Empty(await remote.Run("tag", "--list"));
        await box.Repo.Tag(name, confirmRetry: () => Task.FromResult(true));
        Assert.Equal(vm.State.Head, (await remote.Run("rev-parse", "refs/tags/" + name)).Trim());
    }

    [Fact]
    public async Task CancellationDoesNotWaitForInheritedGitPipes()
    {
        await box.Init();
        using var cancellation = new CancellationTokenSource();
        var git = new GitCli(box.Root, cancellation.Token);
        // The intermediate shell exits, leaving a helper outside Git's process tree
        // with both output pipes open until the test releases it.
        var alias = """
            alias.holdpipes=!hold() {
                i=0
                while test "$i" -lt 200 && ! test -f .git/release; do
                    sleep 0.05
                    i=$((i+1))
                done
                : > .git/finished
            }
            (hold &)
            : > .git/started
            """.ReplaceLineEndings("\n");
        var command = git.Run("-c", alias, "holdpipes");
        try
        {
            await HistoryTests.WaitUntil(() => File.Exists(Path.Combine(box.Root, ".git/started")));
            cancellation.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => command.WaitAsync(TimeSpan.FromSeconds(3)));
        }
        finally
        {
            box.Write(".git/release", "");
            await HistoryTests.WaitUntil(() => File.Exists(Path.Combine(box.Root, ".git/finished")));
        }
    }
}
