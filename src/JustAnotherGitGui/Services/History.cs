using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

public interface IHistorySource
{
    Task<GraphCommit[]> History(int skip, int count);
    Task<bool> IsInHistory(string id);
    Task<Change[]> CommitFiles(string id);
    Task<string> ShowCommit(string id, string file, bool preview = false);
}

public sealed partial class Repository : IHistorySource
{
    public async Task<bool> IsInHistory(string id)
    {
        // An amended commit can still exist in the reflog but no longer appear in log --all.
        if (!IsCommitId(id) || (await git.Execute(["rev-parse", "--verify", "--quiet", id + "^{commit}"],
                differenceAllowed: true)).Length == 0) return false;
        return (await git.Run("rev-list", "--max-count=1", id, "--not", "--all", "--")).Length == 0;
    }

    public async Task<GraphCommit[]> History(int skip = 0, int count = 100)
    {
        var raw = await git.Run("log", "--all", "--topo-order", "--decorate=full", "--no-show-signature",
            "--no-notes", "-z", $"--skip={skip}", $"--max-count={count}",
            "--format=%H%x00%P%x00%s%x00%an%x00%as%x00%b%x00%D", "--");
        var fields = raw.Split('\0');
        if (fields.Length % 7 != 1 || fields[^1] != "") throw new FormatException("Unexpected history format.");
        var result = new List<GraphCommit>();
        for (int i = 0; i < fields.Length - 1; i += 7)
        {
            var info = new CommitInfo(fields[i], fields[i + 2], fields[i + 3], fields[i + 4], fields[i + 5]);
            var parents = fields[i + 1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var refs = fields[i + 6].Split(", ", StringSplitOptions.RemoveEmptyEntries).Select(ParseRef)
                .OrderBy(r => r.Kind).ToArray();
            result.Add(new(info, parents, refs));
        }
        return result.ToArray();
    }

    // Git ref names cannot contain spaces, so the comma-space separator is unambiguous.
    private static HistoryRef ParseRef(string value)
    {
        const string head = "HEAD -> refs/heads/";
        const string tag = "tag: refs/tags/";
        const string remote = "refs/remotes/";
        const string local = "refs/heads/";
        if (value.StartsWith(head, StringComparison.Ordinal)) return new("HEAD → " + value[head.Length..], RefKind.Branch);
        if (value.StartsWith(tag, StringComparison.Ordinal)) return new(value[tag.Length..], RefKind.Tag);
        if (value.StartsWith(remote, StringComparison.Ordinal)) return new(value[remote.Length..], RefKind.Remote);
        return new(value.StartsWith(local, StringComparison.Ordinal) ? value[local.Length..] : value, RefKind.Branch);
    }

    public async Task<Change[]> CommitFiles(string id)
    {
        var raw = await git.Run("diff-tree", "--root", "--diff-merges=first-parent", "--no-commit-id",
            "--no-renames", "-r", "-z", "--name-status", id, "--");
        var fields = raw.Split('\0');
        if (fields.Length % 2 != 1 || fields[^1] != "") throw new FormatException("Unexpected commit file list.");
        var files = new List<Change>();
        for (int i = 0; i < fields.Length - 1; i += 2)
        {
            if (fields[i].Length != 1 || fields[i + 1].Contains('\uFFFD'))
                throw new FormatException("Cannot decode commit file information safely.");
            files.Add(new(fields[i + 1], fields[i][0], false));
        }
        return files.ToArray();
    }

    public Task<string> ShowCommit(string id, string file, bool preview = false) =>
        TrackedPatch(["show", "--format=", "--patch", "--root", "--diff-merges=first-parent", "--no-renames",
            "--no-show-signature", "--no-notes", "--no-ext-diff", "--no-textconv", id], file, preview);
}
