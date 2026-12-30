using Avalonia.Interactivity;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;

namespace JustAnotherGitGui.Views;

public partial class MainWindow
{
    private readonly Dictionary<(Tab Tab, string Path), MergeEditor> editors = [];

    private async void Resolve(object? sender, RoutedEventArgs e)
    {
        if (VM.Selected is { IsConflict: true } file) await EditConflict(file);
    }

    private void ShowConflict(bool refreshed = false)
    {
        if (refreshed)
        {
            // A filter hides files temporarily. Only a fresh repository status can retire an editor.
            foreach (var key in editors.Keys.ToArray())
                if (!VM.Tabs.Contains(key.Tab) || key.Tab == VM.Active && VM.State.Head.Length > 0 &&
                    !VM.State.Changes.Any(c => c.IsConflict && c.Path == key.Path))
                    editors.Remove(key);
        }
        var editor = VM.Active is { } tab && VM.Selected is { IsConflict: true } file
            ? editors.GetValueOrDefault((tab, file.Path)) : null;
        if (editor != null)
        {
            // The workspace filter must not hide a conflict from the file count or navigation.
            var files = VM.State.Changes.Where(c => c.IsConflict).ToArray();
            int current = Array.FindIndex(files, c => c.Path == VM.Selected?.Path);
            var next = current >= 0 && files.Length > 1 ? files[(current + 1) % files.Length] : null;
            editor.SetFileProgress(files.Length, next?.Path);
        }
        MergeHost.Content = editor;
        MergeHost.IsVisible = editor != null;
    }

    private async Task EditConflict(Change file, int filesSaved = 0)
    {
        if (VM.Active is not { } tab || VM.Busy) return;
        VM.FullHistory = false;
        if (VM.Filter is { Length: > 0 } filter && !file.Path.Contains(filter, StringComparison.OrdinalIgnoreCase))
            VM.Filter = "";
        VM.Selected = file;
        var key = (tab, file.Path);
        if (editors.TryGetValue(key, out var existing))
        {
            existing.FilesSaved = filesSaved;
            ShowConflict();
            return;
        }
        await VM.Run("Open merge editor", async ct =>
        {
            var repo = new Repository(tab.Path, ct);
            var stages = await repo.ConflictStages(file.Path);
            var conflict = await Task.Run(() => new Conflict(Path.Combine(tab.Path, file.Path)), ct);
            ct.ThrowIfCancellationRequested();
            var editor = new MergeEditor(file.Path, conflict) { FilesSaved = filesSaved };
            editor.Cancelled += (_, _) =>
            {
                editors.Remove(key);
                ShowConflict();
                VM.Report("Resolution cancelled");
            };
            editor.SaveRequested += async (_, _) =>
            {
                if (MergeHost.Content != editor || VM.Active != tab || VM.Busy) return;
                var nextPath = editor.NextPath;
                await VM.Use("Resolve conflict", async active =>
                {
                    await conflict.SaveAndStage(active, stages, editor.PrepareSave());
                    editors.Remove(key);
                    ShowConflict();
                });
                if (VM.Failed || VM.Active != tab || nextPath == null) return;

                // Use the refreshed index. Other conflicts may have been resolved externally.
                var remaining = VM.State.Changes.Where(c => c.IsConflict).ToArray();
                var next = remaining.FirstOrDefault(c => c.Path == nextPath) ?? remaining.FirstOrDefault();
                if (next != null) await EditConflict(next, editor.FilesSaved + 1);
            };
            editors.Add(key, editor);
            ShowConflict();
            VM.Report("Select a block from either side or edit Result directly.");
        }, false);
    }
}
