using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed class HistoryTests
{
    [Fact]
    public async Task MissingSelectionAfterAmendKeepsLongHistoryPaged()
    {
        using var box = new Sandbox();
        await box.Init();
        var commits = Enumerable.Range(1, 150).Select(i =>
            $"commit refs/heads/main\ncommitter Test <test@example.invalid> {1500000000 + i} +0000\ndata 4\nstep\n\n");
        await box.Git.Execute(["fast-import", "--quiet"], input: string.Concat(commits));
        var old = (await box.Repo.Status()).Head;
        var first = (await box.Git.Run("rev-list", "--max-parents=0", "HEAD")).Trim();
        await box.Git.Run("commit", "--allow-empty", "--amend", "-m", "replacement");
        Assert.False(await box.Repo.IsInHistory(old));
        Assert.True(await box.Repo.IsInHistory(first));
        var vm = new MainViewModel(box.Storage);
        await vm.Start(box.Root);
        vm.Inspect(old);
        await WaitUntil(() => vm.Graph.Message != "Loading history…");
        Assert.Null(vm.Graph.SelectedCommit);
        Assert.Contains("no longer in history", vm.Graph.Message);
        Assert.True(vm.Graph.HasMore);
        Assert.Equal(100, vm.Graph.Commits.Count);
        vm.Graph.Show(ct => new Repository(box.Root, ct), first);
        await WaitUntil(() => vm.Graph.SelectedCommit != null);
        Assert.Equal(first, vm.Graph.SelectedCommit!.Commit.Info.Hash);
        Assert.Equal(150, vm.Graph.Commits.Count);
        vm.Close();
    }

    [Fact]
    public async Task MergeListsRefsAndComparesWithFirstParent()
    {
        using var box = new Sandbox();
        await box.Init();
        Assert.Empty(await box.Repo.History());
        box.Write("a.txt", "base\n");
        await box.Repo.Stage();
        await box.Repo.Commit("root", "", false);
        var root = (await box.Repo.Status()).Head;
        await box.Git.Run("tag", "--no-sign", "-a", "v1.0", "-m", "annotated");
        await box.Repo.Switch("topic,1", true);
        box.Write("[notes].txt", "selected file\n");
        box.Write("n.txt", "other file\n");
        await box.Repo.Stage();
        await box.Repo.Commit("topic", "", false);
        var side = (await box.Repo.Status()).Head;
        await box.Git.Run("update-ref", "refs/remotes/origin/topic", side);
        await box.Repo.Switch("main", false);
        box.Write("a.txt", "main\n");
        await box.Repo.Stage();
        await box.Repo.Commit("main line", "", false);
        var first = (await box.Repo.Status()).Head;
        await box.Git.Run("merge", "--no-ff", "topic,1", "-m", "Merge * abc123", "-m", "line 1\nline 2");
        var head = (await box.Repo.Status()).Head;
        box.Write("[notes].txt", "uncommitted\n");

        var history = await box.Repo.History();
        Assert.Equal(4, history.Length);
        Assert.Equal(head, history[0].Info.Hash);
        Assert.Equal([first, side], history[0].Parents);
        Assert.Equal("line 1\nline 2", history[0].Info.Body.Trim());
        Assert.Contains(new HistoryRef("HEAD → main", RefKind.Branch), history[0].Refs);
        var topic = history.Single(c => c.Info.Hash == side);
        Assert.Contains(new HistoryRef("topic,1", RefKind.Branch), topic.Refs);
        Assert.Contains(new HistoryRef("origin/topic", RefKind.Remote), topic.Refs);
        Assert.Contains(new HistoryRef("v1.0", RefKind.Tag), history[^1].Refs);

        var graph = new HistoryGraph();
        var rows = history.Select(graph.Add).ToArray();
        Assert.True(rows[0].IsMerge);
        Assert.Equal(2, rows[0].Edges.Length);
        Assert.NotEqual(rows[0].Edges[0].Color, rows[0].Edges[1].Color);
        Assert.True(rows[^1].Incoming);
        Assert.Empty(rows[^1].Edges);
        Assert.Equal(0, rows[^1].BottomWidth);

        var files = await box.Repo.CommitFiles(head);
        Assert.Equal(new[] { "[notes].txt", "n.txt" }, files.Select(f => f.Path));
        Assert.All(files, f => Assert.Equal('A', f.Code));
        var diff = await box.Repo.ShowCommit(head, "[notes].txt");
        Assert.Contains("+selected file", diff);
        Assert.DoesNotContain("other file", diff);
        Assert.DoesNotContain("uncommitted", diff);
        Assert.Equal('A', Assert.Single(await box.Repo.CommitFiles(root)).Code);
        Assert.Contains("+base", await box.Repo.ShowCommit(root, "a.txt"));
        await box.Git.Run("commit", "--allow-empty", "-m", "empty");
        Assert.Empty(await box.Repo.CommitFiles((await box.Repo.Status()).Head));
    }

    [Fact]
    public async Task GraphPagesKeepTracksAndRejectMovingBoundaries()
    {
        using var box = new Sandbox();
        await box.Init();
        var tree = (await box.Git.Run("write-tree")).Trim();
        var parent = (await box.Git.Run("commit-tree", tree, "-m", "root")).Trim();
        for (int i = 0; i < 101; i++)
            parent = (await box.Git.Run("commit-tree", tree, "-p", parent, "-m", $"commit {i}")).Trim();
        await box.Git.Run("update-ref", "refs/heads/main", parent);
        var graph = new HistoryViewModel();
        graph.Show(ct => new Repository(box.Root, ct));
        await WaitUntil(() => graph.HasMore && graph.DetailMessage == "No files changed in this commit");
        Assert.Equal(100, graph.Commits.Count);
        await graph.More();
        Assert.Equal(102, graph.Commits.Count);
        Assert.Equal(102, graph.Commits.Select(r => r.Commit.Info.Hash).Distinct().Count());
        Assert.False(graph.HasMore);
        Assert.True(graph.Commits[100].Incoming);
        Assert.Empty(graph.Commits[^1].Edges);
        var target = graph.Commits[^1].Commit.Info.Hash;
        graph.Close();
        graph.Show(ct => new Repository(box.Root, ct), target);
        await WaitUntil(() => graph.SelectedCommit?.Commit.Info.Hash == target);
        graph.Close();
        graph.Show(ct => new Repository(box.Root, ct));
        await WaitUntil(() => graph.HasMore);
        await box.Git.Run("commit", "--allow-empty", "-m", "new head");
        await graph.More();
        Assert.Contains("Refresh", graph.Message);
        Assert.Equal(100, graph.Commits.Count);
        graph.Close();
    }

    internal static async Task WaitUntil(Func<bool> ready)
    {
        for (int i = 0; i < 500 && !ready(); i++) await Task.Delay(10);
        Assert.True(ready());
    }
}
