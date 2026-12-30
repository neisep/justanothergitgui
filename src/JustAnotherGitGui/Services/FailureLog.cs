using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace JustAnotherGitGui.Services;

// Only fixed operation names and timestamps may reach disk. Git and hook
// diagnostics can contain credentials, paths or private repository contents.
public sealed class FailureLog
{
    private const int Limit = 250;
    private readonly string file;

    internal FailureLog(string folder, string repository)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(repository));
        if (OperatingSystem.IsWindows()) root = root.ToUpperInvariant();
        var id = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(root)));
        file = Path.Combine(folder, id + ".log");
    }

    public bool Exists => File.Exists(file);

    public static string Redact(string message) => Regex.Replace(message,
        """(?i)(https?://[^\s/]+@|(?:bearer|basic)\s+\S+|(?:access_token|token|password|passwd|client_secret|device_code)["']?\s*[:=]\s*["']?[^&\s"',}]+)""",
        "[redacted]", RegexOptions.NonBacktracking);

    public string[] Read() => Exists
        ? File.ReadLines(file).Where(line => !string.IsNullOrWhiteSpace(line)).Take(Limit).ToArray()
        : [];

    public void Record(string operation)
    {
        var name = operation switch
        {
            "Stage" or "Unstage" or "Commit" or "Discard" or "Delete" or "Undo" or "Move commit"
                or "Refresh" or "History" or "Worktrees" or "Open merge editor" or "Resolve conflict"
                or "Fetch" or "Pull" or "Push" or "Tag" or "Reset" or "Add origin" or "Pull request"
                or "Switch branch" or "Create branch" or "Delete branch" => operation,
            _ => null
        };
        if (name == null) return;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        var temp = file + "." + Guid.NewGuid().ToString("N");
        try
        {
            var entries = Read().Prepend($"{DateTime.UtcNow:u}  {name} failed").Take(Limit);
            File.WriteAllLines(temp, entries);
            File.Move(temp, file, true);
        }
        finally { File.Delete(temp); }
    }

    public void Clear() => File.Delete(file);
}
