using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.ViewModels;

public sealed class Tab(string path)
{
    public string Path { get; } = path;
    public string Name => System.IO.Path.GetFileName(Path);
    public string Summary { get; set; } = "";
    public string Body { get; set; } = "";
    public Change? Selected { get; set; }
}

public sealed partial class MainViewModel(Storage storage, IAccountStore? accounts = null) : ObservableObject
{
    public Storage Storage { get; } = storage;
    private readonly IAccountStore accountStore = accounts ?? new AccountStore();
    private bool rememberGitHub;
    public Account? GitHubAccount { get; private set; }
    public Preferences Settings { get; private set; } = new();
    public Func<Snapshot, Task<(bool Confirmed, string? NewBranch)>>? ConfirmMainCommit { get; set; }
    public ObservableCollection<Tab> Tabs { get; } = [];
    public ObservableCollection<string> Log { get; } = [];
    public Snapshot State { get; private set; } = new("", "", "", []);
    private CancellationTokenSource? operation;
    private CancellationTokenSource? preview;
    private string patch = "";
    private bool canSave;
    public string Root => Active?.Path ?? "";
    public bool HasRepo => Active != null;
    public string RepositoryName => Active?.Name ?? "Open repository…";
    public string Branch => State.Branch;
    public string Tracking => State.Tracking;
    private Change[] allPending = [];
    private Change[] allStaged = [];
    private bool hasConflicts;
    public Change[] Pending { get; private set; } = [];
    public Change[] Staged { get; private set; } = [];
    public string StagedCount => $"{allStaged.Length} staged";
    public string Status => $"{allPending.Length} changed  ·  {StagedCount}";
    public bool HasSelection => Selected != null;
    public string EmptyMessage => State.Changes.Count > 0 ? "No matching files"
        : State.MergeInProgress ? "All conflicts resolved. Commit to finish the merge." : "Working tree clean";
    public bool Conflict => Selected?.Code == 'U';
    public string Added => "+" + Rows.Count(row => row.Added);
    public string Removed => "−" + Rows.Count(row => row.Deleted);
    public bool CanCommit => HasRepo && !Busy && !string.IsNullOrWhiteSpace(Summary)
        && (State.MergeInProgress || allStaged.Length > 0) && !hasConflicts;
    public ObservableCollection<CommitInfo> History { get; } = [];
    private const int PageSize = 100;
    [ObservableProperty] public partial bool HasMore { get; set; }
    [ObservableProperty] public partial bool Sidebar { get; set; } = true;
    [ObservableProperty] public partial bool HistoryOpen { get; set; } = true;
    [ObservableProperty] public partial bool FullHistory { get; set; }
    public HistoryViewModel Graph { get; } = new();
    private string? requestedCommit;

    public void Inspect(string hash)
    {
        requestedCommit = hash;
        FullHistory = true;
    }

    partial void OnFullHistoryChanged(bool value)
    {
        if (value && HasRepo)
        {
            var path = Root;
            Graph.Show(ct => new Repository(path, ct), requestedCommit);
            requestedCommit = null;
        }
        else Graph.Close();
    }

