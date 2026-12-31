using Avalonia.Controls;
using Avalonia.Controls.Primitives;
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

    private CancellationTokenSource? tagLoad;
    private (Tab? Tab, Snapshot State)? tagTarget;

    private async void TagRelease(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (!VM.CanCreateTag) return;
        tagTarget = (VM.Active, VM.State);
        MoreActions.IsVisible = false;
        ActionForm.IsVisible = true;
        ActionHint.Text = $"Tag the latest commit on {VM.Branch}. If origin is configured, the tag will also be pushed.";
        ApplyAction.IsEnabled = false;
        VersionHint.IsVisible = false;
        ActionInput.Focus();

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

    private async void AddOrigin(object? sender, RoutedEventArgs e) => await VM.Use("Add origin", async repo =>
    {
        var url = VM.GitHubAccount is { } account ? await ChooseOrigin(account) : await AskOrigin();
        if (url == null) VM.Report("Add origin cancelled");
        else await repo.AddOrigin(url);
    });

    private Task<string?> AskOrigin() => Ask("Add origin", $"Remote URL for {VM.RepositoryName}");

    private async Task<string?> ChooseOrigin(Account account)
    {
        var search = Input("Search repositories…");
        var status = Label("Loading GitHub repositories…");
        var list = new ListBox { Height = 290 };
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Auto);
        var manual = new Button { Content = "Enter remote URL manually…" };
        var add = new Button { Content = "Add origin", IsEnabled = false };
        string[] names = [];

        void Filter()
        {
            var query = search.Text?.Trim() ?? "";
            var matches = names.Where(name => name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
            list.SelectedIndex = -1;
            list.ItemsSource = matches;
            status.Text = names.Length == 0 ? "No GitHub repositories available." : "No matching repositories.";
            status.IsVisible = matches.Length == 0;
        }

        using var source = new CancellationTokenSource();
        async Task Load()
        {
            try
            {
                names = await github.Repos(account, source.Token);
                if (source.IsCancellationRequested) return;
                Filter();
                search.TextChanged += (_, _) => Filter();
            }
            catch (OperationCanceledException) when (source.IsCancellationRequested) { }
            catch (Exception error) when (error is HttpRequestException or InvalidOperationException or
                                          InvalidDataException or OperationCanceledException)
            {
                status.Text = $"Could not load GitHub repositories. {error.Message}";
            }
        }

        search.Loaded += (_, _) => search.Focus();
        list.SelectionChanged += (_, _) => add.IsEnabled = list.SelectedItem is string;
        var loading = Load();
        Button? choice;
        try
        {
            choice = await ActionDialog("Choose origin", DialogSize.Medium, [search, status, list],
                add, manual, heading: $"Add origin for {VM.RepositoryName}");
        }
        finally
        {
            source.Cancel();
            await loading;
        }
        if (choice == manual) return await AskOrigin();
        return choice == add && list.SelectedItem is string name ? $"https://github.com/{name}.git" : null;
    }

    private void ValidateAction(object? sender, TextChangedEventArgs e)
    {
        var value = ActionInput.Text?.Trim() ?? "";
        VersionHint.IsVisible = value.Length > 0 && !Repository.IsVersion(value);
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
        TagAction.Focus();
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
        if (target is not { } shown || shown.Tab != VM.Active) return;
        await VM.Use("Tag", async repo => await repo.Tag(value, await Auth(repo, push: true), shown.State,
            () => Confirm("Push existing tag", $"{value} already points to this commit locally. Push it to origin?")));
    }
}
