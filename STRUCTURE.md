# Code Structure Index

## src/JustAnotherGitGui/Program.cs

### class Icons
- Location: src/JustAnotherGitGui/Program.cs:13
- Namespace: JustAnotherGitGui
- Anchor: public sealed class Icons : FontCollectionBase

#### method Icons.Icons
- Location: src/JustAnotherGitGui/Program.cs:15
- Namespace: JustAnotherGitGui
- Anchor: public Icons()

### class App
- Location: src/JustAnotherGitGui/Program.cs:23
- Namespace: JustAnotherGitGui
- Anchor: public partial class App : Application
- Summary: Launches the live client or an isolated workspace with --demo or --demo-history.
- Tags: startup, demo, avalonia, demo-history, historik

#### method App.Main
- Location: src/JustAnotherGitGui/Program.cs:26
- Namespace: JustAnotherGitGui
- Anchor: public static void Main(string[] args)
- Summary: Configures X11 rendering, dark window decorations and the desktop lifetime.
- Tags: startup, x11, uppstart, prestanda

#### method App.Initialize
- Location: src/JustAnotherGitGui/Program.cs:47
- Namespace: JustAnotherGitGui
- Anchor: public override void Initialize() => AvaloniaXamlLoader.Load(this);

#### method App.OnFrameworkInitializationCompleted
- Location: src/JustAnotherGitGui/Program.cs:48
- Namespace: JustAnotherGitGui
- Anchor: public override void OnFrameworkInitializationCompleted()
- Summary: Selects the standalone demo window for demo flags and the live main window for normal startup.
- Tags: demo, startup, startsida

## src/JustAnotherGitGui/Models/Patch.cs

### class PatchRow
- Location: src/JustAnotherGitGui/Models/Patch.cs:6
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record PatchRow(string Left, string Right, string Old, string New, bool Deleted, bool Added, bool Header)
- Summary: Pairs added and removed lines for split and unified patch displays.
- Tags: diff, line numbers

#### method PatchRow.Parse
- Location: src/JustAnotherGitGui/Models/Patch.cs:43
- Namespace: JustAnotherGitGui.Models
- Anchor: public static IEnumerable<PatchRow> Parse(string patch, bool split) => ParseLines(patch, split, 0);
- Called-by: DemoPatch.Render (src/JustAnotherGitGui/Views/DemoPatch.cs:14)

#### method PatchRow.Preview
- Location: src/JustAnotherGitGui/Models/Patch.cs:7
- Summary: Limits workspace and history previews to 12,000 rows without copying the patch.
- Tags: performance, prestanda, workspace, diff, förhandsvisning
- Calls: PatchRow.ParseLines (src/JustAnotherGitGui/Models/Patch.cs:59)

#### method PatchRow.ReadLine
- Location: src/JustAnotherGitGui/Models/Patch.cs:45
- Namespace: JustAnotherGitGui.Models
- Anchor: private static ReadOnlySpan<char> ReadLine(string patch, ref int position)
- Called-by: PatchRow.ParseLines (src/JustAnotherGitGui/Models/Patch.cs:59)

#### method PatchRow.ParseLines
- Location: src/JustAnotherGitGui/Models/Patch.cs:59
- Namespace: JustAnotherGitGui.Models
- Anchor: private static IEnumerable<PatchRow> ParseLines(string patch, bool split, int position)
- Summary: Walks adjacent deletion and addition runs in parallel to align split rows without buffering a hunk.
- Tags: performance, prestanda, workspace
- Calls: PatchRow.ReadLine (src/JustAnotherGitGui/Models/Patch.cs:45)
- Called-by: PatchRow.Preview (src/JustAnotherGitGui/Models/Patch.cs:7)

#### method PatchRow.ReadPreview
- Location: src/JustAnotherGitGui/Models/Patch.cs:10
- Namespace: JustAnotherGitGui.Models
- Anchor: internal static async Task<string> ReadPreview(StreamReader output)
- Summary: Keeps enough Git output for 12,000 rows in either view and drains the rest without retaining the patch.
- Tags: memory, minne, diff, förhandsvisning
- Called-by: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:50), Repository.ShowCommit (src/JustAnotherGitGui/Services/History.cs:62), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:69)

## src/JustAnotherGitGui/Models/DemoData.cs

### class DemoCommit
- Location: src/JustAnotherGitGui/Models/DemoData.cs:3
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record DemoCommit(string Summary, string Id, string Author, string Time, DemoFile[] Files,
- Summary: Carries file patches and ref labels for the in-memory history example.
- Tags: historik, graf, taggar

### class DemoFile
- Location: src/JustAnotherGitGui/Models/DemoData.cs:6
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record DemoFile(string Path, string Code, string Patch)

### class DemoData
- Location: src/JustAnotherGitGui/Models/DemoData.cs:15
- Namespace: JustAnotherGitGui.Models
- Anchor: internal static class DemoData
- Summary: Provides sample file changes and commits from the approved design.
- Tags: fixtures, exempeldata, demo, example

### class StatusReader
- Location: src/JustAnotherGitGui/Models/DemoData.cs:21
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class StatusReader

#### method StatusReader.HasChanges
- Location: src/JustAnotherGitGui/Models/DemoData.cs:35
- Namespace: JustAnotherGitGui.Models
- Anchor: public bool HasChanges(string status)

### class GitClient
- Location: src/JustAnotherGitGui/Models/DemoData.cs:61
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class GitClient

#### method DemoData.GetHistory
- Location: src/JustAnotherGitGui/Models/DemoData.cs:84
- Namespace: JustAnotherGitGui.Models
- Anchor: public string[] GetHistory()

### class RepositoryTests
- Location: src/JustAnotherGitGui/Models/DemoData.cs:93
- Namespace: JustAnotherGitGui.Models
- Anchor: public class RepositoryTests

#### method RepositoryTests.OnKeyDown
- Location: src/JustAnotherGitGui/Models/DemoData.cs:121
- Namespace: JustAnotherGitGui.Models
- Anchor: private void OnKeyDown(KeyEventArgs e)

#### method RepositoryTests.Open
- Location: src/JustAnotherGitGui/Models/DemoData.cs:154
- Namespace: JustAnotherGitGui.Models
- Anchor: private void Open()

## src/JustAnotherGitGui/ViewModels/DemoViewModel.cs

### class FileItem
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:7
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed record FileItem(DemoFile File, bool Selected, bool Staged);

### class DemoViewModel
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:10
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed partial class DemoViewModel : ObservableObject
- Summary: Simulates filtering, staging, history and commits entirely in memory.
- Tags: demo, presentation, staging

#### method DemoViewModel.Items
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:42
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private FileItem[] Items(bool inIndex) => Visible.Where(f => staged.Contains(f) == inIndex)

#### method DemoViewModel.OnSummaryChanged
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:49
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSummaryChanged(string value) => CommitCommand.NotifyCanExecuteChanged();

#### method DemoViewModel.OnFilterChanged
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:50
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnFilterChanged(string value) => Refresh();

#### method DemoViewModel.Refresh
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:52
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void Refresh()

#### method DemoViewModel.Select
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:64
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Select(DemoFile file)

#### method DemoViewModel.ToggleStage
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:72
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void ToggleStage(DemoFile? file)

#### method DemoViewModel.StageAll
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:79
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void StageAll() { staged.UnionWith(Visible); Refresh(); }

#### method DemoViewModel.UnstageAll
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:80
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void UnstageAll() { staged.ExceptWith(Visible); Refresh(); }

#### method DemoViewModel.ToggleSplit
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:81
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleSplit() => Split = !Split;

#### method DemoViewModel.ToggleSidebar
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:82
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleSidebar() => Sidebar = !Sidebar;

#### method DemoViewModel.ToggleHistory
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:85
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void ToggleHistory()

#### method DemoViewModel.ExpandHistory
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:92
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void ExpandHistory()

#### method DemoViewModel.Commit
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:99
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Commit()

#### method DemoViewModel.Simulate
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:115
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void Simulate(string operation)

#### method DemoViewModel.OnFullHistoryChanged
- Location: src/JustAnotherGitGui/ViewModels/DemoViewModel.cs:32
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnFullHistoryChanged(bool value)
- Tags: demo, graf
- Calls: HistoryViewModel.Show, HistoryViewModel.Close

## src/JustAnotherGitGui/Views/DemoWindow.axaml.cs

### class DemoWindow
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:10
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class DemoWindow : Window
- Summary: Displays the dark two-pane design with inline commit and collapsible history.
- Tags: avalonia, historik, layout, demo

#### method DemoWindow.DemoWindow
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:14
- Namespace: JustAnotherGitGui.Views
- Anchor: public DemoWindow()

#### method DemoWindow.ModelChanged
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:32
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ModelChanged(object? sender, PropertyChangedEventArgs args)

#### method DemoWindow.ArrangeHistory
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:47
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ArrangeHistory()

#### method DemoWindow.ShowDiff
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:53
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ShowDiff()
- Calls: DemoPatch.Render (src/JustAnotherGitGui/Views/DemoPatch.cs:14)

#### method DemoWindow.Shortcut
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:59
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Shortcut(object? sender, KeyEventArgs args)

#### method DemoWindow.SelectFile
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:75
- Namespace: JustAnotherGitGui.Views
- Anchor: private void SelectFile(object? sender, RoutedEventArgs args)

#### method DemoWindow.ToggleFile
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:80
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ToggleFile(object? sender, RoutedEventArgs args)

#### method DemoWindow.ChooseRepo
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:85
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ChooseRepo(object? sender, RoutedEventArgs args)

#### method DemoWindow.ChooseBranch
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:90
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ChooseBranch(object? sender, RoutedEventArgs args)

## src/JustAnotherGitGui/Views/DemoPatch.cs

### class DemoPatch
- Location: src/JustAnotherGitGui/Views/DemoPatch.cs:11
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static class DemoPatch
- Summary: Draws highlighted lines of the single-hunk patch samples.
- Tags: diff, syntax highlighting

#### method DemoPatch.Render
- Location: src/JustAnotherGitGui/Views/DemoPatch.cs:14
- Namespace: JustAnotherGitGui.Views
- Anchor: public static Control Render(string patch, bool split)
- Summary: Builds the isolated demo's split or unified diff with the live line renderer.
- Tags: demo, patch, diff, rader
- Calls: PatchRow.Parse (src/JustAnotherGitGui/Models/Patch.cs:43), PatchVisuals.Line (src/JustAnotherGitGui/Views/PatchVisuals.cs:50)
- Called-by: DemoWindow.ShowDiff (src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:53)

#### method DemoPatch.Text
- Location: src/JustAnotherGitGui/Views/DemoPatch.cs:43
- Namespace: JustAnotherGitGui.Views
- Anchor: private static TextBlock Text(string text) => new()

## tests/JustAnotherGitGui.Tests/WindowTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:16
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Exercises the client and the isolated demo in headless Avalonia.
- Tags: screenshots, GUI tests, storlek

#### method WindowTests.BuildAvaloniaApp
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:20
- Namespace: JustAnotherGitGui.Tests
- Anchor: public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()

#### method WindowTests.Workspace
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:25
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task Workspace()

#### method WindowTests.LocalDemo
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:668
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task LocalDemo() => Session.Value.Dispatch(() =>

#### method WindowTests.Idle
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1249
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task Idle(MainViewModel vm)
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:46), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:136)

#### method WindowTests.Capture
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1256
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void Capture(Window view, string name)
- Called-by: WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:225), WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:174)

#### method WindowTests.WorkspaceButtons
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:128
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WorkspaceButtons()

#### method WindowTests.BranchPickerKeepsWorkspaceActive
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:503
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BranchPickerKeepsWorkspaceActive()
- Summary: Checks branch filtering, dismissal and real checkout while preserving edits and the draft.
- Tags: branch selector, grenbyte, UI

#### method WindowTests.RepositoryPickerDistinguishesIdenticalNames
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:183
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RepositoryPickerDistinguishesIdenticalNames()
- Summary: Switches by path between identically named repositories and verifies both drafts.
- Tags: repoväljare, utkast

#### method WindowTests.ToolbarFormsOnlyApplyOnConfirmation
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:224
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ToolbarFormsOnlyApplyOnConfirmation()
- Summary: Checks cancellation, version validation, branch restrictions and local tag and origin creation.
- Tags: meny, taggar, remote

#### method WindowTests.HistoryPreview
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:619
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task HistoryPreview() => Session.Value.Dispatch(() =>
- Summary: Verifies sample history selection, file previews, diff mode and draft preservation.
- Tags: demo, historik, graf
- Calls: DemoViewModel.ExpandHistory, DemoViewModel.Commit, WindowTests.Capture

#### method WindowTests.LiveHistoryKeepsWorkspaceAndLoadsSelectedPatch
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:561
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LiveHistoryKeepsWorkspaceAndLoadsSelectedPatch()
- Summary: Checks rapid file changes, refresh and return to the working draft and mixed index.
- Tags: historik, graf, test
- Calls: MainViewModel.Inspect, MainViewModel.Reload, MainViewModel.ExpandHistory

#### method WindowTests.SlowCommitKeepsWindowResponsive
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1128
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SlowCommitKeepsWindowResponsive(bool cancel)
- Summary: Exercises cancellation and failure through a delayed Git hook.
- Tags: cancel, recovery

#### method WindowTests.ReturningToWorkspaceHonorsRefreshPreference
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1192
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReturningToWorkspaceHonorsRefreshPreference()
- Summary: Checks the window activation handler with refresh enabled and disabled.
- Tags: focus, activation

#### method WindowTests.Until
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1243
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task Until(Func<bool> condition)

#### method WindowTests.SyncButtonsRecoverFromRejectedPushAndBlockedPull
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:329
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SyncButtonsRecoverFromRejectedPushAndBlockedPull()
- Summary: Exercises the real toolbar and Git against a local bare remote.
- Tags: sync, fetch, pull, push

#### method WindowTests.BranchPickerConfirmsDirtyCreationAndMergedCleanup
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:405
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BranchPickerConfirmsDirtyCreationAndMergedCleanup()
- Summary: Checks confirmation, cancellation and retention of drafts and local changes.
- Tags: branch, cleanup

#### method WindowTests.DiscardDialogRequiresConfirmationAndRejectsLateEdits
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1063
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DiscardDialogRequiresConfirmationAndRejectsLateEdits()
- Summary: Exercises discard, delete, cancellation and changes during the dialog.
- Tags: discard, stale state

#### method WindowTests.ResetDialogConfirmsDivergenceAndOptionalCleanup
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:728
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetDialogConfirmsDivergenceAndOptionalCleanup(bool clean)
- Summary: Checks cancellation, reset, Push badge and optional cleanup on diverged branches.
- Tags: reset, återställning, push badge

#### method WindowTests.ResolveMultipleConflictsPreviewsAndStagesOnlyChosenLines
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:822
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResolveMultipleConflictsPreviewsAndStagesOnlyChosenLines(bool manual)
- Summary: Checks cancellation, manual edits, combining sides, draft retention and staging only the intended file.
- Tags: resolve, mixed, konflikthantering, avbryt

#### method WindowTests.RefreshShortcutsAndActivityLogKeepTheDraft
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:287
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RefreshShortcutsAndActivityLogKeepTheDraft()

#### method WindowTests.MergeEditorScrollsUnequalSidesTogetherAndKeepsResultInView
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1011
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorScrollsUnequalSidesTogetherAndKeepsResultInView()
- Summary: Verifies aligned sources, deduplication and accepting a deletion while jumping between unequal blocks.
- Tags: scroll, blockhöjd, radering

#### method WindowTests.FileListFollowsRapidMouseAndKeyboardSelectionAndStagesOnlySelectedPaths
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:85
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FileListFollowsRapidMouseAndKeyboardSelectionAndStagesOnlySelectedPaths()
- Summary: Checks fast mouse to keyboard navigation and staging a Ctrl-click selection in the live file list.
- Tags: ui, avalonia, filbyte, flerval, stage

## src/JustAnotherGitGui/ViewModels/MainViewModel.cs

### class Tab
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:9
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed class Tab(string path)

### class MainViewModel
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:18
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed partial class MainViewModel(Storage storage, IAccountStore? accounts = null) : ObservableObject
- Summary: Coordinates live Git operations, filtered pending and staged changes, preferences and history.
- Tags: workspace, commit, historik, file tree, trädvy, ändrade filer

#### method MainViewModel.ToggleSplit
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:86
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleSplit() => Split = !Split;

#### method MainViewModel.ToggleSidebar
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:87
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleSidebar() => Sidebar = !Sidebar;

#### method MainViewModel.ToggleHistory
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:88
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public void ToggleHistory() { HistoryOpen = !HistoryOpen; FullHistory = false; }

#### method MainViewModel.ExpandHistory
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:89
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public void ExpandHistory() { FullHistory = !FullHistory; HistoryOpen = true; }

#### method MainViewModel.MoreHistory
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:90
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public Task MoreHistory() => Run("History", ct => LoadPage(new Repository(Root, ct)), false);

#### method MainViewModel.LoadPage
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:92
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task LoadPage(Repository repo)

#### method MainViewModel.Filtered
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:128
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private Change[] Filtered(Change[] files, Change[] previous)
- Called-by: MainViewModel.UpdateVisibleFiles (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:165)

#### method MainViewModel.OnBusyChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:136
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnBusyChanged(bool value) => CommitCommand.NotifyCanExecuteChanged();

#### method MainViewModel.OnSummaryChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:137
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSummaryChanged(string value)

#### method MainViewModel.OnBodyChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:142
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnBodyChanged(string value) { if (Active != null) Active.Body = value; }

#### method MainViewModel.OnFilterChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:143
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnFilterChanged(string value)

#### method MainViewModel.OnRowsChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:151
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnRowsChanged(PatchRow[] value)

#### method MainViewModel.OnSplitChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:156
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSplitChanged(bool value) => Render();

#### method MainViewModel.OnSelectedChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:157
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSelectedChanged(Change? value)

#### method MainViewModel.Render
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:191
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void Render() => (Rows, PreviewNotice) = PatchRow.Preview(patch, Split);

#### method MainViewModel.Preview
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:200
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task Preview(Change? file, bool refresh = false)
- Summary: Cancels the previous request and displays only the selected file's patch.
- Tags: selection, filbyte, förhandsvisning
- Calls: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:50)
- Called-by: MainViewModel.Refresh (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:295)

#### method MainViewModel.Report
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:230
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Report(string message, bool error = false)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method MainViewModel.Run
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Run(string label, Func<CancellationToken, Task> work, bool refresh = true)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41), MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199), MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:224), MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55), MainViewModel.Start (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:356)

#### method MainViewModel.Use
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:265
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task Use(string label, Func<Repository, Task> work) =>
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41), MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271), MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50)

#### method MainViewModel.Cancel
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:268
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public void Cancel() => operation?.Cancel();

#### method MainViewModel.Reload
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:269
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public Task Reload() => HasRepo ? Run("Refresh", Refresh, false) : Task.CompletedTask;

#### method MainViewModel.Commit
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task Commit() => !CanCommit ? Task.CompletedTask : Use("Commit", async repo =>
- Summary: Shares the main branch warning between the button and shortcut and clears drafts only after a successful commit.
- Tags: merge, commit, konfliktspärr, guard, warning, draft, ctrl enter, varning, main, master
- Calls: MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:265), Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:105), Repository.ReviewMainCommit (src/JustAnotherGitGui/Services/Repository.cs:89)
- Called-by: WindowTests.CommitWarningSupportsCancellationAndBothDestinations (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:20), WindowTests.CommitWarningKeepsAPendingMergeOnItsOwnBranch (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:111), WorkspaceTests.CommitWarningProtectsTheFirstCommitAndRetainsDraftAfterRejection (tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:201), WorkspaceTests.CommitWarningStopsWhenBranchOrStagedContentsChange (tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:242), WorkspaceTests.ExternalCheckoutCannotBypassTheCommitWarning (tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:275)

#### method MainViewModel.Toggle
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:286
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task Toggle(IEnumerable<Change> selection)
- Called-by: MainWindow.ToggleFile (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:264)

#### method MainViewModel.Refresh
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:295
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Refresh(CancellationToken token)
- Summary: Updates status and history while preserving the selection and rechecking the file even when its status is identical.
- Tags: prestanda, uppdatering, selection
- Calls: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16), MainViewModel.Preview (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:200)

#### method MainViewModel.Select
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:321
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Select(Tab? tab)

#### method MainViewModel.SwitchTo
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:341
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task SwitchTo(Tab tab) => Run("Switch repository", _ =>

#### method MainViewModel.Open
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:347
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Open(string path, CancellationToken token)
- Called-by: MainWindow.OpenLocalFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:205), MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15), MainViewModel.Start (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:356)

#### method MainViewModel.Start
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:356
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Start(string? folder)
- Summary: Restores settings and tabs, opens the requested folder and reports readiness for an empty session.
- Tags: startup, restore, welcome, tabs, session, startsida, återställ
- Calls: MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:347), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238), MainViewModel.LoadSignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:402)

#### method MainViewModel.Save
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:396
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Save()

#### method MainViewModel.Configure
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:448
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Configure(Preferences preferences)
- Called-by: MainWindow.Settings (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:314)

#### method MainViewModel.Inspect
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:62
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Inspect(string hash)

#### method MainViewModel.OnFullHistoryChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:68
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnFullHistoryChanged(bool value)
- Tags: graf, historik
- Calls: HistoryViewModel.Show, HistoryViewModel.Close

