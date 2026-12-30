using System.Text.RegularExpressions;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

public sealed partial class Repository(string path, CancellationToken token = default)
{
    private readonly GitCli git = new(path, token, requireRoot: true);
    public string Root => git.DirectoryPath;
    public static async Task<string> FindRoot(string folder, CancellationToken token = default) =>
        (await Locate(new GitCli(folder, token), false)).Root;

    internal static async Task<(string Root, string Admin)> Locate(GitCli cli, bool requireRoot)
    {
        var paths = (await cli.Run("rev-parse", "--absolute-git-dir", "--show-toplevel"))
            .TrimEnd('\r', '\n').Split('\n');
        if (paths.Length != 2) throw new InvalidOperationException("Could not verify the repository paths.");
        var root = Path.GetFullPath(paths[1]);
        if (requireRoot && !root.Equals(cli.DirectoryPath, Checkout.PathComparison))
            throw new InvalidOperationException("Git is using a different worktree folder.");
        return (root, Path.GetFullPath(paths[0].TrimEnd('\r')));
    }

    internal async Task CheckLocation(string expectedAdmin)
    {
        var (_, admin) = await Locate(git, true);
        if (!admin.Equals(expectedAdmin, Checkout.PathComparison))
            throw new InvalidOperationException("The Git directory changed. Close this tab and reopen the repository.");
    }

    private static readonly string[] StatusArgs = ["status", "--branch", "--ahead-behind", "--porcelain=v2", "-z", "--no-renames", "-uall"];
    private Task<string> RawStatus() => git.Run(StatusArgs);

    public async Task<Snapshot> Status(Snapshot? previous = null)
    {
        var state = await ReadState(previous).ConfigureAwait(false);
        return state with { Outgoing = await CountOutgoing(state) };
    }

    private async Task<Snapshot> ReadState(Snapshot? previous = null)
    {
        var state = await git.Execute(StatusArgs, output => Snapshot.Read(output, previous)).ConfigureAwait(false);
        return await WithRepositoryState(state);
    }

    private async Task<Snapshot> WithRepositoryState(Snapshot state)
    {
        // Choosing Current everywhere can leave a pending merge with a clean index.
        // A linked worktree has a .git file and its own per-worktree MERGE_HEAD.
        var gitDir = Path.Combine(Root, ".git");
        if (!Directory.Exists(gitDir))
            gitDir = (await git.Run("rev-parse", "--absolute-git-dir")).TrimEnd('\r', '\n');
        var merge = Path.Combine(gitDir, "MERGE_HEAD");
        var merging = File.Exists(merge);
        return state with
        {
            MergeInProgress = merging,
            MergeHead = merging ? await File.ReadAllTextAsync(merge, token) : "",
            // Porcelain also prints this sentinel for a real branch with that name.
            IsDetached = state.Branch == "(detached)" && await HeadRef() == ""
        };
    }

    private async Task<int> CountOutgoing(Snapshot state)
    {
        if (state.Head == "(initial)" || state.IsDetached) return 0;

        // Push always targets the same branch name on origin, even with a different upstream.
        var destination = "origin/" + state.Branch;
        var end = state.Tracking.IndexOf(' ');
        if (state.Upstream == destination && end > 1)
            return int.Parse(state.Tracking.AsSpan(1, end - 1));

        var target = (await git.Execute(["rev-parse", "--verify", "--quiet", "refs/remotes/" + destination],
            differenceAllowed: true)).Trim();
        // A branch without a remote tip may still share history with published branches.
        return int.Parse(target.Length == 0
            ? await git.Run("rev-list", "--count", state.Head, "--not", "--remotes", "--")
            : await git.Run("rev-list", "--count", $"{target}..{state.Head}", "--"));
    }

    public Task<string> Diff(Change change, bool preview = false)
    {
        var args = new List<string> { "diff", "--no-ext-diff", "--no-textconv", "--no-renames" };
        if (change.Code == '?')
        {
            if (change.Path.EndsWith('/')) return Task.FromResult("Nested repository");
            args.AddRange(["--no-index", "--", "/dev/null", change.Path]);
        }
        else
        {
            // Combined merge diffs have three columns. Show the working file,
            // including conflict markers, against the current commit in both views.
            if (change.Code == 'U') args.Add("HEAD");
            else if (change.Staged) args.Add("--cached");
            return TrackedPatch([.. args], change.Path, preview);
        }
        return ReadPatch([.. args], preview, differenceAllowed: true);
    }

    // A literal pathspec still matches descendants when a file becomes a directory.
    private Task<string> TrackedPatch(string[] args, string file, bool preview) =>
        ReadPatch(["--no-literal-pathspecs", .. args, "--", ":(literal)" + file,
            ":(exclude,literal)" + file + "/"], preview);

