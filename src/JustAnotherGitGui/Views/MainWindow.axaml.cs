using System.ComponentModel;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using neisep.NerdFonts;

namespace JustAnotherGitGui.Views;

public partial class MainWindow : Window
{
    private MainViewModel VM => (MainViewModel)DataContext!;
    private bool ToolbarOpen => BranchButton.Flyout?.IsOpen == true ||
        Repositories.Flyout?.IsOpen == true || MoreButton.Flyout?.IsOpen == true;
    private bool ready;

    private bool firstActivation = true;
    private bool skipActivationRefresh;

    public MainWindow() : this(new GitHub(), Browse) { }

    public MainWindow(GitHub github, Action<string> openUrl, Func<string, Task<string?>>? chooseFolder = null)
    {
        this.github = github;
        this.openUrl = openUrl;
        this.chooseFolder = chooseFolder ?? PickFolder;
        InitializeComponent();
        DragDrop.AddDragEnterHandler(Welcome, WelcomeDragOver);
        DragDrop.AddDragOverHandler(Welcome, WelcomeDragOver);
        DragDrop.AddDragLeaveHandler(Welcome, (_, _) => DropFrame.IsVisible = false);
        DragDrop.AddDropHandler(Welcome, WelcomeDrop);
        RepoActions.AddHandler(Button.ClickEvent, (_, _) => Repositories.Flyout?.Hide());
        MoreActions.AddHandler(Button.ClickEvent, (_, _) => MoreButton.Flyout?.Hide());
        foreach (var list in new[] { Changes, Index })
        {
            list.FileChosen += FileSelected;
            list.FolderChosen += () => (list == Changes ? Index : Changes).UnselectAll();
            list.ActionRequested += ToggleFile;
            list.PropertyChanged += (_, e) =>
            {
                if (ready && e.Property == ItemsControl.ItemsSourceProperty) ArrangeFiles();
            };
        }
        DataContextChanged += (_, _) =>
        {
            VM.ConfirmMainCommit = ConfirmMainCommit;
            VM.PropertyChanged += ModelChanged;
            ready = true;
            UpdateFiles();
            ArrangeHistory();
            UpdatePatchTemplate();
        };
        SizeChanged += (_, args) =>
        {
            Sidebar.Width = Math.Clamp(args.NewSize.Width * 0.21, 238, 305);
            Details.Height = Math.Clamp(args.NewSize.Height * 0.09, 66, 106);
        };
        FileLists.SizeChanged += (_, _) => ArrangeFiles();
        Closing += (_, args) =>
        {
            if (!ready) return;
            if (VM.Busy) { VM.Cancel(); args.Cancel = true; return; }
            try { VM.Close(); }
            catch (Exception ex) { VM.Report(ex.Message, true); args.Cancel = true; }
        };
        // A dialog can close before the initial activation is dispatched.
        // Startup and the modal command each handle their own refresh.
        Activated += async (_, _) =>
        {
            if (firstActivation) { firstActivation = false; return; }
            if (skipActivationRefresh) { skipActivationRefresh = false; return; }
            if (ready && VM.HasRepo && VM.Settings.AutoRefreshOnFocus && !VM.Busy && !ToolbarOpen)
                await VM.RefreshOnFocus();
        };
        // Block edits while Git runs without applying disabled colors to the entire workspace.
        AddHandler(KeyDownEvent, Shortcut, RoutingStrategies.Tunnel);
        AddHandler(TextInputEvent, (_, e) =>
        {
            if (ready && VM.Busy) e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(VM.Wrap) or nameof(VM.Split)) UpdatePatchTemplate();
        if (e.PropertyName is nameof(VM.HistoryOpen) or nameof(VM.FullHistory)) ArrangeHistory();
        if (e.PropertyName == nameof(VM.Root))
        {
            Changes.ResetTree();
            Index.ResetTree();
            HistoryPreview.ResetFolders();
        }
        if (e.PropertyName is nameof(VM.Pending) or nameof(VM.Selected) or nameof(VM.TreeView) or nameof(VM.Root))
            UpdateFiles();
        if (e.PropertyName is nameof(VM.State) or nameof(VM.Selected)) ShowConflict(e.PropertyName == nameof(VM.State));
        if (e.PropertyName == nameof(VM.Rows) && VM.Rows.Length > 0) Patch.ScrollIntoView(0);
    }

    private void UpdateFiles()
    {
        Changes.Update(VM.Pending, VM.TreeView, VM.Selected?.Staged == false ? VM.Selected : null, VM.Filter);
        Index.Update(VM.Staged, VM.TreeView, VM.Selected?.Staged == true ? VM.Selected : null, VM.Filter);
        ArrangeFiles();
    }

    private void ChangeMode(object? sender, RoutedEventArgs e)
    {
        var tree = sender == TreeMode;
        if (VM.TreeView == tree) return;
        try { VM.Configure(VM.Settings with { FileTreeView = tree }); }
        catch (Exception ex) { VM.Report(ex.Message, true); }
    }

    private void ExpandFiles(object? sender, RoutedEventArgs e) => ExpandFiles(true);
    private void CollapseFiles(object? sender, RoutedEventArgs e) => ExpandFiles(false);

    private void ExpandFiles(bool expand)
    {
        Changes.ExpandAll(expand);
        Index.ExpandAll(expand);
        ArrangeFiles();
    }

    private void ArrangeFiles()
    {
        // Keep short lists together and give each long list its own scroll area.
        var available = Math.Max(0, FileLists.Bounds.Height - 72);
        var stagedHeight = Math.Min(Index.ItemCount * 33, available / 2);
        FileLists.RowDefinitions[1].Height = new GridLength(Math.Min(Changes.ItemCount * 33, available - stagedHeight));
    }

    private void ArrangeHistory()
    {
        Workspace.RowDefinitions[0].Height = VM.FullHistory ? new GridLength(0) : GridLength.Star;
        Workspace.RowDefinitions[1].Height = VM.FullHistory ? GridLength.Star : new GridLength(VM.HistoryOpen ? 184 : 42);
    }

    private void UpdatePatchTemplate()
    {
        ScrollViewer.SetHorizontalScrollBarVisibility(Patch, VM.Wrap ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto);
        Patch.ItemTemplate = new FuncDataTemplate<PatchRow>((row, _) => row is null ? null :
            PatchVisuals.RenderRow(row, VM.Split, VM.Wrap, VM.Selected?.CanSplit == true));
    }

    private async void Shortcut(object? sender, KeyEventArgs e)
    {
        if (!ready) return;
        if (VM.Busy)
        {
            if (e.Key == Key.Escape) VM.Cancel();
            e.Handled = true;
            return;
        }
        if (ToolbarOpen) return;
        var ctrl = e.KeyModifiers == KeyModifiers.Control;
        if (!VM.HasRepo)
        {
            if (e.Key != Key.O) return;
            if (ctrl) OpenFolder(sender, e);
            else if (e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift)) Clone(sender, e);
            else return;
            e.Handled = true;
            return;
        }
        e.Handled = true;
        if (e.Key == Key.F5 || ctrl && e.Key == Key.R) await VM.Reload();
        else if (MergeHost.IsVisible) e.Handled = false;
        else if (ctrl && e.Key == Key.L) { VM.Sidebar = true; Subject.Focus(); }
        else if (ctrl && e.Key == Key.S && !VM.FullHistory) await ToggleSelection();
        else if (ctrl && e.Key == Key.Enter && VM.Sidebar) await VM.Commit();
        else e.Handled = false;
    }

