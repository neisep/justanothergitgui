using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

public sealed record BranchOption(string Name, bool Current);

public partial class MainWindow
{
    private enum BranchPage { Switch, Create, ConfirmCreate, Cleanup, Delete }

    private BranchPage branchPage;
    private CancellationTokenSource? branchLoad;
    private BranchOption[] branches = [];
    private string? pendingBranch;

    private async void BranchesOpened(object? sender, EventArgs e) => await ShowBranches(BranchPage.Switch);

    private void BranchesClosed(object? sender, EventArgs e)
    {
        branchLoad?.Cancel();
        pendingBranch = null;
    }

    private async void BackToBranches(object? sender, RoutedEventArgs e) => await ShowBranches(BranchPage.Switch);
    private async void NewBranch(object? sender, RoutedEventArgs e) => await ShowBranches(BranchPage.Create);
    private async void StaleBranches(object? sender, RoutedEventArgs e) => await ShowBranches(BranchPage.Cleanup);

    private async Task ShowBranches(BranchPage page)
    {
        branchLoad?.Cancel();
        branchPage = page;
        pendingBranch = null;
        branches = [];
        BranchRows.ItemsSource = null;
        BranchBack.IsVisible = page != BranchPage.Switch;
        BranchActions.IsVisible = page == BranchPage.Switch;
        BranchScroll.IsVisible = page != BranchPage.Create;
        BranchTitle.Text = page switch
        {
            BranchPage.Create => "Create branch",
            BranchPage.Cleanup => "Clean merged branches",
            _ => "Switch branch"
        };
        BranchMessage.IsVisible = true;
        BranchSearch.IsVisible = true;
        BranchSearch.Text = "";
        BranchSearch.PlaceholderText = page == BranchPage.Create ? "New branch name" : "Filter branches…";
        ConfirmBranch.IsVisible = page == BranchPage.Create;
        BranchSearch.Focus();
        if (page == BranchPage.Create)
        {
            BranchMessage.Text = VM.State.Head == "(initial)" ? "Make a first commit before creating a branch."
                : $"Start from {VM.Branch} and keep your local changes.";
            ConfirmBranch.Content = VM.State.Changes.Count == 0 ? "Create and switch" : "Review changes";
            ConfirmBranch.IsEnabled = false;
            return;
        }

        BranchMessage.Text = "Loading branches…";
        using var source = new CancellationTokenSource();
        branchLoad = source;
        try
        {
            var repo = new Repository(VM.Root, source.Token);
            var names = page == BranchPage.Cleanup ? await repo.StaleBranches() : await repo.Branches();
            if (source.IsCancellationRequested) return;
            branches = names.Select(name => new BranchOption(name, !VM.State.IsDetached && name == VM.Branch))
                .OrderByDescending(item => item.Current).ToArray();
            UpdateBranches();
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested) { }
        catch (Exception error)
        {
            if (!source.IsCancellationRequested) BranchMessage.Text = error.Message;
        }
        finally { if (branchLoad == source) branchLoad = null; }
    }

    private void FilterBranches(object? sender, TextChangedEventArgs e)
    {
        if (branchPage == BranchPage.Create)
            ConfirmBranch.IsEnabled = VM.State.Head != "(initial)" && !string.IsNullOrWhiteSpace(BranchSearch.Text);
        else if (branches.Length > 0 && branchPage is BranchPage.Switch or BranchPage.Cleanup) UpdateBranches();
    }

    private void UpdateBranches()
    {
        var query = BranchSearch.Text?.Trim() ?? "";
        var matches = branches.Where(b => b.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
        BranchRows.ItemsSource = matches;
        BranchScroll.Offset = default;
        BranchMessage.IsVisible = matches.Length == 0;
        BranchMessage.Text = branches.Length > 0 ? "No matching branches" :
            branchPage == BranchPage.Cleanup ? "No merged branches to clean up" : "No local branches yet";
    }

    private void BranchKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            BranchButton.Flyout?.Hide();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && BranchSearch.IsFocused)
        {
            e.Handled = true;
            if (branchPage == BranchPage.Create && ConfirmBranch.IsEnabled) ApplyBranch(sender, e);
            else if (BranchRows.ItemsSource is BranchOption[] { Length: 1 } match) PickBranch(match[0]);
        }
    }

    private void ChooseBranch(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: BranchOption option }) PickBranch(option);
    }

    private void PickBranch(BranchOption option)
    {
        if (option.Current) { BranchButton.Flyout?.Hide(); return; }
        if (branchPage == BranchPage.Cleanup)
        {
            ConfirmBranchAction(BranchPage.Delete, option.Name, "Delete local branch",
                $"Delete the merged branch “{option.Name}”?", "Delete merged branch");
            return;
        }
        if (branchPage == BranchPage.Switch) RunBranchAction(option.Name);
    }

    private void ConfirmBranchAction(BranchPage page, string name, string title, string message, string action)
    {
        branchPage = page;
        pendingBranch = name;
        BranchSearch.IsVisible = BranchScroll.IsVisible = false;
        BranchTitle.Text = title;
        BranchMessage.Text = message;
        BranchMessage.IsVisible = true;
        ConfirmBranch.Content = action;
        ConfirmBranch.IsEnabled = ConfirmBranch.IsVisible = true;
    }

    private void ApplyBranch(object? sender, RoutedEventArgs e)
    {
        var name = pendingBranch ?? BranchSearch.Text?.Trim();
        if (string.IsNullOrEmpty(name)) return;
        var changes = VM.State.Changes;
        if (branchPage == BranchPage.Create && changes.Count > 0)
        {
            var counts = $"{changes.Count(c => c.Staged)} staged, {changes.Count(c => !c.Staged && c.Code != '?')} unstaged, " +
                         $"{changes.Count(c => c.Code == '?')} untracked";
            ConfirmBranchAction(BranchPage.ConfirmCreate, name, "Keep local changes?",
                $"Create “{name}” from {VM.Branch} and bring your changes with you?\n{counts}", "Create and switch");
            return;
        }
        RunBranchAction(name);
    }

    private async void RunBranchAction(string name)
    {
        var page = branchPage;
        BranchButton.Flyout?.Hide();
        if (page == BranchPage.Delete)
            await VM.Use("Delete branch", repo => repo.DeleteStaleBranch(name));
        else if (page == BranchPage.Switch)
            await VM.Use("Switch branch", repo => repo.Switch(name, false));
        else
            await VM.Use("Create branch", repo => repo.Switch(name, true, VM.State));
    }
}