#### method MainViewModel.UpdateVisibleFiles
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:165
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void UpdateVisibleFiles()
- Summary: Updates both file lists before notifying bindings.
- Tags: performance, prestanda, workspace
- Calls: MainViewModel.Filtered (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:128)
- Called-by: MainViewModel.SetState (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:173)

#### method MainViewModel.SetState
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:173
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void SetState(Snapshot state)
- Summary: Retains unchanged file lists on refresh while publishing current branch, merge and tracking state.
- Tags: performance, prestanda, workspace
- Calls: MainViewModel.UpdateVisibleFiles (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:165)

#### method MainViewModel.ClearPreview
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:193
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void ClearPreview(string notice = "")

#### method MainViewModel.ApplyView
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:442
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void ApplyView()

#### method MainViewModel.LoadSignIn
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:402
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task LoadSignIn(CancellationToken ct)
- Summary: Restores the remembered GitHub account locally and clears the preference when the entry is missing.
- Tags: restart, GitHub, omstart, nyckelring
- Calls: IAccountStore.Load (src/JustAnotherGitGui/Services/AccountStore.cs:9)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55), MainViewModel.Start (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:356)

#### method MainViewModel.SignIn
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:409
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task SignIn(Account user, bool remember, CancellationToken ct)
- Summary: Keeps a GitHub session in memory and persists it only on request, reporting keyring failures.
- Tags: GitHub, inloggning
- Calls: IAccountStore.Save (src/JustAnotherGitGui/Services/AccountStore.cs:10)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55)

#### method MainViewModel.SignOut
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:426
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task SignOut(CancellationToken ct)
- Summary: Ends the local session and removes the saved credential when applicable.
- Tags: GitHub, utloggning
- Calls: IAccountStore.Delete (src/JustAnotherGitGui/Services/AccountStore.cs:11)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55)

## src/JustAnotherGitGui/Views/MainWindow.axaml.cs

### class MainWindow
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:19
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow : Window
- Summary: Hosts the welcome page, repository menus, dialogs, shortcuts and separate pending and staged file lists.
- Tags: Avalonia, workspace, huvudfönster, welcome, start, startsida, drag, keyboard, dialogs, file tree, trädvy, ändrade filer

#### method MainWindow.MainWindow
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:31
- Namespace: JustAnotherGitGui.Views
- Anchor: public MainWindow(GitHub github, Action<string> openUrl, Func<string, Task<string?>>? chooseFolder = null)

#### method MainWindow.ModelChanged
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:92
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ModelChanged(object? sender, PropertyChangedEventArgs e)

#### method MainWindow.ArrangeFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:133
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ArrangeFiles()

#### method MainWindow.ArrangeHistory
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:141
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ArrangeHistory()

#### method MainWindow.UpdatePatchTemplate
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:147
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdatePatchTemplate()

#### method MainWindow.Shortcut
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:153
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Shortcut(object? sender, KeyEventArgs e)
- Summary: Routes open and clone shortcuts only on the welcome page and preserves workspace shortcuts and cancellation.
- Tags: shortcut, keyboard, startsida, ctrl o, kortkommandon
- Calls: MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199), MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9)
- Called-by: WindowTests.WelcomeOffersLocalCloneAndGitHubActionsOnlyBeforeOpening (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:19)

#### method MainWindow.CloseTab
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:182
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void CloseTab(object? sender, RoutedEventArgs e)

#### method MainWindow.OpenFolder
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void OpenFolder(object? sender, RoutedEventArgs e) => await VM.Run("Open", async ct =>
- Summary: Opens a chosen local repository and reports cancellation without changing tabs.
- Tags: folder, welcome, open, browse, öppna mapp
- Calls: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238), MainWindow.OpenLocalFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:205)
- Called-by: Welcome (src/JustAnotherGitGui/Views/MainWindow.axaml:290), MainWindow.Shortcut (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:153)

#### method MainWindow.FileSelected
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:240
- Namespace: JustAnotherGitGui.Views
- Anchor: private void FileSelected(Change selected)

#### method MainWindow.ToggleSelection
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:248
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task ToggleSelection()

#### method MainWindow.DoubleStage
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:258
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void DoubleStage(object? sender, TappedEventArgs e)

#### method MainWindow.ToggleFile
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:264
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void ToggleFile(IFileRow row)
- Summary: Sends explicit folder paths to Git through the existing selection checks or opens a single conflict.
- Tags: file tree, trädvy, ändrade filer
- Calls: MainViewModel.Toggle (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:286)

#### method MainWindow.InspectCommit
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:270
- Namespace: JustAnotherGitGui.Views
- Anchor: private void InspectCommit(object? sender, RoutedEventArgs e)
- Summary: Opens a recent commit directly in All history.
- Tags: graf, historik
- Calls: MainViewModel.Inspect

#### method MainWindow.StageAll
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:275
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void StageAll(object? sender, RoutedEventArgs e) => await VM.Toggle(VM.Pending.Where(c => c.Code != 'U'));

#### method MainWindow.UnstageAll
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:276
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void UnstageAll(object? sender, RoutedEventArgs e) => await VM.Toggle(VM.Staged);

#### method MainWindow.Prefix
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:278
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Prefix(object? sender, SelectionChangedEventArgs e)

#### method MainWindow.Discard
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:287
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Discard(object? sender, RoutedEventArgs e)
- Summary: Confirms file removal or restoration and reports cancellation.
- Tags: confirmation, discard
- Calls: Repository.PrepareDiscard (src/JustAnotherGitGui/Services/Repository.cs:184), Repository.Discard (src/JustAnotherGitGui/Services/Repository.cs:213)

#### method MainWindow.Undo
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:308
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Undo(object? sender, RoutedEventArgs e) => await VM.Use("Undo", async repo =>

#### method MainWindow.Settings
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:314
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Settings(object? sender, RoutedEventArgs e)
- Summary: Edits focus refresh, main and master warnings, Conventional Commits and custom scopes.
- Tags: settings, warn, preference, commit, huvudgren, varning
- Calls: MainViewModel.Configure (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:448)
- Called-by: WorkspaceLayout (src/JustAnotherGitGui/Views/MainWindow.axaml:1), WindowTests.WelcomeOffersLocalCloneAndGitHubActionsOnlyBeforeOpening (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:19)

#### method MainWindow.Activity
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:333
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Activity(object? sender, RoutedEventArgs e) =>

#### method MainWindow.Label
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:336
- Namespace: JustAnotherGitGui.Views
- Anchor: private static TextBlock Label(string text) => new() { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap };

#### method MainWindow.Input
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:337
- Namespace: JustAnotherGitGui.Views
- Anchor: private static TextBox Input(string hint, string text = "") => new() { PlaceholderText = hint, Text = text };

#### method MainWindow.Confirm
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:338
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task<bool> Confirm(string action, string message, DialogAction kind = DialogAction.Normal) =>

#### method MainWindow.Ask
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:341
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> Ask(string title, string hint, string initial = "")
- Summary: Focuses a single text prompt after activation so keyboard input can replace the proposed clone directory.
- Tags: clone, dialog, text input, focus, keyboard, klona, fokus
- Called-by: MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), WindowTests.WelcomeClonesALocalRepositoryUsingTheKeyboard (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:95)

#### method MainWindow.Choose
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:354
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> Choose(string title, string[] items)
- Summary: Selects a repository or file in a wide scrollable list.
- Tags: dialog, lista, bredd
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55)

#### method MainWindow.Display
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:362
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task<bool> Display(string title, string text) => Dialog(title, "Done", DialogSize.Large,

#### method MainWindow.Dialog
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:372
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<bool> Dialog(string title, string action, DialogSize size, DialogAction kind, params Control[] children)

#### method MainWindow.PickFolder
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:196
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> PickFolder(string title) =>

#### method MainWindow.ActionDialog
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:379
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<Button?> ActionDialog(string title, DialogSize size, Control[] children,
- Summary: Renders sized modal windows with scrollable content, Octicons for actions and a fixed footer with text-only Cancel.
- Tags: dialog, choice, confirm, cancel, alternativ, bredd, storlek, modal, ikon, knappar, Octicons
- Called-by: MainWindow.BranchDialog (src/JustAnotherGitGui/Views/CommitActions.cs:81), MainWindow.GitHubChoices (src/JustAnotherGitGui/Views/GitHubActions.cs:36)

#### method MainWindow.WelcomeDragOver
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:215
- Namespace: JustAnotherGitGui.Views
- Anchor: private void WelcomeDragOver(object? sender, DragEventArgs e)
- Summary: Highlights supported file drags and never asks the drag source to move the folder.
- Tags: drag, copy, folder, welcome, dra, startsida
- Called-by: MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:224), WindowTests.WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:138)

#### method MainWindow.WelcomeDrop
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:224
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void WelcomeDrop(object? sender, DragEventArgs e)
- Summary: Accepts one local storage folder on the welcome page and opens its repository.
- Tags: drop, drag and drop, open, repository, folder, släpp, startsida
- Calls: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238), MainWindow.OpenLocalFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:205), MainWindow.WelcomeDragOver (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:215)
- Called-by: WindowTests.WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:138)

#### method MainWindow.OpenLocalFolder
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:205
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task OpenLocalFolder(string path, CancellationToken token)
- Summary: Resolves a selected or dropped folder through Git and keeps the folder name and diagnostic on failure.
- Tags: local, repository, Git, error, mapp, öppna
- Calls: MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:347)
- Called-by: MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199), MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:224)

### enum DialogSize
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:366
- Namespace: JustAnotherGitGui.Views
- Anchor: private enum DialogSize { Small = 400, Medium = 520, Large = 800 }

### enum DialogAction
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:367
- Namespace: JustAnotherGitGui.Views
- Anchor: private enum DialogAction { Normal, Explicit, Destructive }

#### method MainWindow.UpdateFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:108
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateFiles()

#### method MainWindow.ChangeMode
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:115
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ChangeMode(object? sender, RoutedEventArgs e)

#### method MainWindow.ExpandFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:126
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ExpandFiles(bool expand)

#### method MainWindow.CollapseFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:124
- Namespace: JustAnotherGitGui.Views
- Anchor: private void CollapseFiles(object? sender, RoutedEventArgs e) => ExpandFiles(false);

## src/JustAnotherGitGui/Models/Changes.cs

### class Change
- Location: src/JustAnotherGitGui/Models/Changes.cs:3
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record Change(string Path, char Code, bool Staged) : IFileRow
- Summary: Represents one staged or unstaged file and doubles as its list or root row.
- Tags: file tree, trädvy, ändrade filer

### class Snapshot
- Location: src/JustAnotherGitGui/Models/Changes.cs:22
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record Snapshot(string Branch, string Head, string Tracking, List<Change> Changes)
- Summary: Parses Git status records and carries the pending merge state separately from staged changes.
- Tags: status, staging, merge, conflict, olöst, index

#### method Snapshot.Parse
- Location: src/JustAnotherGitGui/Models/Changes.cs:28
- Namespace: JustAnotherGitGui.Models
- Anchor: public static Snapshot Parse(string raw)
- Summary: Splits NUL-delimited status records into field ranges and preserves literal path whitespace.
- Tags: performance, prestanda, workspace
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16)

### class CommitInfo
- Location: src/JustAnotherGitGui/Models/Changes.cs:135
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record CommitInfo(string Hash, string Summary, string Author, string Time, string Body)

#### method Snapshot.Read
- Location: src/JustAnotherGitGui/Models/Changes.cs:35
- Namespace: JustAnotherGitGui.Models
- Anchor: internal static async Task<Snapshot> Read(StreamReader output, Snapshot? previous)
- Summary: Reads complete status records in chunks and rejects an unfinished record.
- Tags: status, porcelain, minne, uppdatering
- Calls: StatusReader.Parse (src/JustAnotherGitGui/Models/Changes.cs:96)
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16)

### class StatusReader
- Location: src/JustAnotherGitGui/Models/Changes.cs:60
- Namespace: JustAnotherGitGui.Models
- Anchor: private sealed class StatusReader(List<Change> previous, List<Change>? files = null)
- Summary: Accumulates branch information and reuses matching file entries during status refresh.
- Tags: git, status, filstatus, minne, parser

#### method StatusReader.Finish
- Location: src/JustAnotherGitGui/Models/Changes.cs:65
- Namespace: JustAnotherGitGui.Models
- Anchor: public Snapshot Finish() => new(branch, head, tracking, files ??

#### method StatusReader.Matches
- Location: src/JustAnotherGitGui/Models/Changes.cs:68
- Namespace: JustAnotherGitGui.Models
- Anchor: private bool Matches(int index, ReadOnlySpan<char> path, char code, bool staged) =>

#### method StatusReader.Add
- Location: src/JustAnotherGitGui/Models/Changes.cs:72
- Namespace: JustAnotherGitGui.Models
- Anchor: private void Add(ReadOnlySpan<char> path, char code, bool staged)
- Summary: Checks the literal path, status and index side before reusing a change without mutating the old list.
- Tags: refresh, återanvänd, status
- Called-by: StatusReader.Parse (src/JustAnotherGitGui/Models/Changes.cs:96)

#### method StatusReader.Parse
- Location: src/JustAnotherGitGui/Models/Changes.cs:96
- Namespace: JustAnotherGitGui.Models
- Anchor: public void Parse(ReadOnlySpan<char> records)
- Summary: Parses complete NUL-separated branch, tracked, untracked and conflict status records.
- Tags: git, porcelain, status, konflikt
- Calls: StatusReader.Add (src/JustAnotherGitGui/Models/Changes.cs:72)
- Called-by: Snapshot.Read (src/JustAnotherGitGui/Models/Changes.cs:35)

## src/JustAnotherGitGui/Views/PatchVisuals.cs

### class PatchVisuals
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:11
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static class PatchVisuals
- Summary: Builds highlighted line controls for both sample and real patches.
- Tags: syntax, split, unified

#### method PatchVisuals.Text
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:26
- Namespace: JustAnotherGitGui.Views
- Anchor: private static TextBlock Text(string text) => new()

#### method PatchVisuals.RenderRow
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:31
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static Control RenderRow(PatchRow row, bool split, bool wrap)

#### method PatchVisuals.Line
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:50
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static Control Line(PatchRow row, bool split, bool right, bool wrap = false)
- Called-by: DemoPatch.Render (src/JustAnotherGitGui/Views/DemoPatch.cs:14)

#### method PatchVisuals.Highlight
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:88
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static void Highlight(TextBlock code, string text)
- Summary: Uses plain text on lines without syntax tokens and styled runs for matched strings and keywords.
- Tags: syntax, färger, diff, patch

## src/JustAnotherGitGui/Services/Branches.cs

### class Repository
- Location: src/JustAnotherGitGui/Services/Branches.cs:6
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository
- Summary: Provides CLI-backed history pages, branch and remote operations.
- Tags: historik, branches, remote

#### method Repository.Lines
- Location: src/JustAnotherGitGui/Services/Branches.cs:8
- Namespace: JustAnotherGitGui.Services
- Anchor: private static string[] Lines(string output) => output.Split('\n', StringSplitOptions.RemoveEmptyEntries);

#### method Repository.Branches
- Location: src/JustAnotherGitGui/Services/Branches.cs:9
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string[]> Branches() => Lines(await git.Run("branch", "--format=%(refname:lstrip=2)"));
- Called-by: MainWindow.ShowBranches (src/JustAnotherGitGui/Views/BranchPicker.cs:31)

#### method Repository.Switch
- Location: src/JustAnotherGitGui/Services/Branches.cs:13
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Switch(string branch, bool create, Snapshot? expected = null)
- Summary: Checks the branch creation preview and protects ignored files during checkout.
- Tags: switch, create, branch, checkout, skapa gren
- Calls: Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:25), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:34), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12)
- Called-by: MainWindow.RunBranchAction (src/JustAnotherGitGui/Views/BranchPicker.cs:160)

#### method Repository.StaleBranches
- Location: src/JustAnotherGitGui/Services/Branches.cs:93
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string[]> StaleBranches()
- Summary: Finds merged branches with missing remote upstreams and excludes protected and checked-out branches.
- Tags: cleanup, upstream, worktree
- Called-by: MainWindow.ShowBranches (src/JustAnotherGitGui/Views/BranchPicker.cs:31), Repository.DeleteStaleBranch (src/JustAnotherGitGui/Services/Branches.cs:110)

#### method Repository.DeleteMerged
- Location: src/JustAnotherGitGui/Services/Branches.cs:117
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task DeleteMerged(string branch) => git.Run("branch", "-d", "--", branch);
- Called-by: MainWindow.RunBranchAction (src/JustAnotherGitGui/Views/BranchPicker.cs:160), Repository.DeleteStaleBranch (src/JustAnotherGitGui/Services/Branches.cs:110)

#### method Repository.ReadHistory
- Location: src/JustAnotherGitGui/Services/Branches.cs:120
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<CommitInfo[]> ReadHistory(string head, int skip, int count)

#### method Repository.AddOrigin
- Location: src/JustAnotherGitGui/Services/Branches.cs:134
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task AddOrigin(string url) => git.Run("remote", "add", "--", "origin", url);

#### method Repository.Origin
- Location: src/JustAnotherGitGui/Services/Branches.cs:135
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> Origin() => (await git.Run("remote", "get-url", "origin")).Trim();

#### method Repository.HasOrigin
- Location: src/JustAnotherGitGui/Services/Branches.cs:136
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<bool> HasOrigin() => Lines(await git.Run("remote")).Contains("origin");
- Called-by: Repository.Push (src/JustAnotherGitGui/Services/Branches.cs:145)

#### method Repository.Clone
- Location: src/JustAnotherGitGui/Services/Branches.cs:138
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Task Clone(string url, string destination, CancellationToken token, string? auth = null) =>

#### method Repository.Fetch
- Location: src/JustAnotherGitGui/Services/Branches.cs:142
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Fetch(string? auth = null) => git.Execute(["fetch", "--prune", "origin"], githubToken: auth);

#### method Repository.Pull
- Location: src/JustAnotherGitGui/Services/Branches.cs:143
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Pull(string? auth = null) => git.Execute(["pull", "--no-rebase", "--no-edit"], githubToken: auth);

#### method Repository.Push
- Location: src/JustAnotherGitGui/Services/Branches.cs:145
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Push(string? auth = null, string? expectedBranch = null)
- Summary: Publishes the current local branch under the same name on origin and configures upstream tracking, including single-branch clones.
- Tags: push, origin, upstream
- Calls: Repository.HasOrigin (src/JustAnotherGitGui/Services/Branches.cs:136)
- Called-by: MainWindow.Push (src/JustAnotherGitGui/Views/RepositoryActions.cs:31), MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:93)

#### method Repository.Tag
- Location: src/JustAnotherGitGui/Services/Branches.cs:185
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Tag(string name, string? auth = null)
- Summary: Tags the checked main or master commit and rolls back after a rejected publication.
- Tags: release, tagg, semver, rollback
- Calls: Repository.IsVersion, Repository.HasOrigin, Repository.IsVersion (src/JustAnotherGitGui/Services/Branches.cs:173)

#### method Repository.IsVersion
- Location: src/JustAnotherGitGui/Services/Branches.cs:173
- Namespace: JustAnotherGitGui.Services
- Anchor: public static bool IsVersion(string name)
- Summary: Checks the release tag format shared by the toolbar and Git service.
- Tags: tag, version, tagg
- Called-by: Repository.Tag (src/JustAnotherGitGui/Services/Branches.cs:185)

#### method Repository.DeleteStaleBranch
- Location: src/JustAnotherGitGui/Services/Branches.cs:110
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task DeleteStaleBranch(string branch)
- Summary: Rechecks cleanup eligibility and requests a merged-only Git deletion.
- Tags: cleanup, delete
- Calls: Repository.StaleBranches (src/JustAnotherGitGui/Services/Branches.cs:93), Repository.DeleteMerged (src/JustAnotherGitGui/Services/Branches.cs:117)

#### method Repository.CheckWorkspace
- Location: src/JustAnotherGitGui/Services/Branches.cs:25
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<Snapshot> CheckWorkspace(Snapshot? expected)
- Summary: Rejects changes to the branch, tip, merge state or visible file list after a preview.
- Tags: snapshot, stale, branch, merge, workspace, kontroll
- Calls: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16)
- Called-by: Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:13), Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:50), Repository.CheckCommit (src/JustAnotherGitGui/Services/Repository.cs:98)

#### method Repository.CreateBranch
- Location: src/JustAnotherGitGui/Services/Branches.cs:34
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task CreateBranch(string branch)
- Summary: Creates and checks out a literal local branch without inheriting an upstream.
- Tags: branch, create, no-track, switch, ny gren
- Calls: GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12)
- Called-by: Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:13), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67), Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:105)

#### method Repository.RequireUnpublished
- Location: src/JustAnotherGitGui/Services/Branches.cs:42
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task RequireUnpublished(string head)
- Summary: Refuses a commit reachable from a known remote-tracking branch.
- Tags: remote, contains, published, opushad
- Calls: GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12)
- Called-by: Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:50), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67), Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:119)

#### method Repository.MoveParent
- Location: src/JustAnotherGitGui/Services/Branches.cs:50
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> MoveParent(Snapshot expected)
- Summary: Checks eligibility for moving a single unpublished tip and returns its parent.
- Tags: move, parent, merge, worktree, flytta commit
- Calls: Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:25), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:42), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12)
- Called-by: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67), MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50)

