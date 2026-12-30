using System.Text.RegularExpressions;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

public sealed record Checkout(string Path, string Root, string Key, string Branch, string Head, WorktreeInfo Info)
{
    internal string AdminDirectory { get; init; } = "";
    public bool IsDetached { get; init; }
    public bool OperationInProgress { get; init; }
    public bool Current { get; init; }
    public bool Missing { get; init; }
    public string? Error { get; init; }
    public string? LockReason { get; init; }
    public bool Ignored { get; init; }
    public int Staged { get; init; }
    public int Modified { get; init; }
    public int Untracked { get; init; }
    public bool Main => Key == "main:";
    public bool Dirty => Staged + Modified + Untracked > 0;
    public string State
    {
        get
        {
            if (Error != null) return Error;
            if (OperationInProgress && !Dirty) return "Git operation in progress";
            if (Missing) return "Missing";
            if (!Dirty) return "Clean";
            var counts = new List<string>();
            if (Staged > 0) counts.Add($"{Staged} staged");
            if (Modified > 0) counts.Add($"{Modified} modified");
            if (Untracked > 0) counts.Add($"{Untracked} untracked");
            return string.Join(" · ", counts);
        }
    }

    public string? RemovalBlocker => Main ? "The main worktree cannot be removed."
        : Current ? "Switch to another checkout and close this tab before removal."
        : LockReason != null ? "Worktree locked" + (LockReason.Length == 0 ? "." : " · " + LockReason)
        : Error != null ? Error
        : OperationInProgress ? "Finish or abort the Git operation before removal."
        : Missing && Dirty ? "Restore the missing worktree and save its staged changes before removal."
        : Dirty ? "Commit or discard uncommitted changes before removal."
        : Ignored ? "Move or delete ignored files before removal."
        : null;

    internal static StringComparison PathComparison => OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    public bool Matches(string path) => Path.Equals(path, PathComparison);
}