    public bool NoHistory => History.Count == 0;
    public bool HasPreviewNotice => PreviewNotice.Length != 0;
    public string StageLabel => string.IsNullOrEmpty(Filter) ? "Stage all" : "Stage filtered";
    public string UnstageLabel => string.IsNullOrEmpty(Filter) ? "Unstage all" : "Unstage filtered";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasPreviewNotice))]
    public partial string PreviewNotice { get; set; } = "";

    [RelayCommand] private void ToggleSplit() => Split = !Split;
    [RelayCommand] private void ToggleSidebar() => Sidebar = !Sidebar;
    [RelayCommand] public void ToggleHistory() { HistoryOpen = !HistoryOpen; FullHistory = false; }
    [RelayCommand] public void ExpandHistory() { FullHistory = !FullHistory; HistoryOpen = true; }
    [RelayCommand] public Task MoreHistory() => Run("History", ct => LoadPage(new Repository(Root, ct)), false);

    private async Task LoadPage(Repository repo)
    {
        var page = await repo.ReadHistory(State.Head, History.Count, PageSize + 1);
        HasMore = page.Length > PageSize;
        foreach (var item in page.Take(PageSize)) History.Add(item);
        OnPropertyChanged(nameof(NoHistory));
    }

    public bool Conventional => Settings.Conventional;
    public IEnumerable<string> Prefixes
    {
        get
        {
            var scopes = Settings.CommitMessageCustomScopes.Concat(allStaged
                .SelectMany(c => c.Path.Split('/').SkipLast(1)).Where(x => x is not ("src" or "tests" or "docs")))
                .Distinct().Take(15).ToArray();
            foreach (var type in "feat fix docs test chore refactor perf build ci style revert".Split(' '))
            {
                yield return type + ": ";
                foreach (var scope in scopes) yield return $"{type}({scope}): ";
            }
        }
    }

    [ObservableProperty] public partial Tab? Active { get; set; }
    [ObservableProperty] public partial bool Busy { get; set; }
    [ObservableProperty] public partial string Message { get; set; } = "Ready";
    [ObservableProperty] public partial bool Failed { get; set; }
    [ObservableProperty] public partial string Filter { get; set; } = "";
    [ObservableProperty] public partial string Summary { get; set; } = "";
    [ObservableProperty] public partial string Body { get; set; } = "";
    [ObservableProperty] public partial Change? Selected { get; set; }
    [ObservableProperty] public partial bool Split { get; set; } = true;
    [ObservableProperty] public partial bool Wrap { get; set; }
    [ObservableProperty] public partial PatchRow[] Rows { get; set; } = [];

    private Change[] Filtered(Change[] files, Change[] previous)
    {
        if (string.IsNullOrEmpty(Filter)) return files;
        var visible = files.Where(c => c.Path.Contains(Filter, StringComparison.OrdinalIgnoreCase)).ToArray();
        // Keep Avalonia's realized rows when another keystroke leaves the same files visible.
        return visible.AsSpan().SequenceEqual(previous) ? previous : visible;
    }

    partial void OnBusyChanged(bool value) => CommitCommand.NotifyCanExecuteChanged();
    partial void OnSummaryChanged(string value)
    {
        if (Active != null) Active.Summary = value;
        CommitCommand.NotifyCanExecuteChanged();
    }
    partial void OnBodyChanged(string value) { if (Active != null) Active.Body = value; }
    partial void OnFilterChanged(string value)
    {
        OnPropertyChanged(nameof(StageLabel));
        OnPropertyChanged(nameof(UnstageLabel));
        UpdateVisibleFiles();
        if (Selected == null || !Selected.Path.Contains(value ?? "", StringComparison.OrdinalIgnoreCase))
            Selected = Pending.FirstOrDefault() ?? Staged.FirstOrDefault();
    }
    partial void OnRowsChanged(PatchRow[] value)
    {
        OnPropertyChanged(nameof(Added));
        OnPropertyChanged(nameof(Removed));
    }
    partial void OnSplitChanged(bool value) => Render();
    partial void OnSelectedChanged(Change? value)
    {
        if (Active != null) Active.Selected = value;
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(Conflict));
        _ = Preview(value);
    }

    private void UpdateVisibleFiles()
    {
        Pending = Filtered(allPending, Pending);
        Staged = Filtered(allStaged, Staged);
        OnPropertyChanged(nameof(Pending));
        OnPropertyChanged(nameof(Staged));
    }

    private void SetState(Snapshot state)
    {
        // A refresh can change the diff or branch without changing either file list.
        if (State.Changes == state.Changes || State.Changes.SequenceEqual(state.Changes))
            State = state with { Changes = State.Changes };
        else
        {
            State = state;
            allPending = state.Changes.Where(c => !c.Staged).ToArray();
            allStaged = state.Changes.Where(c => c.Staged).ToArray();
            hasConflicts = state.Changes.Any(c => c.IsConflict);
            UpdateVisibleFiles();
        }
        foreach (var name in new[] { nameof(State), nameof(Status), nameof(StagedCount),
                     nameof(Tracking), nameof(EmptyMessage), nameof(Branch), nameof(Prefixes), nameof(Conventional) })
            OnPropertyChanged(name);
    }

    private void Render() => (Rows, PreviewNotice) = PatchRow.Preview(patch, Split);

    private void ClearPreview(string notice = "")
    {
        patch = "";
        Rows = [];
        PreviewNotice = notice;
    }

    private async Task Preview(Change? file, bool refresh = false)
    {
        preview?.Cancel();
        preview = null;
        if (file == null || !HasRepo)
        {
            ClearPreview();
            return;
        }
        using var source = new CancellationTokenSource();
        preview = source;
        try
        {
            // Let Git start while the view releases the previous rows.
            var request = new Repository(Root, source.Token).Diff(file, preview: true);
            if (!refresh) ClearPreview();
            var text = await request;
            if (source.IsCancellationRequested) return;
            if (text.Length == 0) text = "No textual difference";
            if (text == patch) return;
            patch = text;
            Render();
        }
        catch (Exception ex)
        {
            if (!source.IsCancellationRequested) ClearPreview(ex.Message);
        }
        finally { if (preview == source) preview = null; }
    }

    public void Report(string message, bool error = false)
    {
        Failed = error;
        Message = message;
        Log.Insert(0, $"{DateTime.Now:T}  {message}");
        if (Log.Count > 250) Log.RemoveAt(Log.Count - 1);
    }

    public async Task Run(string label, Func<CancellationToken, Task> work, bool refresh = true)
    {
        if (Busy) return;
        using var source = new CancellationTokenSource();
        operation = source;
        Busy = true;
        var progress = label + "…";
        Report(progress);
        try
        {
            await work(source.Token);
            if (refresh && HasRepo) await Refresh(source.Token);
            if (Message == progress) Report(label + " completed");
        }
        catch (Exception error)
        {
            var message = error is OperationCanceledException ? "Operation cancelled" : error.Message;
            if (refresh && HasRepo)
            {
                try { await Refresh(default); }
                catch (Exception recovery) { message += " · " + recovery.Message; }
            }
            Report(message, true);
        }
        finally { Busy = false; operation = null; }
    }

    public Task Use(string label, Func<Repository, Task> work) =>
        Run(label, ct => work(new Repository(Root, ct)));

    [RelayCommand] public void Cancel() => operation?.Cancel();
    [RelayCommand] public Task Reload() => HasRepo ? Run("Refresh", Refresh, false) : Task.CompletedTask;
    [RelayCommand(CanExecute = nameof(CanCommit))]
    public Task Commit() => !CanCommit ? Task.CompletedTask : Use("Commit", async repo =>
    {
        var review = Settings.WarnBeforeMainCommit ? await repo.ReviewMainCommit(State) : null;
        string? newBranch = null;
        if (review != null)
        {
            if (ConfirmMainCommit == null) throw new InvalidOperationException("Commit confirmation is unavailable.");
            var choice = await ConfirmMainCommit(review.State);
            if (!choice.Confirmed) { Report("Commit cancelled"); return; }
            newBranch = choice.NewBranch;
        }
        await repo.Commit(Summary, Body, Conventional, review, newBranch);
        Summary = Body = "";
    });

    public Task Toggle(IEnumerable<Change> selection)
    {
        var items = selection.Where(c => c.CanToggle && c.Code != 'U').ToArray();
        if (items.Length == 0) return Task.CompletedTask;
        string[] paths = items.Select(x => x.Path).ToArray();
        return items[0].Staged ? Use("Unstage", repo => repo.Unstage(paths))
            : Use("Stage", repo => repo.Stage(paths));
    }

    public async Task Refresh(CancellationToken token)
    {
        var current = Active;
        if (current == null) return;
        var state = await new Repository(current.Path, token).Status(State);
        if (current != Active) return;
        var selected = current.Selected;
        var changedHead = State.Head != state.Head;
        SetState(state);
        var visible = Pending.Concat(Staged);
        var next = selected == null ? visible.FirstOrDefault()
            : visible.FirstOrDefault(c => c == selected)
            ?? visible.FirstOrDefault(c => c.Path == selected.Path && c.Staged == selected.Staged)
            ?? visible.FirstOrDefault(c => c.Path == selected.Path)
            ?? visible.FirstOrDefault();
        if (next == Selected) await Preview(next, refresh: true);
        else Selected = next;
        if (FullHistory) Graph.Refresh();
        if (changedHead || History.Count == 0)
        {
            History.Clear();
            HasMore = false;
            await LoadPage(new Repository(current.Path, token));
        }
    }

    public void Select(Tab? tab)
    {
        History.Clear();
        OnPropertyChanged(nameof(NoHistory));
        HasMore = false;
        FullHistory = false;
        Sidebar = true;
        Active = tab;
        Summary = tab?.Summary ?? "";
        Body = tab?.Body ?? "";
        var previous = tab?.Selected;
        Selected = null;
        if (tab != null) tab.Selected = previous;
        SetState(new("", "", "", []));
        Filter = "";
        OnPropertyChanged(nameof(HasRepo));
        OnPropertyChanged(nameof(RepositoryName));
        OnPropertyChanged(nameof(Root));
    }

    public Task SwitchTo(Tab tab) => Run("Switch repository", _ =>
    {
        Select(tab);
        return Task.CompletedTask;
    });

    public async Task Open(string path, CancellationToken token)
    {
        var root = await Repository.FindRoot(path, token);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var tab = Tabs.FirstOrDefault(t => t.Path.Equals(root, comparison));
        if (tab == null) { tab = new(root); Tabs.Add(tab); }
        Select(tab);
    }

    public async Task Start(string? folder)
    {
        await Run("Startup", async ct =>
        {
            var problems = new List<string>();
            try { Settings = Storage.Read("settings.json", new Preferences()); }
            catch (InvalidDataException error) { problems.Add(error.Message); }

            ApplyView();
            var session = new Session([], null);
            canSave = false;
            try
            {
                session = Storage.Read("session.json", session);
                canSave = true;
            }
            catch (InvalidDataException error) { problems.Add(error.Message); }
            var missing = new List<string>();
            foreach (var path in session.OpenRepos)
            {
                try { await Open(path, ct); }
                catch (Exception error) when (error is InvalidOperationException or ArgumentException)
                { missing.Add(path); }
            }
            if (Tabs.FirstOrDefault(t => t.Path == session.ActiveRepo) is { } active) Select(active);
            if (folder != null) await Open(folder, ct);
            if (missing.Count > 0) problems.Add("Could not reopen: " + string.Join(", ", missing));
            // Only consult the OS keyring after the user chose to remember a sign-in.
            rememberGitHub = session.RememberGitHub;
            if (rememberGitHub)
            {
                try { await LoadSignIn(ct); }
                catch (Exception error) when (error is InvalidDataException or InvalidOperationException)
                { problems.Add(error.Message); }
            }
            if (problems.Count > 0) throw new InvalidOperationException(string.Join(" · ", problems));
            if (!HasRepo) Report("Ready");
        });
    }

    public void Save()
    {
        if (canSave) Storage.Write("session.json", new Session(Tabs.Select(t => t.Path).ToArray(), Active?.Path)
            { RememberGitHub = rememberGitHub });
    }

    public async Task LoadSignIn(CancellationToken ct)
    {
        GitHubAccount = await accountStore.Load(ct);
        rememberGitHub = GitHubAccount != null;
        if (!rememberGitHub) throw new InvalidOperationException("No saved GitHub sign-in. Sign in with a device code.");
    }

    public async Task SignIn(Account user, bool remember, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        try
        {
            if (remember) await accountStore.Save(user, ct);
        }
        catch (InvalidOperationException error)
        {
            GitHubAccount = user;
            rememberGitHub = false;
            throw new InvalidOperationException($"Signed in for this session only. {error.Message}", error);
        }
        GitHubAccount = user;
        rememberGitHub = remember;
    }

    public async Task SignOut(CancellationToken ct)
    {
        var saved = rememberGitHub;
        GitHubAccount = null;
        rememberGitHub = false;
        if (!saved) return;
        try { await accountStore.Delete(ct); }
        catch (Exception error) when (error is InvalidOperationException or OperationCanceledException)
        {
            throw new InvalidOperationException(
                "Signed out locally. The saved sign-in may remain in the keyring. Load it and sign out again to retry.", error);
        }
    }

    public bool TreeView => Settings.FileTreeView;

    private void ApplyView()
    {
        Graph.TreeView = TreeView;
        OnPropertyChanged(nameof(TreeView));
    }

    public void Configure(Preferences preferences)
    {
        Storage.Write("settings.json", preferences);
        Settings = preferences;
        ApplyView();
        OnPropertyChanged(nameof(Prefixes));
        OnPropertyChanged(nameof(Conventional));
    }
}
