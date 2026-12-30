namespace JustAnotherGitGui.Models;

public sealed record DemoCommit(string Summary, string Id, string Author, string Time, DemoFile[] Files,
    string Body = "", string? Branch = null, string? Remote = null, string? Tag = null);

public sealed record DemoFile(string Path, string Code, string Patch)
{
    public string Name => System.IO.Path.GetFileName(Path);
    public string Folder => Path[..^Name.Length];
    public string Added => "+" + Patch.Split('\n').Count(line => line.StartsWith('+'));
    public string Removed => "−" + Patch.Split('\n').Count(line => line.StartsWith('-'));
    public bool IsNew => Code == "A";
    public bool CanSplit => !IsNew && Code != "D";
}

internal static class DemoData
{
    internal static readonly DemoFile[] Files =
    [
        new("src/Services/StatusReader.cs", "M", """
            @@ -22,15 +22,16 @@
             public sealed class StatusReader
             {
                 private readonly GitClient git;

            -    public string ReadStatus()
            +    public async Task<string> ReadStatusAsync(
            +        CancellationToken token)
                 {
            -        var args = "status";
            -        return git.Run(args);
            +        var args = "status --short --branch";
            +        return await git.RunAsync(args, token);
                 }

                 public bool HasChanges(string status)
                 {
            -        return status.Length > 0;
            +        return status.Contains("\n");
                 }
             }
            """.Replace("\n\n", "\n \n")),
        new("src/Views/MainWindow.axaml", "M", """
            @@ -34,3 +34,4 @@
             <StackPanel Orientation="Horizontal">
            -    <Button Content="Reload" />
            +    <Button Content="Refresh"
            +            Command="{Binding RefreshCommand}" />
             </StackPanel>
            """),
        new("src/Models/BranchInfo.cs", "A", """
            @@ -0,0 +1,6 @@
            +namespace GitClient.Models;
            +
            +public record BranchInfo(
            +    string Name,
            +    int Ahead,
            +    int Behind);
            """),
        new("src/Services/GitClient.cs", "M", """
            @@ -47,7 +47,7 @@
             public sealed class GitClient
             {
            -    public string Run(string args)
            +    public Task<string> RunAsync(string args, CancellationToken token)
                 {
            -        return process.Execute(args);
            +        return process.ExecuteAsync(args, token);
                 }
             }
            """),
        new("README.md", "M", """
            @@ -7,4 +7,6 @@
             ## Features

             - Review changes
            +- Track incoming and outgoing commits
            +- Cancel pending operations
             - Stage files
            """.Replace("\n\n", "\n \n"))
    ];

    private static readonly DemoFile EmptyRepo = new("src/Services/Repository.cs", "M", """
        @@ -38,4 +38,6 @@
         public string[] GetHistory()
         {
        +    if (!HasHead())
        +        return [];
             return git.Lines("log", "--oneline");
         }
        """);
    private static readonly DemoFile EmptyTest = new("tests/RepositoryTests.cs", "M", """
        @@ -21,2 +21,8 @@
         public class RepositoryTests
         {
        +    [Fact]
        +    public void EmptyHistory()
        +    {
        +        var repo = CreateRepository();
        +        Assert.Empty(repo.GetHistory());
        +    }
        """);

    private static readonly DemoFile DiffLayout = new("src/Views/DiffView.axaml", "A", """
        @@ -0,0 +1,3 @@
        +<Grid ColumnDefinitions="*,*">
        +    <GridSplitter />
        +</Grid>
        """);
    private static readonly DemoFile DiffColors = new("src/Views/DiffView.cs", "M", """
        @@ -20,1 +20,2 @@
        -row.Background = panel;
        +if (added) row.Background = green;
        +if (removed) row.Background = red;
        """);