    private Task<string> ReadPatch(string[] args, bool preview, bool differenceAllowed = false) =>
        git.Execute<string>(args, preview ? PatchRow.ReadPreview : reader => reader.ReadToEndAsync(),
            differenceAllowed, patch: true);

    public Task Stage(params string[] files) => UpdateIndex(true, files);
    public Task Unstage(params string[] files) => UpdateIndex(false, files);

    private async Task UpdateIndex(bool stage, string[] files)
    {
        if (files.Any(path => string.IsNullOrEmpty(path) || path.Contains('\0')))
            throw new ArgumentException("Expected literal file names.", nameof(files));
        var selected = files.ToHashSet(StringComparer.Ordinal);
        var parents = selected.SelectMany(Ancestors).ToHashSet(StringComparer.Ordinal);
        // Updating a path can evict an index entry above or below it. Recheck the
        // complete selection, including paths hidden by a UI filter, before writing.
        foreach (var change in Snapshot.Parse(await RawStatus()).Changes)
        {
            if (selected.Count == 0 || selected.Contains(change.Path))
            {
                if (change.IsConflict)
                    throw new InvalidOperationException("Resolve conflicts in the merge editor before changing these files.");
            }
            else if ((change.IsConflict || change.Staged != stage) &&
                     (parents.Contains(change.Path) || Ancestors(change.Path).Any(selected.Contains)))
                throw new InvalidOperationException($"This also affects {change.Path}. Review and select all affected files.");
        }

        string[] command = stage ? ["add", "-A"] : ["reset", "-q"];
        if (selected.Count == 0) await git.Run([.. command, "--"]);
        else await git.Execute([.. command, "--pathspec-from-file=-", "--pathspec-file-nul"],
            input: string.Join('\0', selected) + '\0');
    }

    private static IEnumerable<string> Ancestors(string file)
    {
        for (int i = file.IndexOf('/'); i >= 0; i = file.IndexOf('/', i + 1))
            yield return file[..i];
    }

    private const string ConventionalPrefix = @"^(build|chore|ci|docs|feat|fix|perf|refactor|style|test|revert)(\([^)]+\))?!?: ";

    public static string ApplyPrefix(string summary, string prefix)
    {
        var text = summary.TrimStart();
        return prefix.StartsWith(text, StringComparison.Ordinal)
            ? prefix
            : prefix + Regex.Replace(text, ConventionalPrefix, "").TrimStart();
    }

    public static void ValidateMessage(string summary, bool conventional)
    {
        if (string.IsNullOrWhiteSpace(summary) || summary.Contains('\n') || summary.Contains('\r'))
            throw new ArgumentException("Enter a one-line commit summary.");
        if (conventional && !Regex.IsMatch(summary, ConventionalPrefix + @"\S.*$"))
            throw new ArgumentException("Use a Conventional Commit, e.g. feat(ui): add filter.");
    }

    internal async Task CheckCommit(Snapshot expected)
    {
        var current = await ReadState(expected);
        if (current.Branch != expected.Branch || current.IsDetached != expected.IsDetached)
            throw new InvalidOperationException("The workspace changed because the active branch changed. Review it before committing.");
        if (current.Head != expected.Head || current.MergeInProgress != expected.MergeInProgress ||
            current.MergeHead != expected.MergeHead || current.Changes.Any(c => c.IsConflict))
            throw new InvalidOperationException("The workspace changed. Check the latest commit and merge state before committing.");
        if (current.StagedIndex != expected.StagedIndex)
            throw new InvalidOperationException("The index changed. Review the staged files before committing.");
    }

    public async Task Commit(string summary, string body, bool conventional, Snapshot? expected = null, string? newBranch = null)
    {
        ValidateMessage(summary, conventional);
        if (expected != null) await CheckCommit(expected);
        if (newBranch != null)
        {
            ArgumentNullException.ThrowIfNull(expected);
            await CreateBranch(newBranch);
            await CheckCommit(expected with { Branch = newBranch, IsDetached = false });
        }
        if (string.IsNullOrWhiteSpace(body)) await git.Run("commit", "-m", summary);
        else await git.Run("commit", "-m", summary, "-m", body);
    }

    public async Task Undo(string expectedHead, string? expectedBranch = null)
    {
        var state = await ReadState();
        if (state.IsDetached || state.Head != expectedHead || state.Head == "(initial)" ||
            expectedBranch != null && state.Branch != expectedBranch)
            throw new InvalidOperationException("Cannot undo this HEAD. Refresh and check the branch.");
        if (state.MergeInProgress || state.Changes.Any(c => c.IsConflict))
            throw new InvalidOperationException("Finish or abort the merge before undoing a commit.");
        await RequireUnpublished(state.Head);
        var ids = (await git.Run("--no-replace-objects", "rev-list", "--parents", "-1", state.Head, "--")).Trim().Split(' ');
        // Move only the confirmed ref if its tip is unchanged. Preserve soft reset's recovery point.
        var branch = "refs/heads/" + state.Branch;
        if (ids.Length == 1)
            await git.Run("update-ref", "--no-deref", "-d", branch, expectedHead);
        else
            await git.Execute(["update-ref", "--no-deref", "-m", "undo: move to first parent", "--stdin"],
                input: $"update ORIG_HEAD {expectedHead}\nupdate {branch} {ids[1]} {expectedHead}\n");
    }

