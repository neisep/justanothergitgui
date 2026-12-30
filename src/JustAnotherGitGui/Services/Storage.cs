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
            var value = (T?)JsonSerializer.Deserialize(File.ReadAllText(file), typeof(T), StorageJson.Default);
            // Nullable annotations do not validate collection elements in JSON.
            if (value == null) throw new JsonException();
            var invalid = value switch
            {
                Session session => session.OpenRepos == null || session.OpenRepos.Any(string.IsNullOrWhiteSpace),
                Preferences settings => settings.CommitMessageCustomScopes.Any(string.IsNullOrWhiteSpace),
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

    public WorktreeInfo Info(string root, string key) =>
        Read("worktree-metadata.json", new Metadata()).Repositories.GetValueOrDefault(root)?.GetValueOrDefault(key) ?? new();

    public void SaveInfo(string root, string key, WorktreeInfo? info)
    {
        var data = Read("worktree-metadata.json", new Metadata());
        if (!data.Repositories.TryGetValue(root, out var map)) data.Repositories[root] = map = [];
        if (info == null) map.Remove(key);
        else map[key] = info;
        Write("worktree-metadata.json", data);
    }
}
