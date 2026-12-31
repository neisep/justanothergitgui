namespace JustAnotherGitGui.Models;

public enum RefKind { Branch, Remote, Tag }
public sealed record HistoryRef(string Name, RefKind Kind)
{
    public bool IsTag => Kind == RefKind.Tag;
    public bool IsRemote => Kind == RefKind.Remote;
    public bool IsBranch => Kind == RefKind.Branch;
}

public sealed record GraphCommit(CommitInfo Info, string[] Parents, HistoryRef[] Refs)
{
    public HistoryRef[] VisibleRefs { get; } = Refs.Take(Refs.Length == 2 && Refs.Sum(r => r.Name.Length) <= 21 ? 2 : 1).ToArray();
    public bool HasExtraRefs => ExtraRefs > 0;
    public int ExtraRefs => Refs.Length - VisibleRefs.Length;
    public string Details => Refs.Length == 0 ? Info.Details :
        $"{string.Join("  ·  ", Refs.Select(r => r.Name))}\n{Info.Details}";
}
public sealed record GraphEdge(int From, int To, int Color, bool StartsAtNode);
public sealed record GraphRow(GraphCommit Commit, int Lane, int Color, bool Incoming, int TopWidth, int BottomWidth, GraphEdge[] Edges)
{
    public bool IsMerge => Commit.Parents.Length > 1;
}

// Each track ends at the next ancestor expected in topological order.
// Retain pending tracks across page boundaries, including long-lived side branches.
public sealed class HistoryGraph
{
    private sealed record Track(string Hash, int Color);
    private readonly List<Track> tracks = [];

    private int FreeColor()
    {
        var color = 0;
        while (tracks.Any(t => t.Color == color)) color++;
        return color;
    }

    public GraphRow Add(GraphCommit commit)
    {
        var before = tracks.ToArray();
        var index = tracks.FindIndex(t => t.Hash == commit.Info.Hash);
        var lane = index < 0 ? tracks.Count : index;
        var color = index < 0 ? FreeColor() : tracks[index].Color;
        if (index >= 0) tracks.RemoveAt(index);
        var parents = commit.Parents.Distinct().ToArray();
        for (int i = 0; i < parents.Length; i++)
        {
            if (tracks.Any(t => t.Hash == parents[i])) continue;
            if (i == 0) tracks.Insert(lane, new(parents[i], color));
            else tracks.Add(new(parents[i], FreeColor()));
        }

        // Surviving tracks keep their relative order; skip any newly inserted tracks.
        var edges = new List<GraphEdge>();
        int next = 0;
        for (int i = 0; i < before.Length; i++)
        {
            if (i == index) continue;
            while (tracks[next] != before[i]) next++;
            edges.Add(new(i, next++, before[i].Color, false));
        }
        for (int i = 0; i < parents.Length; i++)
        {
            var target = tracks.FindIndex(t => t.Hash == parents[i]);
            edges.Add(new(lane, target, i == 0 ? color : tracks[target].Color, true));
        }
        return new(commit, lane, color, index >= 0, before.Length, tracks.Count, edges.ToArray());
    }
}
