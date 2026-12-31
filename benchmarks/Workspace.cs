#:project ../src/JustAnotherGitGui/JustAnotherGitGui.csproj
#:property PublishAot=false
// Run with dotnet run -c Release --no-cache --file benchmarks/Workspace.cs
// Median of 21 runs without window rendering. Allocation counts cover synchronous work only.
using System.Diagnostics;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;

var folder = Directory.CreateTempSubdirectory("jagg-perf-");
try
{
    Environment.SetEnvironmentVariable("GIT_CONFIG_GLOBAL", Path.Combine(folder.FullName, "empty-config"));
    Environment.SetEnvironmentVariable("GIT_CONFIG_NOSYSTEM", "1");
    var root = folder.CreateSubdirectory("repo").FullName;
    var git = new GitCli(root);
    await git.Run("init", "-q");
    for (int i = 0; i < 10000; i++)
        File.WriteAllText(Path.Combine(root, $"file-{i:D5}.txt"), "one\n");
    await git.Run("add", "-A");
    await git.Run("-c", "user.name=Benchmark", "-c", "user.email=bench@example.org",
        "commit", "-qm", "base", "--no-gpg-sign");
    foreach (var file in Directory.EnumerateFiles(root))
        File.AppendAllText(file, "two\n");

    var raw = await git.Run("status", "--branch", "--porcelain=v2", "-z", "--no-renames", "-uall");
    var vm = new MainViewModel(new Storage(folder.FullName));
    await vm.Start(root);
    if (vm.Failed) throw new InvalidOperationException(vm.Message);
    await vm.Reload();
    if (vm.Failed) throw new InvalidOperationException(vm.Message);
    if (vm.Pending.Length != 10000) throw new InvalidOperationException("Expected 10,000 modified files.");
    Measure("Parse 10k modified paths", () => Snapshot.Parse(raw));
    // Keep the first file selected. Read both lists for bindings, counts and layout.
    void Filter(string query, int expected)
    {
        vm.Filter = query;
        for (int i = 0; i < 3; i++)
            if (vm.Pending.Length + vm.Staged.Length != expected) throw new InvalidOperationException("Unexpected file count");
    }
    Measure("Filter and clear 10k", () =>
    {
        Filter("file-00", 1000);
        Filter("", 10000);
    });

    var flatTree = new FileTree();
    Measure("Filter + tree rows 10k", () =>
    {
        Filter("file-00", 1000);
        flatTree.Update(vm.Pending, true, vm.Filter);
        Filter("", 10000);
        flatTree.Update(vm.Pending, true);
    });

    var nested = vm.Pending.Select((file, i) => file with { Path = $"src/project{i / 100}/files/{file.Name}" }).ToArray();
    var tree = new FileTree();
    Measure("Tree 10k expanded", () =>
    {
        tree = new FileTree();
        tree.Update(nested, true);
        if (tree.Rows.Length != 10101) throw new InvalidOperationException("Expected 101 folders.");
    });
    tree.Toggle(tree.Rows[0]);
    var matching = nested[..1000];
    Measure("Tree filter and restore", () =>
    {
        tree.Update(matching, true, "file-00");
        if (tree.Rows.Length != 1011) throw new InvalidOperationException("Expected expanded matches.");
        tree.Update(nested, true);
        if (tree.Rows.Length != 1) throw new InvalidOperationException("Expected collapsed root.");
    });

    var patch = "diff --git a/a b/a\n@@ -0,0 +1,250000 @@\n" +
        string.Concat(Enumerable.Repeat("+public class Example {}\n", 250000));
    Measure("Split 250k additions", () => PatchRow.Preview(patch, true));
    Measure("Unified 250k additions", () => PatchRow.Preview(patch, false));

    async Task Refresh(string label, int expectedRows)
    {
        var times = new List<double>();
        for (int i = 0; i < 21; i++)
        {
            var start = Stopwatch.GetTimestamp();
            await vm.Reload();
            var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            if (vm.Failed) throw new InvalidOperationException(vm.Message);
            if (vm.Rows.Length != expectedRows)
                throw new InvalidOperationException($"Expected {expectedRows} rows, got {vm.Rows.Length}.");
            times.Add(elapsed);
        }
        Console.WriteLine($"{label,-24} {times.Order().ElementAt(10):F3} ms");
    }
    await Refresh("Git refresh, 10k files", 3);
    File.WriteAllText(Path.Combine(root, "file-00000.txt"),
        string.Concat(Enumerable.Repeat("public class Example {}\n", 250000)));
    await Refresh("Same + 250k-line diff", 12000);
}
finally { folder.Delete(true); }

static void Measure(string name, Action action)
{
    for (int i = 0; i < 5; i++) action();
    var times = new double[21];
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < times.Length; i++)
    {
        var start = Stopwatch.GetTimestamp();
        action();
        times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }
    long bytes = (GC.GetAllocatedBytesForCurrentThread() - before) / times.Length;
    Console.WriteLine($"{name,-24} {times.Order().ElementAt(10):F3} ms  {bytes:N0} B/op");
}
