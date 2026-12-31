using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.ViewModels;

public sealed class Tab(string path, string gitDirectory)
{
    public string Path { get; } = path;
    public string Name => System.IO.Path.GetFileName(Path);
    public string Summary { get; set; } = "";
    public string Body { get; set; } = "";
    public Change? Selected { get; set; }

    internal async Task<Repository> CheckedRepository(CancellationToken token)
    {
        var repo = new Repository(Path, token);
        await repo.CheckLocation(gitDirectory);
        return repo;
    }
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
    private bool selectingForRefresh;
    private string patch = "";
    private bool canSave;
    private string? settingsError;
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
    public bool CanStage => Pending.Any(c => c.CanToggle && !c.IsConflict);
    public bool CanUnstage => Staged.Any(c => c.CanToggle && !c.IsConflict);
    public string PendingCount => VisibleCount(Pending.Length, allPending.Length);
    public string IndexCount => VisibleCount(Staged.Length, allStaged.Length);
    private static string VisibleCount(int count, int total) => count == total ? count.ToString() : $"{count}/{total}";
    public string StagedCount => $"{allStaged.Length} staged";
    public string CommitCount => Staged.Length == allStaged.Length ? StagedCount
        : $"{StagedCount} · {allStaged.Length - Staged.Length} hidden";
    public string Status => $"{allPending.Length} changed  ·  {StagedCount}";
    public bool HasSelection => Selected != null;
    public string EmptyMessage => State.Changes.Count > 0 ? "No matching files"
        : State.MergeInProgress ? "All conflicts resolved. Commit to finish the merge." : "Working tree clean";
    public bool Conflict => Selected?.Code == 'U';
    public string Added => "+" + Rows.Count(row => row.Added);
    public string Removed => "−" + Rows.Count(row => row.Deleted);
    private string? CommitBlocker => !HasRepo ? "Open a repository first."
        : Busy ? "Wait for the current operation to finish."
        : hasConflicts ? "Resolve and save all conflicted files first."
        : !State.MergeInProgress && allStaged.Length == 0 ? "Stage files to include in this commit."
        : string.IsNullOrWhiteSpace(Summary) ? "Enter a commit summary."
        : null;
    public bool CanCommit => CommitBlocker == null;
    public string CommitHint => CommitBlocker ?? (Staged.Length < allStaged.Length
        ? "Commit all staged files, including those hidden by the filter (Ctrl+Enter)."
        : "Commit staged changes (Ctrl+Enter).");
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

    private bool hasOrigin;
    private (string Branch, string Head, string Repository)? pushed;
    private bool LocalTip => HasRepo && !State.IsDetached && State.Head is not ("" or "(initial)");
    public bool HasOrigin => HasRepo && State.Head != "" && hasOrigin;
    public bool CanAddOrigin => HasRepo && State.Head != "" && !hasOrigin;
    public bool CanOpenPullRequest => GitHubAccount != null && LocalTip && pushed != null;

