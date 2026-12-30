using System.Text.Json;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.ViewModels;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class WorkspaceTests
{
    [Fact]
    public async Task LegacyTabsAndMetadataSurviveRestartWithoutRewritingOriginals()
    {
        using var first = new Sandbox();
        using var second = new Sandbox();
        await first.Init();
        await second.Init();
        var dir = Directory.CreateDirectory(Path.Combine(first.Folder, "config")).FullName;
        var legacy = new Dictionary<string, string>
        {
            ["session.json"] = JsonSerializer.Serialize(new { open_repos = new[] { first.Root, second.Root }, active_repo = first.Root }),
            ["settings.json"] = """{"commit_message_ruleset":"conventional_commits","commit_message_custom_scopes":["core","api"],"auto_refresh_on_focus":false}""",
            ["worktree-metadata.json"] = JsonSerializer.Serialize(new
            {
                repositories = new Dictionary<string, object>
                {
                    [first.Root] = new Dictionary<string, object>
                    {
                        ["main:"] = new { task = "main task", agent = "local", notes = "keep", base_commit = "old", started = 123, review = "approved", test = "passing" },
                        ["wt:feature"] = new { task = "other task" }
                    }
                }
            })
        };
        foreach (var (name, data) in legacy) File.WriteAllText(Path.Combine(dir, name), data);

        var vm = new MainViewModel(first.Storage);
        await vm.Start(null);
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal(new[] { first.Root, second.Root }, vm.Tabs.Select(t => t.Path));
        Assert.Equal(first.Root, vm.Root);
        Assert.True(vm.Conventional);
        Assert.False(vm.Settings.AutoRefreshOnFocus);
        Assert.Contains("fix(core): ", vm.Prefixes);
        Assert.Contains("feat(api): ", vm.Prefixes);
        var tree = Assert.Single(await first.Repo.Worktrees(first.Storage));
        Assert.Equal("main task", tree.Info.Task);
        Assert.Equal("local", tree.Info.Agent);
        Assert.Equal("old", tree.Info.BaseCommit);
        Assert.Equal(123, tree.Info.Started);
        Assert.Equal("approved", tree.Info.Review);
        Assert.Equal("passing", tree.Info.Test);
        tree.Info.Notes = "updated";
        first.Storage.SaveInfo(first.Root, tree.Key, tree.Info);
        await vm.SwitchTo(vm.Tabs[1]);
        vm.Configure(vm.Settings);
        vm.Save();

        var savedSettings = JsonElement.Parse(File.ReadAllText(Path.Combine(dir, "dotnet", "settings.json")));
        Assert.False(savedSettings.GetProperty("auto_refresh_on_focus").GetBoolean());
        Assert.False(savedSettings.TryGetProperty("conventional", out _));
        var savedSession = JsonElement.Parse(File.ReadAllText(Path.Combine(dir, "dotnet", "session.json")));
        Assert.Equal(second.Root, savedSession.GetProperty("active_repo").GetString());

        var restored = new MainViewModel(first.Storage);
        await restored.Start(null);
        Assert.False(restored.Failed, restored.Message);
        Assert.Equal(new[] { first.Root, second.Root }, restored.Tabs.Select(t => t.Path));
        Assert.Equal(second.Root, restored.Root);
        Assert.Equal(new[] { "core", "api" }, restored.Settings.CommitMessageCustomScopes);
        Assert.Equal("updated", first.Storage.Info(first.Root, "main:").Notes);
        Assert.Equal("other task", first.Storage.Info(first.Root, "wt:feature").Task);
        foreach (var (name, data) in legacy) Assert.Equal(data, File.ReadAllText(Path.Combine(dir, name)));
    }

    [Theory]
    [InlineData("settings.json", "{")]
    [InlineData("settings.json", "{\"commit_message_custom_scopes\":[null]}")]
    [InlineData("settings.json", "{\"commit_message_ruleset\":\"unsupported\"}")]
    [InlineData("settings.json", "{\"commit_message_custom_scopes\":null}")]
    [InlineData("session.json", "{")]
    [InlineData("session.json", "{\"open_repos\":[null]}")]
    [InlineData("session.json", "{\"open_repos\":null}")]
    public async Task MalformedConfigKeepsExplicitRepositoryUsable(string file, string data)
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        var dir = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "config", "dotnet")).FullName;
        var invalid = Path.Combine(dir, file);
        File.WriteAllText(invalid, data);
        var vm = new MainViewModel(sandbox.Storage);
        await vm.Start(sandbox.Root);
        Assert.True(vm.Failed);
        Assert.Contains(file, vm.Message);
        Assert.Equal(sandbox.Root, vm.Root);
        Assert.Equal("main", vm.Branch);
        if (file == "settings.json")
            Assert.Throws<InvalidDataException>(() => vm.Configure(new() { FileTreeView = false }));
        vm.Save();
        Assert.Equal(data, File.ReadAllText(invalid));
        File.WriteAllText(invalid, file == "session.json" ? """{"open_repos":[]}""" : "{}");
        var recovered = new MainViewModel(sandbox.Storage);
        await recovered.Start(sandbox.Root);
        Assert.False(recovered.Failed, recovered.Message);
        Assert.Equal(sandbox.Root, recovered.Root);
        recovered.Configure(new() { AutoRefreshOnFocus = false });
        Assert.False(recovered.Settings.AutoRefreshOnFocus);
    }

    [Fact]
    public async Task MissingLegacyFieldsUseDefaultsAndLeaveOriginalFilesIntact()
    {
        using var sandbox = new Sandbox();
        var dir = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "config")).FullName;
        var files = new[] { "settings.json", "session.json", "worktree-metadata.json" };
        foreach (var name in files) File.WriteAllText(Path.Combine(dir, name), "{}");
        var vm = new MainViewModel(sandbox.Storage);
        await vm.Start(null);
        Assert.False(vm.Failed, vm.Message);
        Assert.Empty(vm.Tabs);
        Assert.True(vm.Settings.AutoRefreshOnFocus);
        Assert.Empty(vm.Settings.CommitMessageCustomScopes);
        Assert.False(vm.Conventional);
        Assert.Empty(vm.Storage.Info(sandbox.Root, "main:").Task);
        vm.Save();
        vm.Configure(vm.Settings);
        foreach (var name in files) Assert.Equal("{}", File.ReadAllText(Path.Combine(dir, name)));
    }

    [Fact]
    public void InvalidMetadataCannotReplaceLegacyData()
    {
        using var sandbox = new Sandbox();
        var config = Directory.CreateDirectory(Path.Combine(sandbox.Folder, "config"));
        var file = Path.Combine(config.FullName, "worktree-metadata.json");
        const string broken = """{"repositories":{"example":{"main:":null}}}""";
        File.WriteAllText(file, broken);
        Assert.Throws<InvalidDataException>(() => sandbox.Storage.Info("example", "main:"));
        Assert.Throws<InvalidDataException>(() => sandbox.Storage.SaveInfo("example", "main:", new()));
        Assert.Equal(broken, File.ReadAllText(file));
        Assert.False(File.Exists(Path.Combine(config.FullName, "dotnet", "worktree-metadata.json")));
    }

    [Fact]
    public async Task SwitchKeepsDraftAndIndexSeparate()
    {
        using var first = new Sandbox();
        using var second = new Sandbox();
        await first.Init();
        await second.Init();
        first.Write("shared.txt", "first index\n");
        await first.Repo.Stage("shared.txt");
        first.Write("shared.txt", "first working tree\n");
        second.Write("shared.txt", "second\n");
        var vm = new MainViewModel(first.Storage);
        await vm.Start(first.Root);
        Assert.False(vm.Failed, vm.Message);
        Assert.Empty(vm.History);
        vm.Selected = Assert.Single(vm.Staged);
        vm.Summary = "initial";
        vm.Body = "original draft";
        vm.ExpandHistory();
        var original = Assert.Single(vm.Tabs);
        await vm.Run("Open", ct => vm.Open(second.Root, ct));
        Assert.False(vm.Failed, vm.Message);
        Assert.False(vm.FullHistory);
        Assert.Equal("", vm.Summary);
        Assert.Empty(vm.Staged);
        await WaitForPreview(vm, "second");
        vm.Summary = "other draft";
        await vm.SwitchTo(original);
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal("initial", vm.Summary);
        Assert.Equal("original draft", vm.Body);
        Assert.Equal(Assert.Single(vm.Staged), vm.Selected);
        await WaitForPreview(vm, "first index");
        Assert.DoesNotContain(vm.Rows, r => r.Right.Contains("second"));
        await vm.Commit();
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal("first index\n", await first.Git.Run("show", "HEAD:shared.txt"));
        Assert.Equal("first working tree\n", File.ReadAllText(Path.Combine(first.Root, "shared.txt")));
        Assert.Equal("original draft", Assert.Single(vm.History).Body.Trim());
        await vm.SwitchTo(vm.Tabs.Last());
        Assert.Equal("other draft", vm.Summary);
        Assert.Empty(vm.History);
        Assert.Equal("(initial)", (await second.Repo.Status()).Head);
    }

    private static async Task WaitForPreview(MainViewModel vm, string text)
    {
        for (int i = 0; i < 200 && !vm.Rows.Any(r => r.Right.Contains(text)); i++) await Task.Delay(10);
        Assert.Contains(vm.Rows, r => r.Right.Contains(text));
    }

    [Fact]
    public async Task FilteredStageAndFailedCommitPreserveWork()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("src/a", "a");
        box.Write("src/b", "b");
        box.Write("other", "other");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Filter = "src/";
        Assert.Equal(2, vm.Pending.Length);
        await vm.Toggle(vm.Pending);
        Assert.Equal(2, vm.Staged.Length);
        vm.Filter = "missing";
        Assert.Null(vm.Selected);
        Assert.Empty(vm.Rows);
        vm.Filter = "";
        Assert.Equal("other", Assert.Single(vm.Pending).Path);
        vm.Configure(new Preferences { CommitMessageRuleset = "conventional_commits" });
        vm.Summary = "invalid";
        vm.Body = "keep";
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Equal("keep", vm.Body);
        Assert.Equal("invalid", vm.Summary);
        Assert.Equal(2, vm.Staged.Length);
        await vm.Toggle(vm.Staged);
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal(3, vm.Pending.Length);
        Assert.False(vm.CanCommit);
    }

    [Fact]
    public async Task CommitWarningProtectsTheFirstCommitAndRetainsDraftAfterRejection()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("file", "first version");
        await box.Repo.Stage();
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Configure(new() { WarnBeforeMainCommit = true, CommitMessageRuleset = "conventional_commits" });
        vm.ConfirmMainCommit = _ => Task.FromResult<(bool, string?)>((true, "feature/initial"));
        vm.Summary = "invalid";
        vm.Body = "draft";
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Equal("main", vm.Branch);
        Assert.Empty(await box.Repo.Branches());

        var hook = box.Write(".git/hooks/pre-commit", "#!/bin/sh\necho 'rejected' >&2\nexit 1\n");
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(hook, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        vm.Summary = "feat: start work";
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Contains("rejected", vm.Message);
        Assert.Equal("feature/initial", vm.Branch);
        Assert.Equal("(initial)", vm.State.Head);
        Assert.Equal("file", Assert.Single(vm.Staged).Path);
        Assert.Equal("feat: start work", vm.Summary);
        Assert.Equal("draft", vm.Body);

        File.Delete(hook);
        await vm.Commit();
        Assert.False(vm.Failed, vm.Message);
        Assert.Equal("feature/initial", Assert.Single(await box.Repo.Branches()));
        Assert.Equal("first version", await box.Git.Run("show", "HEAD:file"));
        Assert.Empty(vm.Summary);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CommitWarningStopsWhenBranchOrStagedContentsChange(bool switchBranch)
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        box.Write("file", "staged");
        await box.Repo.Stage();
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Configure(new() { WarnBeforeMainCommit = true });
        var head = vm.State.Head;
        vm.Summary = "keep";
        vm.ConfirmMainCommit = async _ =>
        {
            if (switchBranch) await box.Git.Run("switch", "-c", "external");
            else
            {
                box.Write("file", "staged again");
                await box.Repo.Stage();
            }
            return (true, switchBranch ? null : "topic");
        };
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Contains(switchBranch ? "workspace changed" : "index changed", vm.Message);
        Assert.Equal(switchBranch ? "external" : "main", vm.Branch);
        Assert.Equal(head, vm.State.Head);
        Assert.DoesNotContain("topic", await box.Repo.Branches());
        Assert.Equal("keep", vm.Summary);
        Assert.Equal(switchBranch ? "staged" : "staged again", await box.Git.Run("show", ":file"));
    }

    [Fact]
    public async Task ExternalCheckoutCannotBypassTheCommitWarning()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        await box.Git.Run("switch", "-c", "feature");
        box.Write("file", "staged");
        await box.Repo.Stage();
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Configure(new() { WarnBeforeMainCommit = true });
        var head = vm.State.Head;
        vm.Summary = "keep";

        await box.Git.Run("switch", "main");
        Assert.Equal("feature", vm.Branch);
        await vm.Commit();
        Assert.True(vm.Failed);
        Assert.Contains("active branch changed", vm.Message);
        Assert.Equal("main", vm.Branch);
        Assert.Equal(head, vm.State.Head);
        Assert.Equal("keep", vm.Summary);
        Assert.Single(vm.Staged);
    }

    [Fact]
    public async Task HistoryPagesStayOnOriginalHead()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "first · abc123", "-m", "line 1\nline 2");
        await box.Git.Run("commit", "--allow-empty", "-m", "second");
        var head = (await box.Repo.Status()).Head;
        var latest = Assert.Single(await box.Repo.ReadHistory(head, 0, 1));
        Assert.Equal("second", latest.Summary);
        Assert.Equal(head, latest.Hash);
        await box.Git.Run("commit", "--allow-empty", "-m", "third");
        var previous = Assert.Single(await box.Repo.ReadHistory(head, 1, 1));
        Assert.Equal("first · abc123", previous.Summary);
        Assert.Equal("line 1\nline 2", previous.Body.Trim());
        Assert.Equal("Integration Test", previous.Author);
        Assert.Empty(await box.Repo.ReadHistory(head, 2, 1));
    }

    [Fact]
    public void StatusPreservesLiteralPathsAndRejectsBrokenRecords()
    {
        const string path = " folder/with  spaces\tand\nlines ";
        var status = Snapshot.Parse($"# branch.head main\0# branch.ab +1 -2\0" +
            $"1 MM N... 100644 100644 100644 a b {path}\0" +
            $"u UU N... 100644 100644 100644 100644 a b c {path}\0? {path}\0");
        Assert.Equal("main", status.Branch);
        Assert.Equal("+1 -2", status.Tracking);
        Assert.Equal(new[] { new Change(path, 'M', true), new Change(path, 'M', false),
            new Change(path, 'U', false), new Change(path, '?', false) }, status.Changes);
        Assert.Equal(["Modified", "Modified", "Conflict", "New"], status.Changes.Select(c => c.Status));
        Assert.Equal(["M", "M", "U", "A"], status.Changes.Select(c => c.DisplayCode));
        Assert.Equal('?', status.Changes[^1].Code);
        Assert.Throws<FormatException>(() => Snapshot.Parse("1 M. truncated\0"));
        Assert.Throws<FormatException>(() => Snapshot.Parse("? undecodable\uFFFD\0"));
    }

    [Fact]
    public async Task StatusRefreshHandlesMatchingChunksNewPathsAndShorterOutput()
    {
        using var box = new Sandbox();
        await box.Init();
        for (int i = 0; i < 900; i++) box.Write($"file {i:D4} - åäö.txt", "a");
        var first = await box.Repo.Status();
        var same = await box.Repo.Status(first);
        Assert.Same(first.Changes, same.Changes);

        var inserted = box.Write("0 - inserted.txt", "a");
        var shifted = await box.Repo.Status(same);
        Assert.Equal(901, shifted.Changes.Count);
        Assert.Same(first.Changes[^1], shifted.Changes[^1]);
        File.Delete(inserted);
        var restored = await box.Repo.Status(shifted);
        Assert.Same(first.Changes[0], restored.Changes[0]);
        Assert.Equal(first.Changes, restored.Changes);

        var last = box.Write("z - appended.txt", "b");
        var longer = await box.Repo.Status(restored);
        Assert.Equal(901, longer.Changes.Count);
        Assert.Equal("z - appended.txt", longer.Changes[^1].Path);
        File.Delete(last);
        var shorter = await box.Repo.Status(longer);
        Assert.Equal(first.Changes, shorter.Changes);

        await box.Repo.Stage("file 0288 - åäö.txt");
        var changed = await box.Repo.Status(shorter);
        Assert.Equal((await box.Repo.Status()).Changes, changed.Changes);
        Assert.Equal("file 0288 - åäö.txt", Assert.Single(changed.Changes, c => c.Staged).Path);
        Assert.All(first.Changes, c => Assert.False(c.Staged));
    }

    [Fact]
    public async Task InvalidStatusStopsGitEvenWhenTheRemainingOutputExceedsThePipe()
    {
        using var box = new Sandbox();
        await box.Init();
        var invalid = box.Write("000-unsafe-\uFFFD.txt", "bad name");
        var suffix = new string('x', 150);
        for (int i = 0; i < 800; i++) box.Write($"file-{i:D4}-{suffix}", "a");
        await Assert.ThrowsAsync<FormatException>(() => box.Repo.Status().WaitAsync(TimeSpan.FromSeconds(10)));
        File.Delete(invalid);
        Assert.Equal(800, (await box.Repo.Status()).Changes.Count);
    }

    [Fact]
    public async Task IdenticalStatusStillChecksPendingMerge()
    {
        using var box = new Sandbox();
        await box.Init();
        await box.Git.Run("commit", "--allow-empty", "-m", "base");
        var clean = await box.Repo.Status();
        var marker = Path.Combine(box.Root, ".git", "MERGE_HEAD");
        File.WriteAllText(marker, clean.Head + "\n");
        var pending = await box.Repo.Status(clean);
        Assert.Same(clean.Changes, pending.Changes);
        Assert.True(pending.MergeInProgress);
        File.Delete(marker);
        Assert.False((await box.Repo.Status(pending)).MergeInProgress);
    }

    [Fact]
    public async Task FilterReusesListsAndRefreshesHiddenFiles()
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("visible", "one");
        box.Write("hidden", "two");
        await box.Repo.Stage("hidden");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Summary = "test";
        var staged = vm.Staged;
        vm.Filter = "VIS";
        var visible = vm.Pending;
        vm.Filter = "VISI";
        Assert.Same(visible, vm.Pending);
        box.Write("visible", "updated");
        await vm.Reload();
        Assert.Same(visible, vm.Pending);
        Assert.Contains(vm.Rows, row => row.Right == "+updated");
        var rows = vm.Rows;
        await vm.Reload();
        Assert.Same(rows, vm.Rows);
        box.Write("visible", "changed again");
        await vm.Reload();
        Assert.Contains(vm.Rows, row => row.Right == "+changed again");
        Assert.Empty(vm.Staged);
        Assert.Equal("1 changed  ·  1 staged", vm.Status);
        Assert.True(vm.CanCommit);
        vm.Filter = "";
        Assert.Same(staged, vm.Staged);
        vm.Filter = "vis";
        await box.Repo.Unstage("hidden");
        await vm.Reload();
        Assert.False(vm.CanCommit);
        Assert.Single(vm.Pending);
        vm.Filter = "";
        Assert.Empty(vm.Staged);
        Assert.Equal(2, vm.Pending.Length);
    }

    [Fact]
    public void SplitPreviewPairsAcrossTheLimitAndKeepsLineNumbers()
    {
        var patch = "diff --git a/a b/a\n@@ -1,12000 +10,2 @@\n" +
            string.Concat(Enumerable.Repeat("-old\n", 12000)) + "+first\n+second\n";
        var (rows, notice) = PatchRow.Preview(patch, true);
        Assert.NotEmpty(notice);
        Assert.Equal(12000, rows.Length);
        Assert.Equal(new PatchRow("-old", "+first", "1", "10", true, true, false), rows[1]);
        Assert.Equal(new PatchRow("-old", "+second", "2", "11", true, true, false), rows[2]);
        Assert.Equal(new PatchRow("-old", "", "11999", "", true, false, false), rows[^1]);
        var unified = PatchRow.Preview(patch, false);
        Assert.NotEmpty(unified.Notice);
        Assert.DoesNotContain(unified.Rows, r => r.Added);
    }

    [Fact]
    public async Task BoundedPreviewsMatchFullGitOutputAcrossLongDeletionAndAdditionRuns()
    {
        using var box = new Sandbox();
        await box.Init();
        const string file = "large.txt";
        box.Write(file, string.Concat(Enumerable.Repeat("before\r\n", 25000)));
        await box.Repo.Stage();
        await box.Repo.Commit("original", "", false);
        box.Write(file, string.Concat(Enumerable.Range(1, 25000).Select(i => $"ändring {i}\r\n")));
        var change = Assert.Single((await box.Repo.Status()).Changes);
        var full = await box.Repo.Diff(change);
        Assert.Contains("+ändring 25000", full);

        void Check(string preview)
        {
            Assert.DoesNotContain("+ändring 25000", preview);
            foreach (var split in new[] { true, false })
            {
                var expected = PatchRow.Preview(full, split);
                var actual = PatchRow.Preview(preview, split);
                Assert.Equal(expected.Notice, actual.Notice);
                Assert.Equal(expected.Rows, actual.Rows);
            }
        }

        Check(await box.Repo.Diff(change, preview: true));
        await box.Repo.Stage();
        Check(await box.Repo.Diff(Assert.Single((await box.Repo.Status()).Changes), preview: true));
        await box.Repo.Commit("replace", "", false);
        Check(await box.Repo.ShowCommit("HEAD", file, preview: true));
        Assert.Contains("+ändring 25000", await box.Repo.ShowCommit("HEAD", file));
    }

    [Theory]
    [InlineData(11999, false)]
    [InlineData(12000, true)]
    public async Task UntrackedPreviewCountsTheHunkHeaderAtTheLimit(int lines, bool truncated)
    {
        using var box = new Sandbox();
        await box.Init();
        box.Write("new.txt", string.Concat(Enumerable.Repeat("addition\n", lines)));
        var file = Assert.Single((await box.Repo.Status()).Changes);
        var patch = await box.Repo.Diff(file, preview: true);
        var (rows, notice) = PatchRow.Preview(patch, true);
        Assert.Equal(12000, rows.Length);
        Assert.Equal(truncated, notice.Length > 0);
        Assert.Equal("11999", rows[^1].New);
    }

    [Fact]
    public void ExtraAdditionsAndContextKeepTheirColumnsInBothModes()
    {
        const string patch = "@@ -7,2 +9,3 @@\r\n-old\r\n+one\r\n+two\r\n context";
        var split = PatchRow.Parse(patch, true).ToArray();
        Assert.Equal(new PatchRow("", "+two", "", "10", false, true, false), split[2]);
        Assert.Equal(new PatchRow(" context", " context", "8", "11", false, false, false), split[3]);
        var unified = PatchRow.Parse(patch, false).ToArray();
        Assert.Equal(new PatchRow("+two", "", "", "10", false, true, false), unified[3]);
        Assert.Equal(new PatchRow(" context", "", "8", "11", false, false, false), unified[4]);
    }

    [Fact]
    public async Task LongPatchAndMissingFolder()
    {
        using var box = new Sandbox();
        await box.Init();
        var name = new string('a', 100) + ".cs";
        box.Write(name, string.Concat(Enumerable.Repeat("public class Example {}\n", 13000)));
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        await WaitForPreview(vm, "Example");
        Assert.Equal(12000, vm.Rows.Length);
        Assert.True(vm.HasPreviewNotice);
        await vm.Run("Open", ct => vm.Open(Path.Combine(box.Folder, "missing"), ct));
        Assert.True(vm.Failed);
        Assert.Equal(box.Root, vm.Root);
        Assert.Equal(name, vm.Selected?.Name);
        Assert.Single(vm.Tabs);
    }

    [Fact]
    public async Task MultipleHunksAndBinaryFiles()
    {
        using var box = new Sandbox();
        await box.Init();
        var lines = Enumerable.Range(1, 50).Select(n => $"line {n}").ToArray();
        box.Write("file", string.Join('\n', lines) + "\n");
        await box.Repo.Stage();
        await box.Repo.Commit("initial", "", false);
        lines[2] = "first edit";
        lines[45] = "second edit";
        box.Write("file", string.Join('\n', lines) + "\n");
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        await WaitForPreview(vm, "second edit");
        Assert.Equal(2, vm.Rows.Count(r => r.Header));
        Assert.Equal("46", vm.Rows.Single(r => r.Right.Contains("second edit")).New);
        Assert.Equal("+2", vm.Added);
        Assert.Equal("−2", vm.Removed);
        vm.Split = false;
        Assert.Contains(vm.Rows, r => r.Left == "+first edit");
        File.WriteAllBytes(Path.Combine(box.Root, "file"), [0, 1, 2]);
        await vm.Reload();
        Assert.Contains(vm.Rows, r => r.Left.Contains("Binary files"));
    }
}
