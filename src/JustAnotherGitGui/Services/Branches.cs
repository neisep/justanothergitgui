using JustAnotherGitGui.Models;
using System.Text.RegularExpressions;

namespace JustAnotherGitGui.Services;

public sealed partial class Repository
{
    private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    public async Task<string[]> Branches() => Lines(await git.Run("branch", "--format=%(refname:lstrip=2)"));
    private async Task<string> HeadRef() =>
        (await git.Execute(["symbolic-ref", "--quiet", "HEAD"], differenceAllowed: true)).TrimEnd('\r', '\n');

    public async Task Switch(string branch, bool create, Snapshot? expected = null)
    {
        if (create)
        {
            var current = await CheckWorkspace(expected);
            if (current.Head == "(initial)")
                throw new InvalidOperationException("Make a first commit before creating a branch.");
            await CreateBranch(branch);
        }
        else await git.Run("switch", "--no-overwrite-ignore", "--no-guess", "--", branch);
    }

    private async Task<Snapshot> CheckWorkspace(Snapshot? expected)
    {
        var current = await Status(expected);
        if (expected != null && (current.Branch != expected.Branch || current.Head != expected.Head ||
            current.MergeInProgress != expected.MergeInProgress || !current.Changes.SequenceEqual(expected.Changes)))
            throw new InvalidOperationException("The workspace changed. Review the current branch and files, then try again.");
        return current;
    }

    private async Task CreateBranch(string branch)
    {
        // Git expands shorthand such as @{-1}. Only accept the literal name shown in the dialog.
        if (string.IsNullOrWhiteSpace(branch) || (await git.Run("check-ref-format", "--branch", branch)).TrimEnd('\r', '\n') != branch)
            throw new ArgumentException("Enter a new branch name.");
        await git.Run("switch", "--no-overwrite-ignore", "--no-track", "-c", branch);
    }

    private async Task RequireUnpublished(string head)
    {
        var remote = (await git.Run("--no-replace-objects", "for-each-ref", "--count=1", "--format=%(refname:lstrip=2)",
            "--contains=" + head, "refs/remotes")).TrimEnd('\r', '\n');
        if (remote.Length > 0)
            throw new InvalidOperationException($"This commit is already on a remote branch ({remote}).");
    }

    public async Task<string> MoveParent(Snapshot expected)
    {
        var current = await CheckWorkspace(expected);
        if (current.Branch == "(detached)" || current.Head == "(initial)")
            throw new InvalidOperationException("Select a local branch with a commit to move.");
        if (current.MergeInProgress || current.Changes.Any(c => c.IsConflict))
            throw new InvalidOperationException("Finish the merge or resolve conflicts before moving a commit.");
        var worktrees = (await git.Run("worktree", "list", "--porcelain", "-z")).Split('\0');
        if (worktrees.Count(field => field == "branch refs/heads/" + current.Branch) > 1)
            throw new InvalidOperationException($"{current.Branch} is also checked out in another worktree.");
        await RequireUnpublished(current.Head);
        var ids = (await git.Run("--no-replace-objects", "rev-list", "--parents", "-1", current.Head, "--")).Trim().Split(' ');
        if (ids.Length != 2)
            throw new InvalidOperationException("Move requires a single parent. Initial and merge commits cannot be moved.");
        return ids[1];
    }

    public async Task MoveCommitToNewBranch(Snapshot expected, string branch)
    {
        var parent = await MoveParent(expected);
        // Keep the original commit reachable and the index intact before moving the old branch.
        await CreateBranch(branch);
        try
        {
            var source = "refs/heads/" + expected.Branch;
            var target = "refs/heads/" + branch;
            await RequireUnpublished(expected.Head);
            // A hook may have switched away, or a different worktree may now own the source.
            const string format = "%(refname) %(if)%(HEAD)%(then)current%(else)" +
                                  "%(if)%(worktreepath)%(then)busy%(else)free%(end)%(end)";
            var refs = Lines(await git.Run("for-each-ref", "--format=" + format, source, target));
            if (!refs.Contains($"{target} current") || !refs.Contains($"{source} free"))
                throw new InvalidOperationException("A branch changed or is checked out in another worktree.");
            // Lock and verify both tips in one transaction. Git ref names cannot contain spaces or newlines.
            await git.Execute(["update-ref", "--no-deref", "-m", $"move commit to {branch}", "--stdin"],
                input: $"verify {target} {expected.Head}\nupdate {source} {parent} {expected.Head}\n");
        }
        catch (InvalidOperationException error)
        {
            throw new InvalidOperationException($"Created {branch}, but could not move {expected.Branch} back. {error.Message}", error);
        }
    }

    public async Task<string[]> StaleBranches()
    {
        // Compare full ref names instead of parsing Git's translated tracking description.
        var remotes = Lines(await git.Run("for-each-ref", "--format=%(refname)", "refs/remotes")).ToHashSet();
        const string format = "%(refname:lstrip=2)%09%(upstream)%09%(if)%(worktreepath)%(then)busy%(end)";
        var entries = Lines(await git.Run("for-each-ref", "--merged=HEAD", "--format=" + format, "refs/heads"));
        var result = new List<string>();
        foreach (var entry in entries)
        {
            var fields = entry.Split('\t');
            if (fields[0] is "main" or "master" || fields[2].Length > 0) continue;
            if (fields[1].StartsWith("refs/remotes/", StringComparison.Ordinal) && !remotes.Contains(fields[1]))
                result.Add(fields[0]);
        }
        return result.ToArray();
    }

