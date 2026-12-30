using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.ViewModels;

internal sealed class DemoHistorySource(IList<DemoCommit> history) : IHistorySource
{
    public Task<bool> IsInHistory(string id) => Task.FromResult(history.Any(commit => commit.Id == id));

    public Task<GraphCommit[]> History(int skip, int count) =>
        Task.FromResult(history.Skip(skip).Take(count).Select((commit, i) =>
        {
            var info = new CommitInfo(commit.Id, commit.Summary, commit.Author, commit.Time, commit.Body);
            var refs = new List<HistoryRef>();
            if (commit.Branch != null) refs.Add(new(commit.Branch, RefKind.Branch));
            if (commit.Remote != null) refs.Add(new(commit.Remote, RefKind.Remote));
            if (commit.Tag != null) refs.Add(new(commit.Tag, RefKind.Tag));
            string[] parents = commit.Id switch
            {
                "e014d32" => ["6c54fc8"],
                "a159bf7" => ["10aad25", "a59b8c2"],
                "6c54fc8" or "10aad25" => ["d26fa7c"],
                "a59b8c2" => ["d76a227"],
                "9fb4a6d" => ["a703d1b", "072f137"],
                _ => i + skip + 1 < history.Count ? [history[i + skip + 1].Id] : []
            };
            return new GraphCommit(info, parents, refs.ToArray());
        }).ToArray());

    public Task<Change[]> CommitFiles(string id) =>
        Task.FromResult(history.Single(c => c.Id == id).Files.Select(f => new Change(f.Path, f.Code[0], false)).ToArray());

    public Task<string> ShowCommit(string id, string file, bool preview = false) =>
        Task.FromResult(history.Single(c => c.Id == id).Files.Single(f => f.Path == file).Patch);
}
