using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.ViewModels;

public sealed partial class HistoryViewModel : ObservableObject
{
    private const int PageSize = 100;
    private const string MissingCommit = "The selected commit is no longer in history. Select another commit.";
    private HistoryGraph layout = new();
    private Func<CancellationToken, IHistorySource>? source;
    private CancellationTokenSource? loading, listing, preview;
    private string patch = "";
    private string? preferredPath;
    private string? loadingTarget;

    [ObservableProperty] public partial bool TreeView { get; set; }
    public ObservableCollection<GraphRow> Commits { get; } = [];
    [ObservableProperty] public partial bool Open { get; set; }
    [ObservableProperty] public partial bool HasMore { get; set; }
    [ObservableProperty] public partial string Message { get; set; } = "";
    [ObservableProperty] public partial string DetailMessage { get; set; } = "";
    [ObservableProperty] public partial GraphRow? SelectedCommit { get; set; }
    [ObservableProperty] public partial Change[] Files { get; set; } = [];
    [ObservableProperty] public partial Change? SelectedFile { get; set; }
    public string ModeLabel => Split ? "Unified" : "Split";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(ModeLabel))] public partial bool Split { get; set; }
    [ObservableProperty] public partial PatchRow[] Rows { get; set; } = [];
    [ObservableProperty] public partial string Added { get; set; } = "";
    [ObservableProperty] public partial string Removed { get; set; } = "";

    public void Show(Func<CancellationToken, IHistorySource> createSource, string? hash = null)
    {
        source = createSource;
        Open = true;
        _ = Load(false, hash);
    }

    public void Close()
    {
        Open = false;
        source = null;
        loading?.Cancel();
        listing?.Cancel();
        preview?.Cancel();
        preferredPath = loadingTarget = null;
        SelectedCommit = null;
        Commits.Clear();
        layout = new();
        HasMore = false;
    }

    public void Refresh()
    {
        if (Open) _ = Load(false, SelectedCommit?.Commit.Info.Hash ?? loadingTarget);
    }

    [RelayCommand] public Task More() => Load(true, null);

    private async Task Load(bool append, string? target)
    {
        if (source == null) return;
        loading?.Cancel();
        using var request = new CancellationTokenSource();
        loading = request;
        if (!append && SelectedFile != null) preferredPath = SelectedFile.Path;
        loadingTarget = target;
        var repo = source(request.Token);
        var count = append ? PageSize : Math.Max(PageSize, Commits.Count);
        HasMore = false;
        Message = "Loading history…";
        try
        {
            if (!append)
            {
                SelectedCommit = null;
                Commits.Clear();
                layout = new();
            }
            GraphRow? match = null;
            bool more;
            while (true)
            {
                // Check the previous page boundary before appending older rows.
                var overlap = Commits.Count == 0 ? 0 : 1;
                var page = await repo.History(Commits.Count - overlap, count + overlap + 1);
                if (request.IsCancellationRequested) return;
                if (overlap == 1 && page.FirstOrDefault()?.Info.Hash != Commits[^1].Commit.Info.Hash)
                    throw new InvalidOperationException("History changed. Refresh to reload the graph.");
                more = page.Length > count + overlap;
                foreach (var commit in page.Skip(overlap).Take(count))
                {
                    var row = layout.Add(commit);
                    Commits.Add(row);
                    if (commit.Info.Hash == target) match = row;
                }
                if (!more || target == null || match != null || SelectedCommit != null) break;
                // Avoid loading an entire large repository just to discover that
                // the selected commit was replaced. The extra row is already known.
                if (overlap == 0 && page[^1].Info.Hash != target)
                {
                    var reachable = await repo.IsInHistory(target);
                    if (request.IsCancellationRequested) return;
                    if (!reachable || SelectedCommit != null) break;
                }
                count = PageSize;
            }
            HasMore = more;
            Message = Commits.Count == 0 ? "No commits yet" : "";
            if (!append && SelectedCommit == null)
            {
                if (target != null && match == null)
                {
                    preferredPath = null;
                    Message = MissingCommit;
                }
                else SelectedCommit = match ?? Commits.FirstOrDefault();
            }
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception ex) { if (!request.IsCancellationRequested) Message = ex.Message; }
        finally { if (loading == request) { loading = null; loadingTarget = null; } }
    }

    partial void OnSelectedCommitChanged(GraphRow? value)
    {
        listing?.Cancel();
        SelectedFile = null;
        Files = [];
        DetailMessage = "";
        if (value != null && source != null)
        {
            if (Message == MissingCommit) Message = "";
            var path = loadingTarget == value.Commit.Info.Hash ? preferredPath : null;
            preferredPath = null;
            _ = LoadFiles(value.Commit.Info.Hash, path);
        }
    }

    private async Task LoadFiles(string hash, string? path)
    {
        using var request = new CancellationTokenSource();
        listing = request;
        DetailMessage = "Loading files…";
        try
        {
            var files = await source!(request.Token).CommitFiles(hash);
            if (request.IsCancellationRequested) return;
            Files = files;
            DetailMessage = files.Length == 0 ? "No files changed in this commit" : "";
            SelectedFile = files.FirstOrDefault(f => f.Path == path) ?? files.FirstOrDefault();
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception ex) { if (!request.IsCancellationRequested) DetailMessage = ex.Message; }
        finally { if (listing == request) listing = null; }
    }

    partial void OnSelectedFileChanged(Change? value)
    {
        preview?.Cancel();
        patch = "";
        Rows = [];
        Added = Removed = DetailMessage = "";
        if (value != null && SelectedCommit != null && source != null)
            _ = LoadPatch(SelectedCommit.Commit.Info.Hash, value.Path);
    }

    private async Task LoadPatch(string hash, string path)
    {
        using var request = new CancellationTokenSource();
        preview = request;
        DetailMessage = "Loading diff…";
        try
        {
            var text = await source!(request.Token).ShowCommit(hash, path, preview: true);
            if (request.IsCancellationRequested) return;
            patch = text.Length == 0 ? "No textual difference" : text;
            Render();
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception ex) { if (!request.IsCancellationRequested) DetailMessage = ex.Message; }
        finally { if (preview == request) preview = null; }
    }

    [RelayCommand] private void ToggleMode() => Split = !Split;
    partial void OnSplitChanged(bool value) { if (patch.Length > 0) Render(); }

    private void Render()
    {
        (Rows, DetailMessage) = PatchRow.Preview(patch, Split);
        Added = "+" + Rows.Count(row => row.Added);
        Removed = "−" + Rows.Count(row => row.Deleted);
    }
}
