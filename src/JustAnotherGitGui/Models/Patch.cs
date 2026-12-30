using System.Text;
using System.Text.RegularExpressions;

namespace JustAnotherGitGui.Models;

public sealed record PatchRow(string Left, string Right, string Old, string New, bool Deleted, bool Added, bool Header)
{
    private const int PreviewLimit = 12000;

    internal static async Task<string> ReadPreview(StreamReader output)
    {
        var text = new StringBuilder();
        int deletions = 0, other = 0;
        bool inPatch = false;
        while (await output.ReadLineAsync().ConfigureAwait(false) is { } line)
        {
            if (line.StartsWith("@@ ", StringComparison.Ordinal)) inPatch = true;
            // In split mode the first addition can follow a very long deletion run.
            // Keep one extra row on each side so both modes detect truncation.
            if (inPatch && line.StartsWith('-'))
            {
                if (++deletions > PreviewLimit + 1) continue;
            }
            else if (inPatch) other++;
            text.Append(line).Append('\n');
            if (other > PreviewLimit)
            {
                // Let Git finish and report its exit status without retaining the tail.
                await output.BaseStream.CopyToAsync(Stream.Null).ConfigureAwait(false);
                break;
            }
        }
        return text.ToString();
    }

    public static (PatchRow[] Rows, string Notice) Preview(string patch, bool split, bool showMetadata = false)
    {
        var start = showMetadata ? 0 : patch.IndexOf("\n@@ ", StringComparison.Ordinal) + 1;
        var rows = ParseLines(patch, split, start).Take(PreviewLimit + 1).ToArray();
        return rows.Length > PreviewLimit ? (rows[..PreviewLimit], "Preview limited to 12,000 rows") : (rows, "");
    }

    public static IEnumerable<PatchRow> Parse(string patch, bool split) => ParseLines(patch, split, 0);

    private static ReadOnlySpan<char> ReadLine(string patch, ref int position)
    {
        var rest = patch.AsSpan(position);
        int length = rest.IndexOfAny('\r', '\n');
        if (length < 0)
        {
            position = patch.Length;
            return rest;
        }
        position += length + 1;
        if (rest[length] == '\r' && position < patch.Length && patch[position] == '\n') position++;
        return rest[..length];
    }

    private static IEnumerable<PatchRow> ParseLines(string patch, bool split, int position)
    {
        int oldLine = 0, newLine = 0;
        bool hunk = false;
        while (position < patch.Length)
        {
            if (hunk && split && patch[position] == '-')
            {
                // Git puts deletions before additions. Walk the two runs side by side
                // without copying the whole hunk or queuing lines past the preview limit.
                int left = position;
                while (position < patch.Length && patch[position] == '-') ReadLine(patch, ref position);
                int end = position;
                while (left < end)
                {
                    var removed = ReadLine(patch, ref left).ToString();
                    bool paired = position < patch.Length && patch[position] == '+';
                    var added = paired ? ReadLine(patch, ref position).ToString() : "";
                    yield return new(removed, added, (oldLine++).ToString(), paired ? (newLine++).ToString() : "",
                        true, paired, false);
                }
                continue;
            }

            var line = ReadLine(patch, ref position).ToString();
            if (hunk && line.StartsWith('+'))
            {
                yield return new(split ? "" : line, split ? line : "", "", (newLine++).ToString(), false, true, false);
                continue;
            }
            if (hunk && line.StartsWith('-'))
            {
                yield return new(line, "", (oldLine++).ToString(), "", true, false, false);
                continue;
            }
            if (line.StartsWith("diff ", StringComparison.Ordinal)) hunk = false;
            if (line.StartsWith("@@ ", StringComparison.Ordinal))
            {
                var match = Regex.Match(line, @"^@@ -(\d+)(?:,\d+)? \+(\d+)");
                if (match.Success)
                {
                    oldLine = int.Parse(match.Groups[1].Value);
                    newLine = int.Parse(match.Groups[2].Value);
                    hunk = true;
                }
            }
            var context = hunk && line.StartsWith(' ');
            yield return new(line, split && context ? line : "", context ? (oldLine++).ToString() : "",
                context ? (newLine++).ToString() : "", false, false, !context);
        }
    }
}
