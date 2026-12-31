using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using JustAnotherGitGui.Models;
using neisep.NerdFonts;

namespace JustAnotherGitGui.Views;

public partial class FileList : ListBox
{
    protected override Type StyleKeyOverride => typeof(ListBox);
    public bool Editable { get; set; }
    public event Action<Change>? FileChosen;
    public event Action? FolderChosen;
    public event Action<IFileRow>? ActionRequested;
    private FileTree tree = new();
    private bool updating;
    private Change? current;

    public static readonly FuncValueConverter<int, double> Indent = new(depth => Math.Min(depth, 6) * 12);
    public static readonly FuncValueConverter<IFileRow, string> Icon = new(row =>
        row?.IsFolder != true ? Oct.File : row.Expanded ? Oct.ChevronDown : Oct.ChevronRight);
    private static readonly IBrush CountColor = Brush.Parse("#9BA9BE");
    private static readonly IBrush NewColor = Brush.Parse("#61D6A0");
    private static readonly IBrush ChangedColor = Brush.Parse("#79B2FF");
    public static readonly FuncValueConverter<IFileRow, IBrush> StatusBrush = new(row =>
        row?.IsFolder == true ? CountColor : row?.File?.IsNew == true ? NewColor : ChangedColor);
    public static readonly FuncValueConverter<IFileRow, string> Hint = new(row =>
        row?.File?.ToggleHint ?? (row?.Staged == true ? "Unstage folder" : "Stage folder"));
    public static readonly FuncValueConverter<IFileRow, string> ActionIcon = new(row =>
        row?.File?.IsConflict == true ? Oct.GitMerge : row?.Staged == true ? Oct.Dash : Oct.Plus);

    public FileList()
    {
        InitializeComponent();
        SelectionChanged += (_, _) =>
        {
            if (updating || SelectedItem is not IFileRow row) return;
            if (row.File is { } file)
            {
                current = file;
                FileChosen?.Invoke(file);
            }
            else FolderChosen?.Invoke();
        };
        AddHandler(KeyDownEvent, FolderKey, RoutingStrategies.Tunnel);
    }

    internal static void ConnectFolderToggle(Button button, params FileList[] lists)
    {
        bool ExpandNext() => lists.Any(list => list.tree.HasCollapsedFolders);

        void UpdateButton()
        {
            button.IsVisible = lists.Any(list => list.tree.HasFolders);
            var expand = ExpandNext();
            var label = expand ? "Expand all folders" : "Collapse all folders";
            ((TextBlock)button.Content!).Text = expand ? Oct.Unfold : Oct.Fold;
            ToolTip.SetTip(button, label);
            Avalonia.Automation.AutomationProperties.SetName(button, label);
        }

        foreach (var list in lists)
            list.PropertyChanged += (_, e) =>
            {
                if (e.Property == ItemsSourceProperty) UpdateButton();
            };
        button.Click += (_, _) =>
        {
            var expand = ExpandNext();
            foreach (var list in lists) list.ExpandAll(expand);
        };
        UpdateButton();
    }

    public void ResetTree() => tree = new();

    public void Update(Change[] files, bool showTree, Change? selected, string? filter = null)
    {
        tree.Update(files, showTree, filter);
        if (ItemsSource == tree.Rows && current == selected) return;
        current = selected;
        updating = true;
        ItemsSource = tree.Rows;
        SelectedItem = selected == null ? null : Array.Find(tree.Rows, row => row.File == selected);
        updating = false;
    }

    public void ExpandAll(bool expand)
    {
        tree.ExpandAll(expand);
        RefreshRows(null);
    }

    private void RefreshRows(IFileRow? folder)
    {
        if (ItemsSource == tree.Rows) return;
        updating = true;
        if (folder != null)
        {
            ItemsSource = tree.Rows;
            SelectedIndex = Array.FindIndex(tree.Rows, r => r.IsFolder && r.Path == folder.Path);
            FolderChosen?.Invoke();
            UpdateLayout();
            ContainerFromIndex(SelectedIndex)?.Focus();
        }
        else
        {
            var selected = SelectedItems!.Cast<IFileRow>().Select(r => r.File).OfType<Change>().ToHashSet();
            ItemsSource = tree.Rows;
            for (int i = 0; i < tree.Rows.Length; i++)
                if (tree.Rows[i].File is { } file && selected.Contains(file)) Selection.Select(i);
        }
        updating = false;
    }

    private void ToggleFolder(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: IFileRow { IsFolder: true } row })
        {
            e.Handled = true;
            tree.Toggle(row);
            RefreshRows(row);
        }
    }

    private void FolderKey(object? sender, KeyEventArgs e)
    {
        if (SelectedItem is not IFileRow { IsFolder: true } row ||
            e.Key is not (Key.Enter or Key.Left or Key.Right)) return;
        e.Handled = true;
        if (e.Key == Key.Enter || row.Expanded == (e.Key == Key.Left))
        {
            tree.Toggle(row);
            RefreshRows(row);
        }
    }

    private void HandledTap(object? sender, TappedEventArgs e) => e.Handled = true;

    private void ToggleFile(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (Editable && sender is Button { DataContext: IFileRow row }) ActionRequested?.Invoke(row);
    }
}
