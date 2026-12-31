using Avalonia.Controls;
using Avalonia.LogicalTree;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class RegressionTests : IDisposable
{
    private readonly Sandbox box = new();
    private Repository Repo => box.Repo;
    private GitCli Git => box.Git;
    public void Dispose() => box.Dispose();

    [Fact]
    public async Task StageAllTracksAddEditAndDeleteAndHistoryReportsTheDeletion()
    {
        await box.Init();
        var deleted = box.Write("deleted", "first\n");
        box.Write("edited", "base\n");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        var first = (await Repo.Status()).Head;
        Assert.EndsWith("\n\nbase\n", await Git.Run("cat-file", "commit", first));

        File.Delete(deleted);
        box.Write("edited", "second\n");
        box.Write("new", "added\n");
        var pending = (await Repo.Status()).Changes;
        Assert.Contains(new Change("deleted", 'D', false), pending);
        Assert.Contains(new Change("edited", 'M', false), pending);
        Assert.Contains(new Change("new", '?', false), pending);
        await Repo.Stage("deleted");
        Assert.Equal(new Change("deleted", 'D', true), Assert.Single((await Repo.Status()).Changes, c => c.Staged));
        await Repo.Unstage();
        await Repo.Stage();
        var staged = (await Repo.Status()).Changes;
        Assert.Equal(3, staged.Count);
        Assert.Contains(new Change("deleted", 'D', true), staged);
        Assert.Contains(new Change("edited", 'M', true), staged);
        Assert.Contains(new Change("new", 'A', true), staged);
        await Repo.Commit("changes", "details", false);
        var head = (await Repo.Status()).Head;
        Assert.Equal(first, (await Git.Run("rev-parse", head + "^")).Trim());
        Assert.EndsWith("\n\nchanges\n\ndetails\n", await Git.Run("cat-file", "commit", head));
        Assert.Contains(new Change("deleted", 'D', false), await Repo.CommitFiles(head));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.CommitFiles(new string('f', head.Length)));
    }

    [Fact]
    public async Task DiffDisplaysNonUtf8TextAndDiscardChecksTheSelectedFileKind()
    {
        await box.Init();
        var path = box.Write("folder/tracked", "keep\n");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.PrepareDiscard(new("folder/tracked", '?', false)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.PrepareDiscard(new("folder/tracked", 'M', false)));
        var other = box.Write("folder/new", "");
        File.WriteAllBytes(other, [97, 255, 98, 10]);
        var added = Assert.Single((await Repo.Status()).Changes);
        Assert.Contains("+a\uFFFDb", await Repo.Diff(added));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.PrepareDiscard(new("folder", '?', false)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.PrepareDiscard(added with { Code = 'M' }));
        Assert.True(File.Exists(other));
        Assert.Equal("keep\n", File.ReadAllText(path));
        await Repo.Discard(await Repo.PrepareDiscard(added));
        Assert.False(File.Exists(other));
        Assert.Equal("keep\n", File.ReadAllText(path));
    }

    [Fact]
    public async Task ResetReportsTheFileThatCouldNotBeCleaned()
    {
        if (OperatingSystem.IsWindows() || Environment.UserName == "root") return;
        await box.Init();
        await Git.Run("commit", "--allow-empty", "-m", "base");
        var remote = Path.Combine(box.Folder, "bare");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        await Repo.Push();
        var removable = box.Write("removable", "remove");
        var keep = box.Write("blocked/locked", "preserve");
        var directory = Path.GetDirectoryName(keep)!;
        var mode = File.GetUnixFileMode(directory);
        try
        {
            File.SetUnixFileMode(directory, UnixFileMode.UserRead | UnixFileMode.UserExecute);
            var preview = await Repo.PrepareReset("main");
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.ResetToRemote(preview, true));
            Assert.Contains("blocked/locked", error.Message);
            Assert.Equal("preserve", File.ReadAllText(keep));
            Assert.False(File.Exists(removable));
        }
        finally { File.SetUnixFileMode(directory, mode); }
    }

    [Fact]
    public async Task StagingThroughALinkPreservesTheIndexAndStagingALinkReportsTypeChange()
    {
        if (OperatingSystem.IsWindows()) return;
        await box.Init();
        var path = box.Write("parent/file", "original");
        await Repo.Stage();
        await Repo.Commit("base", "", false);
        File.Delete(path);
        var parent = Path.GetDirectoryName(path)!;
        Directory.Delete(parent);
        Directory.CreateSymbolicLink(parent, "parent");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Stage("parent/file"));
        Assert.Equal("original", await Git.Run("show", ":parent/file"));
        File.Delete(parent);
        Directory.CreateDirectory(parent);
        File.CreateSymbolicLink(path, "missing");
        await Repo.Stage("parent/file");
        Assert.Equal(new Change("parent/file", 'T', true), Assert.Single((await Repo.Status()).Changes));
    }

    [Fact]
    public async Task DetachedHeadRejectsUndoAndTagsAndAnEmptyReleaseNameIsInvalid()
    {
        await box.Init();
        await Git.Run("commit", "--allow-empty", "-m", "initial");
        await Assert.ThrowsAsync<ArgumentException>(() => Repo.Tag(""));
        await Git.Run("switch", "--detach");
        var head = (await Repo.Status()).Head;
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Undo(head));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repo.Tag("v1.0.0"));
        Assert.Equal(head, (await Repo.Status()).Head);
        Assert.Empty(await Git.Run("tag"));
    }

    [Fact]
    public async Task RejectedPushReportsRollbackFailureAndProtectsTheReplacementTag()
    {
        await box.Init();
        await Git.Run("commit", "--allow-empty", "-m", "initial");
        var first = (await Repo.Status()).Head;
        await Git.Run("commit", "--allow-empty", "-m", "release");
        var remote = Path.Combine(box.Folder, "bare");
        await Git.Run("init", "--bare", "-b", "main", remote);
        await Repo.AddOrigin(remote);
        var hook = box.Write(".git/hooks/pre-push", "#!/bin/sh\ngit update-ref refs/tags/v1.0.0 HEAD^\necho blocked >&2\nexit 1\n");
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserExecute);

        var error = await Assert.ThrowsAsync<AggregateException>(() => Repo.Tag("v1.0.0"));
        Assert.Collection(error.InnerExceptions, push => Assert.Contains("blocked", push.Message),
            rollback => Assert.Contains("refs/tags/v1.0.0", rollback.Message));
        Assert.Equal(first, (await Git.Run("rev-parse", "refs/tags/v1.0.0")).Trim());
        Assert.Empty(await new GitCli(remote).Run("tag"));
    }

    [Fact]
    public void ConflictsKeepBlankLinesAndAllowExplicitlyEmptyResults()
    {
        var path = box.Write("story", "<<<<<<< HEAD\n=======\nnew\n>>>>>>> topic\n");
        var conflict = new Conflict(path);
        var section = Assert.Single(conflict.Sections);
        section.Take(ConflictSide.Both);
        Assert.Equal("new\n", conflict.Result);
        section.Take(ConflictSide.Current);
        Assert.Equal("", conflict.Result);
        conflict.Save(conflict.Result);
        Assert.Empty(File.ReadAllBytes(path));

        var blank = new ConflictSection("", ["left\n", "\n"], ["right\n", "\n"], "\n");
        blank.Take(ConflictSide.Both);
        Assert.Equal("left\nright\n\n", blank.Result);
        Assert.Equal("\n", Assert.Single(blank.Lines, l => l.Side == ConflictSide.Both).Text);
        blank.Lines[0].Included = false;
        Assert.Equal("right\n\n", blank.Result);
    }

    [Fact]
    public void LargeConflictsKeepBothSourcesWithoutQuadraticAlignment()
    {
        var lines = Enumerable.Repeat("shared\n", 1000).ToList();
        var section = new ConflictSection("", lines, lines, "\n");
        Assert.Equal(2000, section.Lines.Length);
        section.Take(ConflictSide.Incoming);
        Assert.Equal(string.Concat(lines), section.Result);
        Assert.All(section.Selected, line => Assert.Equal(ConflictSide.Incoming, line.Side));
    }

    [Fact]
    public void AdjacentPatchReplacementsStaySeparateAndHeadersResetLineNumbers()
    {
        const string patch = "@@ -1,2 +3,2 @@\n-a\n+b\n-c\n+d\n@@ -8 +9 @@\n-e\n+f\n";
        var rows = PatchRow.Parse(patch, true).ToArray();
        Assert.Equal(5, rows.Length);
        Assert.True(rows[0].Header);
        Assert.Equal(new PatchRow("-a", "+b", "1", "3", true, true, false), rows[1]);
        Assert.Equal(new PatchRow("-c", "+d", "2", "4", true, true, false), rows[2]);
        Assert.True(rows[3].Header);
        Assert.Equal(new PatchRow("-e", "+f", "8", "9", true, true, false), rows[4]);
    }
}

