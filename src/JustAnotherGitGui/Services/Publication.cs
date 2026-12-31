using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

public sealed partial class Repository
{
    private bool NestedCheckout(Change file) =>
        !file.CanToggle || Path.Exists(Path.Combine(Root, file.Path, ".git"));

    internal async Task<ChangeReview> ReviewPublication()
    {
        if (await HasOrigin()) throw new InvalidOperationException("This folder already has an origin.");
        var review = await ReviewChanges();
        var state = review.State;
        if (state.IsDetached) throw new InvalidOperationException("Switch to a local branch before publishing.");
        if (state.MergeInProgress || state.Changes.Any(c => c.IsConflict))
            throw new InvalidOperationException("Finish or abort the merge before publishing.");
        if (state.Changes.Any(NestedCheckout))
            throw new InvalidOperationException("Review nested repositories separately before publishing this folder.");
        if (state.Changes.Count == 0 && state.Head == "(initial)")
            throw new InvalidOperationException("The folder is empty.");
        return review;
    }

    internal async Task<Snapshot> CommitForPublication(ChangeReview review, string summary, bool conventional)
    {
        if (await HasOrigin()) throw new InvalidOperationException("This folder already has an origin.");
        var state = await VerifyChanges(review);
        if (state.Changes.Count == 0) return state;

        // A staged deletion has no path left to add. An empty Stage call would add everything.
        var pending = state.Changes.Where(c => !c.Staged).Select(c => c.Path).Distinct().ToArray();
        if (pending.Length > 0) await Stage(pending);

        // Re-hash in the original order because staging moves untracked paths into the index.
        var staged = await Status();
        var paths = state.Changes.Select(c => c.Path).ToHashSet(StringComparer.Ordinal);
        if (staged.Head != state.Head || staged.Branch != state.Branch || staged.IsDetached || staged.MergeInProgress ||
            staged.Changes.Any(c => !c.Staged || NestedCheckout(c)) || !paths.SetEquals(staged.Changes.Select(c => c.Path)) ||
            !(await ChangedContents(state)).SequenceEqual(review.Contents))
            throw new InvalidOperationException("The workspace changed during staging. Review the files again.");

        var tree = (await git.Run("write-tree")).Trim();
        await Commit(summary, "", conventional, staged);

        // A hook can change the index, add a parent or move HEAD during git commit.
        var committed = await Status();
        var actual = (await git.Run("--no-replace-objects", "log", "-1", "--no-show-signature", "--no-notes",
            "--format=%T %P", committed.Head, "--")).Trim();
        var expected = state.Head == "(initial)" ? tree : $"{tree} {state.Head}";
        if (committed.IsDetached || committed.Branch != state.Branch || committed.MergeInProgress || actual != expected)
            throw new InvalidOperationException("The new commit differs from the review. Check local history before publishing.");
        return committed;
    }

    internal async Task PublishBranch(Snapshot confirmed, string url, string auth, Func<GitCli, string[], string, Task> push)
    {
        // GitHub creation can take time. Never use a moving local branch as the push source.
        await CheckWorkspace(confirmed);
        await AddOrigin(url);
        if (await PushUrls() is not [var destination] || destination != url)
        {
            // A later ordinary Push must not inherit the rejected destination.
            // Undo only the two values from remote add. Keep all existing refs.
            try
            {
                await git.Run("config", "--local", "--fixed-value", "--unset", "remote.origin.url", url);
                await git.Run("config", "--local", "--fixed-value", "--unset", "remote.origin.fetch", "+refs/heads/*:refs/remotes/origin/*");
            }
            catch (InvalidOperationException error)
            {
                throw new InvalidOperationException("Git changed the destination and origin could not be removed safely. Check origin before pushing. Nothing was pushed.", error);
            }
            throw new InvalidOperationException("Git changed the publish destination. Check your Git URL settings. Nothing was pushed.");
        }

        var branch = confirmed.Branch;
        await push(git, ["push", "--no-follow-tags", "--recurse-submodules=no", "origin",
            $"{confirmed.Head}:refs/heads/{branch}"], auth);

        // Pushing a raw object ID cannot set the local branch's upstream automatically.
        var tracking = $"refs/remotes/origin/{branch}";
        try
        {
            await git.Run("branch", "--set-upstream-to=" + tracking, "--", branch);
            var upstream = (await git.Run("for-each-ref", "--format=%(upstream)", "refs/heads/" + branch)).Trim();
            if (upstream != tracking || (await git.Run("rev-parse", "--verify", tracking)).Trim() != confirmed.Head)
                throw new InvalidOperationException("Unexpected upstream or commit.");
        }
        catch (InvalidOperationException error)
        {
            throw new InvalidOperationException("Published the commit, but could not verify its upstream. Check origin before retrying.", error);
        }
    }
}
