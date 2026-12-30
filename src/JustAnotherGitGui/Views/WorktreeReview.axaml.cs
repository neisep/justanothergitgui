using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

public partial class WorktreeReview : UserControl
{
    private CancellationTokenSource? loading;
    private CancellationToken lifetime;
    private string root = "";
    private string start = "";

    public WorktreeReview()
    {
        InitializeComponent();
        Preview.ItemTemplate = new FuncDataTemplate<PatchRow>((row, _) => row == null ? null : PatchVisuals.RenderRow(row, false, false));
        Files.SelectionChanged += async (_, _) => await LoadFile();
    }

    public void ShowFiles(string path, string basis, string[] files, CancellationToken ct)
    {
        root = path;
        start = basis;
        lifetime = ct;
        Count.Text = $"Changed files   {files.Length}";
        Total.IsVisible = files.Length > 0;
        Files.ItemsSource = files;
        if (files.Length == 0) Notice.Text = "No changes since the base commit.";
        else Files.SelectedIndex = 0;
    }

    private async Task LoadFile()
    {
        loading?.Cancel();
        Preview.ItemsSource = null;
        if (Files.SelectedItem is not string file) return;
        FileName.Text = file;
        ToolTip.SetTip(FileName, file);
        using var request = CancellationTokenSource.CreateLinkedTokenSource(lifetime);
        loading = request;
        Notice.IsVisible = true;
        Notice.Text = "Loading diff…";
        try
        {
            var patch = await new Repository(root, request.Token).ReviewDiff(start, file, preview: true);
            if (request.IsCancellationRequested) return;
            var (rows, notice) = PatchRow.Preview(patch, false);
            Preview.ItemsSource = rows;
            if (rows.Length > 0) Preview.ScrollIntoView(0);
            Notice.Text = rows.Length == 0 ? "No textual difference" : notice;
            Notice.IsVisible = Notice.Text.Length != 0;
        }
        catch (Exception ex) { if (!request.IsCancellationRequested) Notice.Text = ex.Message; }
        finally { if (loading == request) loading = null; }
    }

    private async void CountLines(object? sender, RoutedEventArgs e)
    {
        Total.IsVisible = false;
        Totals.Text = "Counting…";
        try
        {
            var counts = await new Repository(root, lifetime).ReviewLineCounts(start);
            Totals.Text = $"All files   +{counts.Added}   −{counts.Removed}";
        }
        catch (Exception ex)
        {
            if (lifetime.IsCancellationRequested) return;
            Totals.Text = "Could not count lines";
            ToolTip.SetTip(Totals, ex.Message);
            Total.IsVisible = true;
        }
    }
}
