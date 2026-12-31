using System.Text;
using System.Text.RegularExpressions;

namespace JustAnotherGitGui.Services;

[Flags]
public enum ConflictSide { Current = 1, Incoming = 2, Both = Current | Incoming }

public sealed record ConflictLine(string Text, ConflictSide Side)
{
    public bool Included { get; set; }
}

public sealed class ConflictSection(string before, List<string> current, List<string> incoming, string newline)
{
    private bool incomingFirst;
    private ConflictSide choice;
    internal ConflictSide WithoutNewline { get; set; }
    public string Before { get; } = before;
    public ConflictLine[] Lines { get; } = Align(current, incoming).ToArray();
    public string? Custom { get; private set; }
    public bool Resolved => Custom != null || Lines.Any(l => l.Included);
    public IEnumerable<ConflictLine> Selected => Ordered(incomingFirst).Where(l => l.Included);
    public string Result => Custom ?? Render(Selected, choice);

    internal string TextFor(ConflictSide side, bool incomingFirst) =>
        Render(Ordered(incomingFirst).Where(l => (l.Side & side) != 0), side);

    private string Render(IEnumerable<ConflictLine> lines, ConflictSide side)
    {
        var text = string.Concat(lines.Select(l => l.Text));
        if (side == 0 || (WithoutNewline & side) != side || !text.EndsWith('\n')) return text;
        return text.EndsWith("\r\n", StringComparison.Ordinal) ? text[..^2] : text[..^1];
    }

    private IEnumerable<ConflictLine> Ordered(bool incomingFirst) => incomingFirst ? IncomingFirst() : Lines;

    private IEnumerable<ConflictLine> IncomingFirst()
    {
        // Reverse the order of alternatives between shared lines, leaving each side intact.
        var deferred = new List<ConflictLine>();
        foreach (var line in Lines)
        {
            if (line.Side == ConflictSide.Both)
            {
                foreach (var pending in deferred) yield return pending;
                deferred.Clear();
            }
            if (line.Side == ConflictSide.Current) deferred.Add(line);
            else yield return line;
        }
        foreach (var pending in deferred) yield return pending;
    }

    public void Clear()
    {
        Custom = null;
        choice = 0;
        incomingFirst = false;
        foreach (var line in Lines) line.Included = false;
    }

    public void Take(ConflictSide side, bool incomingFirst = false)
    {
        Custom = null;
        choice = side;
        this.incomingFirst = incomingFirst;
        foreach (var line in Lines) line.Included = (line.Side & side) != 0;
        if (!Resolved) Custom = ""; // Choosing an empty side explicitly accepts its deletion.
    }

    public void Replace(string text)
    {
        if (!Conflict.IsResolvedText(text)) throw new InvalidDataException("Remove conflict markers before applying.");
        Clear();
        Custom = text.Replace("\r\n", "\n").Replace("\n", newline);
        if (Custom.Length != 0 && !Custom.EndsWith('\n')) Custom += newline;
    }

    // Link shared lines in both panes so a mixed selection keeps them once, in order.
    private static IEnumerable<ConflictLine> Align(List<string> left, List<string> right)
    {
        int n = left.Count, m = right.Count;
        if ((n + 1L) * (m + 1L) > 1_000_000)
        {
            // Bound the longest common subsequence table on very large replacements.
            foreach (var line in left) yield return new(line, ConflictSide.Current);
            foreach (var line in right) yield return new(line, ConflictSide.Incoming);
            yield break;
        }
        var lengths = new int[n + 1, m + 1];
        for (int i = n - 1; i >= 0; i--)
            for (int j = m - 1; j >= 0; j--)
                lengths[i, j] = left[i] == right[j] ? lengths[i + 1, j + 1] + 1
                    : Math.Max(lengths[i + 1, j], lengths[i, j + 1]);

        int a = 0, b = 0;
        while (a < n || b < m)
        {
            if (a < n && b < m && left[a] == right[b])
            {
                yield return new(left[a++], ConflictSide.Both);
                b++;
            }
            else if (b == m || a < n && lengths[a + 1, b] >= lengths[a, b + 1])
                yield return new(left[a++], ConflictSide.Current);
            else yield return new(right[b++], ConflictSide.Incoming);
        }
    }
}

public sealed class Conflict
{
    private static readonly UTF8Encoding Strict = new(false, true);
    private readonly string original;
    private readonly string path;
    private string? pendingStage;
    public List<ConflictSection> Sections { get; } = [];
    public IEnumerable<ConflictLine> Lines => Sections.SelectMany(s => s.Lines);
    public string After { get; }
    public string CurrentLabel { get; private set; } = "";
    public string IncomingLabel { get; private set; } = "";
    public string Result
    {
        get
        {
            var result = new StringBuilder();
            foreach (var section in Sections) result.Append(section.Before).Append(section.Result);
            return result.Append(After).ToString();
        }
    }

