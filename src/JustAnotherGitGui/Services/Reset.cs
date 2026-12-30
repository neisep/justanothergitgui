using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

public sealed partial class Repository
{
    public sealed record ResetPreview(string Branch, string Target, int LocalCommits, int TrackedFiles,
        int UntrackedCount, ChangeReview Review);

    public async Task<ResetPreview> PrepareReset(string branch, string? auth = null)
    {
        var current = await Status();
        if (branch != current.Branch || current.IsDetached || current.Head == "(initial)")
            throw new InvalidOperationException("Select a local branch with a commit before resetting.");

        if (!await HasOrigin()) throw new InvalidOperationException("Add origin before resetting.");

        // Fetch this exact branch even in a narrow clone. Never fall back to a
        // cached ref when the branch was deleted from origin.
        var remote = "refs/remotes/origin/" + branch;
        await git.Execute(["fetch", "--no-tags", "--no-recurse-submodules", "origin", $"+refs/heads/{branch}:{remote}"], githubToken: auth);
        var target = (await git.Run("rev-parse", "--verify", remote + "^{commit}")).Trim();
        var count = int.Parse(await git.Run("rev-list", "--count", $"{target}..{current.Head}", "--"));
        var review = await ReviewChanges();
        var state = review.State;
        if (state.IsDetached || state.Branch != branch || state.Head != current.Head)
            throw new InvalidOperationException("The branch changed while fetching. Review it before resetting.");
        var tracked = state.Changes.Where(c => c.Code != '?').Select(c => c.Path).Distinct().Count();
        return new(branch, target, count, tracked, UntrackedFiles(state).Count(), review);
    }

    private static IEnumerable<string> UntrackedFiles(Snapshot state) =>
        state.Changes.Where(c => c.Code == '?' && c.CanToggle).Select(c => c.Path);

    public async Task ResetToRemote(ResetPreview preview, bool clean)
    {
        // A hard reset can overwrite obstructing untracked or ignored paths
        // even without git clean. Check paths Git will need to put back.
        var missing = await git.Run("diff", "--no-renames", "--name-only", "--diff-filter=D", "-z", preview.Target, "--");
        foreach (var name in missing.Split('\0', StringSplitOptions.RemoveEmptyEntries))
        {
            var path = CheckedPath(name);
            if (Path.Exists(path) || new FileInfo(path).LinkTarget != null)
                throw new InvalidOperationException($"Move {name} out of the way before resetting.");
        }
        var remote = (await git.Run("rev-parse", "--verify", $"refs/remotes/origin/{preview.Branch}^{{commit}}")).Trim();
        if (remote != preview.Target) throw new InvalidOperationException("The remote branch changed. Review the reset again.");
        var state = await VerifyChanges(preview.Review);
        await git.Run("reset", "--hard", "--no-recurse-submodules", preview.Target);
        if (!clean) return;

        // The reset may have changed .gitignore. Never clean newly visible files.
        foreach (var batch in UntrackedFiles(state).Chunk(64))
            await git.Run(["clean", "-f", "--", .. batch]);
    }
}