public sealed partial class WindowTests
{
    [Fact]
    public async Task SettingsAcceptDistinctScopesAndRejectInvalidInputWithoutSaving()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                var more = view.FindControl<Button>("MoreButton")!;
                async Task SaveScopes(string text)
                {
                    more.Flyout!.ShowAt(more);
                    Press(view, "SettingsAction");
                    await Answer(view, "Settings", "Save", dialog =>
                        Assert.Single(dialog.GetLogicalDescendants().OfType<TextBox>()).Text = text);
                }

                Assert.Contains("fix: ", vm.Prefixes);
                Assert.DoesNotContain(vm.Prefixes, value => value.Contains('('));
                await SaveScopes(" api, ui, api , ");
                await Until(() => vm.Settings.CommitMessageCustomScopes.Length > 0);
                Assert.Equal(["api", "ui"], vm.Settings.CommitMessageCustomScopes);
                Assert.Contains("fix(api): ", vm.Prefixes);
                await SaveScopes("valid, invalid scope");
                await Until(() => vm.Failed);
                Assert.Contains("Invalid scope", vm.Message);
                Assert.Contains("invalid scope", vm.Message);
                await vm.RefreshOnFocus();
                Assert.True(vm.Failed);
                Assert.Contains("invalid scope", vm.Message);
                Assert.Equal(["api", "ui"], vm.Settings.CommitMessageCustomScopes);
                Assert.Equal(["api", "ui"], sandbox.Storage.Read("settings.json", new Preferences()).CommitMessageCustomScopes);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));
    }
}
