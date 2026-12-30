using System.Text.RegularExpressions;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

public sealed partial class Repository(string path, CancellationToken token = default)
{
    private readonly GitCli git = new(path, token);
    public string Root => git.DirectoryPath;
    public static async Task<string> FindRoot(string folder, CancellationToken token = default) =>
        Path.GetFullPath((await new GitCli(folder, token).Run("rev-parse", "--show-toplevel")).TrimEnd('\r', '\n'));

    private static readonly string[] StatusArgs = ["status", "--branch", "--ahead-behind", "--porcelain=v2", "-z", "--no-renames", "-uall"];
    private Task<string> RawStatus() => git.Run(StatusArgs);

    public async Task<Snapshot> Status(Snapshot? previous = null)
    {
        var state = await git.Execute(StatusArgs, output => Snapshot.Read(output, previous)).ConfigureAwait(false);
        // Choosing Current everywhere can leave a pending merge with a clean index.
        // A linked worktree has a .git file and its own per-worktree MERGE_HEAD.
        var gitDir = Path.Combine(Root, ".git");
        if (!Directory.Exists(gitDir))
            gitDir = (await git.Run("rev-parse", "--absolute-git-dir")).TrimEnd('\r', '\n');
        return state with
        {
            MergeInProgress = File.Exists(Path.Combine(gitDir, "MERGE_HEAD")),
            Outgoing = await CountOutgoing(state)
        };
    }

    private async Task<int> CountOutgoing(Snapshot state)
    {
        if (state.Head == "(initial)" || state.Branch == "(detached)") return 0;

        // Push always targets the same branch name on origin, even with a different upstream.
        var destination = "origin/" + state.Branch;
        var end = state.Tracking.IndexOf(' ');
        if (state.Upstream == destination && end > 1)
            return int.Parse(state.Tracking.AsSpan(1, end - 1));

        if (!await HasOrigin()) return 0;
        var target = (await git.Execute(["rev-parse", "--verify", "--quiet", "refs/remotes/" + destination],
            differenceAllowed: true)).Trim();
        // On a new branch, exclude shared history already published on origin.
        return int.Parse(target.Length == 0
            ? await git.Run("rev-list", "--count", state.Head, "--not", "--remotes=origin", "--")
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
            args.AddRange(["--", change.Path]);
        }
        return ReadPatch([.. args], preview, differenceAllowed: change.Code == '?');
    }

    private Task<string> ReadPatch(string[] args, bool preview, bool differenceAllowed = false) =>
        preview ? git.Execute(args, PatchRow.ReadPreview, differenceAllowed) : git.Execute(args, differenceAllowed);

    public Task Stage(params string[] files) => git.Run(["add", "-A", "--", .. files]);
    public Task Unstage(params string[] files) => git.Run(["reset", "-q", "--", .. files]);

    public static void ValidateMessage(string summary, bool conventional)
    {
        if (string.IsNullOrWhiteSpace(summary) || summary.Contains('\n') || summary.Contains('\r'))
            throw new ArgumentException("Enter a one-line commit summary.");
        if (conventional && !Regex.IsMatch(summary, @"^(build|chore|ci|docs|feat|fix|perf|refactor|style|test|revert)(\([^)]+\))?!?: \S.*$"))
            throw new ArgumentException("Use a Conventional Commit, e.g. feat(ui): add filter.");
    }

    public sealed record CommitReview(Snapshot State, string Index);

    // Include staged object IDs and modes, even if a different edit was staged at the same path.
    private Task<string> StagedIndex() =>
        git.Run("diff", "--cached", "--raw", "--no-abbrev", "--no-renames", "-z", "--");

    public async Task<CommitReview?> ReviewMainCommit(Snapshot state)
    {
        // An external checkout must not bypass the warning. Other branches only need this cheap check.
        var expected = state.Branch == "(detached)" ? "" : "refs/heads/" + state.Branch;
        if (await HeadRef() != expected)
            throw new InvalidOperationException("The active branch changed. Review it before committing.");
        return state.Branch is "main" or "master" ? new(state, await StagedIndex()) : null;
    }

    private async Task CheckCommit(CommitReview review, string? newBranch = null)
    {
        await CheckWorkspace(newBranch == null ? review.State : review.State with { Branch = newBranch });
        if (await StagedIndex() != review.Index)
            throw new InvalidOperationException("The index changed. Review the staged files before committing.");
    }

    public async Task Commit(string summary, string body, bool conventional, CommitReview? review = null, string? newBranch = null)
    {
        ValidateMessage(summary, conventional);
        if (review != null) await CheckCommit(review);
        if (newBranch != null)
        {
            ArgumentNullException.ThrowIfNull(review);
            await CreateBranch(newBranch);
            await CheckCommit(review, newBranch);
        }
        if (string.IsNullOrWhiteSpace(body)) await git.Run("commit", "-m", summary);
        else await git.Run("commit", "-m", summary, "-m", body);
    }

    public async Task Undo(string expectedHead)
    {
        var state = await Status();
        if (state.Branch == "(detached)" || state.Head != expectedHead || state.Head == "(initial)"
            || state.Changes.Any(c => c.Code == 'U'))
            throw new InvalidOperationException("Cannot undo this HEAD. Refresh and check the branch.");
        await RequireUnpublished(state.Head);
        var ids = (await git.Run("rev-list", "--parents", "-1", "HEAD")).Trim().Split(' ');
        if (ids.Length == 1)
            await git.Run("update-ref", "-d", "refs/heads/" + state.Branch, expectedHead);
        else
            await git.Run("reset", "--soft", ids[1]);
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
        var state = Snapshot.Parse(raw);
        return new(Root, state, raw, await ChangedContents(state));
    }

    public async Task<Snapshot> VerifyChanges(ChangeReview review)
    {
        var current = await ReviewChanges();
        if (current.Root != review.Root || current.Status != review.Status || !current.Contents.SequenceEqual(review.Contents))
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
