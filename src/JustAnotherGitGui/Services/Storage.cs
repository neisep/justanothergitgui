using System.Text.Json;
using System.Text.Json.Serialization;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Services;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    WriteIndented = true, IgnoreReadOnlyProperties = true, RespectNullableAnnotations = true)]
[JsonSerializable(typeof(Preferences))]
[JsonSerializable(typeof(Session))]
[JsonSerializable(typeof(Metadata))]
internal partial class StorageJson : JsonSerializerContext;

public sealed class Storage(string folder)
{
    public FailureLog Failures(string repository) => new(Path.Combine(folder, "dotnet", "failures"), repository);

    public static Storage Default()
    {
        var config = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData,
            Environment.SpecialFolderOption.DoNotVerify);
        if (!Path.IsPathFullyQualified(config))
            throw new InvalidOperationException("Cannot locate the user configuration directory.");
        return new Storage(Path.Combine(config, "justanothergitgui"));
    }

    public T Read<T>(string name, T fallback)
    {
        var file = Path.Combine(folder, "dotnet", name);
        if (!File.Exists(file)) file = Path.Combine(folder, name);
        if (!File.Exists(file)) return fallback;
        try
        {
            // Windows readers must allow another instance to atomically replace the file.
            using var input = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            var value = (T?)JsonSerializer.Deserialize(input, typeof(T), StorageJson.Default);
            // Nullable annotations do not validate collection elements in JSON.
            if (value == null) throw new JsonException();
            var invalid = value switch
            {
                Session session => session.OpenRepos == null || session.OpenRepos.Any(string.IsNullOrWhiteSpace),
                Preferences settings => settings.CommitMessageRuleset is not ("off" or "conventional_commits")
                    || settings.CommitMessageCustomScopes.Any(string.IsNullOrWhiteSpace),
                Metadata metadata => metadata.Repositories.Values.Any(map => map == null || map.Values.Any(info => info == null)),
                _ => false
            };
            if (invalid) throw new JsonException();
            return value;
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"Invalid data in {file}. Repair the file and restart.", error);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new InvalidDataException($"Cannot read {file}. Check file access and restart.", error);
        }
    }

    public void Write<T>(string name, T value)
    {
        var dir = Directory.CreateDirectory(Path.Combine(folder, "dotnet"));
        var file = Path.Combine(dir.FullName, name);
        var temp = file + "." + Guid.NewGuid().ToString("N");
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(value, typeof(T), StorageJson.Default));
            File.Move(temp, file, true);
        }
        finally { File.Delete(temp); }
    }

    private const string WorktreeFile = "worktree-metadata.json";

    // Rust canonicalizes Windows paths with a verbatim prefix, including UNC shares.
    private static string MetadataKey(Metadata data, string root)
    {
        if (!OperatingSystem.IsWindows() || data.Repositories.ContainsKey(root)) return root;
        var legacy = root.StartsWith(@"\\") ? @"\\?\UNC\" + root[2..] : @"\\?\" + root;
        return data.Repositories.Keys.FirstOrDefault(k => k.Equals(root, StringComparison.OrdinalIgnoreCase)
            || k.Equals(legacy, StringComparison.OrdinalIgnoreCase)) ?? root;
    }

    internal Dictionary<string, WorktreeInfo> WorktreeEntries(string root)
    {
        var data = Read(WorktreeFile, new Metadata());
        return data.Repositories.GetValueOrDefault(MetadataKey(data, root)) ?? [];
    }

    public WorktreeInfo Info(string root, string key) => WorktreeEntries(root).GetValueOrDefault(key)?.Normalized() ?? new();

    public void SaveInfo(string root, string key, WorktreeInfo? info, WorktreeInfo? expected = null)
    {
        // All repositories share one file. Serialize the whole update across app instances.
        using var gate = new Mutex("JustAnotherGitGui.WorktreeMetadata", new NamedWaitHandleOptions
            { CurrentUserOnly = true, CurrentSessionOnly = false });
        try
        {
            if (!gate.WaitOne(TimeSpan.FromSeconds(5)))
                throw new InvalidOperationException("Worktree metadata is busy. Try saving again.");
        }
        catch (AbandonedMutexException) { } // We own the lock now. Read the last atomic write.
        try
        {
            var data = Read(WorktreeFile, new Metadata());
            root = MetadataKey(data, root);
            if (!data.Repositories.TryGetValue(root, out var map)) data.Repositories[root] = map = [];
            if (expected != null && (map.GetValueOrDefault(key)?.Normalized() ?? new()) != expected)
                throw new InvalidOperationException("The worktree metadata changed. Review it before saving.");
            var normalized = info?.Normalized();
            if (normalized == null || normalized == new WorktreeInfo()) map.Remove(key);
            else map[key] = normalized;
            if (map.Count == 0) data.Repositories.Remove(root);
            Write(WorktreeFile, data);
        }
        finally { gate.ReleaseMutex(); }
    }
}