#### method Repository.MoveCommitToNewBranch
- Location: src/JustAnotherGitGui/Services/Branches.cs:67
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task MoveCommitToNewBranch(Snapshot expected, string branch)
- Summary: Keeps the commit checked out on a new branch and verifies both tips in one ref transaction before moving the original branch back.
- Tags: move commit, update-ref, recover, wrong branch, flytta, fel branch, master
- Calls: Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:50), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:34), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:42), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12), GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:14)
- Called-by: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50), RepositoryTests.MoveCommitPreservesIdentityIndexAndUncommittedWork (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:254), RepositoryTests.MoveRejectsPublishedDetachedAndOutdatedCommits (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:290), RepositoryTests.MoveRejectsInvalidOrOccupiedBranchesAndMerges (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:315), RepositoryTests.MoveStopsIfCheckoutHookChangesEitherTipOrPublishesTheCommit (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:347), RepositoryTests.MoveDoesNotRewindABranchCheckedOutInAnotherWorktree (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:367)

#### method Repository.HeadRef
- Location: src/JustAnotherGitGui/Services/Branches.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<string> HeadRef() =>
- Summary: Reads the full symbolic HEAD for push and pre-commit branch checks.
- Tags: symbolic-ref, HEAD, branch, aktiv gren
- Calls: GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:14)
- Called-by: Repository.ReviewMainCommit (src/JustAnotherGitGui/Services/Repository.cs:89)

## src/JustAnotherGitGui/Services/Repository.cs

### class Repository
- Location: src/JustAnotherGitGui/Services/Repository.cs:6
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository(string path, CancellationToken token = default)
- Summary: Exposes local Git status, diff, stage, commit, undo and discard operations.
- Tags: staging, index

#### method Repository.FindRoot
- Location: src/JustAnotherGitGui/Services/Repository.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: public static async Task<string> FindRoot(string folder, CancellationToken token = default) =>

#### method Repository.Status
- Location: src/JustAnotherGitGui/Services/Repository.cs:16
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Snapshot> Status(Snapshot? previous = null)
- Summary: Reads status incrementally and checks the worktree merge marker on every call.
- Tags: merge_head, clean index, sammanslagning, refresh, prestanda, merge, uppdatering, git
- Calls: Repository.RawStatus (src/JustAnotherGitGui/Services/Repository.cs:14), Snapshot.Parse (src/JustAnotherGitGui/Models/Changes.cs:28), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12), Snapshot.Read (src/JustAnotherGitGui/Models/Changes.cs:35), GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:14)
- Called-by: MainViewModel.Refresh (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:295), Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:25), Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:119)

#### method Repository.Diff
- Location: src/JustAnotherGitGui/Services/Repository.cs:50
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task<string> Diff(Change change, bool preview = false)
- Summary: Requests a full or preview diff for a tracked, untracked, staged or conflicted path.
- Tags: workspace, ändringar, förhandsvisning, diff, git, patch
- Calls: GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:14), PatchRow.ReadPreview (src/JustAnotherGitGui/Models/Patch.cs:10), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:69)
- Called-by: MainViewModel.Preview (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:200)

#### method Repository.Stage
- Location: src/JustAnotherGitGui/Services/Repository.cs:72
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Stage(params string[] files) => git.Run(["add", "-A", "--", .. files]);
- Called-by: Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:210)

#### method Repository.Unstage
- Location: src/JustAnotherGitGui/Services/Repository.cs:73
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Unstage(params string[] files) => git.Run(["reset", "-q", "--", .. files]);

#### method Repository.ValidateMessage
- Location: src/JustAnotherGitGui/Services/Repository.cs:75
- Namespace: JustAnotherGitGui.Services
- Anchor: public static void ValidateMessage(string summary, bool conventional)
- Called-by: Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:105)

#### method Repository.Commit
- Location: src/JustAnotherGitGui/Services/Repository.cs:105
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Commit(string summary, string body, bool conventional, CommitReview? review = null, string? newBranch = null)
- Summary: Validates the commit message, optionally creates a branch after confirmation and commits the index.
- Tags: commit, branch, staged, message, conventional commits, ny gren
- Calls: Repository.ValidateMessage (src/JustAnotherGitGui/Services/Repository.cs:75), Repository.CheckCommit (src/JustAnotherGitGui/Services/Repository.cs:98), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:34), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12)
- Called-by: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271)

#### method Repository.Undo
- Location: src/JustAnotherGitGui/Services/Repository.cs:119
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Undo(string expectedHead)
- Summary: Moves back one unpublished commit while keeping its contents staged.
- Tags: undo, soft, reset, initial commit, ångra
- Calls: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:42), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12)

#### method Repository.Discard
- Location: src/JustAnotherGitGui/Services/Repository.cs:213
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Discard(DiscardState expected)
- Summary: Rechecks the confirmation and restores or deletes only the selected Git path.
- Tags: discard, restore, delete
- Calls: Repository.PrepareDiscard (src/JustAnotherGitGui/Services/Repository.cs:184)
- Called-by: MainWindow.Discard (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:287)

### class DiscardState
- Location: src/JustAnotherGitGui/Services/Repository.cs:182
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record DiscardState(string Root, Change File, string Status, string? Contents);

#### method Repository.PrepareDiscard
- Location: src/JustAnotherGitGui/Services/Repository.cs:184
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<DiscardState> PrepareDiscard(Change file)
- Summary: Captures the selected path, HEAD, index and on-disk contents before a destructive confirmation.
- Tags: discard, stale state, binary, symlink
- Called-by: Repository.Discard (src/JustAnotherGitGui/Services/Repository.cs:213), MainWindow.Discard (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:287)

#### method Repository.RawStatus
- Location: src/JustAnotherGitGui/Services/Repository.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: private Task<string> RawStatus() => git.Run(StatusArgs);
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16)

#### method Repository.CheckedPath
- Location: src/JustAnotherGitGui/Services/Repository.cs:133
- Namespace: JustAnotherGitGui.Services
- Anchor: private string CheckedPath(string relativePath)

### class ChangeReview
- Location: src/JustAnotherGitGui/Services/Repository.cs:147
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record ChangeReview(string Root, Snapshot State, string Status, string[] Contents);

#### method Repository.VerifyChanges
- Location: src/JustAnotherGitGui/Services/Repository.cs:156
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Snapshot> VerifyChanges(ChangeReview review)

#### method Repository.ChangedContents
- Location: src/JustAnotherGitGui/Services/Repository.cs:166
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<string[]> ChangedContents(Snapshot state)

#### method Repository.ReadPatch
- Location: src/JustAnotherGitGui/Services/Repository.cs:69
- Namespace: JustAnotherGitGui.Services
- Anchor: private Task<string> ReadPatch(string[] args, bool preview, bool differenceAllowed = false) =>
- Summary: Uses the bounded preview reader for display requests and preserves full Git output for other callers.
- Tags: diff, förhandsvisning, begränsning
- Calls: PatchRow.ReadPreview (src/JustAnotherGitGui/Models/Patch.cs:10), GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:14)
- Called-by: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:50), Repository.ShowCommit (src/JustAnotherGitGui/Services/History.cs:62)

### class CommitReview
- Location: src/JustAnotherGitGui/Services/Repository.cs:83
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record CommitReview(Snapshot State, string Index);
- Summary: Pairs the displayed branch and file state with raw staged object IDs and modes.
- Tags: commit, preview, index, staged, snapshot

#### method Repository.CheckCommit
- Location: src/JustAnotherGitGui/Services/Repository.cs:98
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task CheckCommit(CommitReview review, string? newBranch = null)
- Summary: Checks the expected branch and rejects staged content changes during confirmation or checkout.
- Tags: stale, branch, index, commit, confirmation
- Calls: Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:25), Repository.StagedIndex (src/JustAnotherGitGui/Services/Repository.cs:63)
- Called-by: Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:105)

#### method Repository.ReviewMainCommit
- Location: src/JustAnotherGitGui/Services/Repository.cs:89
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<CommitReview?> ReviewMainCommit(Snapshot state)
- Summary: Checks the active branch and captures staged contents for the optional main or master confirmation.
- Tags: main, master, guard, warning, commit, varning
- Calls: Repository.HeadRef (src/JustAnotherGitGui/Services/Branches.cs:10), Repository.StagedIndex (src/JustAnotherGitGui/Services/Repository.cs:63)
- Called-by: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271)

#### method Repository.StagedIndex
- Location: src/JustAnotherGitGui/Services/Repository.cs:63
- Summary: Reads raw staged paths, modes and full object IDs without rendering patches.
- Tags: index, staged, object id, diff, ändringar
- Calls: GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:12)
- Called-by: Repository.ReviewMainCommit (src/JustAnotherGitGui/Services/Repository.cs:89), Repository.CheckCommit (src/JustAnotherGitGui/Services/Repository.cs:98)

#### method Repository.CountOutgoing
- Location: src/JustAnotherGitGui/Services/Repository.cs:31
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<int> CountOutgoing(Snapshot state)
- Summary: Counts commits ahead of the Push destination, excluding shared origin history on new branches.
- Tags: push badge, opushade commits, räknare, origin

## src/JustAnotherGitGui/Services/GitCli.cs

### class GitCli
- Location: src/JustAnotherGitGui/Services/GitCli.cs:8
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class GitCli(string directory, CancellationToken cancellation = default, string executable = "git")
- Summary: Runs cancellable Git processes with literal arguments.
- Tags: CLI, git

#### method GitCli.Run
- Location: src/JustAnotherGitGui/Services/GitCli.cs:12
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task<string> Run(params string[] args) => Execute(args);
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16), Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:13), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:34), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:42), Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:50), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67), Repository.StagedIndex (src/JustAnotherGitGui/Services/Repository.cs:63), Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:105), Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:119)

#### method GitCli.Execute
- Location: src/JustAnotherGitGui/Services/GitCli.cs:17
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task<T> Execute<T>(string[] args, Func<StreamReader, Task<T>> reader,
- Summary: Starts a cancellable Git subprocess, optionally writes UTF-8 input, reads output and verifies the exit status.
- Tags: git, cancellation, avbryt, process, stdin, subprocess, gitkommando
- Called-by: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:50), Repository.ShowCommit (src/JustAnotherGitGui/Services/History.cs:62), Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:16), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:69), Repository.HeadRef (src/JustAnotherGitGui/Services/Branches.cs:10), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67)

## tests/JustAnotherGitGui.Tests/WorkspaceTests.cs

### class WorkspaceTests
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:8
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class WorkspaceTests
- Summary: Checks real Git workspace transitions, history paging and previews in disposable repositories.
- Tags: integration, workspace

#### method WorkspaceTests.SwitchKeepsDraftAndIndexSeparate
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:117
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SwitchKeepsDraftAndIndexSeparate()

#### method WorkspaceTests.WaitForPreview
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:161
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task WaitForPreview(MainViewModel vm, string text)

#### method WorkspaceTests.FilteredStageAndFailedCommitPreserveWork
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:168
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FilteredStageAndFailedCommitPreserveWork()

#### method WorkspaceTests.HistoryPagesStayOnOriginalHead
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:301
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task HistoryPagesStayOnOriginalHead()

#### method WorkspaceTests.LongPatchAndMissingFolder
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:517
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LongPatchAndMissingFolder()

#### method WorkspaceTests.MultipleHunksAndBinaryFiles
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:536
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MultipleHunksAndBinaryFiles()

#### method WorkspaceTests.LegacyTabsAndMetadataSurviveRestartWithoutRewritingOriginals
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:11
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LegacyTabsAndMetadataSurviveRestartWithoutRewritingOriginals()

#### method WorkspaceTests.MalformedConfigKeepsExplicitRepositoryUsable
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:80
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MalformedConfigKeepsExplicitRepositoryUsable(string file, string data)

#### method WorkspaceTests.InvalidMetadataCannotReplaceLegacyData
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:103
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void InvalidMetadataCannotReplaceLegacyData()

#### method WorkspaceTests.StatusPreservesLiteralPathsAndRejectsBrokenRecords
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:320
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void StatusPreservesLiteralPathsAndRejectsBrokenRecords()

#### method WorkspaceTests.FilterReusesListsAndRefreshesHiddenFiles
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:398
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FilterReusesListsAndRefreshesHiddenFiles()
- Summary: Checks stable lists, fresh diff text and hidden staged changes after filtering.
- Tags: performance, prestanda, workspace

#### method WorkspaceTests.SplitPreviewPairsAcrossTheLimitAndKeepsLineNumbers
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:439
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void SplitPreviewPairsAcrossTheLimitAndKeepsLineNumbers()
- Summary: Checks deletion runs larger than the preview limit in both modes.
- Tags: performance, prestanda, workspace

#### method WorkspaceTests.ExtraAdditionsAndContextKeepTheirColumnsInBothModes
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:505
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ExtraAdditionsAndContextKeepTheirColumnsInBothModes()

#### method WorkspaceTests.BoundedPreviewsMatchFullGitOutputAcrossLongDeletionAndAdditionRuns
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:455
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BoundedPreviewsMatchFullGitOutputAcrossLongDeletionAndAdditionRuns()
- Summary: Checks long replacements in worktree, index and history previews against full Git output.
- Tags: preview, prestanda, förhandsvisning

#### method WorkspaceTests.UntrackedPreviewCountsTheHunkHeaderAtTheLimit
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:491
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task UntrackedPreviewCountsTheHunkHeaderAtTheLimit(int lines, bool truncated)

#### method WorkspaceTests.StatusRefreshHandlesMatchingChunksNewPathsAndShorterOutput
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:335
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task StatusRefreshHandlesMatchingChunksNewPathsAndShorterOutput()
- Summary: Compares fresh Git output with incremental status reads across additions, deletions and staging.
- Tags: regression, status, uppdatering

#### method WorkspaceTests.IdenticalStatusStillChecksPendingMerge
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:382
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task IdenticalStatusStillChecksPendingMerge()

#### method WorkspaceTests.InvalidStatusStopsGitEvenWhenTheRemainingOutputExceedsThePipe
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:369
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task InvalidStatusStopsGitEvenWhenTheRemainingOutputExceedsThePipe()
- Summary: Checks that a malformed filename aborts a large Git output stream and a later refresh succeeds.
- Tags: git, status, felhantering, test

#### method WorkspaceTests.CommitWarningProtectsTheFirstCommitAndRetainsDraftAfterRejection
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:201
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningProtectsTheFirstCommitAndRetainsDraftAfterRejection()
- Summary: Covers unborn branches, message rules, pre-commit rejection, retained work and retry.
- Tags: test, warning, retry, draft, first commit
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271)

#### method WorkspaceTests.CommitWarningStopsWhenBranchOrStagedContentsChange
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:242
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningStopsWhenBranchOrStagedContentsChange(bool switchBranch)
- Summary: Changes the active branch or restages one path while the commit prompt is open.
- Tags: test, warning, stage, changed index, race
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271)

#### method WorkspaceTests.ExternalCheckoutCannotBypassTheCommitWarning
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:275
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ExternalCheckoutCannotBypassTheCommitWarning()
- Summary: Checks for an external switch to main even when the displayed branch is a feature.
- Tags: test, checkout, warning, stale, main
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271)

## tests/JustAnotherGitGui.Tests/RepositoryTests.cs

### class Sandbox
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:8
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class Sandbox : IDisposable

#### method Sandbox.Init
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:15
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task Init()

#### method Sandbox.Identity
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:21
- Namespace: JustAnotherGitGui.Tests
- Anchor: public static async Task Identity(GitCli git)

#### method Sandbox.Write
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:28
- Namespace: JustAnotherGitGui.Tests
- Anchor: public string Write(string path, string value)

#### method Sandbox.Dispose
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:35
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void Dispose()

### class RepositoryTests
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:43
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class RepositoryTests : IDisposable
- Summary: Verifies local Git changes and remote operations with disposable repositories.
- Tags: Git, regression

#### method RepositoryTests.Dispose
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:48
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void Dispose() => box.Dispose();

#### method RepositoryTests.LiteralNamesAndMixedIndex
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:51
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LiteralNamesAndMixedIndex()

#### method RepositoryTests.BinaryFolderAndSymlink
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:85
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BinaryFolderAndSymlink()

#### method RepositoryTests.SafeDiscardAndClean
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:106
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SafeDiscardAndClean()

#### method RepositoryTests.UndoInitialAndSubsequentCommit
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:234
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task UndoInitialAndSubsequentCommit()

#### method RepositoryTests.RealConflict
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:384
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RealConflict()

#### method RepositoryTests.WorktreeReviewAndMetadata
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:527
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WorktreeReviewAndMetadata()

#### method RepositoryTests.RemoteLifecycleAndTagRollback
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:876
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemoteLifecycleAndTagRollback()

#### method RepositoryTests.InvalidAndCancelled
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:923
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task InvalidAndCancelled()

#### method RepositoryTests.LegacySessionAndPreferences
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:939
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LegacySessionAndPreferences()

#### method RepositoryTests.DiscardRestoresOnlyTheConfirmedLayerAndLiteralPath
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:126
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DiscardRestoresOnlyTheConfirmedLayerAndLiteralPath()

#### method RepositoryTests.RestoreStagedDeletionProtectsReplacementFilesAndDirectories
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:162
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RestoreStagedDeletionProtectsReplacementFilesAndDirectories()

#### method RepositoryTests.DeleteNewFilesRejectsChangedBinaryAndIndex
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:187
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeleteNewFilesRejectsChangedBinaryAndIndex()

#### method RepositoryTests.DiscardDoesNotFollowLinksOrEnterNestedRepositories
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:211
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DiscardDoesNotFollowLinksOrEnterNestedRepositories()

#### method RepositoryTests.BranchCreationAndCheckoutProtectLocalWork
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:555
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BranchCreationAndCheckoutProtectLocalWork()

#### method RepositoryTests.CleanupProtectsActiveUnmergedAndRestoredUpstreams
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:585
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CleanupProtectsActiveUnmergedAndRestoredUpstreams()

#### method RepositoryTests.ReleaseVersions
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:625
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ReleaseVersions(string name, bool valid) => Assert.Equal(valid, Repository.IsVersion(name));

#### method RepositoryTests.TagPublishesOnlyTheRequestedReleaseAndPreservesExistingRefs
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:628
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task TagPublishesOnlyTheRequestedReleaseAndPreservesExistingRefs()

#### method RepositoryTests.CloneFailuresPreserveDestinationAndExistingOrigin
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:659
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CloneFailuresPreserveDestinationAndExistingOrigin()

#### method RepositoryTests.NewBranchDoesNotInheritTheStartingBranchUpstream
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:675
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task NewBranchDoesNotInheritTheStartingBranchUpstream()
- Summary: Checks branch creation and first push with inherited tracking enabled.
- Tags: push, origin, upstream

#### method RepositoryTests.PushRecreatesDeletedBranchWithOrWithoutPruning
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:701
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PushRecreatesDeletedBranchWithOrWithoutPruning(bool prune)
- Summary: Checks remote branch recreation with stale or pruned tracking refs.
- Tags: push, origin, upstream

#### method RepositoryTests.PushTracksNewBranchInSingleBranchClone
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:739
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PushTracksNewBranchInSingleBranchClone()
- Summary: Verifies fetch configuration after accepted and rejected pushes from a narrow clone.
- Tags: push, origin, upstream

#### method RepositoryTests.PushRejectsMissingOriginDetachedHeadAndUnexpectedBranch
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:772
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PushRejectsMissingOriginDetachedHeadAndUnexpectedBranch()
- Summary: Verifies that no remote branches are written when push preconditions fail.
- Tags: push, origin, upstream

#### method RepositoryTests.ConflictPreservesLineEndingsAndRejectsUnsafeInput
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:453
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ConflictPreservesLineEndingsAndRejectsUnsafeInput()

#### method RepositoryTests.ResetRejectsStaleWorkspaceAndMissingRemoteBranch
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:818
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetRejectsStaleWorkspaceAndMissingRemoteBranch()

#### method RepositoryTests.ResetRefusesToOverwriteIgnoredPaths
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:853
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetRefusesToOverwriteIgnoredPaths(string name)

#### method RepositoryTests.ResetCleanupRemovesLinksWithoutFollowingTargets
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:791
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetCleanupRemovesLinksWithoutFollowingTargets()

#### method RepositoryTests.ConflictChoicesKeepCommonLinesInOrderAndDistinguishDeletionFromClear
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:475
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ConflictChoicesKeepCommonLinesInOrderAndDistinguishDeletionFromClear()

#### method RepositoryTests.ConflictSectionEditsUseFileTerminatorsAndProtectExternalChanges
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:512
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ConflictSectionEditsUseFileTerminatorsAndProtectExternalChanges()

#### method RepositoryTests.ConflictStagingCanRetryALockedIndexWithoutOverwritingExternalEdits
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:415
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ConflictStagingCanRetryALockedIndexWithoutOverwritingExternalEdits()

#### method RepositoryTests.MoveCommitPreservesIdentityIndexAndUncommittedWork
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:254
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveCommitPreservesIdentityIndexAndUncommittedWork()
- Summary: Checks exact commit identity, independent upstream state, mixed staging and untracked files.
- Tags: test, move, commit, mixed index, master
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67)

#### method RepositoryTests.MoveRejectsPublishedDetachedAndOutdatedCommits
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:290
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveRejectsPublishedDetachedAndOutdatedCommits()
- Summary: Rejects root commits, remote descendants, detached HEAD and stale branch previews.
- Tags: test, move, remote, guard, detached
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67)

#### method RepositoryTests.MoveRejectsInvalidOrOccupiedBranchesAndMerges
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:315
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveRejectsInvalidOrOccupiedBranchesAndMerges()
- Summary: Checks branch validation, existing names, a pending merge and a merge tip.
- Tags: test, merge, move, branch, conflict
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67)

