using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class WorktreeTests : IDisposable
{
    private readonly Sandbox box = new();
    private Repository Repo => box.Repo;
    private Storage Store => box.Storage;
    private string Linked => Path.Combine(box.Folder, "linked checkout");
    public void Dispose() => box.Dispose();

    private async Task<string> Start()
    {
        await box.Init();
        box.Write(".gitignore", "*.ignore\n");
        box.Write("original", "base\n");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        return (await Repo.Status()).Head;
    }

    private Task<Checkout> Add() => Repo.AddWorktree(Linked, "feature/task", Store);
    private async Task<Checkout> Listed() => (await Repo.Worktrees(Store)).Single(t => t.Path == Linked);

    [Fact]
    public async Task AddFromChosenBranchReuseFreeBranchAndOpenFromLinkedCheckout()
    {
        var first = await Start();
        await box.Git.Run("branch", "old-base");
        box.Write("original", "main\n");
        await Repo.Stage();
        await Repo.Commit("main", "", false);
        var main = (await Repo.Status()).Head;
        Directory.CreateDirectory(Linked);
        var before = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var added = await Repo.AddWorktree(Linked, "feature/task", Store, "old-base");
        Assert.Equal(Linked, added.Path);
        Assert.Equal("linked checkout", Path.GetFileName(added.Path));
        Assert.Equal("feature/task", added.Branch);
        Assert.StartsWith("wt:", added.Key);
        Assert.Equal(first, added.Info.BaseCommit);
        Assert.InRange(added.Info.Started, before, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.Equal("base\n", File.ReadAllText(Path.Combine(Linked, "original")));
        Assert.Equal("main\n", File.ReadAllText(Path.Combine(box.Root, "original")));
        Assert.Equal("Clean", added.State);
        Assert.False(added.Dirty);
        var other = new Repository(Linked);
        var entries = await other.Worktrees(Store);
        Assert.Equal(2, entries.Count);
        Assert.True(entries[0].Main);
        Assert.False(entries[0].Current);
        Assert.Equal(main, entries[0].Head);
        Assert.Equal(added with { Current = true }, entries[1]);
        Assert.Equal("feature/task", (await other.Status()).Branch);
        await Assert.ThrowsAsync<InvalidOperationException>(() => other.RemoveWorktree(entries[0], Store));
        await Assert.ThrowsAsync<InvalidOperationException>(() => other.RemoveWorktree(added, Store));
        await Repo.RemoveWorktree(added, Store);
        Assert.False(Directory.Exists(Linked));
        Assert.Contains("feature/task", await Repo.Branches());
        Assert.Equal(new WorktreeInfo(), Store.Info(added.Root, added.Key));
        var reused = await Add();
        Assert.Equal(first, reused.Head);
        Assert.Equal(first, reused.Info.BaseCommit);
        Assert.Equal("feature/task", (await other.Status()).Branch);
    }

    [Fact]
    public async Task RejectBusyAndInvalidBranchesDuplicateNamesAndOccupiedPaths()
    {
        await Start();
        await Assert.ThrowsAsync<ArgumentException>(() => Repo.AddWorktree(Linked, "", Store));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree("", "feature", Store));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree(Linked, "main", Store));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree(Linked, "bad name", Store));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree(Linked, "topic", Store, "nonexistent"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree(Path.Combine(box.Root, ".git", "nested"), "topic", Store));
        Assert.False(Directory.Exists(Linked));
        var tree = await Add();
        var another = Path.Combine(box.Folder, "another");
        var duplicate = Path.Combine(another, tree.Key[3..]);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree(duplicate, "duplicate", Store));
        Directory.CreateDirectory(another);
        var precious = Path.Combine(another, "precious");
        File.WriteAllText(precious, "keep");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree(another, "topic", Store));
        Assert.Equal("keep", File.ReadAllText(precious));
        Assert.Equal(new[] { "feature/task", "main" }, (await Repo.Branches()).Order());
        Assert.Equal(tree, await Listed());
    }

    [Theory]
    [InlineData("modified")]
    [InlineData("untracked")]
    [InlineData("staged")]
    [InlineData("ignored")]
    [InlineData("nested")]
    [InlineData("locked")]
    public async Task RemovalRechecksContentAndLocksAfterConfirmation(string state)
    {
        await Start();
        var tree = await Add();
        var other = new GitCli(Linked);
        var file = Path.Combine(Linked, state switch
        {
            "modified" or "staged" or "locked" => "original",
            "ignored" => "keep.ignore",
            "nested" => "nested/keep",
            _ => "untracked"
        });
        if (state == "locked") await box.Git.Run("worktree", "lock", "--reason", "External drive", Linked);
        else
        {
            if (state == "nested") await other.Run("init", "nested");
            File.WriteAllText(file, "preserve");
            if (state == "staged") await other.Run("add", "original");
        }
        var listed = await Listed();
        Assert.NotNull(listed.RemovalBlocker);
        if (state == "locked") Assert.Equal("External drive", listed.LockReason);
        else if (state == "ignored") Assert.True(listed.Ignored);
        else
        {
            Assert.True(listed.Dirty);
            Assert.Equal(state == "staged" ? 1 : 0, listed.Staged);
            Assert.Equal(state == "modified" ? 1 : 0, listed.Modified);
            Assert.Equal(state is "nested" or "untracked" ? 1 : 0, listed.Untracked);
            Assert.Equal(state == "nested" ? "1 untracked" : "1 " + state, listed.State);
        }
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal(state == "locked" ? "base\n" : "preserve", File.ReadAllText(file));
        Assert.Equal(tree.Info, Store.Info(tree.Root, tree.Key));
        if (state == "nested") Assert.True(Directory.Exists(Path.Combine(Linked, "nested/.git")));
        if (state == "staged") Assert.Equal("preserve", await other.Run("show", ":original"));
    }

    [Fact]
    public async Task RemovalProtectsNestedGitHistoryEvenWhenFilesMatch()
    {
        await Start();
        box.Write("docs/readme", "tracked\n");
        await Repo.Stage();
        await Repo.Commit("tracked directory", "", false);
        var tree = await Add();
        var nested = new GitCli(Path.Combine(Linked, "docs"));
        await nested.Run("init", "-b", "main");
        await Sandbox.Identity(nested);
        await nested.Run("add", "readme");
        await nested.Run("commit", "-m", "private local history");
        var expected = await nested.Run("rev-parse", "HEAD");
        Assert.False((await Listed()).Dirty);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal(expected, await nested.Run("rev-parse", "HEAD"));
    }

    [Fact]
    public async Task RemovalProtectsPendingMergeAutostash()
    {
        await Start();
        var tree = await Add();
        var linked = new GitCli(Linked);
        await box.Git.Run("commit", "--allow-empty", "-m", "advance main");
        File.WriteAllText(Path.Combine(Linked, "original"), "unfinished\n");
        await linked.Run("merge", "--autostash", "--no-ff", "--no-commit", "main");
        var stash = await linked.Run("rev-parse", "--verify", "MERGE_AUTOSTASH");
        var pending = await Listed();
        Assert.False(pending.Dirty);
        Assert.NotNull(pending.RemovalBlocker);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal(stash, await linked.Run("rev-parse", "--verify", "MERGE_AUTOSTASH"));
        Assert.Equal("unfinished\n", await linked.Run("show", "MERGE_AUTOSTASH:original"));
    }

    [Fact]
    public async Task MissingWorktreeKeepsAnActiveBisect()
    {
        await Start();
        await Add();
        await new GitCli(Linked).Run("bisect", "start");
        Directory.Move(Linked, Path.Combine(box.Folder, "moved"));
        var tree = await Listed();
        Assert.True(tree.Missing);
        Assert.True(tree.OperationInProgress);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal(tree, await Listed());
    }

    [Fact]
    public async Task RemovalProtectsIndexWhenDirectoryMovedOutsideGit()
    {
        await Start();
        await Add();
        var linked = new GitCli(Linked);
        File.WriteAllText(Path.Combine(Linked, "original"), "staged only\n");
        await linked.Run("add", "original");
        await linked.Run("restore", "-s", "HEAD", "--worktree", "--", "original");
        var admin = (await linked.Run("rev-parse", "--absolute-git-dir")).Trim();
        Directory.Move(Linked, Path.Combine(box.Folder, "moved"));
        var tree = await Listed();
        Assert.True(tree.Missing);
        Assert.Equal(1, tree.Staged);
        Assert.NotNull(tree.RemovalBlocker);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal("staged only\n", await box.Git.Run("--git-dir=" + admin, "show", ":original"));
    }

    [Fact]
    public async Task RemovalChecksPhysicalWorktreeEvenWithCoreWorktreeOverride()
    {
        await Start();
        var tree = await Add();
        await box.Git.Run("config", "extensions.worktreeConfig", "true");
        await new GitCli(Linked).Run("config", "--worktree", "core.worktree", box.Root);
        var local = Path.Combine(Linked, "local.ignore");
        File.WriteAllText(local, "local file");
        Assert.NotNull((await Listed()).RemovalBlocker);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal("local file", File.ReadAllText(local));
    }

    [Fact]
    public async Task RemovalProtectsDistinctLocalFileOnCaseSensitiveFileSystem()
    {
        await Start();
        var tree = await Add();
        var local = Path.Combine(Linked, "ORIGINAL");
        if (File.Exists(local)) return; // Cannot create a distinct case variant on this volume.
        await box.Git.Run("config", "core.ignorecase", "true");
        box.Write(".git/info/exclude", "ORIGINAL\n");
        File.WriteAllText(local, "local file");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal("local file", File.ReadAllText(local));
    }

    [Fact]
    public async Task EmptyCheckoutWithEmptyDirectoriesCanBeRemoved()
    {
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "empty");
        var tree = await Add();
        Directory.CreateDirectory(Path.Combine(Linked, "empty", "child"));
        await Repo.RemoveWorktree(tree, Store);
        Assert.False(Directory.Exists(Linked));
        Assert.Single(await Repo.Worktrees(Store));
    }

    [Fact]
    public async Task RemovalDoesNotTraverseTrackedDirectoryLinks()
    {
        if (OperatingSystem.IsWindows()) return;
        await Start();
        var target = Directory.CreateDirectory(Path.Combine(box.Folder, "outside")).FullName;
        var local = Path.Combine(target, "local");
        File.WriteAllText(local, "keep");
        Directory.CreateSymbolicLink(Path.Combine(box.Root, "link"), target);
        await Repo.Stage();
        await Repo.Commit("tracked directory link", "", false);
        var tree = await Add();
        await Repo.RemoveWorktree(tree, Store);
        Assert.False(Directory.Exists(Linked));
        Assert.Equal("keep", File.ReadAllText(local));
    }

    [Fact]
    public async Task ParentSymlinkCannotBorrowAnotherCheckoutsMetadata()
    {
        if (OperatingSystem.IsWindows()) return;
        await Start();
        var first = Path.Combine(box.Folder, "a");
        var second = Path.Combine(box.Folder, "b");
        var previous = await Repo.AddWorktree(Path.Combine(first, "team"), "one", Store);
        await box.Git.Run("worktree", "add", "-b", "two", Path.Combine(second, "team"));
        var other = (await Repo.Worktrees(Store)).Single(t => t.Branch == "two");
        Store.SaveInfo(other.Root, other.Key, new() { Task = "Private task" });
        Directory.Move(first, first + "-old");
        Directory.CreateSymbolicLink(first, second);

        var trees = await Repo.Worktrees(Store);
        var stale = trees.Single(t => t.Branch == "one");
        Assert.NotNull(stale.Error);
        Assert.Empty(stale.Key);
        Assert.Empty(stale.Info.Task);
        Assert.Equal("Private task", trees.Single(t => t.Branch == "two").Info.Task);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.SaveWorktreeInfo(previous, Store, null));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(previous, Store));
        Assert.Equal(previous.Info, Store.Info(previous.Root, previous.Key));
        Assert.Equal("Private task", Store.Info(other.Root, other.Key).Task);
    }

    [Fact]
    public async Task DetachedHeadAndLiteralBranchNameRemainDistinct()
    {
        await Start();
        await box.Git.Run("worktree", "add", "--detach", Path.Combine(box.Folder, "detached"));
        var literal = await Repo.AddWorktree(Linked, "(detached)", Store);
        Assert.False(literal.IsDetached);
        Assert.Equal("(detached)", literal.Branch);
        Assert.Single(await Repo.Worktrees(Store), t => t.IsDetached);
        await Repo.RemoveWorktree(literal, Store);
        Assert.Contains("(detached)", await Repo.Branches());
    }

    [Fact]
    public async Task MixedStateShowsEveryNonzeroCount()
    {
        await Start();
        await Add();
        var path = Path.Combine(Linked, "original");
        File.WriteAllText(path, "index");
        await new Repository(Linked).Stage();
        File.WriteAllText(path, "working");
        File.WriteAllText(Path.Combine(Linked, "extra"), "untracked");
        File.WriteAllText(Path.Combine(Linked, "another"), "untracked");
        var listed = await Listed();
        Assert.Equal("1 staged · 1 modified · 2 untracked", listed.State);
        Assert.Equal((1, 1, 2), (listed.Staged, listed.Modified, listed.Untracked));
    }

    [Theory]
    [InlineData("--assume-unchanged")]
    [InlineData("--skip-worktree")]
    public async Task RemovalProtectsHiddenLocalEdits(string flag)
    {
        await Start();
        var tree = await Add();
        await new GitCli(Linked).Run("update-index", flag, "original");
        var path = Path.Combine(Linked, "original");
        File.WriteAllText(path, "hidden changes");
        Assert.False((await Listed()).Dirty);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal("hidden changes", File.ReadAllText(path));
    }

    [Fact]
    public async Task LinkTargetsAreNeverRemoved()
    {
        if (OperatingSystem.IsWindows()) return;
        await Start();
        var tree = await Add();
        var precious = Path.Combine(box.Folder, "keep");
        File.WriteAllText(precious, "keep");
        File.CreateSymbolicLink(Path.Combine(Linked, "link"), precious);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Equal("keep", File.ReadAllText(precious));
        var alias = Path.Combine(box.Folder, "alias");
        Directory.CreateSymbolicLink(alias, Linked);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddWorktree(alias, "bad", Store));
        Assert.DoesNotContain("bad", await Repo.Branches());
    }

    [Fact]
    public async Task MissingWorktreeCanBeRemovedOnlyWhileAbsent()
    {
        await Start();
        var tree = await Add();
        var moved = Path.Combine(box.Folder, "moved");
        Directory.Move(Linked, moved);
        var missing = await Listed();
        Assert.True(missing.Missing);
        Assert.Equal("Missing", missing.State);
        Assert.False(missing.Dirty);
        Assert.Equal(tree.Key, missing.Key);
        Assert.Equal(tree.Info, missing.Info);
        Directory.Move(moved, Linked);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(missing, Store));
        Assert.Equal(tree, await Listed());
        Directory.Move(Linked, moved);
        await Repo.RemoveWorktree(missing, Store);
        Assert.Single(await Repo.Worktrees(Store));
        Assert.Equal("base\n", File.ReadAllText(Path.Combine(moved, "original")));
        Assert.Equal(new WorktreeInfo(), Store.Info(tree.Root, tree.Key));
    }

    [Fact]
    public async Task ChangedTipMetadataOrDetachedCommitBlocksRemoval()
    {
        await Start();
        var tree = await Add();
        Store.SaveInfo(tree.Root, tree.Key, tree.Info with { Task = "Later edit" });
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, Store));
        Assert.Throws<InvalidOperationException>(() => Store.SaveInfo(tree.Root, tree.Key, null, tree.Info));
        var latest = await Listed();
        Assert.Equal("Later edit", latest.Info.Task);
        var git = new GitCli(Linked);
        await git.Run("commit", "--allow-empty", "-m", "later");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(latest, Store));
        await git.Run("switch", "--detach");
        await git.Run("commit", "--allow-empty", "-m", "detached");
        var detached = await Listed();
        Assert.Equal("(detached)", detached.Branch);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(detached, Store));
        await git.Run("branch", "preserved");
        await Repo.RemoveWorktree(detached, Store);
        Assert.Contains("preserved", await Repo.Branches());
    }

    [Fact]
    public async Task ReusingAnExternallyRemovedCheckoutKeepsExistingMetadataAndReportsCreation()
    {
        await Start();
        var old = await Add();
        var info = old.Info with { Task = "Preserve this task" };
        Store.SaveInfo(old.Root, old.Key, info);
        await box.Git.Run("worktree", "remove", "--", Linked);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(Add);
        Assert.Contains("Worktree created", error.Message);
        Assert.Equal(info, (await Listed()).Info);
        Assert.True(File.Exists(Path.Combine(Linked, "original")));
    }

    [Fact]
    public async Task RemovalReportsGitSuccessIfMetadataCannotBeWritten()
    {
        await Start();
        var tree = await Add();
        var config = Directory.CreateDirectory(Path.Combine(box.Folder, "legacy")).FullName;
        var legacy = new Storage(config);
        const string file = "worktree-metadata.json";
        File.Copy(Path.Combine(box.Folder, "config", "dotnet", file), Path.Combine(config, file));
        File.WriteAllText(Path.Combine(config, "dotnet"), "This file prevents directory creation.");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, legacy));
        Assert.Contains("Worktree removed", error.Message);
        Assert.False(Directory.Exists(Linked));
        Assert.Equal(tree.Info, legacy.Info(tree.Root, tree.Key));
        Assert.Contains(tree.Branch, await Repo.Branches());
    }

    [Fact]
    public async Task ConcurrentMetadataSavesKeepEveryCheckout()
    {
        const int count = 8;
        using var start = new Barrier(count);
        var writes = Enumerable.Range(0, count).Select(i => Task.Factory.StartNew(() =>
        {
            var storage = box.Storage;
            start.SignalAndWait();
            storage.SaveInfo(box.Root, "wt:" + i, new() { Notes = "note " + i }, new());
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToArray();
        await Task.WhenAll(writes);
        for (var i = 0; i < count; ++i)
            Assert.Equal("note " + i, Store.Info(box.Root, "wt:" + i).Notes);
    }

    [Fact]
    public async Task MetadataKeysLimitsReviewStatesAndClearingStayIndependent()
    {
        await Start();
        var dir = Path.Combine(box.Folder, "other", Path.GetFileName(box.Root));
        var tree = await Repo.AddWorktree(dir, "agent", Store);
        Assert.Equal("wt:repo", tree.Key);
        Store.SaveInfo(box.Root, "main:", new() { Agent = "local" });
        Store.SaveInfo(tree.Root, tree.Key, tree.Info with
        {
            Agent = new string('a', 127) + "å", Task = new string('x', 510) + "öx",
            Notes = new string('z', 2047) + "😊", Review = "approved", Test = "passing"
        });
        var info = (await new Repository(dir).Worktrees(Store)).Single(t => t.Current).Info;
        Assert.Equal(new string('a', 127), info.Agent);
        Assert.Equal(new string('x', 510) + "ö", info.Task);
        Assert.Equal(new string('z', 2047), info.Notes);
        Assert.Equal("approved", info.Review);
        Assert.Equal("passing", info.Test);
        Assert.Equal(tree.Info.BaseCommit, info.BaseCommit);
        Assert.Equal(tree.Info.Started, info.Started);
        Store.SaveInfo("other", "main:", new() { Notes = "separate" });
        Store.SaveInfo(tree.Root, tree.Key, null);
        Assert.Equal("local", Store.Info(box.Root, "main:").Agent);
        Store.SaveInfo(box.Root, "main:", new());
        Assert.Equal("other", Assert.Single(Store.Read("worktree-metadata.json", new Metadata()).Repositories).Key);
        Assert.Equal("separate", Store.Info("other", "main:").Notes);
        var files = Directory.GetFiles(Path.Combine(box.Folder, "config", "dotnet"));
        Assert.Equal("worktree-metadata.json", Path.GetFileName(Assert.Single(files)));
    }

    [Fact]
    public void MetadataKeepsAnySingleNonDefaultFieldAndDropsAnEmptyEntry()
    {
        WorktreeInfo[] entries =
        [
            new() { Agent = "Alex" }, new() { Task = "Review" }, new() { Notes = "note" },
            new() { BaseCommit = new string('a', 40) }, new() { Started = 42 },
            new() { Review = "approved" }, new() { Test = "passing" }
        ];
        foreach (var entry in entries)
        {
            Store.SaveInfo(box.Root, "main:", entry);
            Assert.Equal(entry, Store.Info(box.Root, "main:"));
        }
        Store.SaveInfo(box.Root, "main:", new());
        Assert.Empty(Store.Read("worktree-metadata.json", new Metadata()).Repositories);
    }

    [Fact]
    public void MetadataFromNewerVersionsKeepsNotesAndDefaultsUnknownStates()
    {
        var legacy = Directory.CreateDirectory(Path.Combine(box.Folder, "config")).FullName;
        var file = Path.Combine(legacy, "worktree-metadata.json");
        const string data = """{"repositories":{"example":{"main:":{"notes":"hello","future":true,"review":"future","test":"future"}}}}""";
        File.WriteAllText(file, data);
        Assert.Equal(new WorktreeInfo { Notes = "hello" }, Store.Info("example", "main:"));
        Store.SaveInfo("example", "wt:agent", new() { Agent = "agent" });
        Assert.Equal(data, File.ReadAllText(file));
        Assert.Equal("hello", Store.Info("example", "main:").Notes);
        if (!OperatingSystem.IsWindows()) return;
        Store.SaveInfo(@"\\?\C:\Project", "main:", new() { Notes = "Windows" });
        Assert.Equal("Windows", Store.Info(@"C:\project", "main:").Notes);
    }

    [Fact]
    public async Task ReviewUsesRecordedBaseOrForkAndReportsMissingCommits()
    {
        await box.Init();
        var main = Assert.Single(await Repo.Worktrees(Store));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.ReviewBase(main));
        await Assert.ThrowsAsync<InvalidOperationException>(Add);
        box.Write("original", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var tree = await Add();
        var other = new Repository(Linked);
        Assert.Empty(await other.ReviewFiles(await other.ReviewBase(tree)));
        Assert.Equal((0L, 0L), await other.ReviewLineCounts(tree.Head));
        await box.Git.Run("commit", "--allow-empty", "-m", "advance");
        await new GitCli(Linked).Run("merge", "--ff-only", "main");
        Assert.Equal(tree.Head, await other.ReviewBase(tree));
        var fork = (await Repo.Status()).Head;
        foreach (var missing in new[] { "", "bad", "非ASCIIの基点", new string('f', 40) })
            Assert.Equal(fork, await other.ReviewBase(tree with { Info = tree.Info with { BaseCommit = missing } }));
        await Assert.ThrowsAsync<ArgumentException>(() => other.ReviewDiff("--stat", "original"));
    }

    [Fact]
    public async Task ReviewReportsBothSidesWhenUntrackingAReplacedFile()
    {
        var start = await Start();
        await box.Git.Run("rm", "--cached", "original");
        box.Write("original", "replacement\n");
        Assert.Equal("original", Assert.Single(await Repo.ReviewFiles(start)));
        Assert.Equal((1L, 1L), await Repo.ReviewLineCounts(start));
        var patch = await Repo.ReviewDiff(start, "original", preview: true);
        Assert.Contains("-base", patch);
        Assert.Contains("+replacement", patch);
        Assert.Empty(await box.Git.Run("ls-files", "--", "original"));
    }

    [Fact]
    public async Task ReviewOfDeletedFileDoesNotIncludeNewChildren()
    {
        var start = await Start();
        File.Delete(Path.Combine(box.Root, "original"));
        box.Write("original/child", "new child\n");
        await Repo.Stage();
        var deletion = await Repo.ReviewDiff(start, "original");
        Assert.Contains("-base", deletion);
        Assert.DoesNotContain("new child", deletion);
        Assert.Contains("+new child", await Repo.ReviewDiff(start, "original/child"));
    }

    [Fact]
    public async Task ReviewShowsFullChangesExactPathsBinaryAndUntrackedWithoutTouchingTheIndex()
    {
        var start = await Start();
        await Add();
        var other = new Repository(Linked);
        var git = new GitCli(Linked);
        File.WriteAllText(Path.Combine(Linked, "original"), "committed\n");
        await other.Stage();
        await other.Commit("work", "", false);
        File.WriteAllText(Path.Combine(Linked, "literal[a]"), "literal\n");
        File.WriteAllText(Path.Combine(Linked, "literala"), "different\n");
        await other.Stage();
        File.WriteAllText(Path.Combine(Linked, "original"), "committed\nworking\n");
        Directory.CreateDirectory(Path.Combine(Linked, "dir"));
        File.WriteAllText(Path.Combine(Linked, "dir/added"), "line one\nline two");
        File.WriteAllBytes(Path.Combine(Linked, "binary"), [0, 3, 5]);
        File.WriteAllText(Path.Combine(Linked, "skip.ignore"), "excluded");
        var index = await git.Run("ls-files", "-s");
        var files = await other.ReviewFiles(start);
        Assert.Equal(new[] { "binary", "dir/added", "literala", "literal[a]", "original" }.Order(), files.Order());
        Assert.Contains("+working", await other.ReviewDiff(start, "original"));
        Assert.Contains("+committed", await other.ReviewDiff(start, "original"));
        var literal = await other.ReviewDiff(start, "literal[a]");
        Assert.Contains("+literal", literal);
        Assert.DoesNotContain("different", literal);
        Assert.Contains("+line two", await other.ReviewDiff(start, "dir/added"));
        Assert.Contains("Binary", await other.ReviewDiff(start, "binary"));
        Assert.Equal((6L, 1L), await other.ReviewLineCounts(start));
        Assert.Equal(index, await git.Run("ls-files", "-s"));
        Assert.Empty(await Repo.ReviewFiles(start));
    }
}