    private async void CloseTab(object? sender, RoutedEventArgs e)
    {
        if (VM.Active is not { } tab) return;
        if ((tab.Summary.Length + tab.Body.Length > 0) && !await Confirm("Close tab", "Discard this commit draft?", DialogAction.Destructive)) return;
        await VM.Run("Close", _ =>
        {
            VM.Tabs.Remove(tab);
            if (VM.Active == tab) VM.Select(VM.Tabs.LastOrDefault());
            return Task.CompletedTask;
        });
    }

    private readonly Func<string, Task<string?>> chooseFolder;

    private async Task<string?> PickFolder(string title) =>
        (await StorageProvider.OpenFolderPickerAsync(new() { Title = title })).FirstOrDefault()?.TryGetLocalPath();

    private async void OpenFolder(object? sender, RoutedEventArgs e) => await VM.Run("Open", async ct =>
    {
        if (await chooseFolder("Open repository") is { } path) await OpenLocalFolder(path, ct);
        else VM.Report("Open cancelled");
    });

    private async Task OpenLocalFolder(string path, CancellationToken token)
    {
        try { await VM.Open(path, token); }
        catch (InvalidOperationException failure) when (!VM.HasRepo)
        {
            var name = new DirectoryInfo(path).Name;
            throw new InvalidOperationException($"Could not open “{name}” as a Git repository.\n{failure.Message}", failure);
        }
    }