#### method RepositoryTests.MoveStopsIfCheckoutHookChangesEitherTipOrPublishesTheCommit
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:347
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveStopsIfCheckoutHookChangesEitherTipOrPublishesTheCommit(string changed)
- Summary: Uses real hooks to change the source, target or remote refs during checkout and verifies safe failure.
- Tags: test, hook, race, transaction, move
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67)

#### method RepositoryTests.MoveDoesNotRewindABranchCheckedOutInAnotherWorktree
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:367
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveDoesNotRewindABranchCheckedOutInAnotherWorktree()
- Summary: Checks that a second worktree blocks the move before a new branch is created.
- Tags: test, move, worktree, branch
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67)

## src/JustAnotherGitGui/Views/BranchPicker.cs

### class BranchOption
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:8
- Namespace: JustAnotherGitGui.Views
- Anchor: public sealed record BranchOption(string Name, bool Current);

### class MainWindow
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:10
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Hosts a dark toolbar flyout for branch search, checkout, creation and stale branch cleanup.
- Tags: branch selector, grenbyte, dropdown

### enum BranchPage
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:12
- Namespace: JustAnotherGitGui.Views
- Anchor: private enum BranchPage { Switch, Create, ConfirmCreate, Cleanup, Delete }

#### method MainWindow.BranchesOpened
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:19
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void BranchesOpened(object? sender, EventArgs e) => await ShowBranches(BranchPage.Switch);

#### method MainWindow.BranchesClosed
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:21
- Namespace: JustAnotherGitGui.Views
- Anchor: private void BranchesClosed(object? sender, EventArgs e)

#### method MainWindow.BackToBranches
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:27
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void BackToBranches(object? sender, RoutedEventArgs e) => await ShowBranches(BranchPage.Switch);

#### method MainWindow.NewBranch
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:28
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void NewBranch(object? sender, RoutedEventArgs e) => await ShowBranches(BranchPage.Create);

#### method MainWindow.StaleBranches
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:29
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void StaleBranches(object? sender, RoutedEventArgs e) => await ShowBranches(BranchPage.Cleanup);

#### method MainWindow.ShowBranches
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:31
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task ShowBranches(BranchPage page)
- Calls: Repository.Branches (src/JustAnotherGitGui/Services/Branches.cs:9), Repository.StaleBranches (src/JustAnotherGitGui/Services/Branches.cs:93)

#### method MainWindow.FilterBranches
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:82
- Namespace: JustAnotherGitGui.Views
- Anchor: private void FilterBranches(object? sender, TextChangedEventArgs e)

#### method MainWindow.UpdateBranches
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:89
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateBranches()

#### method MainWindow.BranchKeyDown
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:100
- Namespace: JustAnotherGitGui.Views
- Anchor: private void BranchKeyDown(object? sender, KeyEventArgs e)

#### method MainWindow.ChooseBranch
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:115
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ChooseBranch(object? sender, RoutedEventArgs e)

#### method MainWindow.PickBranch
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:120
- Namespace: JustAnotherGitGui.Views
- Anchor: private void PickBranch(BranchOption option)

#### method MainWindow.ApplyBranch
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:144
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ApplyBranch(object? sender, RoutedEventArgs e)

#### method MainWindow.RunBranchAction
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:160
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void RunBranchAction(string name)
- Calls: Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:13), Repository.DeleteMerged (src/JustAnotherGitGui/Services/Branches.cs:117)

#### method MainWindow.ConfirmBranchAction
- Location: src/JustAnotherGitGui/Views/BranchPicker.cs:132
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ConfirmBranchAction(BranchPage page, string name, string title, string message, string action)

## src/JustAnotherGitGui/Views/RepositoryActions.cs

### class MainWindow
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:7
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Hosts clone, remote sync and repository reset actions.
- Tags: git operations, history, remote, clone

#### method MainWindow.Clone
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:9
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Clone(object? sender, RoutedEventArgs e) => await VM.Run("Clone", async ct =>
- Summary: Prompts for a Git URL and reports cancellation before choosing a destination.
- Tags: clone, URL, klona, welcome
- Calls: MainWindow.Ask (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:341), MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238)
- Called-by: Welcome (src/JustAnotherGitGui/Views/MainWindow.axaml:290), MainWindow.Shortcut (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:153)

#### method MainWindow.CloneInto
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:15
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task CloneInto(string url, CancellationToken token)
- Summary: Confirms the parent and new directory before cloning and opening a repository.
- Tags: clone, destination, github, klona, mapp
- Calls: MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:347)
- Called-by: MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55), WindowTests.WelcomeClonesALocalRepositoryUsingTheKeyboard (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:95)

#### method MainWindow.Auth
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:28
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> Auth(Repository repo) =>

#### method MainWindow.Fetch
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:30
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Fetch(object? sender, RoutedEventArgs e) => await VM.Use("Fetch", async repo => await repo.Fetch(await Auth(repo)));

#### method MainWindow.Push
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:31
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Push(object? sender, RoutedEventArgs e) => await VM.Use("Push", async repo => await repo.Push(await Auth(repo), VM.Branch));
- Summary: Passes the displayed branch to Git to guard against checkout changes before a push.
- Tags: push, origin, upstream
- Calls: Repository.Push (src/JustAnotherGitGui/Services/Branches.cs:145)

#### method MainWindow.Pull
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:32
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Pull(object? sender, RoutedEventArgs e) => await VM.Use("Pull", async repo => await repo.Pull(await Auth(repo)));

#### method MainWindow.ResetRemote
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:34
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void ResetRemote(object? sender, RoutedEventArgs e) => await VM.Use("Reset", async repo =>

#### method MainWindow.Worktrees
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:47
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Worktrees(object? sender, RoutedEventArgs e) => await VM.Run("Worktrees", async ct =>

## src/JustAnotherGitGui/Views/ToolbarMenus.cs

### class RepositoryOption
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:9
- Namespace: JustAnotherGitGui.Views
- Anchor: public sealed record RepositoryOption(Tab Tab, bool Current);
- Summary: Identifies an open checkout and marks the active row in the repository picker.
- Tags: repo, sökväg

### class MainWindow
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:11
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Filters open repositories and presents tag and remote forms in anchored toolbar flyouts.
- Tags: repository picker, repoväljare, trepunktsmeny, taggar, origin

#### method MainWindow.RepositoriesOpened
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:13
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RepositoriesOpened(object? sender, EventArgs e)

#### method MainWindow.FilterRepositories
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:20
- Namespace: JustAnotherGitGui.Views
- Anchor: private void FilterRepositories(object? sender, TextChangedEventArgs e) => UpdateRepositories();

#### method MainWindow.UpdateRepositories
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:22
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateRepositories()

#### method MainWindow.RepositoryKeyDown
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:33
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RepositoryKeyDown(object? sender, KeyEventArgs e)

#### method MainWindow.ChooseRepo
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:47
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ChooseRepo(object? sender, RoutedEventArgs e)
- Tags: repo
- Calls: MainWindow.PickRepository

#### method MainWindow.PickRepository
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:52
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void PickRepository(RepositoryOption option)
- Summary: Dismisses the picker before switching tabs.
- Tags: byt repo
- Calls: MainViewModel.SwitchTo

### enum ToolbarAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:58
- Namespace: JustAnotherGitGui.Views
- Anchor: private enum ToolbarAction { Tag, Origin }

#### method MainWindow.TagRelease
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:61
- Namespace: JustAnotherGitGui.Views
- Anchor: private void TagRelease(object? sender, RoutedEventArgs e)
- Tags: release, tagg
- Calls: MainWindow.ShowAction

#### method MainWindow.AddOrigin
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:70
- Namespace: JustAnotherGitGui.Views
- Anchor: private void AddOrigin(object? sender, RoutedEventArgs e)
- Tags: remote
- Calls: MainWindow.ShowAction

#### method MainWindow.ShowAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:77
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ShowAction(ToolbarAction selected, string title, string placeholder, string hint, bool available)

#### method MainWindow.ValidateAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:93
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ValidateAction(object? sender, TextChangedEventArgs e)
- Tags: version
- Calls: Repository.IsVersion

#### method MainWindow.MoreKeyDown
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:100
- Namespace: JustAnotherGitGui.Views
- Anchor: private void MoreKeyDown(object? sender, KeyEventArgs e)

#### method MainWindow.BackToActions
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:107
- Namespace: JustAnotherGitGui.Views
- Anchor: private void BackToActions(object? sender, RoutedEventArgs e)

#### method MainWindow.MoreClosed
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:113
- Namespace: JustAnotherGitGui.Views
- Anchor: private void MoreClosed(object? sender, EventArgs e)

#### method MainWindow.RunAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:120
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void RunAction(object? sender, RoutedEventArgs e)
- Summary: Applies a confirmed release tag or adds origin through the active repository.
- Tags: tagg, origin
- Calls: MainViewModel.Use, Repository.Tag, Repository.AddOrigin, MainWindow.Auth

## src/JustAnotherGitGui/Views/DemoHistory.axaml.cs

## src/JustAnotherGitGui/Views/HistoryView.axaml.cs

### class HistoryView
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:10
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class HistoryView : UserControl
- Summary: Synchronizes commit graph selection and read-only file rows with historical diff previews.
- Tags: historik, graf, diff, file tree, trädvy, ändrade filer

#### method HistoryView.HistoryView
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:12
- Namespace: JustAnotherGitGui.Views
- Anchor: public HistoryView()

### class CommitGraph
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:51
- Namespace: JustAnotherGitGui.Views
- Anchor: public sealed class CommitGraph : Control
- Summary: Draws colored branches and merge nodes from the row's incoming and outgoing tracks.
- Tags: grenlinjer, historik, graph, merge

#### method CommitGraph.OnDataContextChanged
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:57
- Namespace: JustAnotherGitGui.Views
- Anchor: protected override void OnDataContextChanged(EventArgs e)

#### method CommitGraph.Render
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:63
- Namespace: JustAnotherGitGui.Views
- Anchor: public override void Render(DrawingContext context)

#### method HistoryView.ModelChanged
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:39
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ModelChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)

#### method HistoryView.ResetFolders
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:45
- Namespace: JustAnotherGitGui.Views
- Anchor: public void ResetFolders() => FileRows.ResetTree();

#### method HistoryView.UpdateFiles
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:46
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateFiles() => FileRows.Update(model?.Files ?? [], model?.TreeView == true, model?.SelectedFile);

#### method HistoryView.ExpandFiles
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:47
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ExpandFiles(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => FileRows.ExpandAll(true);

#### method HistoryView.CollapseFiles
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:48
- Namespace: JustAnotherGitGui.Views
- Anchor: private void CollapseFiles(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => FileRows.ExpandAll(false);

## src/JustAnotherGitGui/Services/History.cs

### interface IHistorySource
- Location: src/JustAnotherGitGui/Services/History.cs:5
- Namespace: JustAnotherGitGui.Services
- Anchor: public interface IHistorySource
- Summary: Supplies graph pages, file changes and patches to the shared history panel.
- Tags: history, historik

#### method IHistorySource.History
- Location: src/JustAnotherGitGui/Services/History.cs:7
- Namespace: JustAnotherGitGui.Services
- Anchor: Task<GraphCommit[]> History(int skip, int count);

#### method IHistorySource.CommitFiles
- Location: src/JustAnotherGitGui/Services/History.cs:8
- Namespace: JustAnotherGitGui.Services
- Anchor: Task<Change[]> CommitFiles(string id);

#### method IHistorySource.ShowCommit
- Location: src/JustAnotherGitGui/Services/History.cs:9
- Namespace: JustAnotherGitGui.Services
- Anchor: Task<string> ShowCommit(string id, string file, bool preview = false);
- Called-by: HistoryViewModel.LoadPatch (src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:155)

### class Repository
- Location: src/JustAnotherGitGui/Services/History.cs:12
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository : IHistorySource
- Summary: Reads topological log pages and first-parent diffs from local Git.
- Tags: history, historik, graf

#### method Repository.History
- Location: src/JustAnotherGitGui/Services/History.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<GraphCommit[]> History(int skip = 0, int count = 100)
- Summary: Reads NUL-delimited commits across refs with full hash, parents and decorations.
- Tags: history, historik, graf
- Calls: GitCli.Run, Repository.ParseRef

#### method Repository.ParseRef
- Location: src/JustAnotherGitGui/Services/History.cs:34
- Namespace: JustAnotherGitGui.Services
- Anchor: private static HistoryRef ParseRef(string value)

#### method Repository.CommitFiles
- Location: src/JustAnotherGitGui/Services/History.cs:46
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Change[]> CommitFiles(string id)
- Summary: Lists literal paths and statuses changed by a commit compared with its first parent.
- Tags: filer, merge
- Calls: GitCli.Run

#### method Repository.ShowCommit
- Location: src/JustAnotherGitGui/Services/History.cs:62
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task<string> ShowCommit(string id, string file, bool preview = false) =>
- Summary: Reads the full or preview patch for a single literal path in a historical commit.
- Tags: diff, historik, history, commit
- Calls: GitCli.Run, GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:14), PatchRow.ReadPreview (src/JustAnotherGitGui/Models/Patch.cs:10), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:69)

## src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs

### class DemoHistorySource
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:6
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: internal sealed class DemoHistorySource(IList<DemoCommit> history) : IHistorySource
- Summary: Projects in-memory example commits into the same graph as live Git history.
- Tags: demo, historik

#### method DemoHistorySource.History
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:8
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task<GraphCommit[]> History(int skip, int count) =>

#### method DemoHistorySource.CommitFiles
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:28
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task<Change[]> CommitFiles(string id) =>

#### method DemoHistorySource.ShowCommit
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:31
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task<string> ShowCommit(string id, string file, bool preview = false) =>

## src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs

### class HistoryViewModel
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:9
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed partial class HistoryViewModel : ObservableObject
- Summary: Loads commit pages and the selected historical patch while sharing the workspace view mode.
- Tags: graf, historik, diff, file tree, trädvy, ändrade filer

#### method HistoryViewModel.Show
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:34
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Show(Func<CancellationToken, IHistorySource> createSource, string? hash = null)

#### method HistoryViewModel.Close
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:41
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Close()

#### method HistoryViewModel.Refresh
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:54
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Refresh()

#### method HistoryViewModel.More
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:59
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public Task More() => Load(true, null);

#### method HistoryViewModel.Load
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:61
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task Load(bool append, string? target, bool findCommit = false)
- Summary: Checks overlapping page boundaries and locates commits selected in Recent commits.
- Tags: historik, paginering
- Calls: IHistorySource.History, HistoryGraph.Add

#### method HistoryViewModel.OnSelectedCommitChanged
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:113
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSelectedCommitChanged(GraphRow? value)

#### method HistoryViewModel.LoadFiles
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:127
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task LoadFiles(string hash, string? path)
- Tags: filval
- Calls: IHistorySource.CommitFiles

#### method HistoryViewModel.OnSelectedFileChanged
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:145
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSelectedFileChanged(Change? value)

#### method HistoryViewModel.LoadPatch
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:155
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task LoadPatch(string hash, string path)
- Summary: Reads a limited patch for the selected historical file with cancellation.
- Tags: diff, historik, förhandsvisning
- Calls: IHistorySource.ShowCommit, HistoryViewModel.Render, IHistorySource.ShowCommit (src/JustAnotherGitGui/Services/History.cs:9)

#### method HistoryViewModel.ToggleMode
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:172
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleMode() => Split = !Split;

#### method HistoryViewModel.OnSplitChanged
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:173
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSplitChanged(bool value) { if (patch.Length > 0) Render(); }

#### method HistoryViewModel.Render
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:175
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void Render()
- Tags: diff
- Calls: PatchRow.Preview

## src/JustAnotherGitGui/Models/HistoryGraph.cs

### enum RefKind
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:3
- Namespace: JustAnotherGitGui.Models
- Anchor: public enum RefKind { Branch, Remote, Tag }

### class HistoryRef
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:4
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record HistoryRef(string Name, RefKind Kind)

### class GraphCommit
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:11
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record GraphCommit(CommitInfo Info, string[] Parents, HistoryRef[] Refs)
- Summary: Pairs commit metadata with parent hashes and branch, remote or tag labels.
- Tags: ref, tagg, branch

### class GraphEdge
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:19
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record GraphEdge(int From, int To, int Color, bool StartsAtNode);

### class GraphRow
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:20
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record GraphRow(GraphCommit Commit, int Lane, int Color, bool Incoming, int TopWidth, int BottomWidth, GraphEdge[] Edges)

### class HistoryGraph
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:27
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class HistoryGraph
- Summary: Allocates tracks by parent hash and carries pending ancestors into subsequent pages.
- Tags: graf, historik, grenar, lanes

### class Track
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:29
- Namespace: JustAnotherGitGui.Models
- Anchor: private sealed record Track(string Hash, int Color);

#### method HistoryGraph.FreeColor
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:32
- Namespace: JustAnotherGitGui.Models
- Anchor: private int FreeColor()

#### method HistoryGraph.Add
- Location: src/JustAnotherGitGui/Models/HistoryGraph.cs:39
- Namespace: JustAnotherGitGui.Models
- Anchor: public GraphRow Add(GraphCommit commit)
- Summary: Links the current commit to its parents and continues other tracks.
- Tags: föräldrar, merge
- Calls: HistoryGraph.FreeColor

## tests/JustAnotherGitGui.Tests/HistoryTests.cs

### class HistoryTests
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:8
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class HistoryTests
- Summary: Checks merge parents, refs, literal paths, paging and moving page boundaries with temporary Git repositories.
- Tags: graf, historik, tests

#### method HistoryTests.MergeListsRefsAndComparesWithFirstParent
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:11
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeListsRefsAndComparesWithFirstParent()

#### method HistoryTests.GraphPagesKeepTracksAndRejectMovingBoundaries
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:71
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task GraphPagesKeepTracksAndRejectMovingBoundaries()

#### method HistoryTests.WaitUntil
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:104
- Namespace: JustAnotherGitGui.Tests
- Anchor: internal static async Task WaitUntil(Func<bool> ready)

## src/JustAnotherGitGui/Models/Preferences.cs

### class Preferences
- Location: src/JustAnotherGitGui/Models/Preferences.cs:5
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record Preferences
- Summary: Stores file view mode, refresh, commit warnings and message rules.
- Tags: focus, settings, preferences, warn, main, master, commit, varning, inställningar, file tree, trädvy, ändrade filer

### class Session
- Location: src/JustAnotherGitGui/Models/Preferences.cs:15
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record Session(string[] OpenRepos, string? ActiveRepo)
- Summary: Reopens repositories and stores the opt-in flag for GitHub keyring restore without credentials.
- Tags: restart, omstart, remember_github

### class WorktreeInfo
- Location: src/JustAnotherGitGui/Models/Preferences.cs:21
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class WorktreeInfo

### class Metadata
- Location: src/JustAnotherGitGui/Models/Preferences.cs:32
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class Metadata

## src/JustAnotherGitGui/Services/Storage.cs

### class Storage
- Location: src/JustAnotherGitGui/Services/Storage.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class Storage(string folder)
- Summary: Reads legacy settings and writes session state in the .NET configuration directory.
- Tags: settings, migration

#### method Storage.Default
- Location: src/JustAnotherGitGui/Services/Storage.cs:16
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Storage Default()

#### method Storage.Read
- Location: src/JustAnotherGitGui/Services/Storage.cs:25
- Namespace: JustAnotherGitGui.Services
- Anchor: public T Read<T>(string name, T fallback)

#### method Storage.Write
- Location: src/JustAnotherGitGui/Services/Storage.cs:51
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Write<T>(string name, T value)

#### method Storage.Info
- Location: src/JustAnotherGitGui/Services/Storage.cs:64
- Namespace: JustAnotherGitGui.Services
- Anchor: public WorktreeInfo Info(string root, string key) =>

#### method Storage.SaveInfo
- Location: src/JustAnotherGitGui/Services/Storage.cs:67
- Namespace: JustAnotherGitGui.Services
- Anchor: public void SaveInfo(string root, string key, WorktreeInfo? info)

### class StorageJson
- Location: src/JustAnotherGitGui/Services/Storage.cs:12
- Namespace: JustAnotherGitGui.Services
- Anchor: internal partial class StorageJson : JsonSerializerContext;
- Summary: Generates JSON metadata for settings, session and worktree data with the original snake case names.
- Tags: native aot, inställningar, session

## src/JustAnotherGitGui/Views/GitHubActions.cs

### class MainWindow
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:9
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Hosts GitHub actions and publishes local folders to a new GitHub repository.
- Tags: push, origin, upstream

#### method MainWindow.Browse
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:13
- Namespace: JustAnotherGitGui.Views
- Anchor: private static void Browse(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

#### method MainWindow.PullRequest
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:15
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void PullRequest(object? sender, RoutedEventArgs e) => await VM.Run("Pull request", async ct =>

#### method MainWindow.GitHubMenu
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:55
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void GitHubMenu(object? sender, RoutedEventArgs e) => await VM.Run("GitHub", async ct =>
- Summary: Offers device or saved sign-in, session persistence, cloning, publishing and sign-out.
- Tags: GitHub, account, menu, startsida, clone, logga in, dialog, inloggning, remember sign-in, utloggning
- Calls: MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238), MainWindow.Choose (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:354), MainWindow.GitHubChoices (src/JustAnotherGitGui/Views/GitHubActions.cs:36), MainWindow.DeviceSignIn (src/JustAnotherGitGui/Views/GitHubActions.cs:21), MainViewModel.LoadSignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:402), MainViewModel.SignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:409), MainViewModel.SignOut (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:426)
- Called-by: Welcome (src/JustAnotherGitGui/Views/MainWindow.axaml:290)

#### method MainWindow.Publish
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:93
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task Publish(string folder, Account user, CancellationToken ct)
- Summary: Adds the new GitHub URL as origin and publishes the local branch.
- Tags: push, origin, upstream
- Calls: Repository.Push (src/JustAnotherGitGui/Services/Branches.cs:145)

#### method MainWindow.DeviceSignIn
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:21
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<Account> DeviceSignIn(CancellationToken ct)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55)

