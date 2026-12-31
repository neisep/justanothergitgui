using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class Sandbox : IDisposable
{
    public string Folder { get; } = Directory.CreateTempSubdirectory("jagg test ").FullName;
    public string Root => Path.Combine(Folder, "repo");
    public GitCli Git => new(Root);
    public Repository Repo => new(Root);
    public Storage Storage => new(Path.Combine(Folder, "config"));
    public async Task Init()
    {
        Directory.CreateDirectory(Root);
        await Git.Run("init", "-b", "main");
        await Identity(Git);
    }
    public static async Task Identity(GitCli git)
    {
        await git.Run("config", "user.name", "Integration Test");
        await git.Run("config", "user.email", "test@example.invalid");
        await git.Run("config", "commit.gpgsign", "false");
        await git.Run("config", "core.autocrlf", "false");
    }
    public string Write(string path, string value)
    {
        var file = Path.Combine(Root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, value);
        return file;
    }
    public void Dispose()
    {
        if (OperatingSystem.IsWindows())
            foreach (var f in Directory.EnumerateFiles(Folder, "*", SearchOption.AllDirectories)) File.SetAttributes(f, FileAttributes.Normal);
        Directory.Delete(Folder, true);
    }
}

public sealed class RepositoryTests : IDisposable
{
    private readonly Sandbox box = new();
    private Repository Repo => box.Repo;
    private GitCli Git => box.Git;
    public void Dispose() => box.Dispose();

    [Fact]
    public async Task LiteralNamesAndMixedIndex()
    {
        await box.Init();
        var initial = await Repo.Status();
        Assert.Equal("main", initial.Branch);
        Assert.Equal("(initial)", initial.Head);
        Assert.Empty(initial.Changes);
        const string file = "--dash [a] ö ;.txt";
        box.Write(file, "first\n");
        box.Write("--dash a ö ;.txt", "other");
        var fresh = (await Repo.Status()).Changes.Single(c => c.Path == file);
        Assert.Contains("+first", await Repo.Diff(fresh));
        await Repo.Stage(file);
        Assert.Single((await Repo.Status()).Changes, c => c.Staged);
        await Repo.Unstage(file);
        Assert.All((await Repo.Status()).Changes, c => Assert.False(c.Staged));
        await Repo.Stage(file);
        await Repo.Commit("feat(ui): add", "detail", true);
        Assert.Contains("detail", await Git.Run("log", "-1", "--format=%B"));
        box.Write(file, "second\n");
        await Repo.Stage(file);
        var path = box.Write(file, "third\n");
        var changes = (await Repo.Status()).Changes.Where(c => c.Path == file).ToArray();
        Assert.Equal(2, changes.Length);
        Assert.Contains("+second", await Repo.Diff(changes.Single(c => c.Staged)));
        Assert.Contains("+third", await Repo.Diff(changes.Single(c => !c.Staged)));
        await Repo.Unstage(file);
        Assert.Equal("third\n", File.ReadAllText(path));
        Assert.Equal("first\n", await Git.Run("show", ":" + file));
        File.Delete(path);
        Assert.Contains("-first", await Repo.Diff((await Repo.Status()).Changes.Single(c => c.Path == file)));
    }

    [Fact]
    public async Task BinaryFolderAndSymlink()
    {
        await box.Init();
        var file = box.Write("nested/data", "abc");
        Assert.Equal(box.Root, await Repository.FindRoot(Path.GetDirectoryName(file)!));
        File.WriteAllBytes(file, [0, 3, 5]);
        Assert.Contains("Binary", await Repo.Diff(Assert.Single((await Repo.Status()).Changes)));
        await Repo.Stage("nested/data");
        await Repo.Commit("binary", "", false);
        if (OperatingSystem.IsWindows()) return;
        File.Delete(file);
        File.CreateSymbolicLink(file, "missing");
        Assert.Equal('T', Assert.Single((await Repo.Status()).Changes).Code);
        await Repo.Stage("nested/data");
        Assert.StartsWith("120000", await Git.Run("ls-files", "-s"));
        await Repo.Unstage();
        Assert.Equal("missing", new FileInfo(file).LinkTarget);
        Assert.StartsWith("100644", await Git.Run("ls-files", "-s"));
    }

