using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.ViewModels;

public sealed record FileItem(DemoFile File, bool Selected, bool Staged);

// In-memory sample for reviewing the workspace without opening a Git repository.
public sealed partial class DemoViewModel : ObservableObject
{
    private readonly List<DemoFile> files = [.. DemoData.Files];
    private readonly HashSet<DemoFile> staged = [.. DemoData.Files.Skip(3)];
    public System.Collections.ObjectModel.ObservableCollection<DemoCommit> History { get; } = [.. DemoData.History];

    [ObservableProperty] public partial string Repository { get; set; } = "GitClient";
    [ObservableProperty] public partial string Branch { get; set; } = "feature/status";
    [ObservableProperty] public partial string Filter { get; set; } = "";
    [ObservableProperty] public partial string Summary { get; set; } = "";
    [ObservableProperty] public partial string Description { get; set; } = "";
    [ObservableProperty] public partial string Notice { get; set; } = "Local demo";
    [ObservableProperty] public partial int Outgoing { get; set; } = 1;
    [ObservableProperty] public partial bool Split { get; set; } = true;
    [ObservableProperty] public partial bool Sidebar { get; set; } = true;
    [ObservableProperty] public partial bool HistoryOpen { get; set; } = true;
    [ObservableProperty] public partial bool FullHistory { get; set; }
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasSelection))]
    public partial DemoFile? Selected { get; set; } = DemoData.Files[0];

    public HistoryViewModel Graph { get; } = new();

    partial void OnFullHistoryChanged(bool value)
    {
        if (value) Graph.Show(_ => new DemoHistorySource(History));
        else Graph.Close();
    }

    public bool HasSelection => Selected != null;
    private IEnumerable<DemoFile> Visible => files.Where(f => f.Path.Contains(Filter ?? "", StringComparison.OrdinalIgnoreCase));
    public FileItem[] Pending => Items(false);
    public FileItem[] Staged => Items(true);
    private FileItem[] Items(bool inIndex) => Visible.Where(f => staged.Contains(f) == inIndex)
        .Select(f => new FileItem(f, f == Selected, inIndex)).ToArray();
    public string StagedCount => $"{staged.Count} staged";
    public string Status => $"{files.Count} changed  ·  {StagedCount}";
    public string EmptyMessage => files.Count == 0 ? "Working tree clean" : "No matching files";
    public bool CanCommit => staged.Count > 0 && !string.IsNullOrWhiteSpace(Summary);

    partial void OnSummaryChanged(string value) => CommitCommand.NotifyCanExecuteChanged();
    partial void OnFilterChanged(string value) => Refresh();

    private void Refresh()
    {
        if (Selected == null || !Visible.Contains(Selected)) Selected = Visible.FirstOrDefault();
        OnPropertyChanged(nameof(Pending));
        OnPropertyChanged(nameof(Staged));
        OnPropertyChanged(nameof(StagedCount));
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(EmptyMessage));
        CommitCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    public void Select(DemoFile file)
    {
        Selected = file;
        Refresh();
        FullHistory = false;
    }

    [RelayCommand]
    public void ToggleStage(DemoFile? file)
    {
        if (file == null || !files.Contains(file)) return;
        if (!staged.Remove(file)) staged.Add(file);
        Refresh();
    }

    [RelayCommand] private void StageAll() { staged.UnionWith(Visible); Refresh(); }
    [RelayCommand] private void UnstageAll() { staged.ExceptWith(Visible); Refresh(); }
    [RelayCommand] private void ToggleSplit() => Split = !Split;
    [RelayCommand] private void ToggleSidebar() => Sidebar = !Sidebar;

    [RelayCommand]
    public void ToggleHistory()
    {
        HistoryOpen = !HistoryOpen;
        FullHistory = false;
    }

    [RelayCommand]
    public void ExpandHistory()
    {
        FullHistory = !FullHistory;
        HistoryOpen = true;
    }

    [RelayCommand(CanExecute = nameof(CanCommit))]
    public void Commit()
    {
        if (!CanCommit) return;
        History[0] = History[0] with { Branch = null };
        History.Insert(0, new(Summary.Trim(), $"demo{History.Count:000}", "You", "Just now",
            files.Where(staged.Contains).ToArray(), Description, Branch: $"HEAD → {Branch}"));
        if (FullHistory) Graph.Refresh();
        files.RemoveAll(staged.Contains);
        staged.Clear();
        Outgoing++;
        Summary = Description = "";
        Notice = "Demo commit created";
        Refresh();
    }

    [RelayCommand]
    private void Simulate(string operation)
    {
        if (operation == "Push") Outgoing = 0;
        Notice = operation + " simulated locally";
    }
}