#### method MainWindow.GitHubChoices
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:36
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> GitHubChoices(string title, string heading, params string[] actions)
- Summary: Shows direct account actions with up and down keyboard navigation.
- Tags: GitHub, dialog, piltangenter
- Calls: MainWindow.ActionDialog (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:379)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55)

## src/JustAnotherGitGui/Services/Conflict.cs

### class ConflictLine
- Location: src/JustAnotherGitGui/Services/Conflict.cs:9
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record ConflictLine(string Text, ConflictSide Side)

### class Conflict
- Location: src/JustAnotherGitGui/Services/Conflict.cs:101
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class Conflict
- Summary: Parses Git conflicts and diff3 markers, preserves file formatting and checks the file and index before staging a resolution.
- Tags: merge, conflict, diff3, conflict markers, konfliktlösning, konfliktmarkörer, radval

#### method Conflict.Conflict
- Location: src/JustAnotherGitGui/Services/Conflict.cs:129
- Namespace: JustAnotherGitGui.Services
- Anchor: public Conflict(string path)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method Conflict.Unsupported
- Location: src/JustAnotherGitGui/Services/Conflict.cs:175
- Namespace: JustAnotherGitGui.Services
- Anchor: private static InvalidDataException Unsupported() =>

#### method Conflict.ManualResult
- Location: src/JustAnotherGitGui/Services/Conflict.cs:178
- Namespace: JustAnotherGitGui.Services
- Anchor: public string ManualResult(string text)
- Called-by: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:142)

#### method Conflict.IsResolvedText
- Location: src/JustAnotherGitGui/Services/Conflict.cs:184
- Namespace: JustAnotherGitGui.Services
- Anchor: public static bool IsResolvedText(string text) =>
- Summary: Rejects NUL bytes and remaining conflict markers, including markers without branch labels.
- Tags: säkerhet, konfliktmarkörer, markers
- Called-by: Conflict.Save (src/JustAnotherGitGui/Services/Conflict.cs:194)

#### method Conflict.Read
- Location: src/JustAnotherGitGui/Services/Conflict.cs:187
- Namespace: JustAnotherGitGui.Services
- Anchor: private string Read()
- Called-by: Conflict.Save (src/JustAnotherGitGui/Services/Conflict.cs:194)

#### method Conflict.Save
- Location: src/JustAnotherGitGui/Services/Conflict.cs:194
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Save(string result)
- Calls: Conflict.Read (src/JustAnotherGitGui/Services/Conflict.cs:187), Conflict.IsResolvedText (src/JustAnotherGitGui/Services/Conflict.cs:184)
- Called-by: Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:210)

### class Repository
- Location: src/JustAnotherGitGui/Services/Conflict.cs:230
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository

#### method Repository.ConflictStages
- Location: src/JustAnotherGitGui/Services/Conflict.cs:232
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> ConflictStages(string path)
- Called-by: Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:210), MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

### enum ConflictSide
- Location: src/JustAnotherGitGui/Services/Conflict.cs:7
- Namespace: JustAnotherGitGui.Services
- Anchor: public enum ConflictSide { Current = 1, Incoming = 2, Both = Current | Incoming }

### class ConflictSection
- Location: src/JustAnotherGitGui/Services/Conflict.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class ConflictSection(string before, List<string> current, List<string> incoming, string newline)
- Summary: Aligns shared lines and composes one region from selected lines, an ordered combination or a manual replacement.
- Tags: merge choices, incoming, current, gemensamma rader
- Calls: ConflictSection.Align (src/JustAnotherGitGui/Services/Conflict.cs:70)

#### method ConflictSection.Clear
- Location: src/JustAnotherGitGui/Services/Conflict.cs:46
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Clear()

#### method ConflictSection.Take
- Location: src/JustAnotherGitGui/Services/Conflict.cs:53
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Take(ConflictSide side, bool incomingFirst = false)
- Called-by: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:142)

#### method ConflictSection.Replace
- Location: src/JustAnotherGitGui/Services/Conflict.cs:61
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Replace(string text)
- Called-by: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:142)

#### method ConflictSection.Align
- Location: src/JustAnotherGitGui/Services/Conflict.cs:70
- Namespace: JustAnotherGitGui.Services
- Anchor: private static IEnumerable<ConflictLine> Align(List<string> left, List<string> right)
- Called-by: ConflictSection (src/JustAnotherGitGui/Services/Conflict.cs:14)

#### method ConflictSection.IncomingFirst
- Location: src/JustAnotherGitGui/Services/Conflict.cs:29
- Namespace: JustAnotherGitGui.Services
- Anchor: private IEnumerable<ConflictLine> IncomingFirst()
- Called-by: ConflictSection.Ordered (src/JustAnotherGitGui/Services/Conflict.cs:27)

#### method Conflict.SaveAndStage
- Location: src/JustAnotherGitGui/Services/Conflict.cs:210
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task SaveAndStage(Repository repository, string stages, string result)
- Calls: Repository.ConflictStages (src/JustAnotherGitGui/Services/Conflict.cs:232), Conflict.Save (src/JustAnotherGitGui/Services/Conflict.cs:194), Repository.Stage, Repository.Stage (src/JustAnotherGitGui/Services/Repository.cs:72)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method ConflictSection.TextFor
- Location: src/JustAnotherGitGui/Services/Conflict.cs:24
- Namespace: JustAnotherGitGui.Services
- Anchor: internal string TextFor(ConflictSide side, bool incomingFirst) =>
- Summary: Composes either side or both in click order without modifying the staged resolution.
- Tags: incoming, current, kombinera
- Calls: ConflictSection.Ordered (src/JustAnotherGitGui/Services/Conflict.cs:27)
- Called-by: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44)

#### method ConflictSection.Ordered
- Location: src/JustAnotherGitGui/Services/Conflict.cs:27
- Namespace: JustAnotherGitGui.Services
- Anchor: private IEnumerable<ConflictLine> Ordered(bool incomingFirst) => incomingFirst ? IncomingFirst() : Lines;
- Calls: ConflictSection.IncomingFirst (src/JustAnotherGitGui/Services/Conflict.cs:29)
- Called-by: ConflictSection.TextFor (src/JustAnotherGitGui/Services/Conflict.cs:24)

## src/JustAnotherGitGui/Views/ConflictEditor.cs

### class MainWindow
- Location: src/JustAnotherGitGui/Views/ConflictEditor.cs:8
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Keeps per-file merge drafts, stages one resolution and opens the next conflict only after a successful refresh.
- Tags: merge editor, conflict resolution, konfliktvy, konflikthantering, spara, save and next, file progress, konfliktfiler, nästa fil
- Extends: Window, Window (external)

#### method MainWindow.Resolve
- Location: src/JustAnotherGitGui/Views/ConflictEditor.cs:12
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Resolve(object? sender, RoutedEventArgs e)
- Calls: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method MainWindow.EditConflict
- Location: src/JustAnotherGitGui/Views/ConflictEditor.cs:41
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task EditConflict(Change file, int filesSaved = 0)
- Summary: Opens a draft and saves against the original index. A successful save can advance to another conflicted file.
- Tags: stage, next file, konfliktlösning, spara
- Calls: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238), MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:265), Repository.ConflictStages (src/JustAnotherGitGui/Services/Conflict.cs:232), Conflict.Conflict (src/JustAnotherGitGui/Services/Conflict.cs:129), MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40), MergeEditor.PrepareSave (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:24), Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:210), MainWindow.ShowConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:17), MainViewModel.Report (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:230)
- Called-by: MainWindow.Resolve (src/JustAnotherGitGui/Views/ConflictEditor.cs:12)

#### method MainWindow.ShowConflict
- Location: src/JustAnotherGitGui/Views/ConflictEditor.cs:17
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ShowConflict(bool refreshed = false)
- Summary: Counts all conflicts independently of the workspace filter and restores the active draft.
- Tags: file counter, filter, filräknare
- Calls: MergeEditor.SetFileProgress (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:26)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

## src/JustAnotherGitGui/Services/AccountStore.cs

### class AccountStore
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:15
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class AccountStore : IAccountStore
- Summary: Keeps the .NET GitHub sign-in separate from legacy credentials using the Linux keyring or Windows Credential Manager.
- Tags: GitHub, keyring, secret-tool, credential manager, inloggning, nyckelring

#### method AccountStore.Load
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:19
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Account?> Load(CancellationToken ct = default)
- Summary: Reads and validates the .NET credential, distinguishing missing entries from keyring errors.
- Tags: restore, saved sign-in
- Calls: AccountStore.ReadCredential (src/JustAnotherGitGui/Services/AccountStore.cs:76), LinuxKeyring.Load (src/JustAnotherGitGui/Services/LinuxKeyring.cs:12)

#### method AccountStore.Save
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:34
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Save(Account account, CancellationToken ct = default)
- Calls: AccountStore.WriteCredential (src/JustAnotherGitGui/Services/AccountStore.cs:91), LinuxKeyring.Save (src/JustAnotherGitGui/Services/LinuxKeyring.cs:22)

#### method AccountStore.Delete
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:42
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Delete(CancellationToken ct = default) => OperatingSystem.IsWindows()
- Calls: LinuxKeyring.Delete (src/JustAnotherGitGui/Services/LinuxKeyring.cs:31), AccountStore.DeleteCredential (src/JustAnotherGitGui/Services/AccountStore.cs:70)

### struct Credential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:47
- Namespace: JustAnotherGitGui.Services
- Anchor: private struct Credential

#### method AccountStore.CredWriteW
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:63
- Namespace: JustAnotherGitGui.Services
- Anchor: private static extern bool CredWriteW(ref Credential credential, uint flags);

#### method AccountStore.CredReadW
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:65
- Namespace: JustAnotherGitGui.Services
- Anchor: private static extern bool CredReadW(string target, uint type, uint flags, out IntPtr credential);

#### method AccountStore.CredDeleteW
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:67
- Namespace: JustAnotherGitGui.Services
- Anchor: private static extern bool CredDeleteW(string target, uint type, uint flags);
- Called-by: AccountStore.DeleteCredential (src/JustAnotherGitGui/Services/AccountStore.cs:70)

#### method AccountStore.CredFree
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:68
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport("advapi32.dll")] private static extern void CredFree(IntPtr buffer);

#### method AccountStore.ReadCredential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:76
- Namespace: JustAnotherGitGui.Services
- Anchor: private static string? ReadCredential()
- Called-by: AccountStore.Load (src/JustAnotherGitGui/Services/AccountStore.cs:19)

#### method AccountStore.WriteCredential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:91
- Namespace: JustAnotherGitGui.Services
- Anchor: private static void WriteCredential(string json)
- Called-by: AccountStore.Save (src/JustAnotherGitGui/Services/AccountStore.cs:34)

### interface IAccountStore
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:7
- Namespace: JustAnotherGitGui.Services
- Anchor: public interface IAccountStore
- Summary: Isolates OS credential operations so tests can model a locked or missing keyring.
- Tags: GitHub login, nyckelring

#### method IAccountStore.Load
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:9
- Namespace: JustAnotherGitGui.Services
- Anchor: Task<Account?> Load(CancellationToken ct);
- Called-by: MainViewModel.LoadSignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:402)

#### method IAccountStore.Save
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: Task Save(Account account, CancellationToken ct);
- Called-by: MainViewModel.SignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:409)

#### method IAccountStore.Delete
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:11
- Namespace: JustAnotherGitGui.Services
- Anchor: Task Delete(CancellationToken ct);
- Called-by: MainViewModel.SignOut (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:426)

#### method AccountStore.DeleteCredential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:70
- Namespace: JustAnotherGitGui.Services
- Anchor: private static void DeleteCredential()
- Calls: AccountStore.CredDeleteW (src/JustAnotherGitGui/Services/AccountStore.cs:67)
- Called-by: AccountStore.Delete (src/JustAnotherGitGui/Services/AccountStore.cs:42)

## tests/JustAnotherGitGui.Tests/GitHubTests.cs

### class GitHubTests
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:8
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class GitHubTests
- Summary: Tests device authorization, cancellation, private repository access and pull request links with simulated HTTP and local Git remotes.
- Tags: GitHub, OAuth, device flow, pull request, inloggning, enhetskod, privata repon

### class Mock
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:10
- Namespace: JustAnotherGitGui.Tests
- Anchor: internal sealed class Mock(params string[] replies) : HttpMessageHandler
- Summary: Supplies controlled GitHub HTTP responses without contacting a live account.
- Extends: HttpMessageHandler

#### method Mock.SendAsync
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:15
- Namespace: JustAnotherGitGui.Tests
- Anchor: protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)

#### method GitHubTests.DeviceAndPullRequests
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:44
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceAndPullRequests()
- Calls: GitHub.SignIn, GitHub.PullRequest

#### method GitHubTests.DeviceDenial
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:105
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceDenial()
- Calls: GitHub.SignIn

#### method GitHubTests.DevicePollingStopsOnCancellation
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:152
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DevicePollingStopsOnCancellation()
- Calls: GitHub.SignIn

#### method GitHubTests.PrivateListingAndSyncKeepCredentialsOutOfRepositoryConfig
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:61
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PrivateListingAndSyncKeepCredentialsOutOfRepositoryConfig()
- Calls: GitHub.Repos, Repository.Clone, Repository.Push, Repository.Fetch, Repository.Pull

#### method GitHubTests.DeviceErrorsDoNotPromptOrDiscloseResponse
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:127
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceErrorsDoNotPromptOrDiscloseResponse(string response, string expected)

#### method GitHubTests.DevicePollingStopsBeforeExpiredRequest
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:142
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DevicePollingStopsBeforeExpiredRequest(string response)

#### method GitHubTests.RejectedAccountSuggestsReconnectingWithoutDisclosingResponse
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:112
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RejectedAccountSuggestsReconnectingWithoutDisclosingResponse()

## src/JustAnotherGitGui/Services/Reset.cs

### class Repository
- Location: src/JustAnotherGitGui/Services/Reset.cs:5
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository
- Summary: Previews the fetched origin branch and rechecks the target and local changes before a hard reset and optional untracked cleanup.
- Tags: reset, origin, hard reset, untracked, återställning, ospårade filer

### class ResetPreview
- Location: src/JustAnotherGitGui/Services/Reset.cs:7
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record ResetPreview(string Branch, string Target, int LocalCommits, int TrackedFiles,

#### method Repository.PrepareReset
- Location: src/JustAnotherGitGui/Services/Reset.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<ResetPreview> PrepareReset(string branch, string? auth = null)
- Calls: Repository.Status, Repository.HasOrigin, Repository.ReviewChanges, Repository.UntrackedFiles (src/JustAnotherGitGui/Services/Reset.cs:32)

#### method Repository.UntrackedFiles
- Location: src/JustAnotherGitGui/Services/Reset.cs:32
- Namespace: JustAnotherGitGui.Services
- Anchor: private static IEnumerable<string> UntrackedFiles(Snapshot state) =>
- Called-by: Repository.PrepareReset (src/JustAnotherGitGui/Services/Reset.cs:10), Repository.ResetToRemote (src/JustAnotherGitGui/Services/Reset.cs:35)

#### method Repository.ResetToRemote
- Location: src/JustAnotherGitGui/Services/Reset.cs:35
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task ResetToRemote(ResetPreview preview, bool clean)
- Calls: Repository.CheckedPath, Repository.VerifyChanges, Repository.UntrackedFiles (src/JustAnotherGitGui/Services/Reset.cs:32)

## src/JustAnotherGitGui/Views/MergeEditor.axaml.cs

### class MergeEditor
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:13
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MergeEditor : UserControl
- Summary: Shows Incoming and Current beside one another with a sticky checkbox per block and a directly editable Result below.
- Tags: block, checkbox, kryssruta, resultat, konfliktlösning, undo
- Extends: UserControl (external)

#### method MergeEditor.MergeEditor
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42
- Namespace: JustAnotherGitGui.Views
- Anchor: public MergeEditor(string path, Conflict conflict) : this()
- Calls: MergeDraft.MergeDraft (src/JustAnotherGitGui/Views/MergeDraft.cs:26), MergeEditor.SetFileProgress (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:26), SourceSide.Build (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52), MergeEditor.Configure (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:103), MergeEditor.SyncSources (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:129), MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190), MergeEditor.Refresh (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:201)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method MergeEditor.Navigate
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Navigate(int index, bool scrollSources = true)
- Calls: MergeEditor.Refresh (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:201), MergeEditor.ScrollSources (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:171), MergeEditor.ScrollResult (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:180), MergeEditor.RevealBlock (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:160), MergeEditor.MatchLargeBlock (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:144)
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40), MergeEditor.PreviousConflict (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:305), MergeEditor.NextConflict (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:306), MergeEditor.NextUnresolved (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:307), SourceSide.Build (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52)

#### method MergeEditor.PreviousConflict
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:305
- Namespace: JustAnotherGitGui.Views
- Anchor: private void PreviousConflict(object? sender, RoutedEventArgs e) => Navigate((active + draft.Spans.Count - 1) % draft.Spans.Count);
- Calls: MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190)

#### method MergeEditor.NextConflict
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:306
- Namespace: JustAnotherGitGui.Views
- Anchor: private void NextConflict(object? sender, RoutedEventArgs e) => Navigate((active + 1) % draft.Spans.Count);
- Calls: MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190)

#### method MergeEditor.Cancel
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:300
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Cancel(object? sender, RoutedEventArgs e) => Cancelled?.Invoke(this, EventArgs.Empty);

#### method MergeEditor.Save
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:301
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Save(object? sender, RoutedEventArgs e)

#### method MergeEditor.Omit
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:291
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Omit(object? sender, RoutedEventArgs e) => Choose(active, 0, true);
- Calls: MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeEditor.ClearSelection
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:292
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ClearSelection(object? sender, RoutedEventArgs e) => Choose(active, 0);
- Calls: MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeEditor.SyncSources
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:129
- Namespace: JustAnotherGitGui.Views
- Anchor: private void SyncSources(SourceSide source)
- Calls: SourceSide.Marks (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:110), MergeEditor.Scroll (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:123), MergeEditor.MatchLargeBlock (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:144)
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40)

#### method MergeEditor.NextUnresolved
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:307
- Namespace: JustAnotherGitGui.Views
- Anchor: private void NextUnresolved(object? sender, RoutedEventArgs e)
- Calls: MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190)

#### method MergeEditor.PrepareSave
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:24
- Namespace: JustAnotherGitGui.Views
- Anchor: internal string PrepareSave() => draft.PrepareSave();
- Calls: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:142)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method MergeEditor.SetFileProgress
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:26
- Namespace: JustAnotherGitGui.Views
- Anchor: internal void SetFileProgress(int remaining, string? nextPath)
- Summary: Shows the file counter and switches the primary action between Save & Next and Save and stage.
- Tags: filnummer, nästa fil, save and next
- Called-by: MainWindow.ShowConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:17), MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40)

#### method MergeEditor.Configure
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:103
- Namespace: JustAnotherGitGui.Views
- Anchor: private static void Configure(TextEditor editor)
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40), SourceSide.Build (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52)

#### method MergeEditor.Scroll
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:123
- Namespace: JustAnotherGitGui.Views
- Anchor: private static void Scroll(TextEditor editor, double y, bool home = false)
- Called-by: MergeEditor.SyncSources (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:129)

#### method MergeEditor.MatchLargeBlock
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:144
- Namespace: JustAnotherGitGui.Views
- Anchor: private void MatchLargeBlock(SourceSide source)
- Called-by: MergeEditor.SyncSources (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:129), MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190), MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeEditor.RevealBlock
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:160
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RevealBlock()
- Called-by: MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190), MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeEditor.ScrollSources
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:171
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ScrollSources()
- Called-by: MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190)

#### method MergeEditor.ScrollResult
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:180
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ScrollResult()
- Called-by: MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190), MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeEditor.Refresh
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:201
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Refresh()
- Summary: Shows unresolved blocks, pending replacements and the Save and Undo button states.
- Tags: olöst, bekräfta, knappar
- Calls: SourceSide.Marks (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:110), MergeEditor.UndoState (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:256)
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40), MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190), MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeEditor.UndoState
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:256
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UndoState()
- Called-by: MergeEditor.Refresh (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:201)

#### method MergeEditor.Choose
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Choose(int index, ConflictSide pick, bool omit = false, bool replace = false)
- Summary: Applies a block choice after protecting manual edits from accidental replacement.
- Tags: manual edit, blockval, byta sida
- Calls: MergeDraft.Choose (src/JustAnotherGitGui/Views/MergeDraft.cs:53), MergeEditor.RevealBlock (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:160), MergeEditor.Refresh (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:201), MergeEditor.ScrollResult (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:180), MergeEditor.MatchLargeBlock (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:144)
- Called-by: MergeEditor.Omit (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:291), MergeEditor.ClearSelection (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:292), MergeEditor.ReplaceEdit (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:294), SourceSide.BlockCheck (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:152)

#### method MergeEditor.KeepEdit
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:293
- Namespace: JustAnotherGitGui.Views
- Anchor: private void KeepEdit(object? sender, RoutedEventArgs e) { pending = null; Refresh(); }