    internal async Task Push(Repository repo, GitHub github)
    {
        ClearPush();
        var state = State;
        var urls = GitHubAccount != null && await repo.HasOrigin() ? await repo.PushUrls() : [];
        var token = urls.Any(GitHub.IsHttps) ? GitHubAccount?.Token : null;
        await repo.Push(token, state.Branch);
        if (urls is not [var url] || GitHub.RepositoryName(url) is not { } name || GitHubAccount == null) return;

        // The push already succeeded. An unavailable GitHub API should only hide the PR shortcut.
        using var check = CancellationTokenSource.CreateLinkedTokenSource(operation?.Token ?? default);
        check.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            if (await github.DefaultBranch(GitHubAccount, name, check.Token) != state.Branch)
                pushed = (state.Branch, state.Head, name);
        }
        catch (Exception error) when (error is HttpRequestException or InvalidOperationException or
                                      InvalidDataException or OperationCanceledException)
        {
            Report($"Push completed. Could not check the GitHub default branch. {error.Message}");
        }
    }

    private void ClearPush()
    {
        pushed = null;
        OnPropertyChanged(nameof(CanOpenPullRequest));
    }

    internal async Task<string?> PullRequestTarget(Repository repo)
    {
        if (pushed is not { } target || await repo.PushUrls() is not [var url] ||
            !string.Equals(GitHub.RepositoryName(url), target.Repository, StringComparison.OrdinalIgnoreCase))
            return null;
        return url;
    }

    public bool CanCreateTag => LocalTip && Branch is "main" or "master";
    public bool CanReset => LocalTip && hasOrigin;
    public bool CanEditTip => LocalTip && !State.MergeInProgress && !hasConflicts && History.FirstOrDefault()?.Hash == State.Head;
    public bool CanMoveTip => CanEditTip && History[0].HasSingleParent;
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
        OnPropertyChanged(nameof(CanEditTip));
        OnPropertyChanged(nameof(CanMoveTip));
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
    [ObservableProperty] public partial bool ShowPatchMetadata { get; set; }
    [ObservableProperty] public partial PatchRow[] Rows { get; set; } = [];

    private Change[] Filtered(Change[] files, Change[] previous)
    {
        if (string.IsNullOrEmpty(Filter)) return files;
        var visible = files.Where(c => c.Path.Contains(Filter, StringComparison.OrdinalIgnoreCase)).ToArray();
        // Keep Avalonia's realized rows when another keystroke leaves the same files visible.
        return visible.AsSpan().SequenceEqual(previous) ? previous : visible;
    }

    partial void OnBusyChanged(bool value) => UpdateCommit();
    private void UpdateCommit()
    {
        CommitCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CommitHint));
    }
    partial void OnSummaryChanged(string value)
    {
        if (Active != null) Active.Summary = value;
        UpdateCommit();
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
    partial void OnShowPatchMetadataChanged(bool value) => Render();
    partial void OnSelectedChanged(Change? value)
    {
        if (Active != null) Active.Selected = value;
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(Conflict));
        if (!selectingForRefresh) _ = Preview(value);
    }

    private void UpdateVisibleFiles()
    {
        Pending = Filtered(allPending, Pending);
        Staged = Filtered(allStaged, Staged);
        OnPropertyChanged(nameof(Pending));
        OnPropertyChanged(nameof(Staged));
        OnPropertyChanged(nameof(CanStage));
        OnPropertyChanged(nameof(CanUnstage));
        OnPropertyChanged(nameof(PendingCount));
        OnPropertyChanged(nameof(IndexCount));
        OnPropertyChanged(nameof(CommitCount));
        OnPropertyChanged(nameof(CommitHint));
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
        foreach (var name in new[] { nameof(HasOrigin), nameof(CanAddOrigin), nameof(CanOpenPullRequest), nameof(CanCreateTag),
                     nameof(CanReset), nameof(CanMoveTip), nameof(CanEditTip), nameof(State), nameof(Status), nameof(StagedCount),
                     nameof(Tracking), nameof(EmptyMessage), nameof(Branch), nameof(Prefixes), nameof(Conventional) })
            OnPropertyChanged(name);
        UpdateCommit();
    }

    private void Render() => (Rows, PreviewNotice) = PatchRow.Preview(patch, Split, ShowPatchMetadata);

    private void ClearPreview(string notice = "")
    {
        patch = "";
        Rows = [];
        PreviewNotice = notice;
    }

    private async Task Preview(Change? file, bool refresh = false, CancellationToken token = default)
    {
        preview?.Cancel();
        preview = null;
        if (file == null || !HasRepo)
        {
            ClearPreview();
            return;
        }
        using var source = CancellationTokenSource.CreateLinkedTokenSource(token);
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
        finally
        {
            if (preview == source)
            {
                preview = null;
                if (token.IsCancellationRequested) ClearPreview("Preview cancelled. Refresh to reload.");
            }
        }
    }

    public void Report(string message, bool error = false)
    {
        if (GitHubAccount?.Token is { Length: > 0 } token)
            message = message.Replace(token, "[redacted]", StringComparison.Ordinal);
        if (error) message = FailureLog.Redact(message);
        Failed = error;
        Message = message;
        Log.Insert(0, $"{DateTime.Now:T}  {message}");
        if (Log.Count > 250) Log.RemoveAt(Log.Count - 1);
    }

    public async Task Run(string label, Func<CancellationToken, Task> work, bool refresh = true, bool reportProgress = true)
    {
        if (Busy) return;
        using var source = new CancellationTokenSource();
        operation = source;
        Busy = true;
        var progress = label + "…";
        if (reportProgress) Report(progress);
        try
        {
            await work(source.Token);
            if (refresh && HasRepo) await Refresh(source.Token);
            if (reportProgress && Message == progress) Report(label + " completed");
        }
        catch (Exception error)
        {
            var message = error is OperationCanceledException ? "Operation cancelled" : error.Message;
            if (Settings.RememberFailures && HasRepo && error is not OperationCanceledException)
            {
                try { Storage.Failures(Root).Record(label); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    message += " · Could not save failure history. This entry is available in the session log.";
                }
            }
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
        Run(label, async ct =>
        {
            var tab = Active ?? throw new InvalidOperationException("Open a repository first.");
            var repo = await tab.CheckedRepository(ct);
            if (tab != Active) throw new InvalidOperationException("The active repository changed.");
            await work(repo);
        });

    [RelayCommand] public void Cancel() => operation?.Cancel();
    [RelayCommand] public Task Reload() => HasRepo ? Run("Refresh", Refresh, false) : Task.CompletedTask;
    // Returning from a modal must not erase the action's status or validation error.
    public Task RefreshOnFocus() => Run("Refresh", Refresh, refresh: false, reportProgress: false);
    [RelayCommand(CanExecute = nameof(CanCommit))]
    public Task Commit() => !CanCommit ? Task.CompletedTask : Use("Commit", async repo =>
    {
        var expected = State;
        var summary = Summary;
        var body = Body;
        string? newBranch = null;
        if (Settings.WarnBeforeMainCommit && expected.Branch is "main" or "master")
        {
            if (ConfirmMainCommit == null) throw new InvalidOperationException("Commit confirmation is unavailable.");
            await repo.CheckCommit(expected);
            var choice = await ConfirmMainCommit(expected);
            if (!choice.Confirmed) { Report("Commit cancelled"); return; }
            newBranch = choice.NewBranch;
        }
        await repo.Commit(summary, body, Conventional, expected, newBranch);
        if (Summary == summary && Body == body) Summary = Body = "";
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
        var repo = await current.CheckedRepository(token);
        var state = await repo.Status(State);
        var origin = await repo.HasOrigin();
        var clearPush = pushed is { } target && (!origin || state.IsDetached ||
            target.Branch != state.Branch || target.Head != state.Head || await PullRequestTarget(repo) == null);
        if (current != Active) return;
        hasOrigin = origin;
        if (clearPush) ClearPush();
        var selected = current.Selected;
        SetState(state);
        var visible = Pending.Concat(Staged);
        var next = selected == null ? visible.FirstOrDefault()
            : visible.FirstOrDefault(c => c == selected)
            ?? visible.FirstOrDefault(c => c.Path == selected.Path && c.Staged == selected.Staged)
            ?? visible.FirstOrDefault(c => c.Path == selected.Path)
            ?? visible.FirstOrDefault();
        // A refresh owns its preview, including when a changed status selects a different file.
        var sameFile = next == Selected;
        if (!sameFile)
        {
            selectingForRefresh = true;
            try { Selected = next; }
            finally { selectingForRefresh = false; }
        }
        // Recovery can refresh status with a fresh token. Never retry a diff the user just cancelled.
        await Preview(next, sameFile, operation?.Token ?? token);
        token.ThrowIfCancellationRequested();
        if (current != Active) return;
        if (FullHistory) Graph.Refresh();
        if (History.FirstOrDefault()?.Hash != state.Head)
        {
            History.Clear();
            HasMore = false;
            await LoadPage(repo);
        }
    }

    public void Select(Tab? tab)
    {
        ClearPush();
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

    public async Task Open(string path, CancellationToken token, bool requireRoot = false)
    {
        var cli = new GitCli(path, token, requireRoot: requireRoot);
        var (root, admin) = await Repository.Locate(cli, requireRoot);
        var tab = Tabs.FirstOrDefault(t => t.Path.Equals(root, Checkout.PathComparison));
        if (tab == null) { tab = new(root, admin); Tabs.Add(tab); }
        Select(tab);
    }

    public async Task Start(string? folder)
    {
        await Run("Startup", async ct =>
        {
            var problems = new List<string>();
            settingsError = null;
            try { Settings = Storage.Read("settings.json", new Preferences()); }
            catch (InvalidDataException error)
            {
                settingsError = error.Message;
                problems.Add(error.Message);
            }

            ApplyView();
            var session = new Session();
            canSave = false;
            var sessionRead = false;
            try
            {
                session = Storage.Read("session.json", session);
                sessionRead = true;
            }
            catch (InvalidDataException error) { problems.Add(error.Message); }
            rememberGitHub = session.RememberGitHub;
            var missing = new List<string>();
            Tab? active = null;
            foreach (var path in session.OpenRepos)
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    // A vanished nested checkout must not reopen its parent.
                    await Open(path, ct, requireRoot: true);
                    if (path == session.ActiveRepo) active = Active;
                }
                catch (Exception error) when (error is InvalidOperationException or ArgumentException)
                { missing.Add(path); }
            }
            if (active != null) Select(active);
            if (folder != null)
            {
                try { await Open(folder, ct); }
                catch (Exception error) when (error is InvalidOperationException or ArgumentException)
                { problems.Add(error.Message); }
            }
            if (missing.Count > 0) problems.Add("Could not reopen: " + string.Join(", ", missing));
            // Only consult the OS keyring after the user chose to remember a sign-in.
            if (rememberGitHub)
            {
                try { await LoadSignIn(ct); }
                catch (Exception error) when (error is InvalidDataException or InvalidOperationException)
                { problems.Add(error.Message); }
            }
            ct.ThrowIfCancellationRequested();
            canSave = sessionRead;
            if (problems.Count > 0) throw new InvalidOperationException(string.Join(" · ", problems));
            if (!HasRepo) Report("Ready");
        });
    }

    public void Close()
    {
        Save();
        preview?.Cancel();
        Graph.Close();
    }

    public void Save()
    {
        if (canSave) Storage.Write("session.json", new Session
        {
            OpenRepos = Tabs.Select(t => t.Path).ToArray(), ActiveRepo = Active?.Path, RememberGitHub = rememberGitHub
        });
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
        ClearPush();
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
        if (settingsError != null) throw new InvalidDataException(settingsError);
        Storage.Write("settings.json", preferences);
        Settings = preferences;
        ApplyView();
        OnPropertyChanged(nameof(Prefixes));
        OnPropertyChanged(nameof(Conventional));
    }
}