    private string CheckedPath(string relativePath)
    {
        var parent = Root;
        foreach (var part in relativePath.Split('/').SkipLast(1))
        {
            parent = Path.Combine(parent, part);
            if (new DirectoryInfo(parent).LinkTarget != null || File.Exists(parent) ||
                Directory.Exists(Path.Combine(parent, ".git")) || File.Exists(Path.Combine(parent, ".git")))
                throw new InvalidOperationException("Cannot restore through a file, link or nested repository.");
        }

        return Path.Combine(Root, relativePath);
    }

    public sealed record ChangeReview(string Root, Snapshot State, string Status, string[] Contents);

    public async Task<ChangeReview> ReviewChanges()
    {
        var raw = await RawStatus();
        var state = await WithRepositoryState(Snapshot.Parse(raw));
        return new(Root, state, raw, await ChangedContents(state));
    }

    public async Task<Snapshot> VerifyChanges(ChangeReview review)
    {
        var current = await ReviewChanges();
        if (current.Root != review.Root || current.Status != review.Status ||
            current.State.IsDetached != review.State.IsDetached || current.State.MergeInProgress != review.State.MergeInProgress ||
            current.State.MergeHead != review.State.MergeHead || !current.Contents.SequenceEqual(review.Contents))
            throw new InvalidOperationException("The workspace changed. Review the files again.");
        return current.State;
    }

    // Status captures index blobs but not the bytes of local edits. Compare
    // unfiltered contents even when an edit preserves file length and timestamp.
    private async Task<string[]> ChangedContents(Snapshot state)
    {
        var contents = new List<string>();
        var paths = new List<string>();
        foreach (var path in state.Changes.Where(c => c.CanToggle).Select(c => c.Path).Distinct())
        {
            var info = new FileInfo(CheckedPath(path));
            if (info.LinkTarget is { } target) contents.Add($"link {path}\0{target}");
            else if (info.Exists) paths.Add(path);
            else contents.Add($"absent {path}");
        }
        foreach (var batch in paths.Chunk(64))
            contents.Add(await git.Run(["hash-object", "--no-filters", "--", .. batch]));
        return contents.ToArray();
    }

    public sealed record DiscardState(string Root, Change File, string Status, string? Contents);

    public async Task<DiscardState> PrepareDiscard(Change file)
    {
        if (string.IsNullOrEmpty(file.Path) || file.Code == 'U' || !file.CanToggle)
            throw new InvalidOperationException("Cannot discard a conflict or nested repository.");

        // Porcelain v2 includes HEAD and index object IDs and modes. The displayed
        // diff alone cannot identify binary contents or unstaged edits to a staged file.
        var raw = await git.Run("status", "--branch", "--porcelain=v2", "-z", "--no-renames", "-uall", "--", file.Path);
        var state = Snapshot.Parse(raw);
        if (!state.Changes.Contains(file) || state.Changes.Any(c => c.Path != file.Path))
            throw new InvalidOperationException("File changed. Refresh and check the new diff.");

        var path = CheckedPath(file.Path);
        var info = new FileInfo(path);
        string? contents = null;
        if (info.LinkTarget is { } target) contents = "link " + target;
        else if (Directory.Exists(path))
            throw new InvalidOperationException("Cannot discard a directory or nested repository.");
        else if (info.Exists)
            contents = await git.Run("hash-object", "--no-filters", "--", file.Path);

        if (file.Staged && file.Code == 'D' && contents != null)
            throw new InvalidOperationException("A new file occupies this path. Move it before restoring.");
        if (file.Staged && file.Code == 'A' &&
            (await git.Run("ls-files", "-ci", "--exclude-standard", "--", file.Path)).Length != 0)
            throw new InvalidOperationException("Unstage this file to keep it ignored.");
        return new(Root, file, raw, contents);
    }

    public async Task Discard(DiscardState expected)
    {
        var file = expected.File;
        if (await PrepareDiscard(file) != expected)
            throw new InvalidOperationException("File changed. Refresh and check the new diff.");
        if (file.Code == '?') await git.Run("clean", "-f", "--", file.Path);
        else if (file.Staged && file.Code == 'A') await git.Run("rm", "-f", "--", file.Path);
        else if (file.Staged)
            await git.Run("restore", "--source=HEAD", "--staged", "--worktree", "--", file.Path);
        else await git.Run("restore", "--worktree", "--", file.Path);
    }
}