#### method MergeEditor.ReplaceEdit
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:294
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ReplaceEdit(object? sender, RoutedEventArgs e)
- Calls: MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeEditor.UndoEdit
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:298
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UndoEdit(object? sender, RoutedEventArgs e) { Output.Undo(); Refresh(); }

#### method MergeEditor.RedoEdit
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:299
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RedoEdit(object? sender, RoutedEventArgs e) { Output.Redo(); Refresh(); }

## src/JustAnotherGitGui/Views/MergeDraft.cs

### class BlockSpan
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:7
- Namespace: JustAnotherGitGui.Views
- Anchor: internal sealed record BlockSpan(int Start, int Length, ConflictSide Pick = 0, bool IncomingFirst = false,
- Summary: Records the location, source choice and edit state of one result block.
- Tags: range, radintervall

### class MergeDraft
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:15
- Namespace: JustAnotherGitGui.Views
- Anchor: internal sealed class MergeDraft
- Summary: Tracks unresolved ranges, manual edits and undo history in one editable document before validating the Git result.
- Tags: undo, redo, ångra, redigera, resultat, konflikter

#### method MergeDraft.MergeDraft
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:26
- Namespace: JustAnotherGitGui.Views
- Anchor: internal MergeDraft(Conflict conflict)
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40)

#### method MergeDraft.Lf
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:42
- Namespace: JustAnotherGitGui.Views
- Anchor: private static string Lf(string text) => text.Replace("\r\n", "\n");
- Called-by: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44)

#### method MergeDraft.Render
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:44
- Namespace: JustAnotherGitGui.Views
- Anchor: private string Render(int index, BlockSpan span)
- Calls: ConflictSection.TextFor (src/JustAnotherGitGui/Services/Conflict.cs:24), MergeDraft.Lf (src/JustAnotherGitGui/Views/MergeDraft.cs:42)
- Called-by: MergeDraft.Choose (src/JustAnotherGitGui/Views/MergeDraft.cs:53), MergeDraft.OnChange (src/JustAnotherGitGui/Views/MergeDraft.cs:80)

#### method MergeDraft.Choose
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:53
- Namespace: JustAnotherGitGui.Views
- Anchor: internal void Choose(int index, ConflictSide pick, bool omit, bool replaceEdit)
- Calls: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44), MergeDraft.Record (src/JustAnotherGitGui/Views/MergeDraft.cs:130)
- Called-by: MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeDraft.OnChange
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:80
- Namespace: JustAnotherGitGui.Views
- Anchor: private void OnChange(object? sender, DocumentChangeEventArgs e)
- Summary: Moves following blocks after typing and guards edits that span multiple conflicts.
- Tags: edit, klistra in, redigera
- Calls: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44), MergeDraft.Record (src/JustAnotherGitGui/Views/MergeDraft.cs:130)

#### method MergeDraft.Record
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:130
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Record(BlockSpan[] next)
- Called-by: MergeDraft.Choose (src/JustAnotherGitGui/Views/MergeDraft.cs:53), MergeDraft.OnChange (src/JustAnotherGitGui/Views/MergeDraft.cs:80)

### class RestoreSpans
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:136
- Namespace: JustAnotherGitGui.Views
- Anchor: private sealed class RestoreSpans(MergeDraft owner, BlockSpan[] before, BlockSpan[] after) : IUndoableOperation
- Summary: Restores block positions and selections in the same undo operation as the corresponding text change.
- Tags: ångra, historik
- Implements: IUndoableOperation (external)

#### method RestoreSpans.Undo
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:138
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Undo() => owner.spans = before;

#### method RestoreSpans.Redo
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:139
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Redo() => owner.spans = after;

#### method MergeDraft.PrepareSave
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:142
- Namespace: JustAnotherGitGui.Views
- Anchor: internal string PrepareSave()
- Calls: Conflict.ManualResult (src/JustAnotherGitGui/Services/Conflict.cs:178), ConflictSection.Replace (src/JustAnotherGitGui/Services/Conflict.cs:61), ConflictSection.Take (src/JustAnotherGitGui/Services/Conflict.cs:53)
- Called-by: MergeEditor.PrepareSave (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:24)

## src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs

### class MergeEditor
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:16
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MergeEditor
- Summary: Renders aligned source editors, line numbers, checkbox gutters and highlights for changed tokens and result spans.
- Tags: diff, radnummer, highlighting, markering, rullning, konfliktredigering, AvaloniaEdit, syntax highlighting, block alignment

### class Group
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:36
- Namespace: JustAnotherGitGui.Views
- Anchor: private sealed record Group(int Start, int Height, int Length, CheckBox Check);

### class SourceSide
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:37
- Namespace: JustAnotherGitGui.Views
- Anchor: private sealed class SourceSide(MergeEditor owner, ConflictSide side, TextEditor editor, Canvas marks, Canvas numbers, TextBlock state)
- Summary: Pads unequal alternatives for synchronized scrolling and keeps the current block checkbox visible.
- Tags: marginal, kodblock, scroll

#### method SourceSide.Build
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Build()
- Calls: SourceSide.BlockCheck (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:152), SourceSide.Marks (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:110), MergeEditor.Configure (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:103), MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190)
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:40)

#### method SourceSide.Marks
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:110
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Marks()
- Called-by: MergeEditor.SyncSources (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:129), MergeEditor.Refresh (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:201), SourceSide.Build (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52)

#### method SourceSide.BlockCheck
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:152
- Namespace: JustAnotherGitGui.Views
- Anchor: private CheckBox BlockCheck(int index)
- Calls: MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)
- Called-by: SourceSide.Build (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52)

### class Syntax
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:172
- Namespace: JustAnotherGitGui.Views
- Anchor: private sealed class Syntax(SourceSide? side = null) : DocumentColorizingTransformer
- Summary: Highlights code and emphasizes differences between similar lines.
- Tags: syntax, ändringar
- Extends: DocumentColorizingTransformer (external)

#### method Syntax.ColorizeLine
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:178
- Namespace: JustAnotherGitGui.Views
- Anchor: protected override void ColorizeLine(DocumentLine line)

### class Shading
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:206
- Namespace: JustAnotherGitGui.Views
- Anchor: private sealed class Shading(MergeEditor editor, SourceSide? source) : IBackgroundRenderer
- Summary: Draws block backgrounds and unresolved prompts without placing markers in editable text.
- Tags: result, färger, olösta
- Implements: IBackgroundRenderer (external)

#### method Shading.Draw
- Location: src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:209
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Draw(TextView view, DrawingContext context)

## tests/JustAnotherGitGui.Tests/MergeEditorTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:16
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Exercises multi-file conflict resolution against real Git and verifies the interactive result editor in headless Avalonia.
- Tags: save and next, index lock, flera filer, merge, olösta

#### method WindowTests.Block
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static CheckBox Block(MergeEditor editor, string name) =>
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:46), WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:225), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:136), WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:174)

#### method WindowTests.Press
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void Press(Control view, string name)
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:46), WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:225), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:136), WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:174)

#### method WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:46
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits()
- Calls: WindowTests.CreateConflicts (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:28), WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Idle (tests/JustAnotherGitGui.Tests/WindowTests.cs:1249)

#### method WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:225
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult()
- Calls: WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Capture (tests/JustAnotherGitGui.Tests/WindowTests.cs:1256)

#### method WindowTests.CreateConflicts
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:28
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task CreateConflicts(Sandbox sandbox, params string[] files)
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:46), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:136)

#### method WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:136
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences()
- Calls: WindowTests.CreateConflicts (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:28), WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Idle (tests/JustAnotherGitGui.Tests/WindowTests.cs:1249)

#### method WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:174
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo()
- Calls: WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Capture (tests/JustAnotherGitGui.Tests/WindowTests.cs:1256)

## tests/JustAnotherGitGui.Tests/RepeatDialog.cs

## benchmarks/Workspace.cs

### function Measure
- Location: benchmarks/Workspace.cs:101
- Summary: Measures median runtime and allocations for Git status, filtering, 10k tree projections and patch previews.
- Tags: performance, prestanda, workspace, benchmark, status, diff, file tree, trädvy, ändrade filer

## prototypes/slint/src/main.rs