    [Fact]
    public async Task SafeDiscardAndClean()
    {
        await box.Init();
        box.Write(".gitignore", "*.ignore\n");
        var ignored = box.Write("test/save.ignore", "safe");
        var nested = Directory.CreateDirectory(Path.Combine(box.Root, "test/other")).FullName;
        await new GitCli(nested).Run("init");
        var path = box.Write("test/new", "a");
        var file = (await Repo.Status()).Changes.Single(x => x.Path == "test/new");
        var old = await Repo.PrepareDiscard(file);
        box.Write("test/new", "b");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Discard(old));
        Assert.True(File.Exists(path));
        await Repo.Discard(await Repo.PrepareDiscard(file));
        Assert.False(File.Exists(path));
        Assert.True(File.Exists(ignored));
        Assert.True(Directory.Exists(Path.Combine(nested, ".git")));
    }

    [Fact]
    public async Task DiscardRestoresOnlyTheConfirmedLayerAndLiteralPath()
    {
        await box.Init();
        const string file = "[a].txt";
        var path = box.Write(file, "committed");
        var sibling = box.Write("a.txt", "original");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        box.Write(file, "staged");
        box.Write("a.txt", "keep staged");
        await Repo.Stage();
        box.Write(file, "local");
        box.Write("a.txt", "keep local");
        var changes = (await Repo.Status()).Changes.Where(c => c.Path == file).ToArray();
        var staged = changes.Single(c => c.Staged);
        var unstaged = changes.Single(c => !c.Staged);
        var before = await Repo.PrepareDiscard(staged);
        box.Write(file, "newer");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Discard(before));
        Assert.Equal("newer", File.ReadAllText(path));
        await Repo.Discard(await Repo.PrepareDiscard(unstaged));
        Assert.Equal("staged", File.ReadAllText(path));
        Assert.Equal("staged", await Git.Run("show", ":" + file));

        File.Delete(path);
        await Repo.Discard(await Repo.PrepareDiscard(new(file, 'D', false)));
        Assert.Equal("staged", File.ReadAllText(path));
        box.Write(file, "local");
        await Repo.Discard(await Repo.PrepareDiscard(staged));
        Assert.Equal("committed", File.ReadAllText(path));
        Assert.Equal("committed", await Git.Run("show", ":" + file));
        Assert.Equal("keep local", File.ReadAllText(sibling));
        Assert.Equal("keep staged", await Git.Run("show", ":a.txt"));
    }

    [Fact]
    public async Task RestoreStagedDeletionProtectsReplacementFilesAndDirectories()
    {
        await box.Init();
        var path = box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Git.Run("rm", "file");
        var deleted = Assert.Single((await Repo.Status()).Changes);
        var expected = await Repo.PrepareDiscard(deleted);
        box.Write(".gitignore", "file\n");
        box.Write("file", "ignored");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Discard(expected));
        Assert.Equal("ignored", File.ReadAllText(path));
        File.Delete(path);
        var child = box.Write("file/child", "safe");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Discard(expected));
        Assert.Equal("safe", File.ReadAllText(child));
        File.Delete(child);
        Directory.Delete(path);
        await Repo.Discard(await Repo.PrepareDiscard(deleted));
        Assert.Equal("base", File.ReadAllText(path));
        Assert.Equal("base", await Git.Run("show", ":file"));
    }

    [Fact]
    public async Task DeleteNewFilesRejectsChangedBinaryAndIndex()
    {
        await box.Init();
        var path = box.Write("new", "");
        File.WriteAllBytes(path, [0, 1, 2]);
        var untracked = Assert.Single((await Repo.Status()).Changes);
        var expected = await Repo.PrepareDiscard(untracked);
        File.WriteAllBytes(path, [0, 2, 1]);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Discard(expected));
        Assert.Equal(new byte[] { 0, 2, 1 }, File.ReadAllBytes(path));
        await Repo.Stage();
        var added = Assert.Single((await Repo.Status()).Changes);
        var staged = await Repo.PrepareDiscard(added);
        box.Write("new", "replacement");
        await Repo.Stage();
        File.WriteAllBytes(path, [0, 2, 1]);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Discard(staged));
        Assert.Equal("replacement", await Git.Run("show", ":new"));
        await Repo.Discard(await Repo.PrepareDiscard(added));
        Assert.False(File.Exists(path));
        Assert.Empty((await Repo.Status()).Changes);
    }

    [Fact]
    public async Task DiscardDoesNotFollowLinksOrEnterNestedRepositories()
    {
        await box.Init();
        var nested = Directory.CreateDirectory(Path.Combine(box.Root, "inner")).FullName;
        await new GitCli(nested).Run("init");
        var child = box.Write("inner/child", "safe");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.PrepareDiscard(new("inner/", '?', false)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.PrepareDiscard(new("inner/child", '?', false)));
        Assert.Equal("safe", File.ReadAllText(child));
        if (OperatingSystem.IsWindows()) return;
        var link = Path.Combine(box.Root, "link");
        File.CreateSymbolicLink(link, "missing");
        var file = new Change("link", '?', false);
        var expected = await Repo.PrepareDiscard(file);
        File.Delete(link);
        File.CreateSymbolicLink(link, child);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Discard(expected));
        await Repo.Discard(await Repo.PrepareDiscard(file));
        Assert.Null(new FileInfo(link).LinkTarget);
        Assert.Equal("safe", File.ReadAllText(child));
    }

    [Fact]
    public async Task UndoInitialAndSubsequentCommit()
    {
        await box.Init();
        box.Write("a", "initial");
        await Repo.Stage();
        await Repo.Commit("one", "", false);
        await Repo.Undo((await Repo.Status()).Head);
        Assert.Equal("(initial)", (await Repo.Status()).Head);
        Assert.True(Assert.Single((await Repo.Status()).Changes).Staged);
        await Repo.Commit("one", "", false);
        var first = (await Repo.Status()).Head;
        box.Write("a", "second");
        await Repo.Stage();
        await Repo.Commit("two", "", false);
        await Repo.Undo((await Repo.Status()).Head);
        Assert.Equal(first, (await Repo.Status()).Head);
        Assert.Equal("second", await Git.Run("show", ":a"));
    }

    [Fact]
    public async Task MoveCommitPreservesIdentityIndexAndUncommittedWork()
    {
        await box.Init();
        await Git.Run("branch", "-m", "master");
        box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var parent = (await Repo.Status()).Head;
        await Git.Run("update-ref", "refs/remotes/origin/master", parent);
        await Git.Run("config", "branch.autoSetupMerge", "always");
        box.Write("file", "committed");
        await Repo.Stage();
        await Repo.Commit("wrong branch", "also keep this message", false);
        box.Write("file", "staged");
        await Repo.Stage();
        var file = box.Write("file", "unstaged");
        var extra = box.Write("new", "untracked");
        var before = await Repo.Status();

        Assert.Equal(parent, await Repo.MoveParent(before));
        await Repo.MoveCommitToNewBranch(before, "feature/my-work");

        var after = await Repo.Status();
        Assert.Equal("feature/my-work", after.Branch);
        Assert.Equal(before.Head, after.Head);
        Assert.Equal(parent, (await Git.Run("rev-parse", "master")).Trim());
        Assert.Equal(parent, (await Git.Run("rev-parse", "origin/master")).Trim());
        Assert.Empty((await Git.Run("for-each-ref", "--format=%(upstream)", "refs/heads/feature/my-work")).Trim());
        Assert.Equal(before.Changes, after.Changes);
        Assert.Equal("committed", await Git.Run("show", "HEAD:file"));
        Assert.Equal("staged", await Git.Run("show", ":file"));
        Assert.Equal("unstaged", File.ReadAllText(file));
        Assert.Equal("untracked", File.ReadAllText(extra));
    }

    [Fact]
    public async Task MoveRejectsPublishedDetachedAndOutdatedCommits()
    {
        await box.Init();
        await Git.Run("commit", "--allow-empty", "-m", "initial");
        var initial = await Repo.Status();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(initial, "topic"));
        await Git.Run("commit", "--allow-empty", "-m", "local");
        var local = await Repo.Status();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(initial, "topic"));
        await Git.Run("switch", "--detach");
        var detached = await Repo.Status();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(detached, "topic"));
        await Git.Run("switch", "-c", "other");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(local, "topic"));
        await Git.Run("commit", "--allow-empty", "-m", "published child");
        await Git.Run("update-ref", "refs/remotes/other/release", "HEAD");
        await Git.Run("switch", "main");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(local, "topic"));
        Assert.Contains("remote", error.Message);
        Assert.Equal("main", (await Repo.Status()).Branch);
        Assert.Equal(local.Head, (await Repo.Status()).Head);
        Assert.DoesNotContain("topic", await Repo.Branches());
    }

    [Fact]
    public async Task MoveRejectsInvalidOrOccupiedBranchesAndMerges()
    {
        await box.Init();
        await Git.Run("commit", "--allow-empty", "-m", "initial");
        await Git.Run("switch", "-c", "other");
        await Git.Run("commit", "--allow-empty", "-m", "other");
        var other = (await Repo.Status()).Head;
        await Git.Run("switch", "main");
        await Git.Run("commit", "--allow-empty", "-m", "local");
        var local = await Repo.Status();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(local, "other"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(local, "a..b"));
        await Assert.ThrowsAsync<ArgumentException>(() => Repo.MoveCommitToNewBranch(local, "@{-1}"));
        Assert.Equal(other, (await Git.Run("rev-parse", "other")).Trim());
        Assert.Equal("main", (await Repo.Status()).Branch);
        Assert.Equal(local.Head, (await Repo.Status()).Head);

        await Git.Run("merge", "--no-commit", "other");
        var pending = await Repo.Status();
        Assert.True(pending.MergeInProgress);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(pending, "topic"));
        await Repo.Commit("merge", "", false);
        var merged = await Repo.Status();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(merged, "topic"));
        Assert.Equal(merged.Head, (await Repo.Status()).Head);
        Assert.DoesNotContain("topic", await Repo.Branches());
    }

    [Theory]
    [InlineData("main")]
    [InlineData("topic")]
    [InlineData("remote")]
    public async Task MoveStopsIfCheckoutHookChangesEitherTipOrPublishesTheCommit(string changed)
    {
        await box.Init();
        await Git.Run("commit", "--allow-empty", "-m", "initial");
        await Git.Run("commit", "--allow-empty", "-m", "one");
        await Git.Run("commit", "--allow-empty", "-m", "two");
        var before = await Repo.Status();
        var first = (await Git.Run("rev-parse", "HEAD~2")).Trim();
        var update = changed == "remote" ? "refs/remotes/origin/main HEAD" : $"refs/heads/{changed} HEAD~2";
        var hook = box.Write(".git/hooks/post-checkout", $"#!/bin/sh\ngit update-ref {update}\n");
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserExecute);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(before, "topic"));
        Assert.Contains("Created topic", error.Message);
        Assert.Equal(changed == "main" ? first : before.Head, (await Git.Run("rev-parse", "main")).Trim());
        Assert.Equal(changed == "topic" ? first : before.Head, (await Git.Run("rev-parse", "topic")).Trim());
    }

    [Fact]
    public async Task MoveDoesNotRewindABranchCheckedOutInAnotherWorktree()
    {
        await box.Init();
        await Git.Run("commit", "--allow-empty", "-m", "initial");
        await Git.Run("commit", "--allow-empty", "-m", "local");
        var before = await Repo.Status();
        var folder = Path.Combine(box.Folder, "other");
        await Git.Run("worktree", "add", "--force", folder, "main");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.MoveCommitToNewBranch(before, "topic"));
        Assert.Contains("another worktree", error.Message);
        Assert.Equal("main", (await Repo.Status()).Branch);
        Assert.DoesNotContain("topic", await Repo.Branches());
        Assert.Equal(before.Head, (await new Repository(folder).Status()).Head);
        Assert.Equal(before.Head, (await Git.Run("rev-parse", "main")).Trim());
    }

    [Fact]
    public async Task RealConflict()
    {
        await box.Init();
        var file = box.Write("story", "begin\nmiddle\nend\n");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Repo.Switch("other", true);
        box.Write("story", "begin\nother\nend\n");
        await Repo.Stage();
        await Repo.Commit("other", "", false);
        await Repo.Switch("main", false);
        box.Write("story", "begin\nmain\nend\n");
        await Repo.Stage();
        await Repo.Commit("main", "", false);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Git.Run("merge", "other"));
        Assert.Equal('U', Assert.Single((await Repo.Status()).Changes).Code);
        var stages = await Repo.ConflictStages("story");
        box.Write("new", "leave untracked");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Stage());
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Stage("new", "story"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Unstage("story"));
        Assert.Empty(await Git.Run("ls-files", "--", "new"));
        Assert.Equal(stages, await Repo.ConflictStages("story"));
        await Repo.Stage("new");
        Assert.Equal("leave untracked", await Git.Run("show", ":new"));
        await Repo.Unstage("new");
        var edit = new Conflict(file);
        Assert.Contains("<<<<<<<", File.ReadAllText(file));
        foreach (var line in edit.Lines) line.Included = true;
        Assert.Equal("begin\nmain\nother\nend\n", edit.Result);
        await edit.SaveAndStage(Repo, stages, edit.Result);
        Assert.Equal(edit.Result, await Git.Run("show", ":story"));
        Assert.Throws<IOException>(() => edit.Save("stale"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.ConflictStages("story"));
        await Repo.Commit("merge", "", false);
        Assert.Equal(3, (await Git.Run("rev-list", "--parents", "-1", "HEAD")).Trim().Split(' ').Length);
        Assert.False(File.Exists(Path.Combine(box.Root, ".git", "MERGE_HEAD")));
    }

    [Fact]
    public async Task OutgoingCountsLocalHistoryUntilPublishedAndIgnoresDetachedHead()
    {
        await box.Init();
        Assert.Equal(0, (await Repo.Status()).Outgoing);
        await Git.Run("commit", "--allow-empty", "-m", "initial");
        Assert.Equal(1, (await Repo.Status()).Outgoing);
        await Git.Run("commit", "--allow-empty", "-m", "another");
        Assert.Equal(2, (await Repo.Status()).Outgoing);
        await Git.Run("switch", "--detach");
        Assert.Equal(0, (await Repo.Status()).Outgoing);
    }

    [Theory]
    [InlineData("fi", "fix(ui): ")]
    [InlineData("fix(u", "fix(ui): ")]
    [InlineData("fix: keep this", "fix(ui): keep this")]
    [InlineData("  feat(api)!:  keep this", "fix(ui): keep this")]
    [InlineData("note: keep this", "fix(ui): note: keep this")]
    public void PrefixReplacesPartialInputAndPreservesSummary(string current, string expected) =>
        Assert.Equal(expected, Repository.ApplyPrefix(current, "fix(ui): "));

    [Fact]
    public async Task ConflictStagingCanRetryALockedIndexWithoutOverwritingExternalEdits()
    {
        await box.Init();
        const string name = "[story].txt";
        var path = box.Write(name, "initial\n");
        await Repo.Stage();
        await Repo.Commit("initial", "", false);
        await Repo.Switch("other", true);
        box.Write(name, "other\n");
        await Repo.Stage();
        await Repo.Commit("other", "", false);
        await Repo.Switch("main", false);
        box.Write(name, "main\n");
        await Repo.Stage();
        await Repo.Commit("main", "", false);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Git.Run("merge", "other"));
        var stages = await Repo.ConflictStages(name);
        var edit = new Conflict(path);
        Assert.Single(edit.Sections).Take(ConflictSide.Incoming);
        await Assert.ThrowsAsync<InvalidOperationException>(() => edit.SaveAndStage(Repo, stages + "changed", edit.Result));
        Assert.Contains("<<<<<<<", File.ReadAllText(path));
        var indexLock = box.Write(".git/index.lock", "busy");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => edit.SaveAndStage(Repo, stages, edit.Result));
        Assert.Contains("Staging failed", error.Message);
        Assert.Equal(stages, await Repo.ConflictStages(name));
        Assert.Equal(edit.Result, File.ReadAllText(path));
        Assert.Equal("busy", File.ReadAllText(indexLock));
        File.Delete(indexLock);
        box.Write(name, "external edit");
        await Assert.ThrowsAsync<IOException>(() => edit.SaveAndStage(Repo, stages, edit.Result));
        Assert.Equal("external edit", File.ReadAllText(path));
        box.Write(name, edit.Result);
        await edit.SaveAndStage(Repo, stages, edit.Result);
        Assert.Empty(await Git.Run("ls-files", "-u"));
        Assert.Equal("other\n", await Git.Run("show", ":" + name));
    }

    [Fact]
    public void ConflictPreservesLineEndingsAndRejectsUnsafeInput()
    {
        const string text = "start\r\n<<<<<<< HEAD\r\none\r\n=======\r\ntwo\r\n>>>>>>> topic\r\nend";
        var path = box.Write("story", text);
        var edit = new Conflict(path);
        Assert.Equal("start\r\nmerged\r\nend", edit.ManualResult("start\nmerged\nend"));
        Assert.Throws<InvalidDataException>(() => edit.Save(text));
        Assert.Equal(text, File.ReadAllText(path));
        foreach (var line in edit.Lines) line.Included = true;
        edit.Save(edit.Result);
        Assert.Equal("start\r\none\r\ntwo\r\nend", File.ReadAllText(path));
        var lf = text.Replace("\r\n", "\n");
        Assert.Equal("one\ntwo", new Conflict(box.Write("lf", lf)).ManualResult("one\r\ntwo"));
        var mixed = lf.Replace("start\n", "start\r\n");
        Assert.Equal("one\r\ntwo", new Conflict(box.Write("mixed", mixed)).ManualResult("one\ntwo"));
        box.Write("story", text + "\0");
        Assert.Throws<InvalidDataException>(() => new Conflict(path));
        box.Write("story", text + "\n<<<<<<< incomplete");
        Assert.Throws<InvalidDataException>(() => new Conflict(path));
        if (OperatingSystem.IsWindows()) return;
        var link = Path.Combine(box.Root, "link");
        File.CreateSymbolicLink(link, path);
        Assert.Throws<InvalidDataException>(() => new Conflict(link));
    }

    [Fact]
    public void ConflictChoicesKeepCommonLinesInOrderAndDistinguishDeletionFromClear()
    {
        const string text = "begin\n\n<<<<<<< HEAD\nours\nshared\nours again\n=======\ntheirs\nshared\ntheirs again\n" +
            ">>>>>>> topic\n\n<<<<<<< HEAD\n=======\nnew\n>>>>>>> topic";
        var path = box.Write("story", text);
        var conflict = new Conflict(path);
        Assert.Equal("HEAD", conflict.CurrentLabel);
        Assert.Equal("topic", conflict.IncomingLabel);
        Assert.Equal(2, conflict.Sections.Count);
        var first = conflict.Sections[0];
        var last = conflict.Sections[1];
        var aligned = first.Lines;
        Assert.Single(first.Lines, l => l.Side == ConflictSide.Both);
        first.Take(ConflictSide.Both);
        Assert.Equal("ours\ntheirs\nshared\nours again\ntheirs again\n", first.Result);
        first.Take(ConflictSide.Both, incomingFirst: true);
        Assert.Same(aligned, first.Lines);
        Assert.Equal("theirs\nours\nshared\ntheirs again\nours again\n", first.Result);
        Assert.Throws<InvalidDataException>(() => conflict.Save(conflict.Result));
        Assert.Equal(text, File.ReadAllText(path));
        last.Take(ConflictSide.Current);
        Assert.True(last.Resolved);
        Assert.Equal("", last.Result);
        last.Clear();
        Assert.False(last.Resolved);
        last.Take(ConflictSide.Incoming);
        first.Take(ConflictSide.Current);
        Assert.Equal("begin\n\nours\nshared\nours again\n\nnew", conflict.Result);
        Assert.Throws<InvalidDataException>(() => first.Replace("<<<<<<< HEAD\nleftover"));
        Assert.Equal("ours\nshared\nours again\n", first.Result);
        first.Replace("two\nlines");
        Assert.Equal("begin\n\ntwo\nlines\n\nnew", conflict.Result);
        first.Replace("");
        Assert.Equal("begin\n\n\nnew", conflict.Result);
        conflict.Save(conflict.Result);
        Assert.Equal(conflict.Result, File.ReadAllText(path));
    }

    [Fact]
    public void ConflictSectionEditsUseFileTerminatorsAndProtectExternalChanges()
    {
        var path = box.Write("story", "before\r\n<<<<<<< HEAD\r\n\r\n=======\r\nright\r\n>>>>>>> topic\r\nafter");
        var conflict = new Conflict(path);
        var section = Assert.Single(conflict.Sections);
        section.Take(ConflictSide.Current);
        Assert.Equal("before\r\n\r\nafter", conflict.Result);
        section.Replace("first\nsecond");
        Assert.Equal("before\r\nfirst\r\nsecond\r\nafter", conflict.Result);
        File.WriteAllText(path, "external change");
        Assert.Throws<IOException>(() => conflict.Save(conflict.Result));
        Assert.Equal("external change", File.ReadAllText(path));
    }

    [Fact]
    public async Task WorktreeReviewAndMetadata()
    {
        await box.Init();
        box.Write("one", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var dir = Path.Combine(box.Folder, "linked");
        await Repo.AddWorktree(dir, "feature", box.Storage);
        var tree = (await Repo.Worktrees(box.Storage)).Single(t => t.Path == dir);
        tree.Info.Agent = "Test";
        box.Storage.SaveInfo(tree.Root, tree.Key, tree.Info);
        var checkout = new Repository(dir);
        Assert.Equal("Test", (await checkout.Worktrees(box.Storage)).Single(t => t.Path == dir).Info.Agent);
        var start = await checkout.ReviewBase(tree);
        File.WriteAllText(Path.Combine(dir, "one"), "new");
        Assert.Equal("one", Assert.Single(await checkout.ReviewFiles(start)));
        Assert.Contains("+new", await checkout.ReviewDiff(start, "one"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, box.Storage));
        Assert.Empty((await Repo.Status()).Changes);
        await new GitCli(dir).Run("restore", "one");
        await Git.Run("worktree", "lock", dir);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.RemoveWorktree(tree, box.Storage));
        await Git.Run("worktree", "unlock", dir);
        await Repo.RemoveWorktree(tree, box.Storage);
        Assert.Single(await Repo.Worktrees(box.Storage));
    }

    [Fact]
    public async Task BranchCreationAndCheckoutProtectLocalWork()
    {
        await box.Init();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Switch("unborn", true));
        box.Write(".gitignore", "ignored\n");
        var path = box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var before = await Repo.Status();
        box.Write("file", "changed");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Switch("late", true, before));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Switch("bad name", true));
        await Repo.Switch("topic", true);
        await Repo.Stage();
        box.Write("ignored", "tracked on topic");
        await Git.Run("add", "-f", "ignored");
        await Repo.Commit("topic", "", false);
        await Repo.Switch("main", false);
        var ignored = box.Write("ignored", "local only");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Switch("topic", false));
        Assert.Equal("local only", File.ReadAllText(ignored));
        File.Delete(ignored);
        box.Write("file", "local");
        var blocked = await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Switch("topic", false));
        Assert.Contains("file", blocked.Message.Split('\n').Select(line => line.Trim()));
        Assert.Equal("main", (await Repo.Status()).Branch);
        Assert.Equal("local", File.ReadAllText(path));
        Assert.Equal("base", await Git.Run("show", ":file"));
    }

    [Fact]
    public async Task CleanupProtectsActiveUnmergedAndRestoredUpstreams()
    {
        await box.Init();
        box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Repo.AddOrigin(Path.Combine(box.Folder, "remote"));
        await Repo.Switch("unmerged", true);
        box.Write("file", "private work");
        await Repo.Stage();
        await Repo.Commit("keep", "", false);
        await Repo.Switch("main", false);
        await Git.Run("branch", "master");
        await Git.Run("branch", "merged");
        await Git.Run("branch", "in-use");
        await Git.Run("worktree", "add", Path.Combine(box.Folder, "linked"), "in-use");
        await Repo.Switch("active", true);
        foreach (var name in await Repo.Branches())
        {
            await Git.Run("config", $"branch.{name}.remote", "origin");
            await Git.Run("config", $"branch.{name}.merge", $"refs/heads/{name}");
        }
        Assert.Equal("merged", Assert.Single(await Repo.StaleBranches()));
        await Git.Run("update-ref", "refs/remotes/origin/merged", "HEAD");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.DeleteStaleBranch("merged"));
        Assert.Empty(await Repo.StaleBranches());
        Assert.Contains("merged", await Repo.Branches());
        Assert.Equal("private work", await Git.Run("show", "unmerged:file"));
    }

    [Theory]
    [InlineData("v0.0.0", true)]
    [InlineData("1.2.3-rc.1+build.007", true)]
    [InlineData("1.2.3-01a", true)]
    [InlineData("1.2.3-01", false)]
    [InlineData("1.2.3-alpha..1", false)]
    [InlineData("1.2.3+build_", false)]
    [InlineData("1.2.3.4", false)]
    [InlineData("v1.02.3", false)]
    [InlineData("1.2.3\n", false)]
    public void ReleaseVersions(string name, bool valid) => Assert.Equal(valid, Repository.IsVersion(name));

    [Fact]
    public async Task TagPublishesOnlyTheRequestedReleaseAndPreservesExistingRefs()
    {
        await box.Init();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Tag("1.0.0"));
        box.Write("a", "initial");
        await Repo.Stage();
        await Repo.Commit("first", "", false);
        await Repo.Switch("master", true);
        await Assert.ThrowsAsync<ArgumentException>(() => Repo.Tag("v1.0.0-01"));
        await Repo.Tag("v0.1.0");
        var remote = Path.Combine(box.Folder, "bare");
        await Git.Run("init", "--bare", "-b", "master", remote);
        await Repo.AddOrigin(remote);
        var origin = new GitCli(remote);
        const string release = "v1.0.0-rc.1+build.007";
        await Repo.Tag(release);
        var original = (await Repo.Status()).Head;
        Assert.Equal(original, (await origin.Run("rev-parse", "refs/tags/" + release)).Trim());
        Assert.Equal(release, (await origin.Run("tag")).Trim());
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Tag(release));
        Assert.Equal(original, (await Git.Run("rev-parse", "refs/tags/" + release)).Trim());
        await Git.Run("tag", "-d", release);
        box.Write("a", "next");
        await Repo.Stage();
        await Repo.Commit("next", "", false);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Tag(release));
        Assert.Equal("v0.1.0", (await Git.Run("tag")).Trim());
        Assert.Equal(original, (await origin.Run("rev-parse", "refs/tags/" + release)).Trim());
    }

    [Fact]
    public async Task CloneFailuresPreserveDestinationAndExistingOrigin()
    {
        await box.Init();
        var missing = Path.Combine(box.Folder, "missing");
        var existing = box.Write("existing", "safe");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repository.Clone(missing, Path.Combine(box.Folder, "clone"), default));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repository.Clone(box.Root, box.Root, default));
        Assert.Equal("safe", File.ReadAllText(existing));
        await Repo.AddOrigin(missing);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.AddOrigin("another"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Fetch());
        Assert.Equal(missing, await Repo.Origin());
        Assert.Equal("safe", File.ReadAllText(existing));
    }

    [Fact]
    public async Task NewBranchDoesNotInheritTheStartingBranchUpstream()
    {
        await box.Init();
        box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var remote = Path.Combine(box.Folder, "origin.git");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        await Repo.Push();
        await Git.Run("config", "branch.autoSetupMerge", "inherit");
        await Repo.Switch("feature/new", true);
        Assert.Empty((await Repo.Status()).Tracking);
        Assert.Equal(0, (await Repo.Status()).Outgoing);
        await Git.Run("commit", "--allow-empty", "-m", "local");
        Assert.Equal(1, (await Repo.Status()).Outgoing);
        Assert.Empty((await Git.Run("for-each-ref", "--format=%(upstream)", "refs/heads/feature/new")).Trim());
        var origin = new GitCli(remote);
        Assert.Equal("main", (await origin.Run("branch", "--format=%(refname:lstrip=2)")).Trim());
        await Repo.Push();
        Assert.Equal("refs/remotes/origin/feature/new", (await Git.Run("rev-parse", "--symbolic-full-name", "@{upstream}")).Trim());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PushRecreatesDeletedBranchWithOrWithoutPruning(bool prune)
    {
        await box.Init();
        var remote = Path.Combine(box.Folder, "origin.git");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        var origin = new GitCli(remote);
        box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Repo.Push();
        var main = (await Repo.Status()).Head;
        const string branch = "feature/recreate";
        const string reference = "refs/heads/" + branch;
        await Repo.Switch(branch, true);
        box.Write("file", "feature");
        await Repo.Stage();
        await Repo.Commit("feature", "", false);
        var tip = (await Repo.Status()).Head;
        await Repo.Push();
        Assert.Equal(tip, (await origin.Run("rev-parse", reference)).Trim());
        await origin.Run("update-ref", "-d", reference, tip);
        if (prune) await Repo.Fetch();
        Assert.Equal(prune ? "" : "+0 -0", (await Repo.Status()).Tracking);
        Assert.Empty(await origin.Run("for-each-ref", reference));

        await Repo.Push();
        Assert.Equal(tip, (await origin.Run("rev-parse", reference)).Trim());
        Assert.Equal(main, (await origin.Run("rev-parse", "refs/heads/main")).Trim());
        Assert.Equal("origin", (await Git.Run("config", $"branch.{branch}.remote")).Trim());
        Assert.Equal(reference, (await Git.Run("config", $"branch.{branch}.merge")).Trim());
        Assert.Equal(tip, (await Git.Run("rev-parse", "@{upstream}")).Trim());
        Assert.Equal("+0 -0", (await Repo.Status()).Tracking);
        await Repo.Pull();
        Assert.Equal(tip, (await Repo.Status()).Head);
    }

    [Fact]
    public async Task PushTracksNewBranchInSingleBranchClone()
    {
        await box.Init();
        box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var clone = Path.Combine(box.Folder, "clone");
        await Git.Run("clone", "--single-branch", "--branch", "main", "--", box.Root, clone);
        var checkout = new Repository(clone);
        var git = new GitCli(clone);
        await checkout.Switch("feature/narrow", true);
        await checkout.Push();
        Assert.Equal("refs/remotes/origin/feature/narrow",
            (await git.Run("rev-parse", "--symbolic-full-name", "@{upstream}")).Trim());
        Assert.Equal("+0 -0", (await checkout.Status()).Tracking);
        Assert.Equal("refs/remotes/origin/main", (await git.Run("rev-parse", "--symbolic-full-name", "main@{upstream}")).Trim());
        await checkout.Pull();
        await checkout.Push();
        var fetch = await git.Run("config", "--get-all", "remote.origin.fetch");
        Assert.Equal(2, fetch.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);

        box.Write("file", "remote work");
        await Repo.Stage();
        await Repo.Commit("remote change", "", false);
        await Git.Run("branch", "feature/taken");
        await checkout.Switch("feature/taken", true);
        await Assert.ThrowsAsync<InvalidOperationException>(() => checkout.Push());
        Assert.Equal(fetch, await git.Run("config", "--get-all", "remote.origin.fetch"));
        Assert.Empty((await git.Run("for-each-ref", "--format=%(upstream)", "refs/heads/feature/taken")).Trim());
        Assert.Equal("remote work", await Git.Run("show", "feature/taken:file"));
    }

    [Fact]
    public async Task PushRejectsMissingOriginDetachedHeadAndUnexpectedBranch()
    {
        await box.Init();
        box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var missing = await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Push());
        Assert.Contains("Add origin", missing.Message);
        var remote = Path.Combine(box.Folder, "origin.git");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        await Repo.Switch("other", true);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Push(expectedBranch: "main"));
        await Git.Run("switch", "--detach");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Push());
        Assert.Empty(await new GitCli(remote).Run("for-each-ref"));
    }

    [Fact]
    public async Task ResetCleanupRemovesLinksWithoutFollowingTargets()
    {
        if (OperatingSystem.IsWindows()) return;
        await box.Init();
        var remote = Path.Combine(box.Folder, "bare");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        box.Write("tracked", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Repo.Push();
        var target = Path.Combine(box.Folder, "outside");
        File.WriteAllText(target, "untouched");
        var link = Path.Combine(box.Root, "link");
        File.CreateSymbolicLink(link, target);
        var dangling = Path.Combine(box.Root, "dangling");
        File.CreateSymbolicLink(dangling, "missing");
        await Repo.ResetToRemote(await Repo.PrepareReset("main"), false);
        Assert.Equal(target, new FileInfo(link).LinkTarget);
        Assert.Equal("missing", new FileInfo(dangling).LinkTarget);
        await Repo.ResetToRemote(await Repo.PrepareReset("main"), true);
        Assert.Null(new FileInfo(link).LinkTarget);
        Assert.Null(new FileInfo(dangling).LinkTarget);
        Assert.Equal("untouched", File.ReadAllText(target));
    }

    [Fact]
    public async Task ResetRejectsStaleWorkspaceAndMissingRemoteBranch()
    {
        await box.Init();
        var remote = Path.Combine(box.Folder, "bare");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        var path = box.Write("file", "base");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Repo.Switch("topic", true);
        await Repo.Push();
        box.Write("file", "changed");
        var originalTime = File.GetLastWriteTimeUtc(path);
        var preview = await Repo.PrepareReset("topic");
        box.Write("file", "updated");
        File.SetLastWriteTimeUtc(path, originalTime);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.ResetToRemote(preview, true));
        Assert.Equal("updated", File.ReadAllText(path));
        preview = await Repo.PrepareReset("topic");
        var late = box.Write("late", "new");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.ResetToRemote(preview, true));
        Assert.Equal("new", File.ReadAllText(late));
        preview = await Repo.PrepareReset("topic");
        await Repo.Switch("main", false);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.ResetToRemote(preview, false));
        await Repo.Switch("topic", false);
        await new GitCli(remote).Run("update-ref", "-d", "refs/heads/topic");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.PrepareReset("topic"));
        Assert.Equal("updated", File.ReadAllText(path));
        Assert.Equal("new", File.ReadAllText(late));
    }

    [Theory]
    [InlineData("collision")]
    [InlineData("collision/child")]
    public async Task ResetRefusesToOverwriteIgnoredPaths(string name)
    {
        await box.Init();
        var remote = Path.Combine(box.Folder, "bare");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        box.Write("collision", "remote file");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Repo.Push();
        await Git.Run("rm", "collision");
        box.Write(".gitignore", "collision\n");
        await Repo.Stage();
        await Repo.Commit("remove file", "", false);
        var local = (await Repo.Status()).Head;
        var path = box.Write(name, "ignored");
        var preview = await Repo.PrepareReset("main");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.ResetToRemote(preview, true));
        Assert.Equal(local, (await Repo.Status()).Head);
        Assert.Equal("ignored", File.ReadAllText(path));
    }

    [Fact]
    public async Task RemoteLifecycleAndTagRollback()
    {
        await box.Init();
        var remote = Path.Combine(box.Folder, "bare");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        box.Write("a", "base");
        await Repo.Stage();
        await Repo.Commit("first", "", false);
        await Repo.Push();
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await Repo.Undo((await Repo.Status()).Head));
        var clone = Path.Combine(box.Folder, "clone");
        await Repository.Clone(remote, clone, default);
        await Sandbox.Identity(new(clone));
        var other = new Repository(clone);
        await Repo.Tag("v1.0.0");
        box.Write("a", "next");
        await Repo.Stage();
        await Repo.Commit("next", "", false);
        await Repo.Push();
        await other.Fetch();
        Assert.Equal("+0 -1", (await other.Status()).Tracking);
        await other.Pull();
        Assert.Equal("+0 -0", (await other.Status()).Tracking);
        Assert.Equal("next", File.ReadAllText(Path.Combine(clone, "a")));
        await Git.Run("tag", "-d", "v1.0.0");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Tag("v1.0.0"));
        Assert.Empty(await Git.Run("tag"));
        await Repo.Switch("topic", true);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Tag("v2.0.0"));
        await Repo.Switch("main", false);
        await Repo.DeleteMerged("topic");
        Assert.Equal("main", Assert.Single(await Repo.Branches()));
        Assert.Equal(2, (await Repo.History()).Length);
        var head = (await Repo.Status()).Head;
        Assert.Equal("a", Assert.Single(await Repo.CommitFiles(head)).Path);
        Assert.Contains("+next", await Repo.ShowCommit(head, "a"));
        var extra = box.Write("loose", "keep");
        box.Write("a", "local");
        await Repo.ResetToRemote(await Repo.PrepareReset("main"), false);
        Assert.Equal("next", File.ReadAllText(Path.Combine(box.Root, "a")));
        Assert.True(File.Exists(extra));
        await Repo.ResetToRemote(await Repo.PrepareReset("main"), true);
        Assert.False(File.Exists(extra));
    }

    [Fact]
    public async Task InvalidAndCancelled()
    {
        await box.Init();
        await Assert.ThrowsAsync<InvalidOperationException>(() => new GitCli(box.Root, default, "missing-git-jagg").Run("version"));
        await Assert.ThrowsAsync<OperationCanceledException>(() => new GitCli(box.Root, new CancellationToken(true)).Run("version"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repository.FindRoot(box.Folder));
        Assert.Throws<ArgumentException>(() => Repository.ValidateMessage("invalid", true));
        Assert.Throws<ArgumentException>(() => Repository.ValidateMessage(" ", false));
        Repository.ValidateMessage("fix(ui)!: ok", true);
        var rows = PatchRow.Parse("@@ -12 +14 @@\n-old\n+new\n", true).Last();
        Assert.Equal("12", rows.Old);
        Assert.Equal("14", rows.New);
        Assert.Equal("+new", rows.Right);
    }

    [Fact]
    public async Task LegacySessionAndPreferences()
    {
        await box.Init();
        var dir = Directory.CreateDirectory(Path.Combine(box.Folder, "config")).FullName;
        var legacy = Path.Combine(dir, "settings.json");
        var data = """{"commit_message_ruleset":"conventional_commits","commit_message_custom_scopes":["api"]}""";
        File.WriteAllText(legacy, data);
        File.WriteAllText(Path.Combine(dir, "session.json"), System.Text.Json.JsonSerializer.Serialize(new { open_repos = new[] { box.Root }, active_repo = box.Root }));
        var vm = new MainViewModel(box.Storage);
        await vm.Start(null);
        Assert.Equal(box.Root, vm.Root);
        Assert.True(vm.Conventional);
        Assert.Contains("feat(api): ", vm.Prefixes);
        vm.Configure(new() { AutoRefreshOnFocus = false });
        vm.Save();
        Assert.Equal(data, File.ReadAllText(legacy));
        var second = new MainViewModel(box.Storage);
        await second.Start(null);
        Assert.False(second.Settings.AutoRefreshOnFocus);
        Assert.Equal(box.Root, second.Root);
        File.WriteAllText(Path.Combine(dir, "dotnet", "settings.json"), "{");
        var broken = new MainViewModel(box.Storage);
        await broken.Start(null);
        Assert.True(broken.Failed);
        Assert.Equal("{", File.ReadAllText(Path.Combine(dir, "dotnet", "settings.json")));
    }
}