    public Conflict(string path)
    {
        this.path = path;
        original = Read();
        var newline = original.Contains("\r\n") ? "\r\n" : "\n";
        var common = new StringBuilder();
        var current = new List<string>();
        var incoming = new List<string>();
        var source = "";
        foreach (Match match in Regex.Matches(original, @"[^\n]*\n|[^\n]+$"))
        {
            var line = match.Value;
            if (line.StartsWith("<<<<<<< ", StringComparison.Ordinal))
            {
                if (source != "") throw Unsupported();
                source = "Current";
                if (Sections.Count == 0) CurrentLabel = line[8..].Trim();
            }
            else if (line.StartsWith("||||||| ", StringComparison.Ordinal))
            {
                if (source != "Current") throw Unsupported();
                source = "Base";
            }
            else if (source != "" && line.TrimEnd('\r', '\n') == "=======")
            {
                if (source == "Incoming") throw Unsupported();
                source = "Incoming";
            }
            else if (line.StartsWith(">>>>>>> ", StringComparison.Ordinal))
            {
                if (source != "Incoming") throw Unsupported();
                if (Sections.Count == 0) IncomingLabel = line[8..].Trim();
                Sections.Add(new(common.ToString(), current, incoming, newline));
                common.Clear();
                current.Clear();
                incoming.Clear();
                source = "";
            }
            else if (source == "") common.Append(line);
            else if (source == "Current") current.Add(line);
            else if (source == "Incoming") incoming.Add(line);
        }
        if (source != "" || Sections.Count == 0 || original.Contains('\0')) throw Unsupported();
        After = common.ToString();
        if (After.Length == 0 && !original.EndsWith('\n')) Sections[^1].WithoutNewline = ConflictSide.Both;
    }

    private static InvalidDataException Unsupported() =>
        new("This conflict needs manual resolution outside the app.");

    public string ManualResult(string text)
    {
        var lf = text.Replace("\r\n", "\n");
        return original.Contains("\r\n") ? lf.Replace("\n", "\r\n") : lf;
    }

    public static bool IsResolvedText(string text) =>
        !text.Contains('\0') && !Regex.IsMatch(text, @"(?m)^(?:<{7,}|>{7,}|\|{7,})(?:[ \t]|\r?$)");

    private string Read()
    {
        if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
            throw new InvalidDataException("Cannot edit a symbolic link.");
        return Strict.GetString(File.ReadAllBytes(path));
    }

    public void Save(string result)
    {
        if (Read() != (pendingStage ?? original)) throw new IOException("File changed. Cancel and reopen the editor.");
        if (Sections.Any(s => !s.Resolved)) throw new InvalidDataException("Resolve each conflict before saving.");
        if (!IsResolvedText(result))
            throw new InvalidDataException("Remove conflict markers before saving.");
        var temp = path + "." + Guid.NewGuid().ToString("N");
        try
        {
            File.WriteAllBytes(temp, Strict.GetBytes(result));
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(temp, File.GetUnixFileMode(path));
            File.Move(temp, path, true);
        }
        finally { File.Delete(temp); }
    }

    public async Task SaveAndStage(Repository repository, string stages, string result)
    {
        var relative = Path.GetRelativePath(repository.Root, path).Replace(Path.DirectorySeparatorChar, '/');
        if (await repository.ConflictStages(relative) != stages)
            throw new InvalidOperationException("The conflict changed. Cancel and reopen the editor.");
        Save(result);
        try
        {
            await repository.StageResolution(relative, stages);
            pendingStage = null;
        }
        catch (Exception error)
        {
            // Retry against exactly the bytes we wrote. Never overwrite an intervening external edit.
            pendingStage = result;
            throw new InvalidOperationException($"File saved. Staging failed. Check the index and retry. {error.Message}", error);
        }
    }
}

public sealed partial class Repository
{
    internal async Task<(Conflict Conflict, string Stages)> OpenConflict(string path)
    {
        var stages = await ConflictStages(path);
        var conflict = await Task.Run(() => new Conflict(CheckedPath(path)), token);
        // Git inserts line breaks around markers even when the file ended mid-line.
        // Only a conflict at EOF needs the endings of the two original blobs.
        if (conflict.After.Length == 0)
        {
            foreach (var entry in stages.Split('\0', StringSplitOptions.RemoveEmptyEntries))
            {
                var fields = entry[..entry.IndexOf('\t')].Split(' ');
                if (fields[2] is not ("2" or "3")) continue;
                var side = fields[2] == "2" ? ConflictSide.Current : ConflictSide.Incoming;
                if (await git.Execute(["cat-file", "blob", fields[1]], EndsMidLine))
                    conflict.Sections[^1].WithoutNewline |= side;
            }
        }
        return (conflict, stages);
    }

    private static async Task<bool> EndsMidLine(StreamReader reader)
    {
        var buffer = new byte[8192];
        byte last = (byte)'\n';
        int count;
        while ((count = await reader.BaseStream.ReadAsync(buffer).ConfigureAwait(false)) > 0)
            last = buffer[count - 1];
        return last != '\n';
    }

    internal async Task StageResolution(string path, string stages)
    {
        if (await ConflictStages(path) != stages)
            throw new InvalidOperationException("The conflict changed. Cancel and reopen the editor.");
        await git.Run("add", "--", path);
    }

    public async Task<string> ConflictStages(string path)
    {
        var stages = await git.Run("ls-files", "--unmerged", "-z", "--", path);
        if (stages.Length == 0) throw new InvalidOperationException("This conflict has already been resolved.");
        CheckedPath(path);
        return stages;
    }
}
