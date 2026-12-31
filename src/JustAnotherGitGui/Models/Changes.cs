using System.Text;

namespace JustAnotherGitGui.Models;

public sealed record Change(string Path, char Code, bool Staged) : IFileRow
{
    Change IFileRow.File => this;
    IEnumerable<Change> IFileRow.Files => [this];
    public string Name => System.IO.Path.GetFileName(Path.TrimEnd('/'));
    public string Folder => System.IO.Path.GetDirectoryName(Path.TrimEnd('/')) ?? "";
    public bool IsNew => Code is 'A' or '?';
    public bool CanSplit => !IsNew && Code != 'D';
    public string DiscardLabel => IsNew ? "Delete file…" : "Discard changes…";
    public bool CanToggle => !Path.EndsWith('/');
    public bool IsConflict => Code == 'U';
    public bool CanStage => !Staged && !IsConflict;
    public string DisplayCode => Code == '?' ? "A" : Code.ToString();
    public string ToggleHint => !CanToggle ? "Nested repository" : Code == 'U' ? "Resolve conflict" : Staged ? "Unstage" : "Stage";
    public string Status => Code switch
    {
        '?' => "New", 'A' => "Added", 'D' => "Deleted", 'T' => "Type", 'U' => "Conflict", _ => "Modified"
    };
}

public sealed record Snapshot(string Branch, string Head, string Tracking, List<Change> Changes)
{
    public string Upstream { get; init; } = "";
    public int Outgoing { get; init; }
    public bool IsDetached { get; init; }
    public bool MergeInProgress { get; init; }
    public string MergeHead { get; init; } = "";
    internal string StagedIndex { get; init; } = "";

    public static Snapshot Parse(string raw)
    {
        var reader = new StatusReader([], new List<Change>(raw.AsSpan().Count('\0')));
        reader.Parse(raw);
        return reader.Finish();
    }

    internal static async Task<Snapshot> Read(StreamReader output, Snapshot? previous)
    {
        var reader = new StatusReader(previous?.Changes ?? [], previousIndex: previous?.StagedIndex ?? "");
        // Only carry the last incomplete NUL-delimited record across reads.
        var buffer = new char[16_384];
        int used = 0;
        while (true)
        {
            var count = await output.ReadBlockAsync(buffer.AsMemory(used)).ConfigureAwait(false);
            if (count == 0) break;
            used += count;
            int end = buffer.AsSpan(0, used).LastIndexOf('\0') + 1;
            if (end == 0)
            {
                Array.Resize(ref buffer, checked(buffer.Length * 2));
                continue;
            }
            reader.Parse(buffer.AsSpan(0, end));
            used -= end;
            buffer.AsSpan(end, used).CopyTo(buffer);
        }
        if (used != 0) throw new FormatException("Incomplete Git status record.");
        return reader.Finish();
    }

    private sealed class StatusReader(List<Change> previous, List<Change>? files = null, string previousIndex = "")
    {
        private string branch = "", head = "", tracking = "", upstream = "";
        private int next;
        private StringBuilder? staged;
        private int unchanged;

        public Snapshot Finish() => new(branch, head, tracking, files ??
            (next == previous.Count ? previous : previous.GetRange(0, next)))
        {
            Upstream = upstream,
            StagedIndex = staged?.ToString() ?? previousIndex[..unchanged]
        };

        // Keep the exact index entries displayed at refresh, reusing the previous string until a byte changes.
        private void AppendIndex(ReadOnlySpan<char> value)
        {
            if (staged == null && previousIndex.AsSpan(unchanged).StartsWith(value, StringComparison.Ordinal))
            {
                unchanged += value.Length;
                return;
            }
            staged ??= new StringBuilder().Append(previousIndex.AsSpan(0, unchanged));
            staged.Append(value);
        }

        private bool Matches(int index, ReadOnlySpan<char> path, char code, bool staged) =>
            index < previous.Count && previous[index].Code == code &&
            previous[index].Staged == staged && path.SequenceEqual(previous[index].Path);

        private void Add(ReadOnlySpan<char> path, char code, bool staged)
        {
            if (Matches(next, path, code, staged))
            {
                files?.Add(previous[next]);
                next++;
                return;
            }

            // Preserve the previous list until the first difference. Also
            // rejoin the old sequence after inserting or dropping a file.
            if (files == null)
            {
                files = new List<Change>(previous.Count + 8);
                for (int i = 0; i < next; i++) files.Add(previous[i]);
            }
            if (Matches(next + 1, path, code, staged))
            {
                files.Add(previous[next + 1]);
                next += 2;
            }
            else files.Add(new(path.ToString(), code, staged));
        }

        public void Parse(ReadOnlySpan<char> records)
        {
            Span<Range> fields = stackalloc Range[11];
            foreach (var range in records.Split('\0'))
            {
                var entry = records[range];
                if (entry.IsEmpty) continue;
                if (entry[0] == '#')
                {
                    if (entry.StartsWith("# branch.head ")) branch = entry[14..].ToString();
                    else if (entry.StartsWith("# branch.oid ")) head = entry[13..].ToString();
                    else if (entry.StartsWith("# branch.upstream ")) upstream = entry[18..].ToString();
                    else if (entry.StartsWith("# branch.ab ")) tracking = entry[12..].ToString();
                    continue;
                }

                // Limit the split so the last field keeps the entire literal path, including spaces.
                int count = entry[0] switch { '?' => 2, 'u' => 11, '1' => 9, _ => 0 };
                if (count == 0 || entry.Split(fields[..count], ' ') != count || entry[fields[0]].Length != 1
                    || (entry[0] != '?' && entry[fields[1]].Length != 2))
                    throw new FormatException("Unexpected Git status record.");

                var path = entry[fields[count - 1]];
                if (path.Length == 0 || path.Contains('\uFFFD'))
                    throw new FormatException("A filename cannot be decoded safely as UTF-8.");
                if (entry[0] == '?') Add(path, '?', false);
                else if (entry[0] == 'u') Add(path, 'U', false);
                else
                {
                    var xy = entry[fields[1]];
                    if (xy[0] != '.')
                    {
                        // Porcelain v2: mI, hI and the literal path, independent of worktree-only edits.
                        AppendIndex(entry[fields[4].Start..fields[5].Start]);
                        AppendIndex(entry[fields[7].Start..]);
                        AppendIndex("\0");
                        Add(path, xy[0], true);
                    }
                    if (xy[1] != '.') Add(path, xy[1], false);
                }
            }
        }
    }
}


public sealed record CommitInfo(string Hash, string Summary, string Author, string Time, string Body)
{
    internal bool HasSingleParent { get; init; }
    public string ShortId => Hash[..7];
    public string Details => $"{Hash}  ·  {Author}  ·  {Time}\n{Summary}\n{Body}".TrimEnd();
}
