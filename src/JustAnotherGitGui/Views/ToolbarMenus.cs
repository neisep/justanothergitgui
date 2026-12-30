using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;

namespace JustAnotherGitGui.Views;

public sealed record RepositoryOption(Tab Tab, bool Current);

public partial class MainWindow
{
    private void RepositoriesOpened(object? sender, EventArgs e)
    {
        RepoSearch.Text = "";
        UpdateRepositories();
        if (VM.HasRepo) RepoSearch.Focus();
    }

    private void FilterRepositories(object? sender, TextChangedEventArgs e) => UpdateRepositories();

    private void UpdateRepositories()
    {
        var query = RepoSearch.Text?.Trim() ?? "";
        var matches = VM.Tabs.Where(tab => tab.Path.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(tab => new RepositoryOption(tab, tab == VM.Active))
            .OrderByDescending(item => item.Current).ToArray();
        RepoRows.ItemsSource = matches;
        RepoScroll.Offset = default;
        NoRepositories.IsVisible = VM.HasRepo && matches.Length == 0;
    }

    private void RepositoryKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Repositories.Flyout?.Hide();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && e.Source == RepoSearch && RepoRows.ItemsSource is RepositoryOption[] { Length: 1 } match)
        {
            e.Handled = true;
            PickRepository(match[0]);
        }
    }

    private void ChooseRepo(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: RepositoryOption option }) PickRepository(option);
    }

    private async void PickRepository(RepositoryOption option)
    {
        Repositories.Flyout?.Hide();
        if (!option.Current) await VM.SwitchTo(option.Tab);
    }

    private enum ToolbarAction { Tag, Origin }
    private ToolbarAction toolbarAction;
    private CancellationTokenSource? tagLoad;
    private (Tab? Tab, Snapshot State)? tagTarget;

    private async void TagRelease(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        var available = VM.Branch is "main" or "master" && VM.State.Head != "(initial)";
        tagTarget = available ? (VM.Active, VM.State) : null;
        ShowAction(ToolbarAction.Tag, "Create tag", "v1.2.3", available
            ? $"Tag the latest commit on {VM.Branch}. If origin is configured, the tag will also be pushed."
            : "Switch to main or master with at least one commit to create a release tag.", available);
        if (!available) return;

        using var source = new CancellationTokenSource();
        tagLoad = source;
        var tab = VM.Active;
        try
        {
            var suggestion = await new Repository(VM.Root, source.Token).SuggestVersion();
            if (source.IsCancellationRequested || VM.Active != tab) return;
            SuggestedVersion.Text = suggestion;
            UseSuggestion.IsVisible = true;
        }
        catch (Exception error)
        {
            if (!source.IsCancellationRequested && VM.Active == tab)
                ActionHint.Text += $" Could not suggest a version. {error.Message}";
        }
        finally { if (tagLoad == source) tagLoad = null; }
    }

    private void UseSuggestedVersion(object? sender, RoutedEventArgs e)
    {
        ActionInput.Text = SuggestedVersion.Text;
        ActionInput.Focus();
        ActionInput.SelectAll();
    }

    private void AddOrigin(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ShowAction(ToolbarAction.Origin, "Add origin", "Remote URL",
            $"Set the origin remote for {VM.RepositoryName}.", true);
    }

    private void ShowAction(ToolbarAction selected, string title, string placeholder, string hint, bool available)
    {
        toolbarAction = selected;
        MoreActions.IsVisible = false;
        ActionForm.IsVisible = true;
        ActionTitle.Text = title;
        ActionHint.Text = hint;
        ActionInput.PlaceholderText = placeholder;
        ActionInput.IsVisible = ApplyAction.IsVisible = available;
        ApplyAction.Content = title;
        ApplyAction.IsEnabled = false;
        VersionHint.IsVisible = false;
        if (available) ActionInput.Focus();
        else ActionBack.Focus();
    }

    private void ValidateAction(object? sender, TextChangedEventArgs e)
    {
        var value = ActionInput.Text?.Trim() ?? "";
        VersionHint.IsVisible = toolbarAction == ToolbarAction.Tag && value.Length > 0 && !Repository.IsVersion(value);
        ApplyAction.IsEnabled = value.Length > 0 && !VersionHint.IsVisible;
    }

    private void MoreKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        MoreButton.Flyout?.Hide();
        e.Handled = true;
    }

    private void BackToActions(object? sender, RoutedEventArgs e)
    {
        MoreClosed(sender, e);
        (toolbarAction == ToolbarAction.Tag ? TagAction : OriginAction).Focus();
    }

    private void MoreClosed(object? sender, EventArgs e)
    {
        tagLoad?.Cancel();
        tagTarget = null;
        UseSuggestion.IsVisible = false;
        ActionInput.Text = "";
        ActionForm.IsVisible = false;
        MoreActions.IsVisible = true;
    }

    private async void RunAction(object? sender, RoutedEventArgs e)
    {
        var value = ActionInput.Text?.Trim();
        if (string.IsNullOrEmpty(value) || !ApplyAction.IsEnabled) return;
        var target = tagTarget;
        MoreButton.Flyout?.Hide();
        if (toolbarAction == ToolbarAction.Tag)
        {
            if (target is not { } shown || shown.Tab != VM.Active) return;
            await VM.Use("Tag", async repo => await repo.Tag(value, await Auth(repo, push: true), shown.State,
                () => Confirm("Push existing tag", $"{value} already points to this commit locally. Push it to origin?")));
        }
        else
            await VM.Use("Add origin", repo => repo.AddOrigin(value));
    }
}
