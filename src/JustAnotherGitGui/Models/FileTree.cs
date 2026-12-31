namespace JustAnotherGitGui.Models;

public interface IFileRow
{
    Change? File { get; }
    int Depth => 0;
    bool Expanded => false;
    bool IsFolder => File == null;
    bool Staged { get; }
    string Path { get; }
    string Name { get; }
    string DisplayCode { get; }
    bool CanToggle { get; }
    IEnumerable<Change> Files { get; }
}

// Git can report tracked and untracked paths in separate runs. Group by literal
// directory names, preserving Git's order within each directory.
public sealed class FileTree
{
    private sealed record IndentedFile(Change File, int Depth) : IFileRow
    {
        public bool Staged => File.Staged;
        public string Path => File.Path;
        public string Name => File.Name;
        public string DisplayCode => File.DisplayCode;
        public bool CanToggle => File.CanToggle;
        public IEnumerable<Change> Files => [File];
    }

    private sealed record FolderRow(Folder First, Folder Folder, string Name, int Depth, bool Expanded) : IFileRow
    {
        public Change? File => null;
        public string Path => Folder.Path;
        public bool Staged => Folder.Staged;
        public bool CanToggle => Folder.CanToggle;
        public string DisplayCode => Folder.Count.ToString();
        public IEnumerable<Change> Files => Folder.Descendants();
    }

    private sealed class Folder(string path)
    {
        public string Path { get; } = path;
        public Dictionary<string, Folder> Children { get; } = new(StringComparer.Ordinal);
        public List<Change> Files { get; } = [];
        public bool Staged { get; private set; }
        public int Count { get; private set; }
        public bool CanToggle { get; private set; }

        public void Add(Change file)
        {
            var current = this;
            var path = file.Path.AsSpan().TrimEnd('/');
            int start = 0;
            while (true)
            {
                current.Count++;
                current.Staged = file.Staged;
                current.CanToggle |= file.CanToggle && !file.IsConflict;
                int length = path[start..].IndexOf('/');
                if (length < 0) break;
                var name = path.Slice(start, length);
                var children = current.Children.GetAlternateLookup<ReadOnlySpan<char>>();
                start += length + 1;
                if (!children.TryGetValue(name, out var child))
                    children[name] = child = new(file.Path[..(start - 1)]);
                current = child;
            }
            current.Files.Add(file);
        }

        public IEnumerable<Change> Descendants()
        {
            foreach (var file in Files) yield return file;
            foreach (var child in Children.Values)
                foreach (var file in child.Descendants()) yield return file;
        }
    }

    private readonly HashSet<string> collapsed = new(StringComparer.Ordinal);
    private readonly HashSet<string> searchCollapsed = new(StringComparer.Ordinal);
    private HashSet<string> Closed => filter.Length == 0 ? collapsed : searchCollapsed;
    private string filter = "";
    private Change[] files = [];
    private Folder? root;
    private bool tree = true;
    public bool HasFolders => root != null;
    public bool HasCollapsedFolders { get; private set; }
    public IFileRow[] Rows { get; private set; } = [];

    public void Update(Change[] visible, bool showTree, string? query = null)
    {
        query ??= "";
        var searchChanged = query != filter;
        var expansionChanged = searchChanged && (Closed.Count != 0 || query.Length == 0 && collapsed.Count != 0);
        if (searchChanged) searchCollapsed.Clear();
        filter = query;
        if (files == visible && tree == showTree)
        {
            if (expansionChanged && root != null) Render();
            return;
        }
        files = visible;
        tree = showTree;
        root = null;
        if (tree && files.Any(f => f.Path.AsSpan().TrimEnd('/').Contains('/')))
        {
            root = new("");
            foreach (var file in files) root.Add(file);
        }
        Render();
    }

    public void Toggle(IFileRow row)
    {
        if (row is not FolderRow folder) return;
        // A refresh may split a compact path or join previously separate folders.
        var part = folder.First;
        while (true)
        {
            if (row.Expanded) Closed.Add(part.Path);
            else Closed.Remove(part.Path);
            if (part == folder.Folder) break;
            part = part.Children.Values.Single();
        }
        Render();
    }

    public void ExpandAll(bool expand)
    {
        Closed.Clear();
        if (!expand && root != null) Collapse(root);
        Render();

        void Collapse(Folder folder)
        {
            foreach (var child in folder.Children.Values)
            {
                Closed.Add(child.Path);
                Collapse(child);
            }
        }
    }

    private void Render()
    {
        HasCollapsedFolders = false;
        if (root == null)
        {
            Rows = files;
            return;
        }
        var rows = new List<IFileRow>();
        Append(root, 0);
        Rows = rows.ToArray();

        void Append(Folder parent, int depth)
        {
            foreach (var child in parent.Children.Values)
            {
                var folder = child;
                var expanded = !Closed.Contains(folder.Path);
                while (folder.Files.Count == 0 && folder.Children.Count == 1)
                {
                    folder = folder.Children.Values.First();
                    expanded &= !Closed.Contains(folder.Path);
                }
                var name = folder.Path[(parent.Path.Length == 0 ? 0 : parent.Path.Length + 1)..];
                rows.Add(new FolderRow(child, folder, name, depth, expanded));
                if (expanded) Append(folder, depth + 1);
                else HasCollapsedFolders = true;
            }
            foreach (var file in parent.Files) rows.Add(depth == 0 ? file : new IndentedFile(file, depth));
        }
    }
}