### struct State
- Location: prototypes/slint/src/main.rs:17
- Namespace: crate
- Anchor: struct State {
- Summary: Keeps file selection, filter results and the active preview in the read-only Slint workspace.
- Tags: Slint, Rust, prototype, prestanda

### function render
- Location: prototypes/slint/src/main.rs:25
- Namespace: crate
- Anchor: fn render(ui: &Workspace, text: &str) {
- Summary: Updates preview rows and change counts for the active display mode.
- Tags: Slint, Rust, prototype, prestanda
- Calls: preview (prototypes/slint/src/patch.rs:15)

#### method State.select
- Location: prototypes/slint/src/main.rs:44
- Namespace: crate
- Anchor: fn select(&mut self, ui: &Workspace, id: i32) {

#### method State.model
- Location: prototypes/slint/src/main.rs:76
- Namespace: crate
- Anchor: fn model(&self, ids: Vec<usize>) -> ModelRc<FileItem> {

#### method State.filter
- Location: prototypes/slint/src/main.rs:92
- Namespace: crate
- Anchor: fn filter(&mut self, ui: &Workspace, query: &str, preferred: i32, reload: bool) {

#### method State.apply
- Location: prototypes/slint/src/main.rs:124
- Namespace: crate
- Anchor: fn apply(&mut self, ui: &Workspace, snapshot: repo::Snapshot) {

### function main
- Location: prototypes/slint/src/main.rs:167
- Namespace: crate
- Anchor: fn main() -> Result<(), Box<dyn std::error::Error>> {
- Summary: Dispatches workspace, disposable merge demos and read-only conflict file previews.
- Tags: Slint, Rust, prototype, prestanda, rust, slint, merge, konfliktredigering
- Calls: snapshot (prototypes/slint/src/repo.rs:109), diff (prototypes/slint/src/repo.rs:147), workspace (prototypes/slint/src/main.rs:182), demo (prototypes/slint/src/merge/mod.rs:326), preview (prototypes/slint/src/merge/mod.rs:317)

### function workspace
- Location: prototypes/slint/src/main.rs:182
- Namespace: crate
- Anchor: fn workspace(folder: PathBuf) -> Result<(), Box<dyn std::error::Error>> {
- Summary: Starts Git workers, coalesces file selection and opens merge previews from the Slint workspace.
- Tags: rust, git, slint, merge, preview
- Calls: demo (prototypes/slint/src/merge/mod.rs:326), preview (prototypes/slint/src/merge/mod.rs:317)
- Called-by: main (prototypes/slint/src/main.rs:167)

## prototypes/slint/src/repo.rs

### struct Change
- Location: prototypes/slint/src/repo.rs:5
- Namespace: crate::repo
- Anchor: pub struct Change {

### struct Snapshot
- Location: prototypes/slint/src/repo.rs:12
- Namespace: crate::repo
- Anchor: pub struct Snapshot {

### function git
- Location: prototypes/slint/src/repo.rs:19
- Namespace: crate::repo
- Anchor: fn git(dir: &Path, args: &[&str]) -> Result<Vec<u8>, String> {
- Called-by: diff (prototypes/slint/src/repo.rs:147)

### function root
- Location: prototypes/slint/src/repo.rs:55
- Namespace: crate::repo
- Anchor: pub fn root(dir: &Path) -> Result<PathBuf, String> {

### function parse_status
- Location: prototypes/slint/src/repo.rs:61
- Namespace: crate::repo
- Anchor: fn parse_status(raw: &str) -> Result<Snapshot, String> {
- Called-by: snapshot (prototypes/slint/src/repo.rs:109)

### function snapshot
- Location: prototypes/slint/src/repo.rs:109
- Namespace: crate::repo
- Anchor: pub fn snapshot(dir: &Path) -> Result<Snapshot, String> {
- Summary: Reads porcelain v2 status and up to 100 recent commits from the selected HEAD.
- Tags: Slint, Rust, prototype, prestanda
- Calls: parse_status (prototypes/slint/src/repo.rs:61)
- Called-by: main (prototypes/slint/src/main.rs:167)

### function diff
- Location: prototypes/slint/src/repo.rs:147
- Namespace: crate::repo
- Anchor: pub fn diff(dir: &Path, file: &Change) -> Result<String, String> {
- Summary: Requests a literal-path preview for a staged, unstaged, untracked or conflicted file.
- Tags: Slint, Rust, prototype, prestanda
- Calls: git (prototypes/slint/src/repo.rs:19)
- Called-by: main (prototypes/slint/src/main.rs:167)

## prototypes/slint/src/patch.rs

### const LIMIT
- Location: prototypes/slint/src/patch.rs:3
- Namespace: crate::patch
- Anchor: pub const LIMIT: usize = 12_000;

### function number
- Location: prototypes/slint/src/patch.rs:5
- Namespace: crate::patch
- Anchor: fn number(n: &mut usize) -> slint::SharedString {

### function hunk_start
- Location: prototypes/slint/src/patch.rs:11
- Namespace: crate::patch
- Anchor: fn hunk_start(range: &str, sign: char) -> Option<usize> {

### function preview
- Location: prototypes/slint/src/patch.rs:15
- Namespace: crate::patch
- Anchor: pub fn preview(text: &str, split: bool) -> (Vec<PatchRow>, bool) {
- Summary: Pairs changed lines for split mode and limits both modes to 12,000 rows.
- Tags: Slint, Rust, prototype, prestanda
- Called-by: render (prototypes/slint/src/main.rs:25)

## prototypes/slint/src/workspace.slint

### class Workspace
- Location: prototypes/slint/src/workspace.slint:67
- Summary: Displays read-only Git changes, diff and commits with actions for a demo merge or a selected conflict preview.
- Tags: Slint, Rust, prototype, prestanda, slint, git, merge, konflikt, workspace

### class Files
- Location: prototypes/slint/src/workspace.slint:25
- Summary: Filters and selects entries by stable snapshot index.
- Tags: Slint, Rust, prototype, prestanda

### class Code
- Location: prototypes/slint/src/workspace.slint:52
- Summary: Displays one colored side of a diff row.
- Tags: Slint, Rust, prototype, prestanda

### class Label
- Location: prototypes/slint/src/workspace.slint:7
- Summary: Provides the common dark workspace text style.
- Tags: Slint, Rust, prototype, prestanda

### class Action
- Location: prototypes/slint/src/workspace.slint:14
- Summary: Provides the Refresh and diff mode buttons.
- Tags: Slint, Rust, prototype, prestanda

### struct FileItem
- Location: prototypes/slint/src/workspace.slint:3
- Summary: Carries a path and badge for a visible file.
- Tags: Slint, Rust, prototype, prestanda

### struct PatchRow
- Location: prototypes/slint/src/workspace.slint:4
- Summary: Carries text, numbering and change flags.
- Tags: Slint, Rust, prototype, prestanda

### struct Commit
- Location: prototypes/slint/src/workspace.slint:5
- Summary: Displays commit metadata from Git log.
- Tags: Slint, Rust, prototype, prestanda

## prototypes/slint/compare.py

### function ticks
- Location: prototypes/slint/compare.py:23
- Summary: Samples Linux process CPU ticks.
- Tags: Slint, Rust, prototype, prestanda

### function measure
- Location: prototypes/slint/compare.py:28
- Summary: Times window startup, file switches and scroll response through X11 pixels and samples memory and idle CPU.
- Tags: Slint, Rust, prototype, prestanda
- Called-by: main (prototypes/slint/compare.py:157)

### function virtual_screen
- Location: prototypes/slint/compare.py:121
- Summary: Launches a private Xvfb screen for each window and bounds the shutdown wait.
- Tags: Slint, Rust, prototype, prestanda, linux, x11
- Called-by: launch (prototypes/slint/compare_merge.py:30), main (prototypes/slint/compare.py:157)

### function main
- Location: prototypes/slint/compare.py:157
- Summary: Runs the release comparison or a standalone performance check for the published Avalonia executable.
- Tags: Slint, Rust, prototype, prestanda, benchmark, avalonia, slint, latency
- Calls: check_goals (prototypes/slint/compare.py:147), measure (prototypes/slint/compare.py:28), virtual_screen (prototypes/slint/compare.py:121), check_goals (prototypes/slint/compare.py:147)

### function check_goals
- Location: prototypes/slint/compare.py:147
- Summary: Checks median launch time, decimal RSS and file-switch latency against the Avalonia targets.
- Tags: benchmark, performance, minne, filbyte, krav, prestanda, mål
- Called-by: main (prototypes/slint/compare.py:157)

## prototypes/slint/fixture.py

### function git
- Location: prototypes/slint/fixture.py:20
- Summary: Creates reproducible Git test data without user-level Git configuration.
- Tags: Slint, Rust, prototype, prestanda

## prototypes/slint/src/merge/mod.rs

### struct Editor
- Location: prototypes/slint/src/merge/mod.rs:21
- Namespace: crate::merge
- Anchor: struct Editor {
- Summary: Coordinates the draft, visible result lines, input buffer and optional temporary repository.
- Tags: rust, slint, merge editor, konfliktredigering

### function source_label
- Location: prototypes/slint/src/merge/mod.rs:28
- Namespace: crate::merge
- Anchor: fn source_label(lines: usize, picked: bool) -> slint::SharedString {

#### method Editor.refresh
- Location: prototypes/slint/src/merge/mod.rs:42
- Namespace: crate::merge
- Anchor: fn refresh(&self, ui: &MergeWindow) {

#### method Editor.show
- Location: prototypes/slint/src/merge/mod.rs:188
- Namespace: crate::merge
- Anchor: fn show(&mut self, ui: &MergeWindow, sync: bool) {

#### method Editor.operate
- Location: prototypes/slint/src/merge/mod.rs:201
- Namespace: crate::merge
- Anchor: fn operate(&mut self, ui: &MergeWindow, op: Operation, index: usize) {
- Summary: Handles navigation, confirmation, undo and staging in the demo or copying in preview mode.
- Tags: merge, conflicts, val, staging
- Calls: Draft.choose (prototypes/slint/src/merge/draft.rs:336), Draft.history (prototypes/slint/src/merge/draft.rs:287), Demo.stage (prototypes/slint/src/merge/demo.rs:146)
- Called-by: window (prototypes/slint/src/merge/mod.rs:267)

### function window
- Location: prototypes/slint/src/merge/mod.rs:267
- Namespace: crate::merge
- Anchor: fn window(name: &str, draft: Draft, demo: Option<Demo>) -> Result<(), String> {
- Summary: Creates the Slint editor and binds window callbacks to its draft.
- Tags: slint, window, merge
- Calls: source (prototypes/slint/src/merge/rows.rs:140), Editor.operate (prototypes/slint/src/merge/mod.rs:201)
- Called-by: preview (prototypes/slint/src/merge/mod.rs:317), demo (prototypes/slint/src/merge/mod.rs:326)

### function preview
- Location: prototypes/slint/src/merge/mod.rs:317
- Namespace: crate::merge
- Anchor: pub fn preview(path: &Path) -> Result<(), String> {
- Summary: Reads a regular UTF-8 conflict file into a copy-only editor.
- Tags: merge, preview, kopiera
- Calls: Draft.parse (prototypes/slint/src/merge/draft.rs:159), window (prototypes/slint/src/merge/mod.rs:267)
- Called-by: main (prototypes/slint/src/main.rs:167), workspace (prototypes/slint/src/main.rs:182)

### function demo
- Location: prototypes/slint/src/merge/mod.rs:326
- Namespace: crate::merge
- Anchor: pub fn demo(large: bool) -> Result<(), String> {
- Summary: Launches an isolated real Git conflict with optional 5,000-line context.
- Tags: merge, demo, benchmark
- Calls: Demo.new (prototypes/slint/src/merge/demo.rs:76), window (prototypes/slint/src/merge/mod.rs:267)
- Called-by: main (prototypes/slint/src/main.rs:167), workspace (prototypes/slint/src/main.rs:182)

#### method Editor.viewport
- Location: prototypes/slint/src/merge/mod.rs:126
- Namespace: crate::merge
- Anchor: fn viewport(&mut self, ui: &MergeWindow, full: bool) {

#### method Editor.load_page
- Location: prototypes/slint/src/merge/mod.rs:152
- Namespace: crate::merge
- Anchor: fn load_page(&self, ui: &MergeWindow, anchor: usize, cursor: usize) {

#### method Editor.edit
- Location: prototypes/slint/src/merge/mod.rs:164
- Namespace: crate::merge
- Anchor: fn edit(&mut self, ui: &MergeWindow, input: &str, cursor: usize) {
- Summary: Maps edits in the visible buffer back to the full result and refreshes changed code.
- Tags: result, edit, typing, redigera
- Calls: Draft.edit (prototypes/slint/src/merge/draft.rs:365), Page.replace (prototypes/slint/src/merge/page.rs:38), update_line (prototypes/slint/src/merge/rows.rs:176)

#### method Editor.indent
- Location: prototypes/slint/src/merge/mod.rs:176
- Namespace: crate::merge
- Anchor: fn indent(&mut self, ui: &MergeWindow) {

## prototypes/slint/src/merge/draft.rs

### const INCOMING
- Location: prototypes/slint/src/merge/draft.rs:3
- Namespace: crate::merge::draft
- Anchor: pub const INCOMING: u8 = 1;

### const CURRENT
- Location: prototypes/slint/src/merge/draft.rs:4
- Namespace: crate::merge::draft
- Anchor: pub const CURRENT: u8 = 2;

### const BOTH
- Location: prototypes/slint/src/merge/draft.rs:5
- Namespace: crate::merge::draft
- Anchor: pub const BOTH: u8 = INCOMING | CURRENT;

### struct Block
- Location: prototypes/slint/src/merge/draft.rs:7
- Namespace: crate::merge::draft
- Anchor: pub struct Block {

#### method Block.height
- Location: prototypes/slint/src/merge/draft.rs:14
- Namespace: crate::merge::draft
- Anchor: pub fn height(&self) -> usize {

#### method Block.render
- Location: prototypes/slint/src/merge/draft.rs:18
- Namespace: crate::merge::draft
- Anchor: fn render(&self, pick: Pick) -> String {

### function combine
- Location: prototypes/slint/src/merge/draft.rs:31
- Namespace: crate::merge::draft
- Anchor: fn combine(a: &[String], b: &[String]) -> String {

### enum Pick
- Location: prototypes/slint/src/merge/draft.rs:68
- Namespace: crate::merge::draft
- Anchor: pub enum Pick {
- Summary: Represents omission, clearing, either side and both possible selection orders.
- Tags: merge, incoming, current

#### method Pick.mask
- Location: prototypes/slint/src/merge/draft.rs:78
- Namespace: crate::merge::draft
- Anchor: pub fn mask(self) -> u8 {

#### method Pick.toggle
- Location: prototypes/slint/src/merge/draft.rs:87
- Namespace: crate::merge::draft
- Anchor: pub fn toggle(self, side: u8) -> Self {

### struct Span
- Location: prototypes/slint/src/merge/draft.rs:99
- Namespace: crate::merge::draft
- Anchor: pub struct Span {
- Summary: Tracks one result block's range, choice and manual edit protections.
- Tags: merge, block, manual

#### method Span.description
- Location: prototypes/slint/src/merge/draft.rs:108
- Namespace: crate::merge::draft
- Anchor: pub fn description(&self) -> &'static str {

### struct Revision
- Location: prototypes/slint/src/merge/draft.rs:130
- Namespace: crate::merge::draft
- Anchor: pub struct Revision {

### struct Draft
- Location: prototypes/slint/src/merge/draft.rs:137
- Namespace: crate::merge::draft
- Anchor: pub struct Draft {
- Summary: Parses Git conflicts and keeps selections, edits, positions and undo revisions together.
- Tags: rust, merge, diff3, konfliktredigering

### function marker
- Location: prototypes/slint/src/merge/draft.rs:150
- Namespace: crate::merge::draft
- Anchor: fn marker(line: &str) -> bool {

#### method Draft.parse
- Location: prototypes/slint/src/merge/draft.rs:159
- Namespace: crate::merge::draft
- Anchor: pub fn parse(raw: &str) -> Result<Self, String> {
- Called-by: preview (prototypes/slint/src/merge/mod.rs:317)

#### method Draft.ready
- Location: prototypes/slint/src/merge/draft.rs:241
- Namespace: crate::merge::draft
- Anchor: pub fn ready(&self) -> bool {

#### method Draft.result
- Location: prototypes/slint/src/merge/draft.rs:248
- Namespace: crate::merge::draft
- Anchor: pub fn result(&self) -> Result<String, String> {

#### method Draft.can_undo
- Location: prototypes/slint/src/merge/draft.rs:260
- Namespace: crate::merge::draft
- Anchor: pub fn can_undo(&self) -> bool {

#### method Draft.can_redo
- Location: prototypes/slint/src/merge/draft.rs:263
- Namespace: crate::merge::draft
- Anchor: pub fn can_redo(&self) -> bool {

#### method Draft.remember
- Location: prototypes/slint/src/merge/draft.rs:267
- Namespace: crate::merge::draft
- Anchor: fn remember(&mut self) {
- Called-by: Draft.edit (prototypes/slint/src/merge/draft.rs:365)

#### method Draft.history
- Location: prototypes/slint/src/merge/draft.rs:287
- Namespace: crate::merge::draft
- Anchor: pub fn history(&mut self, redo: bool) {
- Called-by: Editor.operate (prototypes/slint/src/merge/mod.rs:201)

#### method Draft.navigate
- Location: prototypes/slint/src/merge/draft.rs:299
- Namespace: crate::merge::draft
- Anchor: pub fn navigate(&mut self, index: usize) {

#### method Draft.replacement
- Location: prototypes/slint/src/merge/draft.rs:324
- Namespace: crate::merge::draft
- Anchor: fn replacement(&self, index: usize, pick: Pick) -> String {

#### method Draft.choose
- Location: prototypes/slint/src/merge/draft.rs:336
- Namespace: crate::merge::draft
- Anchor: pub fn choose(&mut self, index: usize, pick: Pick, confirmed: bool) {
- Called-by: Editor.operate (prototypes/slint/src/merge/mod.rs:201)

#### method Draft.edit
- Location: prototypes/slint/src/merge/draft.rs:365
- Namespace: crate::merge::draft
- Anchor: pub fn edit(&mut self, value: String, cursor: usize) -> bool {
- Summary: Updates byte ranges and protects edits crossing conflict boundaries.
- Tags: merge, undo, redigera
- Calls: change_range (prototypes/slint/src/merge/draft.rs:416), Draft.remember (prototypes/slint/src/merge/draft.rs:267)
- Called-by: Editor.edit (prototypes/slint/src/merge/mod.rs:164)

### function change_range
- Location: prototypes/slint/src/merge/draft.rs:416
- Namespace: crate::merge::draft
- Anchor: fn change_range(old: &str, new: &str, cursor: usize) -> (usize, usize, usize) {
- Called-by: Draft.edit (prototypes/slint/src/merge/draft.rs:365)

#### method Draft.move_cursor
- Location: prototypes/slint/src/merge/draft.rs:305
- Namespace: crate::merge::draft
- Anchor: pub fn move_cursor(&mut self, cursor: usize) -> bool {

## prototypes/slint/src/merge/demo.rs

### const FILE
- Location: prototypes/slint/src/merge/demo.rs:7
- Namespace: crate::merge::demo
- Anchor: const FILE: &str = "src/Services/StatusReader.cs";

### const BASE
- Location: prototypes/slint/src/merge/demo.rs:8
- Namespace: crate::merge::demo
- Anchor: const BASE: &str = r#"using System.Threading;

### struct Demo
- Location: prototypes/slint/src/merge/demo.rs:35
- Namespace: crate::merge::demo
- Anchor: pub struct Demo {
- Summary: Owns the disposable Git repository and original conflict state for the only writable editor mode.
- Tags: rust, git, slint, testrepo, konflikt

### function git
- Location: prototypes/slint/src/merge/demo.rs:41
- Namespace: crate::merge::demo
- Anchor: fn git(folder: &TempDir, args: &[&str]) -> Result<Vec<u8>, String> {
- Called-by: Demo.new (prototypes/slint/src/merge/demo.rs:76), Demo.stage (prototypes/slint/src/merge/demo.rs:146)

### function read
- Location: prototypes/slint/src/merge/demo.rs:71
- Namespace: crate::merge::demo
- Anchor: fn read(path: &Path) -> Result<String, String> {

#### method Demo.new
- Location: prototypes/slint/src/merge/demo.rs:76
- Namespace: crate::merge::demo
- Anchor: pub fn new(large: bool) -> Result<Self, String> {
- Summary: Generates two conflicting branches with a small or large C# fixture.
- Tags: git, demo, fixture
- Calls: git (prototypes/slint/src/merge/demo.rs:41)
- Called-by: demo (prototypes/slint/src/merge/mod.rs:326)

#### method Demo.contents
- Location: prototypes/slint/src/merge/demo.rs:139
- Namespace: crate::merge::demo
- Anchor: pub fn contents(&self) -> &str {

#### method Demo.name
- Location: prototypes/slint/src/merge/demo.rs:142
- Namespace: crate::merge::demo
- Anchor: pub fn name(&self) -> &str {

#### method Demo.stage
- Location: prototypes/slint/src/merge/demo.rs:146
- Namespace: crate::merge::demo
- Anchor: pub fn stage(&mut self, text: &str) -> Result<(), String> {
- Summary: Guards against stale files and index changes, then checks the exact staged bytes.
- Tags: git, stage, index
- Calls: git (prototypes/slint/src/merge/demo.rs:41)
- Called-by: Editor.operate (prototypes/slint/src/merge/mod.rs:201)

## prototypes/slint/src/merge/rows.rs

### function color
- Location: prototypes/slint/src/merge/rows.rs:6
- Namespace: crate::merge::rows
- Anchor: pub fn color(rgb: u32) -> Color {

### function tokens
- Location: prototypes/slint/src/merge/rows.rs:11
- Namespace: crate::merge::rows
- Anchor: fn tokens(line: &str) -> ModelRc<Token> {

### struct Line
- Location: prototypes/slint/src/merge/rows.rs:106
- Namespace: crate::merge::rows
- Anchor: pub struct Line {
- Summary: Keeps raw lines and block metadata for lazy syntax coloring and aligned numbering.
- Tags: slint, rader, syntax, highlights

#### method Line.new
- Location: prototypes/slint/src/merge/rows.rs:115
- Namespace: crate::merge::rows
- Anchor: fn new(text: &str, number: usize) -> Self {

### function model
- Location: prototypes/slint/src/merge/rows.rs:126
- Namespace: crate::merge::rows
- Anchor: pub fn model(lines: Rc<VecModel<Line>>) -> ModelRc<CodeRow> {

### function source
- Location: prototypes/slint/src/merge/rows.rs:140
- Namespace: crate::merge::rows
- Anchor: pub fn source(draft: &Draft, incoming: bool) -> (ModelRc<CodeRow>, i32) {
- Called-by: window (prototypes/slint/src/merge/mod.rs:267)

### function update
- Location: prototypes/slint/src/merge/rows.rs:187
- Namespace: crate::merge::rows
- Anchor: pub fn update(output: &VecModel<Line>, draft: &Draft) {

### function update_line
- Location: prototypes/slint/src/merge/rows.rs:176
- Namespace: crate::merge::rows
- Anchor: pub fn update_line(output: &VecModel<Line>, draft: &Draft) {
- Summary: Invalidates one result row for edits without newlines.
- Tags: slint, performance, prestanda
- Called-by: Editor.edit (prototypes/slint/src/merge/mod.rs:164)

## prototypes/slint/src/merge/page.rs

### struct Page
- Location: prototypes/slint/src/merge/page.rs:6
- Namespace: crate::merge::page
- Anchor: pub struct Page {
- Summary: Keeps a bounded text input around the viewport, expanding to include a selection.
- Tags: slint, typing, prestanda, virtualisering

#### method Page.around
- Location: prototypes/slint/src/merge/page.rs:12
- Namespace: crate::merge::page
- Anchor: pub fn around(text: &str, top: usize, visible: usize, selection: Option<Range<usize>>) -> Self {

#### method Page.needs_update
- Location: prototypes/slint/src/merge/page.rs:31
- Namespace: crate::merge::page
- Anchor: pub fn needs_update(&self, len: usize, top: usize, visible: usize) -> bool {

#### method Page.replace
- Location: prototypes/slint/src/merge/page.rs:38
- Namespace: crate::merge::page
- Anchor: pub fn replace(&mut self, text: &str, input: &str) -> String {
- Called-by: Editor.edit (prototypes/slint/src/merge/mod.rs:164)

## prototypes/slint/src/merge/tests.rs

### const ONE
- Location: prototypes/slint/src/merge/tests.rs:5
- Namespace: crate::merge::tests
- Anchor: const ONE: &str = "<<<<<<< HEAD\nours\n=======\ntheirs\n>>>>>>> topic\n";

### function two
- Location: prototypes/slint/src/merge/tests.rs:7
- Namespace: crate::merge::tests
- Anchor: fn two() -> Draft {

### function choices_preserve_click_order_and_one_copy_of_shared_lines
- Location: prototypes/slint/src/merge/tests.rs:12
- Namespace: crate::merge::tests
- Anchor: fn choices_preserve_click_order_and_one_copy_of_shared_lines() {

### function deletion_neither_and_clear_are_separate_undoable_decisions
- Location: prototypes/slint/src/merge/tests.rs:31
- Namespace: crate::merge::tests
- Anchor: fn deletion_neither_and_clear_are_separate_undoable_decisions() {

### function diff3_crlf_no_final_newline_and_unicode_are_preserved
- Location: prototypes/slint/src/merge/tests.rs:50
- Namespace: crate::merge::tests
- Anchor: fn diff3_crlf_no_final_newline_and_unicode_are_preserved() {

### function manual_edits_survive_other_choices_and_need_confirmation_to_overwrite
- Location: prototypes/slint/src/merge/tests.rs:68
- Namespace: crate::merge::tests
- Anchor: fn manual_edits_survive_other_choices_and_need_confirmation_to_overwrite() {
- Summary: Checks preservation of edits, confirmation and undo across several conflict blocks.
- Tags: test, slint, merge, konflikt

### function crossing_boundaries_keeps_unresolved_blocks_locked_until_undo
- Location: prototypes/slint/src/merge/tests.rs:96
- Namespace: crate::merge::tests
- Anchor: fn crossing_boundaries_keeps_unresolved_blocks_locked_until_undo() {

### function whitespace_and_conflict_markers_cannot_resolve_a_block
- Location: prototypes/slint/src/merge/tests.rs:113
- Namespace: crate::merge::tests
- Anchor: fn whitespace_and_conflict_markers_cannot_resolve_a_block() {

### function rejects_malformed_nested_or_binary_sources
- Location: prototypes/slint/src/merge/tests.rs:132
- Namespace: crate::merge::tests
- Anchor: fn rejects_malformed_nested_or_binary_sources() {

### function repeated_newline_is_inserted_in_the_intended_block
- Location: prototypes/slint/src/merge/tests.rs:147
- Namespace: crate::merge::tests
- Anchor: fn repeated_newline_is_inserted_in_the_intended_block() {

### function source_padding_aligns_blocks_without_adding_line_numbers
- Location: prototypes/slint/src/merge/tests.rs:161
- Namespace: crate::merge::tests
- Anchor: fn source_padding_aligns_blocks_without_adding_line_numbers() {

### function page_edits_preserve_text_before_and_after_the_visible_lines
- Location: prototypes/slint/src/merge/tests.rs:181
- Namespace: crate::merge::tests
- Anchor: fn page_edits_preserve_text_before_and_after_the_visible_lines() {

### function editing_a_later_page_keeps_earlier_decisions_and_complete_undo_history
- Location: prototypes/slint/src/merge/tests.rs:202
- Namespace: crate::merge::tests
- Anchor: fn editing_a_later_page_keeps_earlier_decisions_and_complete_undo_history() {
- Summary: Checks a late-page edit and undo with 5,000 lines of Unicode context.
- Tags: test, slint, performance

### function inline_edits_refresh_syntax_without_moving_other_blocks
- Location: prototypes/slint/src/merge/tests.rs:226
- Namespace: crate::merge::tests
- Anchor: fn inline_edits_refresh_syntax_without_moving_other_blocks() {

### function undo_history_is_bounded_and_new_edits_discard_redo
- Location: prototypes/slint/src/merge/tests.rs:250
- Namespace: crate::merge::tests
- Anchor: fn undo_history_is_bounded_and_new_edits_discard_redo() {

## prototypes/slint/src/merge/editor.slint

### struct Token
- Location: prototypes/slint/src/merge/editor.slint:3
- Summary: Displays one contiguous colored run of literal code.

### struct CodeRow
- Location: prototypes/slint/src/merge/editor.slint:4
- Summary: Associates code tokens with a source number and block limits.

### struct Decision
- Location: prototypes/slint/src/merge/editor.slint:5
- Summary: Describes checked sides, guard state and tint for each block.

### enum Operation
- Location: prototypes/slint/src/merge/editor.slint:6
- Summary: Routes navigation, block choices, history and completion to Rust.

### class Label
- Location: prototypes/slint/src/merge/editor.slint:8
- Summary: Defines common typography for the conflict editor.
- Tags: slint, merge, konfliktredigering, editor

### class Muted
- Location: prototypes/slint/src/merge/editor.slint:15
- Summary: Displays secondary labels and row numbers.
- Tags: slint, merge, konfliktredigering, editor

### class BranchIcon
- Location: prototypes/slint/src/merge/editor.slint:17
- Summary: Draws the branch icon in the header and status bar.
- Tags: slint, merge, konfliktredigering, editor

### class Button
- Location: prototypes/slint/src/merge/editor.slint:22
- Summary: Provides the editor's enabled and accessible actions.
- Tags: slint, merge, konfliktredigering, editor

### class Arrow
- Location: prototypes/slint/src/merge/editor.slint:49
- Summary: Opens the previous or next conflict.
- Tags: slint, merge, konfliktredigering, editor

### class Syntax
- Location: prototypes/slint/src/merge/editor.slint:63
- Summary: Positions colored monospaced text runs by character offset.
- Tags: slint, merge, konfliktredigering, editor

### class Source
- Location: prototypes/slint/src/merge/editor.slint:76
- Summary: Shows one virtualized conflict pane with synchronized scrolling and sticky block checkboxes.
- Tags: slint, merge, konfliktredigering, editor

### class MergeWindow
- Location: prototypes/slint/src/merge/editor.slint:152
- Summary: Shows incoming and current code above a directly editable result with navigation, undo and confirmation.
- Tags: slint, merge, konfliktredigering, editor

#### method MergeWindow.history-key
- Location: prototypes/slint/src/merge/editor.slint:214
- Summary: Maps keyboard shortcuts to the shared undo history.
- Tags: slint, merge

#### method MergeWindow.set-page
- Location: prototypes/slint/src/merge/editor.slint:232
- Summary: Loads the visible editor buffer and selection.
- Tags: slint, merge

#### method MergeWindow.scroll-sources
- Location: prototypes/slint/src/merge/editor.slint:238
- Summary: Aligns both sources to the active block.
- Tags: slint, merge

#### method MergeWindow.follow-block
- Location: prototypes/slint/src/merge/editor.slint:244
- Summary: Follows scrolling in a long single-side selection.
- Tags: slint, merge

#### method MergeWindow.show-location
- Location: prototypes/slint/src/merge/editor.slint:250
- Summary: Reveals the current block while retaining visible edits in place.
- Tags: slint, merge

#### method MergeWindow.copy-result
- Location: prototypes/slint/src/merge/editor.slint:266
- Summary: Copies the full result without changing the visible text selection.
- Tags: slint, merge

## prototypes/slint/compare_merge.py

### function wait_for
- Location: prototypes/slint/compare_merge.py:20
- Summary: Polls X11 probes until their expected state is visible.
- Tags: benchmark, performance

### function launch
- Location: prototypes/slint/compare_merge.py:30
- Summary: Starts a single release GUI on a fresh isolated display.
- Tags: xvfb, benchmark
- Calls: virtual_screen (prototypes/slint/compare.py:121)
- Called-by: measure (prototypes/slint/compare_merge.py:66)

### function measure
- Location: prototypes/slint/compare_merge.py:66
- Summary: Times keystrokes to new glyphs at a distant conflict in an identical file.
- Tags: latency, typing, prestanda, konflikt
- Calls: launch (prototypes/slint/compare_merge.py:30)
- Called-by: main (prototypes/slint/compare_merge.py:118)

### function main
- Location: prototypes/slint/compare_merge.py:118
- Summary: Rotates editor order on a temporary Git conflict and verifies unchanged file and index bytes.
- Tags: avalonia, slint, benchmark, jämförelse
- Calls: measure (prototypes/slint/compare_merge.py:66)

## src/JustAnotherGitGui/Services/GitHub.cs

### class Account
- Location: src/JustAnotherGitGui/Services/GitHub.cs:8
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class Account(string token, string login)
- Summary: Stores a GitHub access token with its login without including the token in ToString.
- Tags: authorization, konto

### class GitHub
- Location: src/JustAnotherGitGui/Services/GitHub.cs:22
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class GitHub
- Summary: Implements the device login flow, repository listing and publication, and pull request navigation.
- Tags: authorization, pull request, inloggning

#### method GitHub.GitHub
- Location: src/JustAnotherGitGui/Services/GitHub.cs:27
- Namespace: JustAnotherGitGui.Services
- Anchor: public GitHub(HttpClient? client = null) => this.client = client ?? DefaultClient;

#### method GitHub.IsHttps
- Location: src/JustAnotherGitGui/Services/GitHub.cs:29
- Namespace: JustAnotherGitGui.Services
- Anchor: public static bool IsHttps(string url) => Regex.IsMatch(url, @"^https://github\.com/[\w.-]+/[\w.-]+/?$", RegexOptions.IgnoreCase);

#### method GitHub.Request
- Location: src/JustAnotherGitGui/Services/GitHub.cs:31
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<JsonElement> Request(string url, CancellationToken ct, HttpContent? body = null, Account? account = null)
- Called-by: GitHub.SignIn (src/JustAnotherGitGui/Services/GitHub.cs:46)

#### method GitHub.SignIn
- Location: src/JustAnotherGitGui/Services/GitHub.cs:46
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Account> SignIn(Func<string, Task> prompt, CancellationToken ct)
- Summary: Requests a device code, polls for authorization with expiry and backoff, then reads the GitHub login.
- Tags: device code, inloggning, GitHub, engångskod
- Calls: GitHub.Request (src/JustAnotherGitGui/Services/GitHub.cs:31)

#### method GitHub.Repos
- Location: src/JustAnotherGitGui/Services/GitHub.cs:111
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string[]> Repos(Account user, CancellationToken ct)

#### method GitHub.Create
- Location: src/JustAnotherGitGui/Services/GitHub.cs:122
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> Create(Account user, string name, bool hidden, CancellationToken ct)

#### method GitHub.PullRequest
- Location: src/JustAnotherGitGui/Services/GitHub.cs:129
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> PullRequest(Account? user, string origin, string branch, CancellationToken ct)

### class CreateRepository
- Location: src/JustAnotherGitGui/Services/GitHub.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: internal sealed record CreateRepository(
- Summary: Defines the repository name and privacy fields posted to GitHub.
- Tags: private, publicering

### class GitHubJson
- Location: src/JustAnotherGitGui/Services/GitHub.cs:20
- Namespace: JustAnotherGitGui.Services
- Anchor: internal partial class GitHubJson : JsonSerializerContext;
- Summary: Generates the account and repository payload formats used by the keyring and HTTP client.
- Tags: native aot, credentials, nyckelring

#### method GitHub.InvalidSignIn
- Location: src/JustAnotherGitGui/Services/GitHub.cs:91
- Namespace: JustAnotherGitGui.Services
- Anchor: private static InvalidDataException InvalidSignIn() => new("Invalid GitHub sign-in response. Try again.");

#### method GitHub.Expired
- Location: src/JustAnotherGitGui/Services/GitHub.cs:92
- Namespace: JustAnotherGitGui.Services
- Anchor: private static TimeoutException Expired() => new("GitHub code expired. Request a new code.");

#### method GitHub.SignInError
- Location: src/JustAnotherGitGui/Services/GitHub.cs:93
- Namespace: JustAnotherGitGui.Services
- Anchor: private static Exception SignInError(string error) => error switch

#### method GitHub.Field
- Location: src/JustAnotherGitGui/Services/GitHub.cs:102
- Namespace: JustAnotherGitGui.Services
- Anchor: private static string Field(JsonElement data, string key) =>

#### method GitHub.Seconds
- Location: src/JustAnotherGitGui/Services/GitHub.cs:107
- Namespace: JustAnotherGitGui.Services
- Anchor: private static int Seconds(JsonElement data, string key) =>

## src/JustAnotherGitGui/App.axaml

### module ApplicationStyles
- Location: src/JustAnotherGitGui/App.axaml:1
- Summary: Loads the Fluent styles, editor theme and workspace resources.
- Tags: theme, tema, avalonia

## src/JustAnotherGitGui/JustAnotherGitGui.csproj

### module DesktopProject
- Location: src/JustAnotherGitGui/JustAnotherGitGui.csproj:1
- Summary: Builds the .NET 10 desktop client and selects an up-to-date compiler for native publishing.
- Tags: aot, publish, publicering

## src/JustAnotherGitGui/Styles/Workspace.axaml

### module WorkspaceStyles
- Location: src/JustAnotherGitGui/Styles/Workspace.axaml:1
- Summary: Styles shared workspace controls and renders dialog choice and footer icons alongside action labels.
- Tags: theme, tema, stil, dialog, knapp, icons, knappar, ikoner

## src/JustAnotherGitGui/Styles/DarkWorkspace.axaml

### module DarkWorkspaceStyles
- Location: src/JustAnotherGitGui/Styles/DarkWorkspace.axaml:1
- Summary: Defines toolbar and file list colors for the dark workspace.
- Tags: hover, tema, färg

## src/JustAnotherGitGui/Views/MainWindow.axaml

### module WorkspaceLayout
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml:1
- Summary: Hosts the welcome page and workspace, shared toolbar, file mode and expansion controls.
- Tags: layout, arbetsyta, konflikt, avalonia, UI, history, toolbar, commit, context menu, högerklick, welcome, startsida, settings, inställningar, more actions, file tree, trädvy, ändrade filer
- Calls: MainWindow.Settings (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:314)

### module Welcome
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml:290
- Summary: Shows the Git illustration, open and clone actions, folder drop target and inline errors.
- Tags: start, empty state, startsida, välkomstsida, dra och släpp, GitHub, clone, file tree, trädvy, ändrade filer
- Calls: MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199), MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:55)

## tests/JustAnotherGitGui.Tests/JustAnotherGitGui.Tests.csproj

### module TestsProject
- Location: tests/JustAnotherGitGui.Tests/JustAnotherGitGui.Tests.csproj:1
- Summary: Builds headless Avalonia and local Git tests for the desktop client.
- Tags: xunit, test, fönster

## src/JustAnotherGitGui/Views/CommitActions.cs

### class MainWindow
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:11
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Hosts live history actions and branch choice dialogs for moving or preventing a misplaced commit.
- Tags: move commit, guard, dialog, wrong branch, flytta, fel branch

#### method MainWindow.CommitContext
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:13
- Namespace: JustAnotherGitGui.Views
- Anchor: private void CommitContext(object? sender, ContextRequestedEventArgs e)
- Summary: Opens a shared right-click menu for recent and graph rows and enables moving only the current tip.
- Tags: context menu, history, graph, right click, högerklick
- Calls: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50)
- Called-by: WindowTests.MoveFromHistoryKeepsTheDraftAndRefreshesBothBranches (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:152)

#### method MainWindow.MoveLastCommit
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:45
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void MoveLastCommit(object? sender, RoutedEventArgs e)
- Summary: Opens the latest commit from More actions.
- Tags: move, toolbar, last commit, senaste commit
- Calls: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50)

#### method MainWindow.MoveCommit
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:50
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task MoveCommit(CommitInfo commit, Snapshot state) => VM.Use("Move commit", async repo =>
- Summary: Shows the original commit and destination of the old branch before creating a new branch.
- Tags: move commit, branch, preview, flytta, opushad
- Calls: MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:265), Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:50), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:67), MainWindow.BranchDialog (src/JustAnotherGitGui/Views/CommitActions.cs:81), MainWindow.CommitSummary (src/JustAnotherGitGui/Views/CommitActions.cs:74)
- Called-by: MainWindow.CommitContext (src/JustAnotherGitGui/Views/CommitActions.cs:13), MainWindow.MoveLastCommit (src/JustAnotherGitGui/Views/CommitActions.cs:45), WindowTests.MoveFromHistoryKeepsTheDraftAndRefreshesBothBranches (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:152)

#### method MainWindow.ConfirmMainCommit
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:63
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<(bool Confirmed, string? NewBranch)> ConfirmMainCommit(Snapshot state)
- Summary: Offers a new branch or a direct commit on main and master and handles pending merges separately.
- Tags: main, master, commit anyway, branch, warning, varning
- Calls: MainWindow.BranchDialog (src/JustAnotherGitGui/Views/CommitActions.cs:81), MainWindow.CommitSummary (src/JustAnotherGitGui/Views/CommitActions.cs:74)

#### method MainWindow.CommitSummary
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:74
- Namespace: JustAnotherGitGui.Views
- Anchor: private static Border CommitSummary(string text) => new()
- Summary: Highlights the subject of the commit under review in a bounded preview.
- Tags: commit, summary, dialog, preview
- Called-by: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50), MainWindow.ConfirmMainCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63)

#### method MainWindow.BranchDialog
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:81
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<(bool Confirmed, string? NewBranch)> BranchDialog(string title, string action, string? alternative,
- Summary: Prompts for a new branch with an optional direct commit alternative and safe keyboard defaults.
- Tags: branch, dialog, choice, name, input, ny gren
- Calls: MainWindow.ActionDialog (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:379)
- Called-by: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50), MainWindow.ConfirmMainCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63)

## tests/JustAnotherGitGui.Tests/CommitWindowTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:15
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Exercises commit warnings and both ways to move a misplaced commit through the live window.
- Tags: avalonia, headless, test, move, warning

#### method WindowTests.MoveFromHistoryKeepsTheDraftAndRefreshesBothBranches
- Location: tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:152
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveFromHistoryKeepsTheDraftAndRefreshesBothBranches(bool graph)
- Summary: Right-clicks recent and graph rows, cancels in More actions and checks refs, the draft and staging after the move.
- Tags: test, history, draft, graph, move, branch, högerklick
- Calls: MainWindow.CommitContext (src/JustAnotherGitGui/Views/CommitActions.cs:13), MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:50)

#### method WindowTests.CommitWarningSupportsCancellationAndBothDestinations
- Location: tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:20
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningSupportsCancellationAndBothDestinations(string branch, bool direct)
- Summary: Checks the saved preference, shortcut cancellation, button confirmation, staged contents and follow-up commits.
- Tags: test, commit, main, master, cancel, branch, staged
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271)

#### method WindowTests.CommitWarningKeepsAPendingMergeOnItsOwnBranch
- Location: tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:111
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningKeepsAPendingMergeOnItsOwnBranch()
- Summary: Verifies explicit merge completion without offering a branch switch.
- Tags: test, merge, warning, commit, main
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:271)

## src/JustAnotherGitGui/Views/WelcomeGraph.cs

### class WelcomeGraph
- Location: src/JustAnotherGitGui/Views/WelcomeGraph.cs:8
- Namespace: JustAnotherGitGui.Views
- Anchor: public sealed class WelcomeGraph : Control
- Summary: Draws the welcome page branch illustration in a single scalable vector control.
- Tags: welcome, start, illustration, graph, startsida, graf, Avalonia

#### method WelcomeGraph.Render
- Location: src/JustAnotherGitGui/Views/WelcomeGraph.cs:28
- Namespace: JustAnotherGitGui.Views
- Anchor: public override void Render(DrawingContext context)
- Summary: Draws the dotted grid and connected commits behind the central Git mark.
- Tags: drawing, vector, branch, startsida, commit, linjer

## tests/JustAnotherGitGui.Tests/WelcomeTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/WelcomeTests.cs:16
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Checks welcome layout, shortcuts and folder drops in headless windows backed by real temporary repositories.
- Tags: tests, Avalonia, welcome, startsida, headless

#### method WindowTests.WelcomeOffersLocalCloneAndGitHubActionsOnlyBeforeOpening
- Location: tests/JustAnotherGitGui.Tests/WelcomeTests.cs:19
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WelcomeOffersLocalCloneAndGitHubActionsOnlyBeforeOpening()
- Summary: Checks welcome actions and shortcuts, verifies that Settings opens only through More actions, and checks status after opening.
- Tags: welcome, clone, GitHub, Ctrl O, test, startsida, inställningar, settings, more actions
- Calls: MainWindow.Shortcut (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:153), MainWindow.Settings (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:314)

#### method WindowTests.WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles
- Location: tests/JustAnotherGitGui.Tests/WelcomeTests.cs:138
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles()
- Summary: Exercises folder drag feedback, rejected file and multiple drops, error recovery and opening from a subfolder.
- Tags: drag, drop, files, folder, test, startsida, dra, släpp
- Calls: MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:224), MainWindow.WelcomeDragOver (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:215)

#### method WindowTests.WelcomeClonesALocalRepositoryUsingTheKeyboard
- Location: tests/JustAnotherGitGui.Tests/WelcomeTests.cs:95
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WelcomeClonesALocalRepositoryUsingTheKeyboard()
- Summary: Confirms focus, replacing a proposed directory name and opening a fresh local clone through the start page shortcut.
- Tags: test, clone, folder, keyboard, genväg, startsida, klona
- Calls: MainWindow.Ask (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:341), MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15)

## tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:13
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Exercises GitHub menu navigation, sign-in, publish review and modal sizes with mock HTTP.
- Tags: dialog, GitHub, test

#### method WindowTests.OpenGitHub
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:54
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void OpenGitHub(MainWindow view, string action = "GitHubAction")

#### method WindowTests.Answer
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:61
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task Answer(MainWindow view, string title, string action,

#### method WindowTests.DeviceLoginClearsCodesAndSupportsSessionSignOut
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:79
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceLoginClearsCodesAndSupportsSessionSignOut(string outcome)

#### method WindowTests.PublishReviewsInitialCommitAndVisibility
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:300
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishReviewsInitialCommitAndVisibility(bool hidden, bool changeAfterReview)

### class TestAccounts
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:15
- Namespace: JustAnotherGitGui.Tests
- Anchor: private sealed class TestAccounts : IAccountStore
- Summary: Simulates the keyring in memory without touching desktop credentials.
- Tags: keyring, nyckelring

#### method TestAccounts.Load
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:21
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task<Account?> Load(CancellationToken ct)

#### method TestAccounts.Save
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:28
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task Save(Account account, CancellationToken ct)

#### method TestAccounts.Delete
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:35
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task Delete(CancellationToken ct)

#### method WindowTests.CheckSignInPrivacy
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:43
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void CheckSignInPrivacy(Sandbox sandbox, MainViewModel vm)

#### method WindowTests.RememberedGitHubSignInSurvivesRestartUntilSignOut
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:155
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RememberedGitHubSignInSurvivesRestartUntilSignOut()
- Summary: Checks device login, restart, sign-out and privacy of configuration and activity logs.
- Tags: GitHub, restart, omstart, sekretess

#### method WindowTests.LockedKeyringAllowsLocalWorkAndRetry
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:246
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LockedKeyringAllowsLocalWorkAndRetry()

#### method WindowTests.LoadSavedGitHubSignInCanRetryAfterMissingCredential
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:204
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LoadSavedGitHubSignInCanRetryAfterMissingCredential()

## src/JustAnotherGitGui/Views/FileList.axaml.cs

### class FileList
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:11
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class FileList : ListBox
- Summary: Virtualizes change and folder rows and routes selection, expansion and explicit file actions.
- Tags: file tree, trädvy, ändrade filer

#### method FileList.FileList
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:35
- Namespace: JustAnotherGitGui.Views
- Anchor: public FileList()

#### method FileList.ResetTree
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:51
- Namespace: JustAnotherGitGui.Views
- Anchor: public void ResetTree() => tree = new();

#### method FileList.Update
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:53
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Update(Change[] files, bool showTree, Change? selected, string? filter = null)
- Summary: Synchronizes the projected rows and selected file.
- Tags: file tree, trädvy, ändrade filer
- Calls: FileTree.Update (src/JustAnotherGitGui/Models/FileTree.cs:89)

#### method FileList.ExpandAll
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:64
- Namespace: JustAnotherGitGui.Views
- Anchor: public void ExpandAll(bool expand)

#### method FileList.RefreshRows
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:70
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RefreshRows(IFileRow? folder)

#### method FileList.ToggleFolder
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:92
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ToggleFolder(object? sender, RoutedEventArgs e)

#### method FileList.FolderKey
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:102
- Namespace: JustAnotherGitGui.Views
- Anchor: private void FolderKey(object? sender, KeyEventArgs e)

#### method FileList.HandledTap
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:114
- Namespace: JustAnotherGitGui.Views
- Anchor: private void HandledTap(object? sender, TappedEventArgs e) => e.Handled = true;

#### method FileList.ToggleFile
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:116
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ToggleFile(object? sender, RoutedEventArgs e)

## src/JustAnotherGitGui/Models/FileTree.cs

### interface IFileRow
- Location: src/JustAnotherGitGui/Models/FileTree.cs:3
- Namespace: JustAnotherGitGui.Models
- Anchor: public interface IFileRow

### class FileTree
- Location: src/JustAnotherGitGui/Models/FileTree.cs:19
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class FileTree
- Summary: Groups literal Git paths, compacts directory chains and projects expanded rows with separate search state.
- Tags: file tree, trädvy, ändrade filer

### class IndentedFile
- Location: src/JustAnotherGitGui/Models/FileTree.cs:21
- Namespace: JustAnotherGitGui.Models
- Anchor: private sealed record IndentedFile(Change File, int Depth) : IFileRow

### class FolderRow
- Location: src/JustAnotherGitGui/Models/FileTree.cs:31
- Namespace: JustAnotherGitGui.Models
- Anchor: private sealed record FolderRow(Folder First, Folder Folder, string Name, int Depth, bool Expanded) : IFileRow

### class Folder
- Location: src/JustAnotherGitGui/Models/FileTree.cs:41
- Namespace: JustAnotherGitGui.Models
- Anchor: private sealed class Folder(string path)

#### method Folder.Add
- Location: src/JustAnotherGitGui/Models/FileTree.cs:50
- Namespace: JustAnotherGitGui.Models
- Anchor: public void Add(Change file)

#### method Folder.Descendants
- Location: src/JustAnotherGitGui/Models/FileTree.cs:72
- Namespace: JustAnotherGitGui.Models
- Anchor: public IEnumerable<Change> Descendants()

#### method FileTree.Update
- Location: src/JustAnotherGitGui/Models/FileTree.cs:89
- Namespace: JustAnotherGitGui.Models
- Anchor: public void Update(Change[] visible, bool showTree, string? query = null)
- Called-by: FileList.Update (src/JustAnotherGitGui/Views/FileList.axaml.cs:53)

#### method FileTree.Toggle
- Location: src/JustAnotherGitGui/Models/FileTree.cs:112
- Namespace: JustAnotherGitGui.Models
- Anchor: public void Toggle(IFileRow row)

#### method FileTree.ExpandAll
- Location: src/JustAnotherGitGui/Models/FileTree.cs:127
- Namespace: JustAnotherGitGui.Models
- Anchor: public void ExpandAll(bool expand)

#### method FileTree.Render
- Location: src/JustAnotherGitGui/Models/FileTree.cs:143
- Namespace: JustAnotherGitGui.Models
- Anchor: private void Render()

## tests/JustAnotherGitGui.Tests/FileTreeTests.cs

### class FileTreeTests
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:13
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class FileTreeTests
- Summary: Checks compact grouping, expansion, selection, filtered Git operations, conflicts and history.
- Tags: file tree, trädvy, ändrade filer

#### method FileTreeTests.CompactsCountsAndRestoresAfterFiltering
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:16
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void CompactsCountsAndRestoresAfterFiltering()

#### method FileTreeTests.FolderSkipsConflictsAndNestedRepositoriesAndReportsGitErrors
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:46
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FolderSkipsConflictsAndNestedRepositoriesAndReportsGitErrors()

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:83
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests

#### method WindowTests.FileTreeSelectionAndDoubleClick
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:88
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FileTreeSelectionAndDoubleClick(bool tree)

#### method WindowTests.FileTreeWorkspaceAndHistory
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:132
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FileTreeWorkspaceAndHistory()

## src/JustAnotherGitGui/Views/HistoryView.axaml

### module CommitFileLayout
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml:117
- Summary: Displays historical files without working tree actions.
- Tags: file tree, trädvy, ändrade filer

## src/JustAnotherGitGui/Views/FileList.axaml

### module FileListLayout
- Location: src/JustAnotherGitGui/Views/FileList.axaml:1
- Summary: Keeps status, count and action columns visible beside a trimmed file name.
- Tags: file tree, trädvy, ändrade filer

## src/JustAnotherGitGui/Services/LinuxKeyring.cs

### class LinuxKeyring
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:7
- Namespace: JustAnotherGitGui.Services
- Anchor: internal static class LinuxKeyring
- Summary: Calls libsecret directly for cancellable Secret Service operations on the desktop keyring.
- Tags: GitHub, keyring, nyckelring, libsecret, secret-tool

#### method LinuxKeyring.Load
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:12
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Task<string?> Load(string target, CancellationToken ct) =>
- Called-by: AccountStore.Load (src/JustAnotherGitGui/Services/AccountStore.cs:19)

#### method LinuxKeyring.Save
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:22
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Task Save(string target, string json, CancellationToken ct) =>
- Called-by: AccountStore.Save (src/JustAnotherGitGui/Services/AccountStore.cs:34)

#### method LinuxKeyring.Delete
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:31
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Task Delete(string target, CancellationToken ct) =>
- Called-by: AccountStore.Delete (src/JustAnotherGitGui/Services/AccountStore.cs:42)

#### method LinuxKeyring.Check
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:40
- Namespace: JustAnotherGitGui.Services
- Anchor: private static void Check(nint error, CancellationToken ct)

#### method LinuxKeyring.Run
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:48
- Namespace: JustAnotherGitGui.Services
- Anchor: private static Task<string?> Run(string target, CancellationToken ct, Func<nint, nint, string?> operation) =>

#### method LinuxKeyring.secret_password_lookupv_sync
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:77
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(Secret)] private static extern nint secret_password_lookupv_sync(nint schema, nint attributes, nint cancel, out nint error);

#### method LinuxKeyring.secret_password_storev_sync
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:78
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(Secret)] private static extern bool secret_password_storev_sync(nint schema, nint attributes, nint collection,

#### method LinuxKeyring.secret_password_clearv_sync
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:80
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(Secret)] private static extern bool secret_password_clearv_sync(nint schema, nint attributes, nint cancel, out nint error);

#### method LinuxKeyring.secret_password_free
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:81
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(Secret)] private static extern void secret_password_free(nint password);

#### method LinuxKeyring.g_hash_table_new
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:82
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(GLib)] private static extern nint g_hash_table_new(nint hash, nint equal);

#### method LinuxKeyring.g_hash_table_insert
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:83
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(GLib)] private static extern bool g_hash_table_insert(nint table, nint key, nint value);

#### method LinuxKeyring.g_hash_table_unref
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:84
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(GLib)] private static extern void g_hash_table_unref(nint table);

#### method LinuxKeyring.g_error_free
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:85
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport(GLib)] private static extern void g_error_free(nint error);

#### method LinuxKeyring.g_cancellable_new
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:86
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport("libgio-2.0.so.0")] private static extern nint g_cancellable_new();

#### method LinuxKeyring.g_cancellable_cancel
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:87
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport("libgio-2.0.so.0")] private static extern void g_cancellable_cancel(nint cancel);

#### method LinuxKeyring.g_object_unref
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:88
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport("libgobject-2.0.so.0")] private static extern void g_object_unref(nint obj);