    private void WelcomeDragOver(object? sender, DragEventArgs e)
    {
        // Only advertise copy. Opening a repository must never move its directory.
        e.DragEffects &= ready && !VM.Busy && !VM.HasRepo && e.DataTransfer.Contains(DataFormat.File)
            ? DragDropEffects.Copy : DragDropEffects.None;
        DropFrame.IsVisible = e.DragEffects == DragDropEffects.Copy;
        e.Handled = true;
    }

    private async void WelcomeDrop(object? sender, DragEventArgs e)
    {
        WelcomeDragOver(sender, e);
        DropFrame.IsVisible = false;
        if (e.DragEffects == DragDropEffects.None) return;
        await VM.Run("Open", ct =>
        {
            if (e.DataTransfer.TryGetFiles() is not [IStorageFolder folder] || folder.TryGetLocalPath() is not { } path)
            {
                e.DragEffects = DragDropEffects.None;
                throw new InvalidOperationException("Drop one local repository folder.");
            }
            return OpenLocalFolder(path, ct);
        });
    }

    private void FileSelected(Change selected)
    {
        if (!ready || VM.Busy) return;
        (selected.Staged ? Changes : Index).UnselectAll();
        VM.FullHistory = false;
        VM.Selected = selected;
    }

    private Task ToggleSelection()
    {
        if (VM.Selected is not { } file) return Task.CompletedTask;
        var list = file.Staged ? Index : Changes;
        var selected = list.SelectedItems!.Cast<IFileRow>().Select(r => r.File).OfType<Change>().ToArray();
        if (selected.Length == 0) return Task.CompletedTask;
        if (file.IsConflict && selected.Length == 1) return EditConflict(file);
        return VM.Toggle(selected);
    }

    private async void DoubleStage(object? sender, TappedEventArgs e)
    {
        if (e.Source is Control { DataContext: IFileRow { File: { } file } } && file == VM.Selected)
            await ToggleSelection();
    }

    private async void ToggleFile(IFileRow row)
    {
        if (row.File is { IsConflict: true } file) await EditConflict(file);
        else await VM.Toggle(row.Files);
    }

