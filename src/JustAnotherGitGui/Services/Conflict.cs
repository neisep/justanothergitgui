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
    public string Before { get; } = before;
    public ConflictLine[] Lines { get; } = Align(current, incoming).ToArray();
    public string? Custom { get; private set; }
    public bool Resolved => Custom != null || Lines.Any(l => l.Included);
    public IEnumerable<ConflictLine> Selected => Ordered(incomingFirst).Where(l => l.Included);
    public string Result => Custom ?? string.Concat(Selected.Select(l => l.Text));

    internal string TextFor(ConflictSide side, bool incomingFirst) =>
        string.Concat(Ordered(incomingFirst).Where(l => (l.Side & side) != 0).Select(l => l.Text));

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
        incomingFirst = false;
        foreach (var line in Lines) line.Included = false;
    }

    public void Take(ConflictSide side, bool incomingFirst = false)
    {
        Custom = null;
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
    internal bool HasFinalNewline => original.EndsWith('\n');
    public string Result
    {
        get
        {
            var result = new StringBuilder();
            foreach (var section in Sections) result.Append(section.Before).Append(section.Result);
            result.Append(After);
            if (!HasFinalNewline && result.Length > 0 && result[^1] == '\n')
            {
                result.Length--;
                if (result.Length > 0 && result[^1] == '\r') result.Length--;
            }
            return result.ToString();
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
            await repository.Stage(relative);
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
    public async Task<string> ConflictStages(string path)
    {
        var stages = await git.Run("ls-files", "--unmerged", "-z", "--", path);
        if (stages.Length == 0) throw new InvalidOperationException("This conflict has already been resolved.");
        CheckedPath(path);
        return stages;
    }
}
