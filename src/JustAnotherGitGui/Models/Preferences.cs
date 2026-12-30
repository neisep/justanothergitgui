using System.Text.Json.Serialization;

namespace JustAnotherGitGui.Models;

public sealed record Preferences
{
    public bool FileTreeView { get; set; } = true;
    public string CommitMessageRuleset { get; set; } = "off";
    public string[] CommitMessageCustomScopes { get; set; } = [];
    public bool AutoRefreshOnFocus { get; set; } = true;
    public bool WarnBeforeMainCommit { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool RememberFailures { get; set; }
    public bool Conventional => CommitMessageRuleset == "conventional_commits";
}

public sealed class Session
{
    public string[] OpenRepos { get; set; } = [];
    public string? ActiveRepo { get; set; }
    [JsonPropertyName("remember_github"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool RememberGitHub { get; set; }
}

public sealed record WorktreeInfo
{
    public const int TaskLimit = 512;
    public const int AgentLimit = 128;
    public const int NotesLimit = 2048;
    public string Task { get; set; } = "";
    public string Agent { get; set; } = "";
    public string BaseCommit { get; set; } = "";
    public string Notes { get; set; } = "";
    public long Started { get; set; }
    public string Review { get; set; } = "unreviewed";
    public string Test { get; set; } = "unknown";

    // Rust limits UTF-8 bytes. Keep whole characters when reading older files.
    private static string Limit(string text, int bytes)
    {
        int length = 0;
        foreach (var rune in text.EnumerateRunes())
        {
            bytes -= rune.Utf8SequenceLength;
            if (bytes < 0) return text[..length];
            length += rune.Utf16SequenceLength;
        }
        return text;
    }

    public WorktreeInfo Normalized() => this with
    {
        Task = Limit(Task, TaskLimit), Agent = Limit(Agent, AgentLimit), Notes = Limit(Notes, NotesLimit),
        Review = Review is "needs_review" or "changes_requested" or "approved" ? Review : "unreviewed",
        Test = Test is "passing" or "failing" ? Test : "unknown"
    };
}

public sealed class Metadata
{
    public Dictionary<string, Dictionary<string, WorktreeInfo>> Repositories { get; set; } = [];
}