public sealed partial class Repository
{
    public async Task<List<Checkout>> Worktrees(Storage storage)
    {
        var entries = (await git.Run("worktree", "list", "--porcelain", "-z"))
            .Split("\0\0", StringSplitOptions.RemoveEmptyEntries);
        var common = Path.GetFullPath((await git.Run("rev-parse", "--path-format=absolute", "--git-common-dir")).TrimEnd('\r', '\n'));
        var (active, _) = await Locate(git, true);
        var root = Path.GetFullPath(entries[0]["worktree ".Length..entries[0].IndexOf('\0')]);
        var metadata = storage.WorktreeEntries(root);
        var trees = new List<Checkout>();
        foreach (var entry in entries)
        {
            var fields = entry.Split('\0');
            if (fields.Contains("bare")) continue;
            var path = Path.GetFullPath(fields[0]["worktree ".Length..]);
            var branch = fields.FirstOrDefault(s => s.StartsWith("branch refs/heads/", StringComparison.Ordinal));
            var head = fields.FirstOrDefault(s => s.StartsWith("HEAD ", StringComparison.Ordinal))?[5..] ?? "";
            var locked = fields.FirstOrDefault(s => s == "locked" || s.StartsWith("locked ", StringComparison.Ordinal));
            var item = new Checkout(path, root, "", branch?["branch refs/heads/".Length..] ?? "(detached)", head, new())
            {
                IsDetached = branch == null,
                Current = path.Equals(active, Checkout.PathComparison),
                LockReason = locked?.Substring("locked".Length).Trim()
            };
            try
            {
                if (path.Contains('\uFFFD') || new DirectoryInfo(path).LinkTarget != null)
                    throw new InvalidOperationException("The worktree path cannot be verified.");
                var other = new GitCli(path, token, requireRoot: true);
                var missing = !Path.Exists(path);
                var main = item.Matches(root);
                var admin = !missing ? await CheckoutDirectory(other, common, main)
                    : main ? common : MissingWorktreeDirectory(common, path);
                var key = main ? "main:" : "wt:" + Path.GetFileName(admin);
                item = item with
                {
                    Key = key, Missing = missing, AdminDirectory = admin,
                    OperationInProgress = HasPendingOperation(admin),
                    Info = metadata.GetValueOrDefault(key)?.Normalized() ?? new()
                };
                if (missing && !main) item = item with { Staged = await CountStagedPaths(admin) };
                if (!missing)
                {
                    // Git can remove ignored files even without --force. Keep these checkouts protected too.
                    var status = (await other.Run("status", "--porcelain=v1", "--no-renames", "-z", "-uall",
                        "--ignored=matching", "--ignore-submodules=none")).Split('\0', StringSplitOptions.RemoveEmptyEntries);
                    item = item with
                    {
                        Staged = status.Count(s => s[0] is not ('?' or '!' or ' ')),
                        Modified = status.Count(s => s[1] is not ('?' or '!' or ' ')),
                        Untracked = status.Count(s => s[0] == '?'),
                        Ignored = status.Any(s => s[0] == '!')
                    };
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException)
            {
                item = item with { Error = ex.Message };
            }
            trees.Add(item);
        }
        return trees;
    }

    private static async Task<string> CheckoutDirectory(GitCli other, string common, bool main)
    {
        var (_, admin) = await Locate(other, true);
        var matches = main ? admin.Equals(common, Checkout.PathComparison)
            : string.Equals(Path.GetDirectoryName(admin), Path.Combine(common, "worktrees"), Checkout.PathComparison)
                && PointsToCheckout(admin, other.DirectoryPath);
        if (!matches)
            throw new InvalidOperationException("This folder no longer matches the registered worktree.");
        return admin;
    }

    // A symlink in a parent folder can lead to another linked checkout of the same repository.
    private static bool PointsToCheckout(string admin, string path)
    {
        var file = Path.Combine(admin, "gitdir");
        if (new DirectoryInfo(admin).LinkTarget != null || !File.Exists(file)) return false;
        var target = Path.GetFullPath(File.ReadAllText(file).TrimEnd('\r', '\n'), admin);
        return target.Equals(Path.Combine(path, ".git"), Checkout.PathComparison);
    }

    private static string MissingWorktreeDirectory(string common, string path) =>
        Directory.EnumerateDirectories(Path.Combine(common, "worktrees")).SingleOrDefault(dir => PointsToCheckout(dir, path))
        ?? throw new InvalidOperationException("Could not verify the missing worktree.");

    // Operations and autostashes are stored per checkout even if the working directory is gone.
    private static bool HasPendingOperation(string admin) =>
        Directory.EnumerateFileSystemEntries(admin).Any(entry => Path.GetFileName(entry) is
            "MERGE_HEAD" or "MERGE_AUTOSTASH" or "CHERRY_PICK_HEAD" or "REVERT_HEAD" or "REBASE_HEAD"
            or "rebase-apply" or "rebase-merge" or "sequencer" or "BISECT_START" or "index.lock" or "HEAD.lock");

    // A missing checkout can still hold the only copy of a staged file in its own index.
    private async Task<int> CountStagedPaths(string admin) =>
        (await git.Run("--no-replace-objects", "--git-dir=" + admin, "diff", "--cached", "--name-only", "-z",
            "--no-ext-diff", "--no-textconv", "--no-renames", "--ignore-submodules=none", "--")).AsSpan().Count('\0');

    public async Task<Checkout> AddWorktree(string directory, string branch, Storage storage, string? baseBranch = null)
    {
        if (string.IsNullOrWhiteSpace(branch) || (await git.Run("check-ref-format", "--branch", branch)).TrimEnd('\r', '\n') != branch)
            throw new ArgumentException("Enter a valid local branch name.");
        if (!Path.IsPathFullyQualified(directory) || new DirectoryInfo(directory).LinkTarget != null ||
            File.Exists(directory) || Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any())
            throw new InvalidOperationException("Choose a new or empty worktree folder.");
        directory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
        if (directory.Split(Path.DirectorySeparatorChar).Contains(".git", StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("Choose a worktree folder outside .git.");
        var trees = await Worktrees(storage);
        var name = Path.GetFileName(directory);
        if (trees.Any(t => !t.Main && (t.Key == "wt:" + name || Path.GetFileName(t.Path) == name)))
            throw new InvalidOperationException("A linked worktree with this name already exists.");
        if (trees.Any(t => !t.IsDetached && t.Branch == branch))
            throw new InvalidOperationException($"Branch '{branch}' is already checked out.");

        var branches = await Branches();
        var existing = branches.Contains(branch);
        if (!existing && baseBranch != null && !branches.Contains(baseBranch))
            throw new InvalidOperationException("Select an existing local base branch.");
        var source = existing ? "refs/heads/" + branch : baseBranch == null ? "HEAD" : "refs/heads/" + baseBranch;
        var head = (await git.Execute(["rev-parse", "--verify", "--quiet", source + "^{commit}"], differenceAllowed: true)).Trim();
        if (head.Length == 0) throw new InvalidOperationException("Create a commit before adding a worktree.");
        if (existing) await git.Run("worktree", "add", "--no-guess-remote", "--", directory, branch);
        else await git.Run("worktree", "add", "--no-track", "-b", branch, "--", directory, head);

        var tree = (await Worktrees(storage)).SingleOrDefault(t => !t.IsDetached && t.Branch == branch);
        if (tree == null || tree.Error != null || tree.Head != head)
            throw new InvalidOperationException("Worktree created, but the checkout changed. Review it before recording a base.");
        var info = new WorktreeInfo { BaseCommit = head, Started = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
        SaveCheckoutMetadata(storage, tree, info);
        return tree with { Info = info };
    }

    public async Task SaveWorktreeInfo(Checkout tree, Storage storage, WorktreeInfo? info)
    {
        // The user may have moved or replaced the checkout while the edit dialog was open.
        var current = (await Worktrees(storage)).SingleOrDefault(t => t.Matches(tree.Path));
        if (current == null || current.Key.Length == 0 || current.Key != tree.Key ||
            current.Root != tree.Root || current.AdminDirectory != tree.AdminDirectory)
            throw new InvalidOperationException("The worktree changed. Check it again before saving.");
        storage.SaveInfo(tree.Root, tree.Key, info, tree.Info);
    }

    public async Task RemoveWorktree(Checkout tree, Storage storage)
    {
        if (tree.RemovalBlocker != null) throw new InvalidOperationException(tree.RemovalBlocker);
        var current = (await Worktrees(storage)).SingleOrDefault(t => t.Matches(tree.Path));
        if (current?.RemovalBlocker != null) throw new InvalidOperationException(current.RemovalBlocker);
        if (current != tree || !tree.Key.StartsWith("wt:", StringComparison.Ordinal))
            throw new InvalidOperationException("The worktree changed. Check it again before removal.");
        if (tree.IsDetached &&
            (await git.Run("--no-replace-objects", "for-each-ref", "--count=1", "--contains=" + tree.Head, "refs/heads", "refs/tags")).Length == 0)
            throw new InvalidOperationException("Keep the detached commit on a branch before removal.");

        var index = await git.Run("--git-dir=" + tree.AdminDirectory, "ls-files", "-v", "-z").ConfigureAwait(false);
        var tracked = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in index.Split('\0', StringSplitOptions.RemoveEmptyEntries))
        {
            // Lowercase and S flags hide modifications from status.
            if (!entry.StartsWith("H ", StringComparison.Ordinal))
                throw new InvalidOperationException("This worktree has paths excluded from Git status. Check them before removal.");
            tracked.Add(entry[2..]);
        }
        if (!tree.Missing) CheckWorktreeFiles(tree.Path, tracked);
        if (await CountStagedPaths(tree.AdminDirectory) != 0 || HasPendingOperation(tree.AdminDirectory)
            || tree.Missing == Path.Exists(tree.Path) || !PointsToCheckout(tree.AdminDirectory, tree.Path))
            throw new InvalidOperationException("The worktree changed. Check it again before removal.");
        await git.Run("worktree", "remove", "--", tree.Path);
        SaveCheckoutMetadata(storage, tree, null);
    }

    // Status can omit nested .git directories and case variants hidden by core.ignorecase.
    // Compare physical files with the index exactly, without traversing links or junctions.
    private void CheckWorktreeFiles(string root, HashSet<string> tracked)
    {
        var folders = new Stack<DirectoryInfo>();
        folders.Push(new DirectoryInfo(root));
        while (folders.TryPop(out var folder))
        {
            foreach (var entry in folder.EnumerateFileSystemInfos())
            {
                token.ThrowIfCancellationRequested();
                var link = entry.Attributes.HasFlag(FileAttributes.ReparsePoint);
                var path = Path.GetRelativePath(root, entry.FullName).Replace(Path.DirectorySeparatorChar, '/');
                if (entry.Name.Equals(".git", Checkout.PathComparison))
                {
                    if (path == ".git" && entry is FileInfo && !link) continue;
                    throw new InvalidOperationException("Move the nested Git repository before removing this worktree.");
                }
                if (entry is DirectoryInfo subdirectory && !link) folders.Push(subdirectory);
                else if (!tracked.Remove(path))
                    throw new InvalidOperationException($"Move or delete the untracked file '{path}' before removal.");
            }
        }
        if (tracked.Count != 0)
            throw new InvalidOperationException("The worktree files do not match the index. Check them before removal.");
    }

    // Git has already succeeded. Never undo a checkout just because the separate metadata write failed.
    private static void SaveCheckoutMetadata(Storage storage, Checkout tree, WorktreeInfo? created)
    {
        try { storage.SaveInfo(tree.Root, tree.Key, created, created == null ? tree.Info : new()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException)
        {
            var result = created == null ? "removed" : "created";
            throw new InvalidOperationException($"Worktree {result}, but its metadata could not be updated. {ex.Message}", ex);
        }
    }

    private static bool IsCommitId(string value) => Regex.IsMatch(value, @"\A[a-f0-9]{40}(?:[a-f0-9]{24})?\z");

    public async Task<string> ReviewBase(Checkout tree)
    {
        if (IsCommitId(tree.Info.BaseCommit))
        {
            var recorded = await git.Execute(["rev-parse", "--verify", "--quiet", tree.Info.BaseCommit + "^{commit}"],
                differenceAllowed: true);
            if (recorded.Length > 0) return recorded.Trim();
        }
        var main = (await new GitCli(tree.Root, token, requireRoot: true).Execute(
            ["rev-parse", "--verify", "--quiet", "HEAD"], differenceAllowed: true)).Trim();
        if (main.Length == 0 || tree.Head.All(c => c == '0'))
            throw new InvalidOperationException("Create a commit before reviewing this worktree.");
        var fork = (await git.Execute(["merge-base", "HEAD", main], differenceAllowed: true)).Trim();
        if (fork.Length == 0) throw new InvalidOperationException("The worktrees have no common history.");
        return fork;
    }

    public async Task<string[]> ReviewFiles(string start)
    {
        if (!IsCommitId(start)) throw new ArgumentException("Invalid base commit.");
        var tracked = await git.Run("diff", "--no-ext-diff", "--no-textconv", "--no-renames", "--name-only", "-z", start, "--");
        var added = await git.Run("ls-files", "-o", "--exclude-standard", "-z");
        return (tracked + added).Split('\0', StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();
    }

    public async Task<(long Added, long Removed)> ReviewLineCounts(string start)
    {
        if (!IsCommitId(start)) throw new ArgumentException("Invalid base commit.");
        long added = 0, removed = 0;
        void Count(string output)
        {
            foreach (var record in output.Split('\0', StringSplitOptions.RemoveEmptyEntries))
            {
                var fields = record.Split('\t', 3);
                if (fields[0] == "-") continue; // Binary data has no line counts.
                added += long.Parse(fields[0]);
                removed += long.Parse(fields[1]);
            }
        }

        Count(await git.Run("diff", "--no-ext-diff", "--no-textconv", "--no-renames", "--numstat", "-z", start, "--"));
        // Ask Git only on demand. New files are outside the index and need their own comparison.
        var untracked = await git.Run("ls-files", "-o", "--exclude-standard", "-z");
        foreach (var file in untracked.Split('\0', StringSplitOptions.RemoveEmptyEntries))
        {
            if (file.EndsWith('/')) continue;
            Count(await git.Execute(["diff", "--no-ext-diff", "--no-textconv", "--no-index", "--numstat", "--",
                "/dev/null", file], differenceAllowed: true));
        }
        return (added, removed);
    }

    public async Task<string> ReviewDiff(string start, string file, bool preview = false)
    {
        if (!IsCommitId(start)) throw new ArgumentException("Invalid base commit.");
        var patch = await TrackedPatch(["diff", "--no-ext-diff", "--no-textconv", "--no-renames", start], file, preview);
        // Removing a file from the index can leave a new, untracked version at the same path.
        if ((await git.Run("ls-files", "-o", "--exclude-standard", "-z", "--", file)) == file + "\0")
            patch += await Diff(new(file, '?', false), preview);
        return patch;
    }
}