    internal static readonly DemoCommit[] History =
    [
        new("Add keyboard shortcuts for staging", "e014d32", "Linnea Berg", "12 min ago",
            [new("src/Views/MainWindow.axaml.cs", "M", """
                @@ -62,5 +62,9 @@
                 private void OnKeyDown(KeyEventArgs e)
                 {
                -    if (e.Key == Key.F5)
                -        Refresh();
                +    if (e.KeyModifiers == KeyModifiers.Control)
                +    {
                +        if (e.Key == Key.S) ToggleStage();
                +        if (e.Key == Key.L) FocusSummary();
                +    }
                +    if (e.Key == Key.F5) Refresh();
                 }
                """),
             new("src/Views/MainWindow.axaml", "M", """
                @@ -41,3 +41,4 @@
                 <Button Command="{Binding StageCommand}"
                -        ToolTip.Tip="Stage">
                +        ToolTip.Tip="Stage (Ctrl+S)"
                +        Focusable="False">
                 </Button>
                """),
             new("README.md", "M", """
                @@ -10,2 +10,5 @@
                 ## Shortcuts
                 - F5 refreshes the repository.
                +- Ctrl+S stages or unstages a file.
                +- Ctrl+L focuses the commit summary.
                +- Ctrl+Enter commits staged changes.
                """)], "Stage the selected file and focus the commit summary from the keyboard.", Branch: "HEAD → feature/status"),
        new("Merge fix/empty-repo into main", "a159bf7", "Alex Lind", "48 min ago",
            [EmptyRepo, EmptyTest], Branch: "main", Remote: "origin/main"),
        new("Improve branch selection", "6c54fc8", "Alex Lind", "1 hour ago",
            [new("src/Views/BranchPicker.cs", "M", """
                @@ -32,4 +32,5 @@
                 private void Open()
                 {
                -    rows = branches;
                +    rows = branches.OrderByDescending(b => b.Current);
                +    search.Focus();
                 }
                """)], Remote: "origin/feature/status"),
        new("Handle empty repositories", "a59b8c2", "Linnea Berg", "3 hours ago",
            [EmptyRepo], Branch: "fix/empty-repo"),
        new("Preserve the selected file on refresh", "10aad25", "Sara Holm", "5 hours ago",
            [new("src/ViewModels/Workspace.cs", "M", """
                @@ -82,3 +82,5 @@
                +var path = Selected?.Path;
                 Files = repository.Changes();
                -Selected = Files.FirstOrDefault();
                +Selected = Files.FirstOrDefault(f => f.Path == path)
                +    ?? Files.FirstOrDefault();
                 UpdateDiff();
                """)]),
        new("Cover the first commit in repository tests", "d76a227", "Linnea Berg", "Yesterday", [EmptyTest]),
        new("Add file filter", "d26fa7c", "Alex Lind", "Yesterday",
            [new("src/Views/MainWindow.axaml", "M", """
                @@ -18,2 +18,4 @@
                 <StackPanel>
                +    <TextBox Text="{Binding Filter}"
                +             PlaceholderText="Filter files…" />
                     <ItemsControl ItemsSource="{Binding Files}" />
                """)], Tag: "v1.4.0"),
        new("Merge feature/diff into main", "9fb4a6d", "Sara Holm", "15 Dec", [DiffLayout, DiffColors]),
        new("Highlight added and removed lines", "072f137", "Alex Lind", "15 Dec", [DiffColors]),
        new("Show side-by-side diffs", "487fc6a", "Alex Lind", "14 Dec", [DiffLayout]),
        new("Introduce repository service", "a703d1b", "Linnea Berg", "13 Dec",
            [new("src/Services/Repository.cs", "A", "@@ -0,0 +1,4 @@\n+public class Repository(GitClient git)\n+{\n+    public string[] GetHistory() => git.Lines(\"log\");\n+}")]),
        new("Create the desktop project", "672be92", "Sara Holm", "12 Dec",
            [new("README.md", "A", "@@ -0,0 +1,3 @@\n+# GitClient\n+\n+A desktop client for Git.")], Tag: "v1.0.0")
    ];
}
