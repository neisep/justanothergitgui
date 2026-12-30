using System.Text.Json.Serialization;

namespace JustAnotherGitGui.Models;

public sealed record Preferences
{
    public bool FileTreeView { get; set; } = true;
    public string CommitMessageRuleset { get; set; } = "off";
    public string[] CommitMessageCustomScopes { get; set; } = [];
    public bool AutoRefreshOnFocus { get; set; } = true;
    public bool WarnBeforeMainCommit { get; set; }
    public bool Conventional => CommitMessageRuleset == "conventional_commits";
}

public sealed record Session(string[] OpenRepos, string? ActiveRepo)
{
    [JsonPropertyName("remember_github"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool RememberGitHub { get; init; }
}

public sealed class WorktreeInfo
{
    public string Task { get; set; } = "";
    public string Agent { get; set; } = "";
    public string BaseCommit { get; set; } = "";
    public string Notes { get; set; } = "";
    public long Started { get; set; }
    public string Review { get; set; } = "unreviewed";
    public string Test { get; set; } = "unknown";
}

public sealed class Metadata
{
    public Dictionary<string, Dictionary<string, WorktreeInfo>> Repositories { get; set; } = [];
}
