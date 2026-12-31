using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Views;

public partial class MainWindow
{
    private void CommitContext(object? sender, ContextRequestedEventArgs e)
    {
        if (VM.Busy || e.Source is not Visual source ||
            source.FindAncestorOfType<ListBoxItem>(true) is not { } row) return;
        var commit = row.DataContext switch
        {
            CommitInfo recent => recent,
            GraphRow graph => graph.Commit.Info,
            _ => null
        };
        if (commit == null) return;

        var state = VM.State;
        var tab = VM.Active;
        var move = new MenuItem { Header = "Move commit to new branch…",
            IsEnabled = commit.Hash == state.Head && VM.CanMoveTip };
        var undo = new MenuItem { Header = "Undo last commit…", IsEnabled = commit.Hash == state.Head && VM.CanEditTip };
        if (!undo.IsEnabled)
        {
            foreach (var item in new[] { move, undo })
            {
                ToolTip.SetShowOnDisabled(item, true);
                ToolTip.SetTip(item, "Requires the latest commit on a local branch with no merge or conflicts.");
            }
        }
        else if (!move.IsEnabled)
        {
            ToolTip.SetShowOnDisabled(move, true);
            ToolTip.SetTip(move, "Only commits with a single parent can be moved.");
        }
        var menu = new ContextMenu { ItemsSource = new[] { move, undo } };
        move.Click += async (_, _) =>
        {
            if (VM.Active == tab) await MoveCommit(commit, state);
        };
        undo.Click += async (_, _) =>
        {
            if (VM.Active == tab && commit.Hash == state.Head) await UndoCommit(state);
        };
        row.ContextMenu = menu;
        menu.Closed += (_, _) => row.ContextMenu = null;
        menu.Open(row);
        e.Handled = true;
    }

    private async void MoveLastCommit(object? sender, RoutedEventArgs e)
    {
        if (VM.History.FirstOrDefault() is { } commit) await MoveCommit(commit, VM.State);
    }

    private Task MoveCommit(CommitInfo commit, Snapshot state) => VM.Use("Move commit", async repo =>
    {
        if (commit.Hash != state.Head)
            throw new InvalidOperationException("Only the latest commit on the current branch can be moved.");
        var parent = await repo.MoveParent(state);
        var choice = await BranchDialog("Move commit to new branch", "Move commit", null,
            CommitSummary($"{commit.ShortId}   {commit.Summary}"),
            Label($"{state.Branch} will move back to {parent[..7]}. You’ll switch to the new branch with this commit and all local changes. Nothing will be pushed."));
        if (choice.NewBranch == null) { VM.Report("Move cancelled"); return; }
        await repo.MoveCommitToNewBranch(state, choice.NewBranch);
        VM.Report($"Moved {commit.ShortId} to {choice.NewBranch} · {state.Branch} is now at {parent[..7]}");
    });

    private async Task<(bool Confirmed, string? NewBranch)> ConfirmMainCommit(Snapshot state)
    {
        var title = $"Commit to {state.Branch}?";
        if (state.MergeInProgress)
            return (await Dialog(title, "Commit anyway", DialogSize.Small, DialogAction.Explicit,
                Label($"This commit will finish the merge on {state.Branch}.")), null);
        return await BranchDialog(title, "Create branch & commit", "Commit anyway",
            CommitSummary(VM.Summary),
            Label($"You’re about to commit directly to {state.Branch}. Enter a new branch name to commit there instead."));
    }

    private static Border CommitSummary(string text) => new()
    {
        Background = Brush.Parse("#233C5C"), Padding = new Thickness(12, 9), CornerRadius = new CornerRadius(5),
        Child = new TextBlock { Text = text, Foreground = Brush.Parse("#B6D7FF"),
            TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = FontWeight.SemiBold }
    };

    private async Task<(bool Confirmed, string? NewBranch)> BranchDialog(string title, string action, string? alternative,
        params Control[] children)
    {
        var name = Input("New branch name");
        name.PlaceholderForeground = Brush.Parse("#9BA9BE");
        name.Background = Brush.Parse("#151921");
        name.MinHeight = 38;
        var create = new Button { Content = action, IsDefault = true, IsEnabled = false };
        var direct = alternative == null ? null : new Button { Content = alternative };
        name.TextChanged += (_, _) => create.IsEnabled =
            !string.IsNullOrWhiteSpace(name.Text) && name.Text.Trim() != VM.Branch;
        name.Loaded += (_, _) => name.Focus();
        var result = await ActionDialog(title, DialogSize.Medium, [.. children, name], create, direct);
        return (result != null, result == create ? name.Text!.Trim() : null);
    }
}