    private void InspectCommit(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: CommitInfo commit }) VM.Inspect(commit.Hash);
    }

    private async void StageAll(object? sender, RoutedEventArgs e) => await VM.Toggle(VM.Pending);
    private async void UnstageAll(object? sender, RoutedEventArgs e) => await VM.Toggle(VM.Staged);

    private void Prefix(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is not ComboBox { SelectedItem: string prefix } box) return;
        VM.Summary = Repository.ApplyPrefix(VM.Summary, prefix);
        box.SelectedIndex = -1;
        Subject.Focus();
        Subject.CaretIndex = VM.Summary.Length;
    }

    private async void Discard(object? sender, RoutedEventArgs e)
    {
        if (VM.Selected is not { } file) return;
        DiffOptions.Flyout?.Hide();
        var action = file.IsNew ? "Delete" : "Discard";
        await VM.Use(action, async repo =>
        {
            var expected = await repo.PrepareDiscard(file);
            var prompt = file switch
            {
                { Code: '?' } => $"Delete “{file.Path}” from disk?",
                { Code: 'A', Staged: true } => $"Delete “{file.Path}” from disk and remove its staged copy?",
                { Staged: true } => $"Restore “{file.Path}” from the last commit? Both staged and unstaged changes will be lost.",
                _ => $"Restore “{file.Path}” from the index? Only unstaged changes will be lost."
            };
            if (await Dialog(action, action, DialogSize.Small, DialogAction.Destructive, Label($"{prompt} This cannot be undone.")))
                await repo.Discard(expected);
            else VM.Report(action + " cancelled");
        });
    }

    private async void Undo(object? sender, RoutedEventArgs e) => await VM.Use("Undo", async repo =>
    {
        var expected = VM.State;
        if (expected.IsDetached || expected.Head == "(initial)" || expected.MergeInProgress)
            throw new InvalidOperationException("Undo requires a local branch with a commit and no merge in progress.");
        if (await Confirm("Undo last commit", $"Move {expected.Branch} back one commit and keep the changes staged?"))
            await repo.Undo(expected.Head, expected.Branch);
    });

    private async void Settings(object? sender, RoutedEventArgs e)
    {
        var rules = new CheckBox { Content = "Conventional Commits", IsChecked = VM.Conventional };
        var focus = new CheckBox { Content = "Refresh on focus", IsChecked = VM.Settings.AutoRefreshOnFocus };
        var warn = new CheckBox { Content = "Warn before committing to main or master", IsChecked = VM.Settings.WarnBeforeMainCommit };
        var failures = new CheckBox { Content = "Remember failed operations per repository (name and time only)",
            IsChecked = VM.Settings.RememberFailures };
        var scopes = Input("Custom scopes, comma separated", string.Join(", ", VM.Settings.CommitMessageCustomScopes));
        if (!await Dialog("Settings", "Save", DialogSize.Medium, focus, warn, failures, rules, scopes)) return;
        var names = (scopes.Text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct().ToArray();
        var invalid = names.FirstOrDefault(scope => !Regex.IsMatch(scope, "^[a-zA-Z0-9][a-zA-Z0-9._/-]*$"));
        if (invalid != null)
        {
            VM.Report($"Invalid scope “{invalid}”. Start with a letter or digit and use only letters, digits, . _ / or -.", true);
            return;
        }
        try
        {
            VM.Configure(VM.Settings with { AutoRefreshOnFocus = focus.IsChecked == true,
                WarnBeforeMainCommit = warn.IsChecked == true,
                RememberFailures = failures.IsChecked == true,
                CommitMessageRuleset = rules.IsChecked == true ? "conventional_commits" : "off", CommitMessageCustomScopes = names });
        }
        catch (Exception ex) { VM.Report(ex.Message, true); }
    }

    private async void Activity(object? sender, RoutedEventArgs e)
    {
        var failures = VM.HasRepo ? VM.Storage.Failures(VM.Root) : null;
        var saved = new Button { Content = "Saved failures…",
            IsVisible = failures != null && (VM.Settings.RememberFailures || failures.Exists) };
        var choice = await ActionDialog("Activity log", DialogSize.Large, [LogText(string.Join("\n", VM.Log))],
            new Button { Content = "Done", IsDefault = true }, saved);
        if (choice != saved || failures == null) return;
        try
        {
            var entries = failures.Read();
            var clear = new Button { Content = "Clear history…", IsEnabled = entries.Length > 0 };
            choice = await ActionDialog("Saved failures", DialogSize.Large, [Label(VM.Root),
                LogText(entries.Length > 0 ? string.Join("\n", entries) : "No saved failures.")],
                new Button { Content = "Done", IsDefault = true }, clear);
            if (choice == clear && await Confirm("Clear saved failures",
                $"Delete the saved failure history for {VM.Root}?", DialogAction.Destructive))
                failures.Clear();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            VM.Report($"Could not access saved failures. {error.Message}", true);
        }
    }

    private static TextBlock Label(string text) => new() { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private static TextBox Input(string hint, string text = "") => new() { PlaceholderText = hint, Text = text };
    private Task<bool> Confirm(string action, string message, DialogAction kind = DialogAction.Normal) =>
        Dialog(action, action, DialogSize.Small, kind, Label(message));

    private async Task<string?> Ask(string title, string hint, string initial = "")
    {
        var input = Input(hint, initial);
        // Opening the next clone prompt can reset selection during window activation.
        input.Loaded += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            if (input.Focus()) input.SelectAll();
        }, DispatcherPriority.Input);
        if (!await Dialog(title, "Continue", DialogSize.Medium, input)) return null;
        if (string.IsNullOrWhiteSpace(input.Text)) throw new ArgumentException(hint);
        return input.Text.Trim();
    }

    private async Task<string?> Choose(string title, string[] items)
    {
        if (items.Length == 0) { await Dialog(title, "OK", DialogSize.Small, Label("Nothing to show.")); return null; }
        var list = new ListBox { ItemsSource = items, SelectedIndex = 0, MaxHeight = 420 };
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Auto);
        return await Dialog(title, "Select", DialogSize.Large, list) ? list.SelectedItem as string : null;
    }

    private static TextBox LogText(string text) => new()
    {
        Text = text, AcceptsReturn = true, IsReadOnly = true, Height = 440,
        FontFamily = new("Consolas,DejaVu Sans Mono,monospace")
    };

    private enum DialogSize { Small = 400, Medium = 520, Large = 800 }
    private enum DialogAction { Normal, Explicit, Destructive }

    private Task<bool> Dialog(string title, string action, DialogSize size, params Control[] children) =>
        Dialog(title, action, size, DialogAction.Normal, children);

    private async Task<bool> Dialog(string title, string action, DialogSize size, DialogAction kind, params Control[] children)
    {
        var ok = new Button { Content = action, IsDefault = kind == DialogAction.Normal };
        if (kind == DialogAction.Destructive) ok.Classes.Add("danger");
        return await ActionDialog(title, size, children, ok) != null;
    }

    private async Task<Button?> ActionDialog(string title, DialogSize size, Control[] children,
        Button? ok = null, Button? alternative = null, Button[]? choices = null, string? heading = null,
        string cancelText = "Cancel")
    {
        var window = new Window
        {
            Title = title, RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark,
            Background = Avalonia.Media.Brush.Parse("#1B202B"), Width = (int)size,
            SizeToContent = SizeToContent.Height, MaxHeight = 720, WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var panel = new StackPanel { Spacing = 12, Margin = new Thickness(24, 20) };
        var header = Label(heading ?? title);
        header.Classes.Add("dialogTitle");
        panel.Children.Add(header);
        foreach (var child in children) panel.Children.Add(child);
        void AddAction(Panel parent, Button button)
        {
            button.Tag = button.Content switch
            {
                "Sign in with device code" => Oct.SignIn,
                "Load saved sign-in" or "Remember sign-in" => Oct.Key,
                "Open GitHub" => Oct.MarkGithub,
                "Clone a repository" => Oct.RepoClone,
                "Publish folder" or "Commit all and publish" => Oct.Upload,
                "Sign out" => Oct.SignOut,
                "Review" => Oct.Eye,
                "Save" or "Select" or "Done" or "OK" => Oct.Check,
                "Continue" => Oct.ArrowRight,
                "Delete" or "Remove checkout" or "Clear metadata" => Oct.Trash,
                "Discard" or "Reset permanently" or "Undo last commit" => Oct.Reply,
                "Close tab" => Oct.X,
                _ => null
            };
            if (button.Tag != null) button.Classes.Add("withIcon");
            button.Click += (_, _) => window.Close(button);
            parent.Children.Add(button);
        }

        foreach (var choice in choices ?? []) AddAction(panel, choice);

        var cancel = new Button { Content = cancelText, IsCancel = true };
        cancel.Click += (_, _) => window.Close();
        var buttons = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right,
            ItemSpacing = 8, LineSpacing = 8, Children = { cancel } };
        if (alternative != null) AddAction(buttons, alternative);
        if (ok != null)
        {
            if (!ok.Classes.Contains("danger")) ok.Classes.Add("accent");
            AddAction(buttons, ok);
        }
        var footer = new Border { Classes = { "dialogFooter" }, Child = buttons };
        DockPanel.SetDock(footer, Dock.Bottom);
        window.Content = new DockPanel { Children = { footer, new ScrollViewer { Content = panel } } };
        window.Closing += (_, _) => skipActivationRefresh = true;
        return await window.ShowDialog<Button?>(this);
    }
}
