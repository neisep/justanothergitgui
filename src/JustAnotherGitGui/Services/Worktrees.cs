using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

public sealed record Checkout(string Path, string Root, string Key, string Branch, string State, WorktreeInfo Info)
{
    public override string ToString() => $"{Branch}   ·   {State}   {Info.Agent}   {Info.Task}   {Path}";
}

public sealed partial class Repository
{
    public async Task<List<Checkout>> Worktrees(Storage storage)
    {
        var paths = (await git.Run("worktree", "list", "--porcelain", "-z"))
            .Split('\0').Where(s => s.StartsWith("worktree ")).Select(s => Path.GetFullPath(s[9..])).ToList();
        var trees = new List<Checkout>();
        foreach (var dir in paths)
        {
            var repo = new Repository(dir, token);
            string key;
            Models.Snapshot status;
            try
            {
                key = dir == paths[0] ? "main:" : "wt:" + Path.GetFileName((await repo.git.Run("rev-parse", "--absolute-git-dir")).TrimEnd());
                status = await repo.Status();
            }
            catch (InvalidOperationException error)
            {
                trees.Add(new(dir, paths[0], "", "Unavailable", error.Message, new()));
                continue;
            }
            var count = status.Changes.Select(x => x.Path).Distinct().Count();
            trees.Add(new(dir, paths[0], key, status.Branch, count == 0 ? "Clean" : $"{count} changed",
                storage.Info(paths[0], key)));
        }
        return trees;
    }

    public async Task AddWorktree(string directory, string branch, Storage storage)
    {
        var head = (await git.Run("rev-parse", "HEAD")).Trim();
        await git.Run("worktree", "add", "-b", branch, "--", directory, head);
        var tree = (await Worktrees(storage)).Single(t => t.Branch == branch);
        storage.SaveInfo(tree.Root, tree.Key, new() { BaseCommit = head, Started = DateTimeOffset.UtcNow.ToUnixTimeSeconds() });
    }

    public async Task RemoveWorktree(Checkout tree, Storage storage)
    {
        if (!tree.Key.StartsWith("wt:") || tree.Path == Root)
            throw new InvalidOperationException("Select an inactive linked worktree.");
        await git.Run("worktree", "remove", "--", tree.Path);
        storage.SaveInfo(tree.Root, tree.Key, null);
    }

    public async Task<string> ReviewBase(Checkout tree)
    {
        if (System.Text.RegularExpressions.Regex.IsMatch(tree.Info.BaseCommit, "^[a-f0-9]{40,64}$"))
        {
            try { return (await git.Run("rev-parse", "--verify", tree.Info.BaseCommit + "^{commit}")).Trim(); }
            catch (InvalidOperationException) { /* Rewritten history, use the fork point. */ }
        }
        var main = (await new GitCli(tree.Root, token).Run("rev-parse", "HEAD")).Trim();
        return (await git.Run("merge-base", "HEAD", main)).Trim();
    }

    public async Task<string[]> ReviewFiles(string start)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(start, "^[a-f0-9]{40,64}$"))
            throw new ArgumentException("Invalid base commit.");
        var tracked = await git.Run("diff", "--no-renames", "--name-only", "-z", start, "--");
        var added = await git.Run("ls-files", "-o", "--exclude-standard", "-z");
        return (tracked + added).Split('\0', StringSplitOptions.RemoveEmptyEntries);
    }

    public async Task<string> ReviewDiff(string start, string file)
    {
        if ((await Status()).Changes.Any(c => c.Path == file && c.Code == '?'))
            return await Diff(new(file, '?', false));
        return await git.Run("diff", "--no-ext-diff", "--no-textconv", start, "--", file);
    }
}