    public async Task DeleteStaleBranch(string branch)
    {
        if (!(await StaleBranches()).Contains(branch))
            throw new InvalidOperationException("This branch is no longer eligible for cleanup.");
        await DeleteMerged(branch);
    }

    public Task DeleteMerged(string branch) => git.Run("branch", "-d", "--", branch);

    // Anchor each page to the same commit, even if HEAD moves while browsing.
    public async Task<CommitInfo[]> ReadHistory(string head, int skip, int count)
    {
        if (head == "(initial)") return [];
        var raw = await git.Run("log", "-z", "--no-show-signature", "--no-notes",
            $"--skip={skip}", $"--max-count={count}", "--format=%H%x00%s%x00%an%x00%ar%x00%b", head, "--");
        if (raw.Length == 0) return [];
        var fields = raw.Split('\0');
        if (fields.Length % 5 != 1 || fields[^1].Length > 0) throw new FormatException("Unexpected Git log format.");
        var result = new List<CommitInfo>();
        for (int i = 0; i < fields.Length - 1; i += 5)
            result.Add(new(fields[i], fields[i + 1], fields[i + 2], fields[i + 3], fields[i + 4]));
        return result.ToArray();
    }

    public Task AddOrigin(string url) => git.Run("remote", "add", "--", "origin", url);
    public async Task<string> Origin() => (await git.Run("remote", "get-url", "origin")).Trim();
    public async Task<bool> HasOrigin() => Lines(await git.Run("remote")).Contains("origin");

    public static Task Clone(string url, string destination, CancellationToken token, string? auth = null) =>
        new GitCli(Path.GetDirectoryName(Path.GetFullPath(destination))!, token)
            .Execute(["clone", "--", url, Path.GetFullPath(destination)], githubToken: auth);

    public Task Fetch(string? auth = null) => git.Execute(["fetch", "--prune", "origin"], githubToken: auth);
    public Task Pull(string? auth = null) => git.Execute(["pull", "--no-rebase", "--no-edit"], githubToken: auth);

    public async Task Push(string? auth = null, string? expectedBranch = null)
    {
        var head = await HeadRef();
        if (!head.StartsWith("refs/heads/", StringComparison.Ordinal))
            throw new InvalidOperationException("Switch to a local branch before pushing.");
        var branch = head["refs/heads/".Length..];
        if (expectedBranch != null && branch != expectedBranch)
            throw new InvalidOperationException("The active branch changed. Review it before pushing.");
        if (!await HasOrigin())
            throw new InvalidOperationException("Add origin from More actions before pushing.");

        // A single-branch clone has an explicit fetch list. Extend only that
        // standard layout, leaving custom mappings and exclusions untouched.
        var fetch = Lines(await git.Execute(["config", "--get-all", "remote.origin.fetch"], differenceAllowed: true));
        var mapping = $"+{head}:refs/remotes/origin/{branch}";
        var extend = fetch.Length > 0 && !fetch.Contains(mapping) &&
            fetch.All(rule => Regex.IsMatch(rule, @"^\+refs/heads/([^*:]+):refs/remotes/origin/\1$"));
        // Let Git update the tracking ref during push, but persist the rule only on success.
        string[] options = extend ? ["-c", "remote.origin.fetch=" + mapping] : [];
        await git.Execute([.. options, "push", "--set-upstream", "origin", $"{head}:{head}"], githubToken: auth);
        if (!extend) return;
        try { await git.Run("config", "--local", "--add", "remote.origin.fetch", mapping); }
        catch (InvalidOperationException error)
        {
            throw new InvalidOperationException($"Pushed to origin/{branch}, but could not save the fetch rule. {error.Message}", error);
        }
    }

    public static bool IsVersion(string name)
    {
        const string number = "(0|[1-9][0-9]*)";
        const string identifier = "[0-9A-Za-z-]+";
        var match = Regex.Match(name, $@"\Av?{number}\.{number}\.{number}" +
            $@"(-(?<pre>{identifier}(\.{identifier})*))?(\+{identifier}(\.{identifier})*)?\z");
        if (!match.Success) return false;
        // Only numeric prerelease identifiers forbid leading zeroes. Build metadata allows them.
        return !match.Groups["pre"].Value.Split('.').Any(part =>
            part.Length > 1 && part[0] == '0' && part.All(char.IsAsciiDigit));
    }

    public async Task Tag(string name, string? auth = null)
    {
        var state = await Status();
        if (state.Branch is not ("main" or "master") || state.Head == "(initial)")
            throw new InvalidOperationException("Switch to main or master with at least one commit to tag a release.");
        if (!IsVersion(name))
            throw new ArgumentException("Expected a version such as v1.2.3.");
        var publish = await HasOrigin();
        var id = state.Head;
        await git.Run("tag", "--no-sign", name, id);
        if (!publish) return;
        try { await git.Execute(["push", "--no-follow-tags", "origin", "refs/tags/" + name], githubToken: auth); }
        catch (InvalidOperationException failure)
        {
            try { await git.Run("update-ref", "-d", "refs/tags/" + name, id); }
            catch (Exception rollback) { throw new AggregateException(failure, rollback); }
            throw;
        }
    }
}
