# Code Structure Index

## src/JustAnotherGitGui/Program.cs

### class Icons
- Location: src/JustAnotherGitGui/Program.cs:17
- Namespace: JustAnotherGitGui
- Anchor: public sealed class Icons : FontCollectionBase
- Summary: Loads the bundled symbol font for the toolbar and workspace.
- Tags: font, toolbar, ikoner

#### method Icons.Icons
- Location: src/JustAnotherGitGui/Program.cs:19
- Namespace: JustAnotherGitGui
- Anchor: public Icons()

### class App
- Location: src/JustAnotherGitGui/Program.cs:27
- Namespace: JustAnotherGitGui
- Anchor: public partial class App : Application
- Summary: Launches the live client or an isolated workspace with --demo or --demo-history.
- Tags: startup, demo, avalonia, demo-history, historik

#### method App.Main
- Location: src/JustAnotherGitGui/Program.cs:30
- Namespace: JustAnotherGitGui
- Anchor: public static void Main(string[] args)
- Summary: Configures X11 rendering, dark window decorations and the desktop lifetime.
- Tags: startup, x11, uppstart, prestanda

#### method App.Initialize
- Location: src/JustAnotherGitGui/Program.cs:51
- Namespace: JustAnotherGitGui
- Anchor: public override void Initialize() => AvaloniaXamlLoader.Load(this);

#### method App.OnFrameworkInitializationCompleted
- Location: src/JustAnotherGitGui/Program.cs:52
- Namespace: JustAnotherGitGui
- Anchor: public override void OnFrameworkInitializationCompleted()
- Summary: Starts the client or an isolated demo and maximizes either window when the desktop cannot fit its default size.
- Tags: demo, startup, startsida, compact, screen, display, liten skärm
- Calls: Storage.Default (src/JustAnotherGitGui/Services/Storage.cs:18), MainViewModel.Start (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:491)

#### method App.SetWindows10TitleBar
- Location: src/JustAnotherGitGui/Program.cs:89
- Namespace: JustAnotherGitGui
- Anchor: private static void SetWindows10TitleBar(Window window, RoutedEventArgs args)
- Summary: Applies a native dark frame to the workspace, demo and dialogs on Windows 10 before showing each window.
- Tags: dark, title bar, titlebar, caption, fönster, titelrad, mörkt, Windows 10, vit list
- Calls: App.DwmSetWindowAttribute

#### method App.DwmSetWindowAttribute
- Location: src/JustAnotherGitGui/Program.cs:104
- Namespace: JustAnotherGitGui
- Anchor: private static extern int DwmSetWindowAttribute(nint window, int attribute, in int value, int size);
- Summary: Calls Windows Desktop Window Manager to request a native dark title bar.
- Tags: DWM, win32, title bar, mörkt tema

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
- Called-by: MainViewModel.Render (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:281)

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
- Called-by: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:82), Repository.ShowCommit (src/JustAnotherGitGui/Services/History.cs:71), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:106)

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
- Summary: Carries a sample patch and selects which file statuses can be compared side by side.
- Tags: cansplit, helbredd

### class DemoData
- Location: src/JustAnotherGitGui/Models/DemoData.cs:16
- Namespace: JustAnotherGitGui.Models
- Anchor: internal static class DemoData
- Summary: Provides sample file changes and commits from the approved design.
- Tags: fixtures, exempeldata, demo, example

### class StatusReader
- Location: src/JustAnotherGitGui/Models/DemoData.cs:22
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class StatusReader

#### method StatusReader.HasChanges
- Location: src/JustAnotherGitGui/Models/DemoData.cs:36
- Namespace: JustAnotherGitGui.Models
- Anchor: public bool HasChanges(string status)

### class GitClient
- Location: src/JustAnotherGitGui/Models/DemoData.cs:62
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class GitClient

#### method DemoData.GetHistory
- Location: src/JustAnotherGitGui/Models/DemoData.cs:85
- Namespace: JustAnotherGitGui.Models
- Anchor: public string[] GetHistory()

### class RepositoryTests
- Location: src/JustAnotherGitGui/Models/DemoData.cs:94
- Namespace: JustAnotherGitGui.Models
- Anchor: public class RepositoryTests

#### method RepositoryTests.OnKeyDown
- Location: src/JustAnotherGitGui/Models/DemoData.cs:122
- Namespace: JustAnotherGitGui.Models
- Anchor: private void OnKeyDown(KeyEventArgs e)

#### method RepositoryTests.Open
- Location: src/JustAnotherGitGui/Models/DemoData.cs:155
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
- Anchor: public static Control Render(DemoFile file, bool preferSplit)
- Summary: Shows single-version demo files at full width and honors the selected mode on modified files.
- Tags: demo, patch, diff, rader, helbredd
- Calls: PatchRow.Parse (src/JustAnotherGitGui/Models/Patch.cs:43), PatchVisuals.Line (src/JustAnotherGitGui/Views/PatchVisuals.cs:105), PatchVisuals.RenderRow (src/JustAnotherGitGui/Views/PatchVisuals.cs:31)
- Called-by: DemoWindow.ShowDiff (src/JustAnotherGitGui/Views/DemoWindow.axaml.cs:53)

#### method DemoPatch.Text
- Location: src/JustAnotherGitGui/Views/DemoPatch.cs:48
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
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:71
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task Workspace()
- Summary: Exercises staging, draft input and a real commit using keyboard shortcuts in the workspace.
- Tags: Ctrl+S, Ctrl+L, Ctrl+Enter, kortkommandon

#### method WindowTests.LocalDemo
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1030
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task LocalDemo() => Session.Value.Dispatch(() =>
- Summary: Checks the demo workspace, full-width additions, comparison state, staging and history.
- Tags: demo, diff, helbredd

#### method WindowTests.Idle
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1649
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task Idle(MainViewModel vm)
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:103), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:243)

#### method WindowTests.Capture
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1656
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void Capture(Window view, string name)
- Called-by: WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:332), WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:281)

#### method WindowTests.WorkspaceButtons
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:471
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WorkspaceButtons()

#### method WindowTests.BranchPickerKeepsWorkspaceActive
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:854
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BranchPickerKeepsWorkspaceActive()
- Summary: Checks branch filtering, dismissal and real checkout while preserving edits and the draft.
- Tags: branch selector, grenbyte, UI

#### method WindowTests.RepositoryPickerDistinguishesIdenticalNames
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:526
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RepositoryPickerDistinguishesIdenticalNames()
- Summary: Switches by path between identically named repositories and verifies both drafts.
- Tags: repoväljare, utkast

#### method WindowTests.ToolbarFormsOnlyApplyOnConfirmation
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:567
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ToolbarFormsOnlyApplyOnConfirmation()
- Summary: Checks cancellation, version validation, branch restrictions and local tag and origin creation.
- Tags: meny, taggar, remote

#### method WindowTests.HistoryPreview
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:981
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task HistoryPreview() => Session.Value.Dispatch(() =>
- Summary: Verifies sample history selection, file previews, diff mode and draft preservation.
- Tags: demo, historik, graf
- Calls: DemoViewModel.ExpandHistory, DemoViewModel.Commit, WindowTests.Capture

#### method WindowTests.LiveHistoryKeepsWorkspaceAndLoadsSelectedPatch
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:912
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LiveHistoryKeepsWorkspaceAndLoadsSelectedPatch()
- Summary: Checks single-version and modified historical files, rapid file selection, refresh and return to the draft and mixed index.
- Tags: historik, graf, test
- Calls: MainViewModel.Inspect, MainViewModel.Reload, MainViewModel.ExpandHistory, WindowTests.CheckFullWidthLine (tests/JustAnotherGitGui.Tests/WindowTests.cs:315)

#### method WindowTests.SlowCommitKeepsWindowResponsive
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1528
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SlowCommitKeepsWindowResponsive(bool cancel)
- Summary: Exercises cancellation and failure through a delayed Git hook.
- Tags: cancel, recovery

#### method WindowTests.ReturningToWorkspaceHonorsRefreshPreference
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1592
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReturningToWorkspaceHonorsRefreshPreference()
- Summary: Checks the window activation handler with refresh enabled and disabled.
- Tags: focus, activation

#### method WindowTests.Until
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1643
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task Until(Func<bool> condition)

#### method WindowTests.SyncButtonsRecoverFromRejectedPushAndBlockedPull
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:680
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SyncButtonsRecoverFromRejectedPushAndBlockedPull()
- Summary: Exercises the real toolbar and Git against a local bare remote.
- Tags: sync, fetch, pull, push

#### method WindowTests.BranchPickerConfirmsDirtyCreationAndMergedCleanup
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:756
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BranchPickerConfirmsDirtyCreationAndMergedCleanup()
- Summary: Checks confirmation, cancellation and retention of drafts and local changes.
- Tags: branch, cleanup

#### method WindowTests.DiscardDialogRequiresConfirmationAndRejectsLateEdits
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1444
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DiscardDialogRequiresConfirmationAndRejectsLateEdits()
- Summary: Checks delete and discard labels, staged-copy wording, cancellation, stale edits and deletion of staged and untracked files.
- Tags: discard, stale state, delete, restore, radera

#### method WindowTests.ResetDialogConfirmsDivergenceAndOptionalCleanup
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1101
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetDialogConfirmsDivergenceAndOptionalCleanup(bool clean)
- Summary: Checks cancellation, reset, Push badge and optional cleanup on diverged branches.
- Tags: reset, återställning, push badge

#### method WindowTests.ResolveMultipleConflictsPreviewsAndStagesOnlyChosenLines
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1195
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResolveMultipleConflictsPreviewsAndStagesOnlyChosenLines(bool manual)
- Summary: Checks cancellation, manual edits, combining sides, draft retention and staging only the intended file.
- Tags: resolve, mixed, konflikthantering, avbryt

#### method WindowTests.RefreshShortcutsAndActivityLogKeepTheDraft
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:638
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RefreshShortcutsAndActivityLogKeepTheDraft()
- Summary: Checks that F5, Ctrl+R and opening the activity log preserve the draft.
- Tags: refresh, shortcuts, uppdatera

#### method WindowTests.MergeEditorScrollsUnequalSidesTogetherAndKeepsResultInView
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:1392
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorScrollsUnequalSidesTogetherAndKeepsResultInView()
- Summary: Verifies aligned sources, deduplication and accepting a deletion while jumping between unequal blocks.
- Tags: scroll, blockhöjd, radering

#### method WindowTests.FileListFollowsRapidMouseAndKeyboardSelectionAndStagesOnlySelectedPaths
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:428
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FileListFollowsRapidMouseAndKeyboardSelectionAndStagesOnlySelectedPaths()
- Summary: Checks fast mouse to keyboard navigation and staging a Ctrl-click selection in the live file list.
- Tags: ui, avalonia, filbyte, flerval, stage

#### method WindowTests.FilteredActionsExplainHiddenFilesAndCommitRequirements
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:369
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FilteredActionsExplainHiddenFilesAndCommitRequirements()
- Summary: Checks matching counts, disabled bulk actions and the whole-index commit hint.
- Tags: filter, hidden, dolda

#### method WindowTests.DiffOptionsRevealPatchMetadataWithoutChangingTheSelection
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:327
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DiffOptionsRevealPatchMetadataWithoutChangingTheSelection()
- Summary: Verifies optional Git headers in patch previews with a stable selection.
- Tags: diff, patch, metadata

#### method WindowTests.SmallDesktopKeepsPushCountAndCommitButtonInView
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:131
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SmallDesktopKeepsPushCountAndCommitButtonInView()
- Summary: Checks Push, More actions and Commit bounds at 960 × 620 with long repository and branch names.
- Tags: small screen, compact, push, liten skärm

#### method WindowTests.SplitDiffKeepsColumnsAlignedWithLongLines
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:173
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SplitDiffKeepsColumnsAlignedWithLongLines(bool existing, bool replacement)
- Summary: Checks new files, insertions into existing empty files and replacements with long, scrolled or wrapped lines.
- Tags: readme.md, sidrullning, radnummer, radbrytning, regression

#### method WindowTests.AddedAndDeletedFilesUseFullWidthAndKeepTheComparisonMode
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:254
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task AddedAndDeletedFilesUseFullWidthAndKeepTheComparisonMode()
- Summary: Verifies full-width additions and deletions before and after staging, then restores the selected mode on a modified file.
- Tags: diff, untracked, helbredd, radnummer
- Calls: WindowTests.CheckFullWidthLine (tests/JustAnotherGitGui.Tests/WindowTests.cs:315)

#### method WindowTests.CheckFullWidthLine
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:315
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void CheckFullWidthLine(ListBox patch, string marker, string content)
- Summary: Checks the first line number, sign and width of a single-version preview.
- Tags: diff, helbredd, radnummer
- Called-by: WindowTests.AddedAndDeletedFilesUseFullWidthAndKeepTheComparisonMode (tests/JustAnotherGitGui.Tests/WindowTests.cs:254), WindowTests.LiveHistoryKeepsWorkspaceAndLoadsSelectedPatch (tests/JustAnotherGitGui.Tests/WindowTests.cs:912)

#### method WindowTests.MenuActionsFollowTheActiveBranchAndOrigin
- Location: tests/JustAnotherGitGui.Tests/WindowTests.cs:25
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MenuActionsFollowTheActiveBranchAndOrigin()
- Summary: Checks menu visibility on initial, local, GitHub and detached branches.
- Tags: toolbar, menu, meny

## src/JustAnotherGitGui/ViewModels/MainViewModel.cs

### class Tab
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:9
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed class Tab(string path, string gitDirectory)
- Summary: Stores the checkout location, selected file and in-memory commit draft for an open repository.
- Tags: flik, gitdir, utkast

### class MainViewModel
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:25
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed partial class MainViewModel(Storage storage, IAccountStore? accounts = null) : ObservableObject
- Summary: Coordinates live Git operations, filtered pending and staged changes, preferences and history.
- Tags: workspace, commit, historik, file tree, trädvy, ändrade filer

#### method MainViewModel.ToggleSplit
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:159
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleSplit() => Split = !Split;

#### method MainViewModel.ToggleSidebar
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:160
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleSidebar() => Sidebar = !Sidebar;

#### method MainViewModel.ToggleHistory
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:161
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public void ToggleHistory() { HistoryOpen = !HistoryOpen; FullHistory = false; }

#### method MainViewModel.ExpandHistory
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:162
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public void ExpandHistory() { FullHistory = !FullHistory; HistoryOpen = true; }

#### method MainViewModel.MoreHistory
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:163
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public Task MoreHistory() => Run("History", ct => LoadPage(new Repository(Root, ct)), false);

#### method MainViewModel.LoadPage
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:165
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task LoadPage(Repository repo)

#### method MainViewModel.Filtered
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:204
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private Change[] Filtered(Change[] files, Change[] previous)
- Summary: Narrows working or staged files while reusing the existing array if visible changes are identical.
- Tags: filter, stage, filtrera
- Called-by: MainViewModel.UpdateVisibleFiles (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:247)

#### method MainViewModel.OnBusyChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:212
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnBusyChanged(bool value) => UpdateCommit();

#### method MainViewModel.OnSummaryChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:218
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSummaryChanged(string value)

#### method MainViewModel.OnBodyChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:223
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnBodyChanged(string value) { if (Active != null) Active.Body = value; }

#### method MainViewModel.OnFilterChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:224
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnFilterChanged(string value)

#### method MainViewModel.OnRowsChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:232
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnRowsChanged(PatchRow[] value)

#### method MainViewModel.OnSplitChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:237
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSplitChanged(bool value) => Render();

#### method MainViewModel.OnSelectedChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:239
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSelectedChanged(Change? value)

#### method MainViewModel.Render
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:281
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void Render() => (Rows, PreviewNotice) = PatchRow.Preview(patch, Split, ShowPatchMetadata);
- Summary: Renders the current working patch with split mode and optional file headers.
- Tags: patch, diff metadata
- Calls: PatchRow.Preview (src/JustAnotherGitGui/Models/Patch.cs:7)

#### method MainViewModel.Preview
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:290
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task Preview(Change? file, bool refresh = false, CancellationToken token = default)
- Summary: Cancels a superseded preview and links Git diff cancellation to the parent refresh.
- Tags: selection, filbyte, förhandsvisning, diff, preview, avbryt, cancellation
- Calls: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:82)
- Called-by: MainViewModel.Refresh (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:414)

#### method MainViewModel.Report
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:327
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Report(string message, bool error = false)
- Summary: Masks the current GitHub token and sensitive error fields before adding a message to the bounded session log.
- Tags: activity, status, aktivitetslogg
- Calls: FailureLog.Redact (src/JustAnotherGitGui/Services/FailureLog.cs:24)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338)

#### method MainViewModel.Run
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Run(string label, Func<CancellationToken, Task> work, bool refresh = true, bool reportProgress = true)
- Summary: Reports cancellable operations, optionally remembers failed action names, then refreshes repository state.
- Tags: operation, error handling, fel
- Calls: MainViewModel.Report (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:327), Storage.Failures (src/JustAnotherGitGui/Services/Storage.cs:16), FailureLog.Record (src/JustAnotherGitGui/Services/FailureLog.cs:32), MainViewModel.Refresh (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:414)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41), MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:193), MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:218), MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61), MainViewModel.Start (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:491), MainViewModel.RefreshOnFocus (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:385), MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:373)

#### method MainViewModel.Use
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:373
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task Use(string label, Func<Repository, Task> work) =>
- Summary: Runs a Git action after checking the active tab and its original checkout location.
- Tags: gitdir, flik, verifiering
- Calls: Tab.CheckedRepository (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:17), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41), MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387), MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63)

#### method MainViewModel.Cancel
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:382
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public void Cancel() => operation?.Cancel();

#### method MainViewModel.Reload
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:383
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public Task Reload() => HasRepo ? Run("Refresh", Refresh, false) : Task.CompletedTask;

#### method MainViewModel.Commit
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task Commit() => !CanCommit ? Task.CompletedTask : Use("Commit", async repo =>
- Summary: Passes the displayed state to Git even when branch warnings are off and preserves drafts on rejection.
- Tags: merge, commit, konfliktspärr, guard, warning, draft, ctrl enter, varning, main, master, index, utkast
- Calls: MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:373), Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:175), Repository.CheckCommit (src/JustAnotherGitGui/Services/Repository.cs:163)
- Called-by: WindowTests.CommitWarningSupportsCancellationAndBothDestinations (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:20), WindowTests.CommitWarningKeepsAPendingMergeOnItsOwnBranch (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:111), WorkspaceTests.CommitWarningProtectsTheFirstCommitAndRetainsDraftAfterRejection (tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:228), WorkspaceTests.CommitWarningStopsWhenBranchOrStagedContentsChange (tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:269), WorkspaceTests.ExternalCheckoutCannotBypassTheCommitWarning (tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:302)

#### method MainViewModel.Toggle
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:405
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task Toggle(IEnumerable<Change> selection)
- Called-by: MainWindow.ToggleFile (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:258)

#### method MainViewModel.Refresh
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:414
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Refresh(CancellationToken token)
- Summary: Keeps file selection, awaits cancellable previews and reloads recent history when the shown tip differs.
- Tags: prestanda, uppdatering, selection, refresh, avbryt, diff, history
- Calls: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34), MainViewModel.Preview (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:290)
- Called-by: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainViewModel.RefreshOnFocus (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:385)

#### method MainViewModel.Select
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:455
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Select(Tab? tab)

#### method MainViewModel.SwitchTo
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:476
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task SwitchTo(Tab tab) => Run("Switch repository", _ =>

#### method MainViewModel.Open
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:482
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Open(string path, CancellationToken token, bool requireRoot = false)
- Summary: Locates an explicitly selected folder or requires an exact saved checkout before restoring its tab.
- Tags: session, tab, flik, checkout, flikar, reporot
- Calls: Repository.FindRoot (src/JustAnotherGitGui/Services/Repository.cs:10), Repository.Locate (src/JustAnotherGitGui/Services/Repository.cs:13)
- Called-by: MainWindow.OpenLocalFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199), MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15), MainViewModel.Start (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:491)

#### method MainViewModel.Start
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:491
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task Start(string? folder)
- Summary: Restores settings, tabs and sign-in preferences before enabling session saves, protecting interrupted restores.
- Tags: startup, restore, welcome, tabs, session, startsida, återställ, recovery, återställning
- Calls: MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:482), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainViewModel.LoadSignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:566)
- Called-by: App.OnFrameworkInitializationCompleted (src/JustAnotherGitGui/Program.cs:52)

#### method MainViewModel.Save
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:558
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Save()
- Summary: Persists open tabs, active path and credential preference after a valid startup.
- Tags: session, save, flikar
- Calls: Storage.Write (src/JustAnotherGitGui/Services/Storage.cs:60)
- Called-by: MainViewModel.Close (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:551)

#### method MainViewModel.Configure
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:613
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Configure(Preferences preferences)
- Summary: Applies saved preferences while protecting unreadable settings against replacement.
- Tags: preferences, file tree, inställningar
- Calls: Storage.Write (src/JustAnotherGitGui/Services/Storage.cs:60)
- Called-by: MainWindow.Settings (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:312)

#### method MainViewModel.Inspect
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:86
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Inspect(string hash)

#### method MainViewModel.OnFullHistoryChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:92
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnFullHistoryChanged(bool value)
- Tags: graf, historik
- Calls: HistoryViewModel.Show, HistoryViewModel.Close

#### method MainViewModel.UpdateVisibleFiles
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:247
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void UpdateVisibleFiles()
- Summary: Updates both file lists before notifying bindings.
- Tags: performance, prestanda, workspace
- Calls: MainViewModel.Filtered (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:204)
- Called-by: MainViewModel.SetState (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:261)

#### method MainViewModel.SetState
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:261
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void SetState(Snapshot state)
- Summary: Retains unchanged file lists on refresh while publishing current branch, merge and tracking state.
- Tags: performance, prestanda, workspace
- Calls: MainViewModel.UpdateVisibleFiles (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:247)

#### method MainViewModel.ClearPreview
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:283
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void ClearPreview(string notice = "")

#### method MainViewModel.ApplyView
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:607
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void ApplyView()

#### method MainViewModel.LoadSignIn
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:566
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task LoadSignIn(CancellationToken ct)
- Summary: Restores the remembered GitHub account locally and clears the preference when the entry is missing.
- Tags: restart, GitHub, omstart, nyckelring
- Calls: IAccountStore.Load (src/JustAnotherGitGui/Services/AccountStore.cs:9)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61), MainViewModel.Start (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:491)

#### method MainViewModel.SignIn
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:573
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task SignIn(Account user, bool remember, CancellationToken ct)
- Summary: Keeps a GitHub session in memory and persists it only on request, reporting keyring failures.
- Tags: GitHub, inloggning
- Calls: IAccountStore.Save (src/JustAnotherGitGui/Services/AccountStore.cs:10)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61)

#### method MainViewModel.SignOut
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:590
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public async Task SignOut(CancellationToken ct)
- Summary: Ends the local session and removes the saved credential when applicable.
- Tags: GitHub, utloggning
- Calls: IAccountStore.Delete (src/JustAnotherGitGui/Services/AccountStore.cs:11)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61)

#### method MainViewModel.VisibleCount
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:56
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private static string VisibleCount(int count, int total) => count == total ? count.ToString() : $"{count}/{total}";
- Summary: Shows matching and total counts when a filter hides paths.
- Tags: filtered count, antal

#### method MainViewModel.UpdateCommit
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:213
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void UpdateCommit()
- Summary: Updates commit command availability and the explanation for its current state.
- Tags: tooltip, commit, hjälptext

#### method MainViewModel.Close
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:551
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Close()
- Summary: Saves the session and cancels active preview and history work on window close.
- Tags: shutdown, stäng, windows
- Calls: MainViewModel.Save (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:558), HistoryViewModel.Close (src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:42)

#### method MainViewModel.RefreshOnFocus
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:385
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task RefreshOnFocus() => Run("Refresh", Refresh, refresh: false, reportProgress: false);
- Summary: Refreshes silently on activation to preserve action feedback across modal dialogs.
- Tags: focus, refresh, uppdatera
- Calls: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainViewModel.Refresh (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:414)

#### method MainViewModel.OnShowPatchMetadataChanged
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:238
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnShowPatchMetadataChanged(bool value) => Render();

#### method Tab.CheckedRepository
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:17
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: internal async Task<Repository> CheckedRepository(CancellationToken token)
- Summary: Verifies that Git still uses the expected root and administrative directory for this tab.
- Tags: flik, fel arbetskopia
- Calls: Repository.CheckLocation (src/JustAnotherGitGui/Services/Repository.cs:24)
- Called-by: MainWindow.PullRequest (src/JustAnotherGitGui/Views/GitHubActions.cs:15), MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:373)

#### method MainViewModel.Push
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:110
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: internal async Task Push(Repository repo, GitHub github)
- Summary: Offers the PR shortcut only on signed-in pushes to a single GitHub target with a different default branch.
- Tags: push, GitHub, pull request
- Calls: GitHub.DefaultBranch (src/JustAnotherGitGui/Services/GitHub.cs:179)
- Called-by: MainWindow.Push (src/JustAnotherGitGui/Views/RepositoryActions.cs:32)

#### method MainViewModel.ClearPush
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:134
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private void ClearPush()

#### method MainViewModel.PullRequestTarget
- Location: src/JustAnotherGitGui/ViewModels/MainViewModel.cs:140
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: internal async Task<string?> PullRequestTarget(Repository repo)
- Summary: Checks the effective push URL against the successful push before offering or opening a PR.
- Tags: pushurl, GitHub
- Called-by: MainWindow.PullRequest (src/JustAnotherGitGui/Views/GitHubActions.cs:15)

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
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:95
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ModelChanged(object? sender, PropertyChangedEventArgs e)

#### method MainWindow.ArrangeFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:126
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ArrangeFiles()

#### method MainWindow.ArrangeHistory
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:134
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ArrangeHistory()

#### method MainWindow.UpdatePatchTemplate
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:140
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdatePatchTemplate()
- Summary: Applies wrapping and the current file status to each patch row without changing the chosen comparison mode.
- Tags: diff, cansplit, helbredd
- Calls: PatchVisuals.RenderRow (src/JustAnotherGitGui/Views/PatchVisuals.cs:31)

#### method MainWindow.Shortcut
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:147
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Shortcut(object? sender, KeyEventArgs e)
- Summary: Routes open and clone shortcuts only on the welcome page and preserves workspace shortcuts and cancellation.
- Tags: shortcut, keyboard, startsida, ctrl o, kortkommandon
- Calls: MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:193), MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9)
- Called-by: WindowTests.WelcomeOffersLocalCloneAndGitHubActionsOnlyBeforeOpening (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:19)

#### method MainWindow.CloseTab
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:176
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void CloseTab(object? sender, RoutedEventArgs e)

#### method MainWindow.OpenFolder
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:193
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void OpenFolder(object? sender, RoutedEventArgs e) => await VM.Run("Open", async ct =>
- Summary: Opens a chosen local repository and reports cancellation without changing tabs.
- Tags: folder, welcome, open, browse, öppna mapp
- Calls: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainWindow.OpenLocalFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199)
- Called-by: Welcome (src/JustAnotherGitGui/Views/MainWindow.axaml:290), MainWindow.Shortcut (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:147)

#### method MainWindow.FileSelected
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:234
- Namespace: JustAnotherGitGui.Views
- Anchor: private void FileSelected(Change selected)

#### method MainWindow.ToggleSelection
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:242
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task ToggleSelection()

#### method MainWindow.DoubleStage
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:252
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void DoubleStage(object? sender, TappedEventArgs e)

#### method MainWindow.ToggleFile
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:258
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void ToggleFile(IFileRow row)
- Summary: Sends explicit folder paths to Git through the existing selection checks or opens a single conflict.
- Tags: file tree, trädvy, ändrade filer
- Calls: MainViewModel.Toggle (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:405)

#### method MainWindow.InspectCommit
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:264
- Namespace: JustAnotherGitGui.Views
- Anchor: private void InspectCommit(object? sender, RoutedEventArgs e)
- Summary: Opens a recent commit directly in All history.
- Tags: graf, historik
- Calls: MainViewModel.Inspect

#### method MainWindow.StageAll
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:269
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void StageAll(object? sender, RoutedEventArgs e) => await VM.Toggle(VM.Pending);

#### method MainWindow.UnstageAll
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:270
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void UnstageAll(object? sender, RoutedEventArgs e) => await VM.Toggle(VM.Staged);

#### method MainWindow.Prefix
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:272
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Prefix(object? sender, SelectionChangedEventArgs e)
- Summary: Applies the selected Conventional Commit prefix and refocuses the summary.
- Tags: prefix, scope, rubrik
- Calls: Repository.ApplyPrefix (src/JustAnotherGitGui/Services/Repository.cs:147)

#### method MainWindow.Discard
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:281
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Discard(object? sender, RoutedEventArgs e)
- Summary: Confirms file removal or restoration and reports cancellation.
- Tags: confirmation, discard
- Calls: Repository.PrepareDiscard (src/JustAnotherGitGui/Services/Repository.cs:261), Repository.Discard (src/JustAnotherGitGui/Services/Repository.cs:290)

#### method MainWindow.Undo
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:302
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Undo(object? sender, RoutedEventArgs e) => await UndoCommit(VM.State);
- Summary: Captures the displayed branch and commit before asking for confirmation.
- Tags: undo, ångra, branch, dialog
- Calls: Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:189)

#### method MainWindow.Settings
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:312
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Settings(object? sender, RoutedEventArgs e)
- Summary: Edits focus refresh, main and master warnings, Conventional Commits and custom scopes.
- Tags: settings, warn, preference, commit, huvudgren, varning
- Calls: MainViewModel.Configure (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:613)
- Called-by: WorkspaceLayout (src/JustAnotherGitGui/Views/MainWindow.axaml:1), WindowTests.WelcomeOffersLocalCloneAndGitHubActionsOnlyBeforeOpening (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:19)

#### method MainWindow.Activity
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:339
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Activity(object? sender, RoutedEventArgs e)
- Summary: Shows session activity, opens the current repository's saved failures and confirms clearing them.
- Tags: activity log, historik, fellogg
- Calls: FailureLog.Read (src/JustAnotherGitGui/Services/FailureLog.cs:28), FailureLog.Clear (src/JustAnotherGitGui/Services/FailureLog.cs:54), Storage.Failures (src/JustAnotherGitGui/Services/Storage.cs:16)

#### method MainWindow.Label
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:364
- Namespace: JustAnotherGitGui.Views
- Anchor: private static TextBlock Label(string text) => new() { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap };

#### method MainWindow.Input
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:365
- Namespace: JustAnotherGitGui.Views
- Anchor: private static TextBox Input(string hint, string text = "") => new() { PlaceholderText = hint, Text = text };

#### method MainWindow.Confirm
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:366
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task<bool> Confirm(string action, string message, DialogAction kind = DialogAction.Normal) =>

#### method MainWindow.Ask
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:369
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> Ask(string title, string hint, string initial = "")
- Summary: Focuses a single text prompt after activation so keyboard input can replace the proposed clone directory.
- Tags: clone, dialog, text input, focus, keyboard, klona, fokus
- Called-by: MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), WindowTests.WelcomeClonesALocalRepositoryUsingTheKeyboard (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:95)

#### method MainWindow.Choose
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:382
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> Choose(string title, string[] items)
- Summary: Selects a repository or file in a wide scrollable list.
- Tags: dialog, lista, bredd
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61)

#### method MainWindow.Dialog
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:402
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<bool> Dialog(string title, string action, DialogSize size, DialogAction kind, params Control[] children)

#### method MainWindow.PickFolder
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:190
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> PickFolder(string title) =>

#### method MainWindow.ActionDialog
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:409
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<Button?> ActionDialog(string title, DialogSize size, Control[] children,
- Summary: Renders sized modal windows with scrollable content, Octicons for actions and a fixed footer with text-only Cancel.
- Tags: dialog, choice, confirm, cancel, alternativ, bredd, storlek, modal, ikon, knappar, Octicons
- Called-by: MainWindow.BranchDialog (src/JustAnotherGitGui/Views/CommitActions.cs:94), MainWindow.GitHubChoices (src/JustAnotherGitGui/Views/GitHubActions.cs:42)

#### method MainWindow.WelcomeDragOver
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:209
- Namespace: JustAnotherGitGui.Views
- Anchor: private void WelcomeDragOver(object? sender, DragEventArgs e)
- Summary: Highlights supported file drags and never asks the drag source to move the folder.
- Tags: drag, copy, folder, welcome, dra, startsida
- Called-by: MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:218), WindowTests.WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:138)

#### method MainWindow.WelcomeDrop
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:218
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void WelcomeDrop(object? sender, DragEventArgs e)
- Summary: Accepts one local storage folder on the welcome page and opens its repository.
- Tags: drop, drag and drop, open, repository, folder, släpp, startsida
- Calls: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainWindow.OpenLocalFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199), MainWindow.WelcomeDragOver (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:209)
- Called-by: WindowTests.WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:138)

#### method MainWindow.OpenLocalFolder
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:199
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task OpenLocalFolder(string path, CancellationToken token)
- Summary: Resolves a selected or dropped folder through Git and keeps the folder name and diagnostic on failure.
- Tags: local, repository, Git, error, mapp, öppna
- Calls: MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:482)
- Called-by: MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:193), MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:218)

### enum DialogSize
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:396
- Namespace: JustAnotherGitGui.Views
- Anchor: private enum DialogSize { Small = 400, Medium = 520, Large = 800 }

### enum DialogAction
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:397
- Namespace: JustAnotherGitGui.Views
- Anchor: private enum DialogAction { Normal, Explicit, Destructive }

#### method MainWindow.UpdateFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:111
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateFiles()

#### method MainWindow.ChangeMode
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:118
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ChangeMode(object? sender, RoutedEventArgs e)

#### method MainWindow.ExpandFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:127
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ExpandFiles(bool expand)
- Stale: anchor not found in source

#### method MainWindow.CollapseFiles
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:125
- Namespace: JustAnotherGitGui.Views
- Anchor: private void CollapseFiles(object? sender, RoutedEventArgs e) => ExpandFiles(false);
- Stale: anchor not found in source

#### method MainWindow.LogText
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:390
- Namespace: JustAnotherGitGui.Views
- Anchor: private static TextBox LogText(string text) => new()

#### method MainWindow.UndoCommit
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:304
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task UndoCommit(Snapshot expected) => VM.Use("Undo", async repo =>
- Summary: Confirms undo against the selected branch and HEAD from either history menu.
- Tags: undo, ångra, last commit
- Called-by: MainWindow.CommitContext (src/JustAnotherGitGui/Views/CommitActions.cs:13)

#### method MainWindow.UpdateFolderToggle
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:128
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateFolderToggle()
- Summary: Hides the Source control toggle without folders and describes the next action for both lists.
- Stale: anchor not found in source
- Tags: source control, mappar, folder toggle

#### method MainWindow.ToggleFolders
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml.cs:137
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ToggleFolders(object? sender, RoutedEventArgs e)
- Summary: Expands both file trees if any folder is collapsed and otherwise collapses both.
- Stale: anchor not found in source
- Tags: folders, mappar

## src/JustAnotherGitGui/Models/Changes.cs

### class Change
- Location: src/JustAnotherGitGui/Models/Changes.cs:5
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record Change(string Path, char Code, bool Staged) : IFileRow
- Summary: Represents a staged or working file and exposes whether its Git status supports a split comparison.
- Tags: file tree, trädvy, ändrade filer, cansplit, status, added, deleted, helbredd

### class Snapshot
- Location: src/JustAnotherGitGui/Models/Changes.cs:25
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record Snapshot(string Branch, string Head, string Tracking, List<Change> Changes)
- Summary: Retains branch, commit and merge parent identity alongside visible changes and the exact staged modes, object IDs and paths.
- Tags: status, staging, merge, conflict, olöst, index, commit, stage, förhandsgranskning

#### method Snapshot.Parse
- Location: src/JustAnotherGitGui/Models/Changes.cs:34
- Namespace: JustAnotherGitGui.Models
- Anchor: public static Snapshot Parse(string raw)
- Summary: Splits NUL-delimited status records into field ranges and preserves literal path whitespace.
- Tags: performance, prestanda, workspace
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34)

### class CommitInfo
- Location: src/JustAnotherGitGui/Models/Changes.cs:166
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record CommitInfo(string Hash, string Summary, string Author, string Time, string Body)

#### method Snapshot.Read
- Location: src/JustAnotherGitGui/Models/Changes.cs:41
- Namespace: JustAnotherGitGui.Models
- Anchor: internal static async Task<Snapshot> Read(StreamReader output, Snapshot? previous)
- Summary: Reads complete status records in chunks and rejects an unfinished record.
- Tags: status, porcelain, minne, uppdatering
- Calls: StatusReader.Parse (src/JustAnotherGitGui/Models/Changes.cs:120)
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34), Repository.ReadState (src/JustAnotherGitGui/Services/Repository.cs:40)

### class StatusReader
- Location: src/JustAnotherGitGui/Models/Changes.cs:66
- Namespace: JustAnotherGitGui.Models
- Anchor: private sealed class StatusReader(List<Change> previous, List<Change>? files = null, string previousIndex = "")
- Summary: Accumulates branch information and reuses matching file entries during status refresh.
- Tags: git, status, filstatus, minne, parser

#### method StatusReader.Finish
- Location: src/JustAnotherGitGui/Models/Changes.cs:73
- Namespace: JustAnotherGitGui.Models
- Anchor: public Snapshot Finish() => new(branch, head, tracking, files ??

#### method StatusReader.Matches
- Location: src/JustAnotherGitGui/Models/Changes.cs:92
- Namespace: JustAnotherGitGui.Models
- Anchor: private bool Matches(int index, ReadOnlySpan<char> path, char code, bool staged) =>

#### method StatusReader.Add
- Location: src/JustAnotherGitGui/Models/Changes.cs:96
- Namespace: JustAnotherGitGui.Models
- Anchor: private void Add(ReadOnlySpan<char> path, char code, bool staged)
- Summary: Checks the literal path, status and index side before reusing a change without mutating the old list.
- Tags: refresh, återanvänd, status
- Called-by: StatusReader.Parse (src/JustAnotherGitGui/Models/Changes.cs:120)

#### method StatusReader.Parse
- Location: src/JustAnotherGitGui/Models/Changes.cs:120
- Namespace: JustAnotherGitGui.Models
- Anchor: public void Parse(ReadOnlySpan<char> records)
- Summary: Preserves staged mode, object ID and literal path separately from the visible change list.
- Tags: git, porcelain, status, konflikt, porcelain v2, staging
- Calls: StatusReader.Add (src/JustAnotherGitGui/Models/Changes.cs:96), StatusReader.AppendIndex (src/JustAnotherGitGui/Models/Changes.cs:81)
- Called-by: Snapshot.Read (src/JustAnotherGitGui/Models/Changes.cs:41)

#### method StatusReader.AppendIndex
- Location: src/JustAnotherGitGui/Models/Changes.cs:81
- Namespace: JustAnotherGitGui.Models
- Anchor: private void AppendIndex(ReadOnlySpan<char> value)
- Summary: Reuses the matching prefix of the last staged index while parsing Git porcelain v2.
- Tags: staged, index, mode, object id, refresh
- Called-by: StatusReader.Parse (src/JustAnotherGitGui/Models/Changes.cs:120)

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
- Anchor: internal static Control RenderRow(PatchRow row, bool split, bool wrap, bool canSplit = true)
- Summary: Renders new and deleted files at full width with one line number, or uses the chosen split or unified view for modifications.
- Tags: git diff, working tree, history, added, deleted, helbredd
- Calls: SplitRow.SplitRow (src/JustAnotherGitGui/Views/PatchVisuals.cs:59), PatchVisuals.Line (src/JustAnotherGitGui/Views/PatchVisuals.cs:105)
- Called-by: MainWindow.UpdatePatchTemplate (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:140), HistoryView.HistoryView (src/JustAnotherGitGui/Views/HistoryView.axaml.cs:12), DemoPatch.Render (src/JustAnotherGitGui/Views/DemoPatch.cs:14)

#### method PatchVisuals.Line
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:105
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static Control Line(string text, string lineNumber, bool wrap = false, string? secondNumber = null)
- Summary: Creates a line with an optional second number and keeps the gutter aligned with the first line of wrapped text.
- Tags: radnummer, radbrytning
- Calls: PatchVisuals.Highlight (src/JustAnotherGitGui/Views/PatchVisuals.cs:149)
- Called-by: DemoPatch.Render (src/JustAnotherGitGui/Views/DemoPatch.cs:14), PatchVisuals.RenderRow (src/JustAnotherGitGui/Views/PatchVisuals.cs:31), SplitRow.SplitRow (src/JustAnotherGitGui/Views/PatchVisuals.cs:59)

#### method PatchVisuals.Highlight
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:149
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static void Highlight(TextBlock code, string text)
- Summary: Uses plain text on lines without syntax tokens and styled runs for matched strings and keywords.
- Tags: syntax, färger, diff, patch
- Called-by: PatchVisuals.Line (src/JustAnotherGitGui/Views/PatchVisuals.cs:105)

### class SplitRow
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:52
- Namespace: JustAnotherGitGui.Views
- Anchor: private sealed class SplitRow : Panel
- Summary: Keeps both sides of a diff aligned with the visible center as long lines scroll.
- Tags: diff, radnummer, mittlinje, sidrullning, långa rader
- Extends: Panel (external)

#### method SplitRow.SplitRow
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:59
- Namespace: JustAnotherGitGui.Views
- Anchor: public SplitRow(PatchRow row, bool wrap)
- Calls: PatchVisuals.Line (src/JustAnotherGitGui/Views/PatchVisuals.cs:105)
- Called-by: PatchVisuals.RenderRow (src/JustAnotherGitGui/Views/PatchVisuals.cs:31)

#### method SplitRow.ViewportChanged
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:69
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
- Summary: Remeasures on resize and only rearranges when the horizontal offset changes.
- Tags: scrolling, resize

#### method SplitRow.MeasureOverride
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:77
- Namespace: JustAnotherGitGui.Views
- Anchor: protected override Size MeasureOverride(Size availableSize)
- Summary: Measures wrapped text at half width and sizes the horizontal scroll range to the longer side.
- Tags: diff, radbrytning

#### method SplitRow.ArrangeOverride
- Location: src/JustAnotherGitGui/Views/PatchVisuals.cs:90
- Namespace: JustAnotherGitGui.Views
- Anchor: protected override Size ArrangeOverride(Size finalSize)
- Summary: Clips both sides to their visible halves and keeps the divider centered during scrolling.
- Tags: gutter, clipping, kolumner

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
- Anchor: public async Task<string[]> Branches() =>
- Called-by: MainWindow.ShowBranches (src/JustAnotherGitGui/Views/BranchPicker.cs:31)

#### method Repository.Switch
- Location: src/JustAnotherGitGui/Services/Branches.cs:22
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Switch(string branch, bool create, Snapshot? expected = null)
- Summary: Checks the branch creation preview and protects ignored files during checkout.
- Tags: switch, create, branch, checkout, skapa gren
- Calls: Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:34), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:45), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: MainWindow.RunBranchAction (src/JustAnotherGitGui/Views/BranchPicker.cs:160)

#### method Repository.StaleBranches
- Location: src/JustAnotherGitGui/Services/Branches.cs:104
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string[]> StaleBranches()
- Summary: Finds merged branches with missing remote upstreams and excludes protected and checked-out branches.
- Tags: cleanup, upstream, worktree
- Called-by: MainWindow.ShowBranches (src/JustAnotherGitGui/Views/BranchPicker.cs:31), Repository.DeleteStaleBranch (src/JustAnotherGitGui/Services/Branches.cs:121)

#### method Repository.DeleteMerged
- Location: src/JustAnotherGitGui/Services/Branches.cs:128
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task DeleteMerged(string branch) => git.Run("branch", "-d", "--", branch);
- Called-by: MainWindow.RunBranchAction (src/JustAnotherGitGui/Views/BranchPicker.cs:160), Repository.DeleteStaleBranch (src/JustAnotherGitGui/Services/Branches.cs:121)

#### method Repository.ReadHistory
- Location: src/JustAnotherGitGui/Services/Branches.cs:131
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<CommitInfo[]> ReadHistory(string head, int skip, int count)

#### method Repository.AddOrigin
- Location: src/JustAnotherGitGui/Services/Branches.cs:146
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task AddOrigin(string url) => git.Run("remote", "add", "--", "origin", url);
- Called-by: Repository.PublishBranch (src/JustAnotherGitGui/Services/Publication.cs:56), MainWindow.RunAction (src/JustAnotherGitGui/Views/ToolbarMenus.cs:195)

#### method Repository.Origin
- Location: src/JustAnotherGitGui/Services/Branches.cs:147
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> Origin() => (await git.Run("remote", "get-url", "origin")).Trim();
- Called-by: GitHub.GitToken (src/JustAnotherGitGui/Services/GitHub.cs:38), Repository.CanRollBackTag (src/JustAnotherGitGui/Services/Branches.cs:281)

#### method Repository.HasOrigin
- Location: src/JustAnotherGitGui/Services/Branches.cs:149
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<bool> HasOrigin() => Lines(await git.Run("remote")).Contains("origin");
- Called-by: Repository.Push (src/JustAnotherGitGui/Services/Branches.cs:167), Repository.ReviewPublication (src/JustAnotherGitGui/Services/Publication.cs:10), GitHub.GitToken (src/JustAnotherGitGui/Services/GitHub.cs:38)

#### method Repository.Clone
- Location: src/JustAnotherGitGui/Services/Branches.cs:151
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Task Clone(string url, string destination, CancellationToken token, string? auth = null)
- Summary: Requires an unused destination name and rejects existing or dangling directory links.
- Tags: klona, symlänk, katalog

#### method Repository.Fetch
- Location: src/JustAnotherGitGui/Services/Branches.cs:160
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Fetch(string? auth = null) => git.Execute(["fetch", "--prune", "origin"], githubToken: auth);

#### method Repository.Pull
- Location: src/JustAnotherGitGui/Services/Branches.cs:161
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Pull(string? auth = null, Snapshot? expected = null)
- Summary: Rechecks the displayed branch and commit before pulling updates.
- Tags: hämta, inaktuell gren, head
- Calls: Repository.CheckHead (src/JustAnotherGitGui/Services/Branches.cs:14)
- Called-by: MainWindow.Pull (src/JustAnotherGitGui/Views/RepositoryActions.cs:33)

#### method Repository.Push
- Location: src/JustAnotherGitGui/Services/Branches.cs:167
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Push(string? auth = null, string? expectedBranch = null)
- Summary: Publishes the current local branch under the same name on origin and configures upstream tracking, including single-branch clones.
- Tags: push, origin, upstream
- Calls: Repository.HasOrigin (src/JustAnotherGitGui/Services/Branches.cs:149)
- Called-by: MainWindow.Push (src/JustAnotherGitGui/Views/RepositoryActions.cs:32)

#### method Repository.Tag
- Location: src/JustAnotherGitGui/Services/Branches.cs:238
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Tag(string name, string? auth = null, Snapshot? expected = null,
- Summary: Tags only the reviewed commit and allows explicit retries of the same local version after interrupted publication.
- Tags: release, tagg, semver, rollback, återförsök
- Calls: Repository.IsVersion, Repository.HasOrigin, Repository.IsVersion (src/JustAnotherGitGui/Services/Branches.cs:226), Repository.CheckHead (src/JustAnotherGitGui/Services/Branches.cs:14), Repository.PushUrls (src/JustAnotherGitGui/Services/Branches.cs:148), Repository.CanRollBackTag (src/JustAnotherGitGui/Services/Branches.cs:281)
- Called-by: MainWindow.RunAction (src/JustAnotherGitGui/Views/ToolbarMenus.cs:195)

#### method Repository.IsVersion
- Location: src/JustAnotherGitGui/Services/Branches.cs:226
- Namespace: JustAnotherGitGui.Services
- Anchor: public static bool IsVersion(string name)
- Summary: Checks the release tag format shared by the toolbar and Git service.
- Tags: tag, version, tagg
- Called-by: Repository.Tag (src/JustAnotherGitGui/Services/Branches.cs:238)

#### method Repository.DeleteStaleBranch
- Location: src/JustAnotherGitGui/Services/Branches.cs:121
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task DeleteStaleBranch(string branch)
- Summary: Rechecks cleanup eligibility and requests a merged-only Git deletion.
- Tags: cleanup, delete
- Calls: Repository.StaleBranches (src/JustAnotherGitGui/Services/Branches.cs:104), Repository.DeleteMerged (src/JustAnotherGitGui/Services/Branches.cs:128)

#### method Repository.CheckWorkspace
- Location: src/JustAnotherGitGui/Services/Branches.cs:34
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<Snapshot> CheckWorkspace(Snapshot? expected)
- Summary: Rejects changes to the branch, tip, merge state or visible file list after a preview.
- Tags: snapshot, stale, branch, merge, workspace, kontroll
- Calls: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34)
- Called-by: Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:22), Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:61), Repository.CheckCommit (src/JustAnotherGitGui/Services/Repository.cs:163), Repository.PublishBranch (src/JustAnotherGitGui/Services/Publication.cs:56)

#### method Repository.CreateBranch
- Location: src/JustAnotherGitGui/Services/Branches.cs:45
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task CreateBranch(string branch)
- Summary: Creates and checks out a literal local branch without inheriting an upstream.
- Tags: branch, create, no-track, switch, ny gren
- Calls: GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:22), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78), Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:175)

#### method Repository.RequireUnpublished
- Location: src/JustAnotherGitGui/Services/Branches.cs:53
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task RequireUnpublished(string head)
- Summary: Refuses a commit reachable from a known remote-tracking branch.
- Tags: remote, contains, published, opushad
- Calls: GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:61), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78), Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:189)

#### method Repository.MoveParent
- Location: src/JustAnotherGitGui/Services/Branches.cs:61
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> MoveParent(Snapshot expected)
- Summary: Checks eligibility for moving a single unpublished tip and returns its parent.
- Tags: move, parent, merge, worktree, flytta commit
- Calls: Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:34), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:53), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78), MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63)

#### method Repository.MoveCommitToNewBranch
- Location: src/JustAnotherGitGui/Services/Branches.cs:78
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task MoveCommitToNewBranch(Snapshot expected, string branch)
- Summary: Keeps the commit checked out on a new branch and verifies both tips in one ref transaction before moving the original branch back.
- Tags: move commit, update-ref, recover, wrong branch, flytta, fel branch, master
- Calls: Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:61), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:45), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:53), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25), GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63), RepositoryTests.MoveCommitPreservesIdentityIndexAndUncommittedWork (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:254), RepositoryTests.MoveRejectsPublishedDetachedAndOutdatedCommits (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:290), RepositoryTests.MoveRejectsInvalidOrOccupiedBranchesAndMerges (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:315), RepositoryTests.MoveStopsIfCheckoutHookChangesEitherTipOrPublishesTheCommit (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:347), RepositoryTests.MoveDoesNotRewindABranchCheckedOutInAnotherWorktree (tests/JustAnotherGitGui.Tests/RepositoryTests.cs:367)

#### method Repository.HeadRef
- Location: src/JustAnotherGitGui/Services/Branches.cs:11
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<string> HeadRef() =>
- Summary: Reads the full symbolic HEAD for push and pre-commit branch checks.
- Tags: symbolic-ref, HEAD, branch, aktiv gren
- Calls: GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: Repository.WithRepositoryState (src/JustAnotherGitGui/Services/Repository.cs:46), Repository.CheckHead (src/JustAnotherGitGui/Services/Branches.cs:14)

#### method Repository.SuggestVersion
- Location: src/JustAnotherGitGui/Services/Branches.cs:195
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> SuggestVersion()
- Summary: Ranks numeric tags by commit date and version, reads legacy four-part releases and proposes an unused SemVer patch with the same v prefix.
- Tags: release, git tags, taggförslag, versionering
- Called-by: MainWindow.TagRelease (src/JustAnotherGitGui/Views/ToolbarMenus.cs:63)

#### method Repository.PushUrls
- Location: src/JustAnotherGitGui/Services/Branches.cs:148
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task<string[]> PushUrls() => Lines(await git.Run("remote", "get-url", "--push", "--all", "origin"));
- Summary: Reads every effective origin push URL after Git applies URL rewrites.
- Tags: pushinsteadof, mottagare, omdirigering
- Called-by: Repository.PublishBranch (src/JustAnotherGitGui/Services/Publication.cs:56), GitHub.GitToken (src/JustAnotherGitGui/Services/GitHub.cs:38), Repository.Tag (src/JustAnotherGitGui/Services/Branches.cs:238), Repository.CanRollBackTag (src/JustAnotherGitGui/Services/Branches.cs:281)

#### method Repository.CheckHead
- Location: src/JustAnotherGitGui/Services/Branches.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task CheckHead(Snapshot expected)
- Summary: Checks the full symbolic branch and current object ID against the displayed selection before acting.
- Tags: pull, tagg, inaktuell vy
- Calls: Repository.HeadRef (src/JustAnotherGitGui/Services/Branches.cs:11)
- Called-by: Repository.Pull (src/JustAnotherGitGui/Services/Branches.cs:161), MainWindow.PullRequest (src/JustAnotherGitGui/Views/GitHubActions.cs:15), Repository.Tag (src/JustAnotherGitGui/Services/Branches.cs:238)

#### method Repository.CanRollBackTag
- Location: src/JustAnotherGitGui/Services/Branches.cs:281
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<bool> CanRollBackTag(string destination, string tag, string id, string? auth)
- Summary: Checks the original push destination before removing a new local tag after a failure.
- Tags: rollback, anslutningsfel, origin
- Calls: Repository.Origin (src/JustAnotherGitGui/Services/Branches.cs:147), Repository.PushUrls (src/JustAnotherGitGui/Services/Branches.cs:148)
- Called-by: Repository.Tag (src/JustAnotherGitGui/Services/Branches.cs:238)

## src/JustAnotherGitGui/Services/Repository.cs

### class Repository
- Location: src/JustAnotherGitGui/Services/Repository.cs:6
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository(string path, CancellationToken token = default)
- Summary: Binds commands to the checkout root and handles status, exact staging selections and reviewed workspace changes.
- Tags: staging, index, arbetskopia, sökväg

#### method Repository.FindRoot
- Location: src/JustAnotherGitGui/Services/Repository.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: public static async Task<string> FindRoot(string folder, CancellationToken token = default) =>
- Called-by: MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:482)

#### method Repository.Status
- Location: src/JustAnotherGitGui/Services/Repository.cs:34
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Snapshot> Status(Snapshot? previous = null)
- Summary: Reads status incrementally and checks the worktree merge marker on every call.
- Tags: merge_head, clean index, sammanslagning, refresh, prestanda, merge, uppdatering, git
- Calls: Repository.RawStatus (src/JustAnotherGitGui/Services/Repository.cs:32), Snapshot.Parse (src/JustAnotherGitGui/Models/Changes.cs:34), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25), Snapshot.Read (src/JustAnotherGitGui/Models/Changes.cs:41), GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: MainViewModel.Refresh (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:414), Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:34), Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:189)

#### method Repository.Diff
- Location: src/JustAnotherGitGui/Services/Repository.cs:82
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task<string> Diff(Change change, bool preview = false)
- Summary: Requests a full or preview diff for a tracked, untracked, staged or conflicted path.
- Tags: workspace, ändringar, förhandsvisning, diff, git, patch
- Calls: GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:25), PatchRow.ReadPreview (src/JustAnotherGitGui/Models/Patch.cs:10), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:106)
- Called-by: MainViewModel.Preview (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:290)

#### method Repository.Stage
- Location: src/JustAnotherGitGui/Services/Repository.cs:110
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Stage(params string[] files) => UpdateIndex(true, files);
- Summary: Stages literal paths after checking for unresolved conflicts.
- Tags: stage, lägg till
- Calls: Repository.UpdateIndex (src/JustAnotherGitGui/Services/Repository.cs:113)
- Called-by: Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:215), Repository.CommitForPublication (src/JustAnotherGitGui/Services/Publication.cs:25)

#### method Repository.Unstage
- Location: src/JustAnotherGitGui/Services/Repository.cs:111
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Unstage(params string[] files) => UpdateIndex(false, files);
- Summary: Resets index paths only after checking for unresolved conflicts.
- Tags: unstage, ta bort
- Calls: Repository.UpdateIndex (src/JustAnotherGitGui/Services/Repository.cs:113)

#### method Repository.ValidateMessage
- Location: src/JustAnotherGitGui/Services/Repository.cs:155
- Namespace: JustAnotherGitGui.Services
- Anchor: public static void ValidateMessage(string summary, bool conventional)
- Called-by: Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:175)

#### method Repository.Commit
- Location: src/JustAnotherGitGui/Services/Repository.cs:175
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Commit(string summary, string body, bool conventional, Snapshot? expected = null, string? newBranch = null)
- Summary: Validates the message, rechecks the reviewed snapshot before commit and checks it again after creating a branch.
- Tags: commit, branch, staged, message, conventional commits, ny gren, validation, index
- Calls: Repository.ValidateMessage (src/JustAnotherGitGui/Services/Repository.cs:155), Repository.CheckCommit (src/JustAnotherGitGui/Services/Repository.cs:163), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:45), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387), Repository.CommitForPublication (src/JustAnotherGitGui/Services/Publication.cs:25)

#### method Repository.Undo
- Location: src/JustAnotherGitGui/Services/Repository.cs:189
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Undo(string expectedHead, string? expectedBranch = null)
- Summary: Moves only the confirmed unpublished tip with an expected object ID and preserves the index and recovery point.
- Tags: undo, soft, reset, initial commit, ångra, ORIG_HEAD, rollback
- Calls: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:53), GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25), Repository.ReadState (src/JustAnotherGitGui/Services/Repository.cs:40)
- Called-by: MainWindow.Undo (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:302)

#### method Repository.Discard
- Location: src/JustAnotherGitGui/Services/Repository.cs:290
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task Discard(DiscardState expected)
- Summary: Rechecks the confirmation and restores or deletes only the selected Git path.
- Tags: discard, restore, delete
- Calls: Repository.PrepareDiscard (src/JustAnotherGitGui/Services/Repository.cs:261)
- Called-by: MainWindow.Discard (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:281)

### class DiscardState
- Location: src/JustAnotherGitGui/Services/Repository.cs:259
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record DiscardState(string Root, Change File, string Status, string? Contents);

#### method Repository.PrepareDiscard
- Location: src/JustAnotherGitGui/Services/Repository.cs:261
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<DiscardState> PrepareDiscard(Change file)
- Summary: Captures the selected path, HEAD, index and on-disk contents before a destructive confirmation.
- Tags: discard, stale state, binary, symlink
- Called-by: Repository.Discard (src/JustAnotherGitGui/Services/Repository.cs:290), MainWindow.Discard (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:281)

#### method Repository.RawStatus
- Location: src/JustAnotherGitGui/Services/Repository.cs:32
- Namespace: JustAnotherGitGui.Services
- Anchor: private Task<string> RawStatus() => git.Run(StatusArgs);
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34), Repository.UpdateIndex (src/JustAnotherGitGui/Services/Repository.cs:113)

#### method Repository.CheckedPath
- Location: src/JustAnotherGitGui/Services/Repository.cs:208
- Namespace: JustAnotherGitGui.Services
- Anchor: private string CheckedPath(string relativePath)

### class ChangeReview
- Location: src/JustAnotherGitGui/Services/Repository.cs:222
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record ChangeReview(string Root, Snapshot State, string Status, string[] Contents);

#### method Repository.VerifyChanges
- Location: src/JustAnotherGitGui/Services/Repository.cs:231
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Snapshot> VerifyChanges(ChangeReview review)
- Called-by: Repository.CommitForPublication (src/JustAnotherGitGui/Services/Publication.cs:25)

#### method Repository.ChangedContents
- Location: src/JustAnotherGitGui/Services/Repository.cs:243
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<string[]> ChangedContents(Snapshot state)
- Called-by: Repository.CommitForPublication (src/JustAnotherGitGui/Services/Publication.cs:25)

#### method Repository.ReadPatch
- Location: src/JustAnotherGitGui/Services/Repository.cs:106
- Namespace: JustAnotherGitGui.Services
- Anchor: private Task<string> ReadPatch(string[] args, bool preview, bool differenceAllowed = false) =>
- Summary: Uses the bounded preview reader for display requests and preserves full Git output for other callers.
- Tags: diff, förhandsvisning, begränsning
- Calls: PatchRow.ReadPreview (src/JustAnotherGitGui/Models/Patch.cs:10), GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:25)
- Called-by: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:82), Repository.ShowCommit (src/JustAnotherGitGui/Services/History.cs:71), Repository.TrackedPatch (src/JustAnotherGitGui/Services/Repository.cs:102)

#### method Repository.CheckCommit
- Location: src/JustAnotherGitGui/Services/Repository.cs:163
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task CheckCommit(Snapshot expected)
- Summary: Rejects changes to the displayed branch, commit, merge or staged file versions before writing.
- Tags: stale, branch, index, commit, confirmation, staged, merge
- Calls: Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:34), Repository.ReadState (src/JustAnotherGitGui/Services/Repository.cs:40)
- Called-by: Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:175), MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387)

#### method Repository.CountOutgoing
- Location: src/JustAnotherGitGui/Services/Repository.cs:64
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<int> CountOutgoing(Snapshot state)
- Summary: Counts unpublished commits relative to the Push destination, excluding all known remote history when the destination is missing.
- Tags: push badge, opushade commits, räknare, origin, ahead, push, utgående, opushat

#### method Repository.UpdateIndex
- Location: src/JustAnotherGitGui/Services/Repository.cs:113
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task UpdateIndex(bool stage, string[] files)
- Summary: Rechecks conflicts and file versus directory collisions before sending exactly the selected paths as NUL-separated standard input.
- Tags: stage, unstage, konflikt, index, långa filnamn, filtrering
- Calls: Repository.Ancestors (src/JustAnotherGitGui/Services/Repository.cs:139), Repository.RawStatus (src/JustAnotherGitGui/Services/Repository.cs:32), GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:30)
- Called-by: Repository.Stage (src/JustAnotherGitGui/Services/Repository.cs:110), Repository.Unstage (src/JustAnotherGitGui/Services/Repository.cs:111)

#### method Repository.ApplyPrefix
- Location: src/JustAnotherGitGui/Services/Repository.cs:147
- Namespace: JustAnotherGitGui.Services
- Anchor: public static string ApplyPrefix(string summary, string prefix)
- Summary: Completes a partial prefix or replaces a recognized Conventional Commit prefix while keeping the message.
- Tags: prefix, commit, förslag
- Called-by: MainWindow.Prefix (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:272)

#### method Repository.WithRepositoryState
- Location: src/JustAnotherGitGui/Services/Repository.cs:46
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<Snapshot> WithRepositoryState(Snapshot state)
- Summary: Reads the per-checkout merge parent and distinguishes detached HEAD from a branch named (detached).
- Tags: merge_head, frikopplad, grennamn
- Calls: Repository.HeadRef (src/JustAnotherGitGui/Services/Branches.cs:11)
- Called-by: Repository.ReadState (src/JustAnotherGitGui/Services/Repository.cs:40)

#### method Repository.TrackedPatch
- Location: src/JustAnotherGitGui/Services/Repository.cs:102
- Namespace: JustAnotherGitGui.Services
- Anchor: private Task<string> TrackedPatch(string[] args, string file, bool preview) =>
- Summary: Excludes descendants from a literal single-file diff even after a file becomes a directory.
- Tags: filbyte, historik, undermapp
- Calls: Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:106)
- Called-by: Repository.ShowCommit (src/JustAnotherGitGui/Services/History.cs:71)

#### method Repository.Ancestors
- Location: src/JustAnotherGitGui/Services/Repository.cs:139
- Namespace: JustAnotherGitGui.Services
- Anchor: private static IEnumerable<string> Ancestors(string file)
- Called-by: Repository.UpdateIndex (src/JustAnotherGitGui/Services/Repository.cs:113)

#### method Repository.ReadState
- Location: src/JustAnotherGitGui/Services/Repository.cs:40
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<Snapshot> ReadState(Snapshot? previous = null)
- Summary: Reads current checkout, staged entries and merge state for local checks without counting outgoing commits.
- Tags: status, index, git, merge
- Calls: Snapshot.Read (src/JustAnotherGitGui/Models/Changes.cs:41), Repository.WithRepositoryState (src/JustAnotherGitGui/Services/Repository.cs:46)
- Called-by: Repository.CheckCommit (src/JustAnotherGitGui/Services/Repository.cs:163), Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:189)

#### method Repository.Locate
- Location: src/JustAnotherGitGui/Services/Repository.cs:13
- Namespace: JustAnotherGitGui.Services
- Anchor: internal static async Task<(string Root, string Admin)> Locate(GitCli cli, bool requireRoot)
- Summary: Gets Git's absolute checkout and administrative paths and verifies the effective worktree when a root is required.
- Tags: gitdir, reporot, nästlat repo
- Called-by: MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:100), Repository.CheckLocation (src/JustAnotherGitGui/Services/Repository.cs:24), MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:482)

#### method Repository.CheckLocation
- Location: src/JustAnotherGitGui/Services/Repository.cs:24
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task CheckLocation(string expectedAdmin)
- Summary: Rejects a tab whose Git directory was replaced, including a linked checkout with a different gitfile.
- Tags: flik, worktree, fel repo
- Calls: Repository.Locate (src/JustAnotherGitGui/Services/Repository.cs:13)
- Called-by: MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:100), Tab.CheckedRepository (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:17)

#### method Repository.ReviewChanges
- Location: src/JustAnotherGitGui/Services/Repository.cs:224
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<ChangeReview> ReviewChanges()
- Summary: Captures the raw status, merge state and working file hashes before reset or publication.
- Tags: publicering, återställning, merge

## src/JustAnotherGitGui/Services/GitCli.cs

### class GitCli
- Location: src/JustAnotherGitGui/Services/GitCli.cs:8
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class GitCli(string directory, CancellationToken cancellation = default, string executable = "git",
- Summary: Runs cancellable Git processes and prevents repository operations from implicitly walking into a parent checkout.
- Tags: CLI, git, repository root, nested, föräldrarepo, utf-8

#### method GitCli.Run
- Location: src/JustAnotherGitGui/Services/GitCli.cs:25
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task<string> Run(params string[] args) => Execute(args);
- Called-by: Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34), Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:22), Repository.CreateBranch (src/JustAnotherGitGui/Services/Branches.cs:45), Repository.RequireUnpublished (src/JustAnotherGitGui/Services/Branches.cs:53), Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:61), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78), Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:175), Repository.Undo (src/JustAnotherGitGui/Services/Repository.cs:189), GitSafetyTests.CancellationDoesNotWaitForInheritedGitPipes (tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:282)

#### method GitCli.Execute
- Location: src/JustAnotherGitGui/Services/GitCli.cs:30
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task<T> Execute<T>(string[] args, Func<StreamReader, Task<T>> reader,
- Summary: Uses strict UTF-8 for machine output, permits legacy patch content and stops Git when a reader or cancellation interrupts the command.
- Tags: git, cancellation, avbryt, process, stdin, subprocess, gitkommando, ogiltiga tecken, pathspec, avbrott
- Called-by: Repository.Diff (src/JustAnotherGitGui/Services/Repository.cs:82), Repository.ShowCommit (src/JustAnotherGitGui/Services/History.cs:71), Repository.Status (src/JustAnotherGitGui/Services/Repository.cs:34), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:106), Repository.HeadRef (src/JustAnotherGitGui/Services/Branches.cs:11), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78), Repository.UpdateIndex (src/JustAnotherGitGui/Services/Repository.cs:113)

#### method GitCli.Normalize
- Location: src/JustAnotherGitGui/Services/GitCli.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: private static string Normalize(string folder)
- Summary: Normalizes legacy Windows drive and UNC paths before comparing a stored root with Git.
- Tags: windows, UNC, äldre sessioner

## tests/JustAnotherGitGui.Tests/WorkspaceTests.cs

### class WorkspaceTests
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:8
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class WorkspaceTests
- Summary: Checks real Git workspace transitions, history paging and previews in disposable repositories.
- Tags: integration, workspace

#### method WorkspaceTests.SwitchKeepsDraftAndIndexSeparate
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:144
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SwitchKeepsDraftAndIndexSeparate()

#### method WorkspaceTests.WaitForPreview
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:188
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task WaitForPreview(MainViewModel vm, string text)

#### method WorkspaceTests.FilteredStageAndFailedCommitPreserveWork
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:195
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FilteredStageAndFailedCommitPreserveWork()

#### method WorkspaceTests.HistoryPagesStayOnOriginalHead
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:328
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task HistoryPagesStayOnOriginalHead()

#### method WorkspaceTests.LongPatchAndMissingFolder
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:547
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LongPatchAndMissingFolder()

#### method WorkspaceTests.MultipleHunksAndBinaryFiles
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:566
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MultipleHunksAndBinaryFiles()

#### method WorkspaceTests.LegacyTabsAndMetadataSurviveRestartWithoutRewritingOriginals
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:11
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LegacyTabsAndMetadataSurviveRestartWithoutRewritingOriginals()

#### method WorkspaceTests.MalformedConfigKeepsExplicitRepositoryUsable
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:83
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MalformedConfigKeepsExplicitRepositoryUsable(string file, string data)

#### method WorkspaceTests.InvalidMetadataCannotReplaceLegacyData
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:130
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void InvalidMetadataCannotReplaceLegacyData()

#### method WorkspaceTests.StatusPreservesLiteralPathsAndRejectsBrokenRecords
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:347
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void StatusPreservesLiteralPathsAndRejectsBrokenRecords()

#### method WorkspaceTests.FilterReusesListsAndRefreshesHiddenFiles
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:428
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FilterReusesListsAndRefreshesHiddenFiles()
- Summary: Checks stable lists, fresh diff text and hidden staged changes after filtering.
- Tags: performance, prestanda, workspace

#### method WorkspaceTests.SplitPreviewPairsAcrossTheLimitAndKeepsLineNumbers
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:469
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void SplitPreviewPairsAcrossTheLimitAndKeepsLineNumbers()
- Summary: Checks deletion runs larger than the preview limit in both modes.
- Tags: performance, prestanda, workspace

#### method WorkspaceTests.ExtraAdditionsAndContextKeepTheirColumnsInBothModes
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:535
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ExtraAdditionsAndContextKeepTheirColumnsInBothModes()

#### method WorkspaceTests.BoundedPreviewsMatchFullGitOutputAcrossLongDeletionAndAdditionRuns
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:485
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BoundedPreviewsMatchFullGitOutputAcrossLongDeletionAndAdditionRuns()
- Summary: Checks long replacements in worktree, index and history previews against full Git output.
- Tags: preview, prestanda, förhandsvisning

#### method WorkspaceTests.UntrackedPreviewCountsTheHunkHeaderAtTheLimit
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:521
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task UntrackedPreviewCountsTheHunkHeaderAtTheLimit(int lines, bool truncated)

#### method WorkspaceTests.StatusRefreshHandlesMatchingChunksNewPathsAndShorterOutput
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:365
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task StatusRefreshHandlesMatchingChunksNewPathsAndShorterOutput()
- Summary: Compares fresh Git output with incremental status reads across additions, deletions and staging.
- Tags: regression, status, uppdatering

#### method WorkspaceTests.IdenticalStatusStillChecksPendingMerge
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:412
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task IdenticalStatusStillChecksPendingMerge()

#### method WorkspaceTests.InvalidStatusStopsGitEvenWhenTheRemainingOutputExceedsThePipe
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:399
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task InvalidStatusStopsGitEvenWhenTheRemainingOutputExceedsThePipe()
- Summary: Checks that a malformed filename aborts a large Git output stream and a later refresh succeeds.
- Tags: git, status, felhantering, test

#### method WorkspaceTests.CommitWarningProtectsTheFirstCommitAndRetainsDraftAfterRejection
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:228
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningProtectsTheFirstCommitAndRetainsDraftAfterRejection()
- Summary: Covers unborn branches, message rules, pre-commit rejection, retained work and retry.
- Tags: test, warning, retry, draft, first commit
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387)

#### method WorkspaceTests.CommitWarningStopsWhenBranchOrStagedContentsChange
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:269
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningStopsWhenBranchOrStagedContentsChange(bool switchBranch)
- Summary: Changes the active branch or restages one path while the commit prompt is open.
- Tags: test, warning, stage, changed index, race
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387)

#### method WorkspaceTests.ExternalCheckoutCannotBypassTheCommitWarning
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:302
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ExternalCheckoutCannotBypassTheCommitWarning()
- Summary: Checks for an external switch to main even when the displayed branch is a feature.
- Tags: test, checkout, warning, stale, main
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387)

#### method WorkspaceTests.MissingLegacyFieldsUseDefaultsAndLeaveOriginalFilesIntact
- Location: tests/JustAnotherGitGui.Tests/WorkspaceTests.cs:110
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MissingLegacyFieldsUseDefaultsAndLeaveOriginalFilesIntact()
- Summary: Checks default settings and startup when legacy JSON omits optional fields.
- Tags: legacy, migration, inställningar

## tests/JustAnotherGitGui.Tests/RepositoryTests.cs

### class Sandbox
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:8
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class Sandbox : IDisposable
- Summary: Creates a disposable repository, temporary configuration and test author for Git integration tests.
- Tags: temporary repository, Git, testmiljö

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
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:564
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WorktreeReviewAndMetadata()

#### method RepositoryTests.RemoteLifecycleAndTagRollback
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:914
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemoteLifecycleAndTagRollback()

#### method RepositoryTests.InvalidAndCancelled
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:961
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task InvalidAndCancelled()

#### method RepositoryTests.LegacySessionAndPreferences
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:977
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
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:592
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BranchCreationAndCheckoutProtectLocalWork()
- Summary: Checks local and ignored edits, the named blocking path in the checkout error and an unchanged index after a rejected switch.
- Tags: branch, checkout, git switch

#### method RepositoryTests.CleanupProtectsActiveUnmergedAndRestoredUpstreams
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:623
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CleanupProtectsActiveUnmergedAndRestoredUpstreams()

#### method RepositoryTests.ReleaseVersions
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:663
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ReleaseVersions(string name, bool valid) => Assert.Equal(valid, Repository.IsVersion(name));

#### method RepositoryTests.TagPublishesOnlyTheRequestedReleaseAndPreservesExistingRefs
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:666
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task TagPublishesOnlyTheRequestedReleaseAndPreservesExistingRefs()

#### method RepositoryTests.CloneFailuresPreserveDestinationAndExistingOrigin
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:697
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CloneFailuresPreserveDestinationAndExistingOrigin()

#### method RepositoryTests.NewBranchDoesNotInheritTheStartingBranchUpstream
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:713
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task NewBranchDoesNotInheritTheStartingBranchUpstream()
- Summary: Checks branch creation and first push with inherited tracking enabled.
- Tags: push, origin, upstream

#### method RepositoryTests.PushRecreatesDeletedBranchWithOrWithoutPruning
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:739
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PushRecreatesDeletedBranchWithOrWithoutPruning(bool prune)
- Summary: Checks remote branch recreation with stale or pruned tracking refs.
- Tags: push, origin, upstream

#### method RepositoryTests.PushTracksNewBranchInSingleBranchClone
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:777
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PushTracksNewBranchInSingleBranchClone()
- Summary: Verifies fetch configuration after accepted and rejected pushes from a narrow clone.
- Tags: push, origin, upstream

#### method RepositoryTests.PushRejectsMissingOriginDetachedHeadAndUnexpectedBranch
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:810
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PushRejectsMissingOriginDetachedHeadAndUnexpectedBranch()
- Summary: Verifies that no remote branches are written when push preconditions fail.
- Tags: push, origin, upstream

#### method RepositoryTests.ConflictPreservesLineEndingsAndRejectsUnsafeInput
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:484
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ConflictPreservesLineEndingsAndRejectsUnsafeInput()

#### method RepositoryTests.ResetRejectsStaleWorkspaceAndMissingRemoteBranch
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:856
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetRejectsStaleWorkspaceAndMissingRemoteBranch()

#### method RepositoryTests.ResetRefusesToOverwriteIgnoredPaths
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:891
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetRefusesToOverwriteIgnoredPaths(string name)

#### method RepositoryTests.ResetCleanupRemovesLinksWithoutFollowingTargets
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:829
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetCleanupRemovesLinksWithoutFollowingTargets()

#### method RepositoryTests.ConflictChoicesKeepCommonLinesInOrderAndDistinguishDeletionFromClear
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:510
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ConflictChoicesKeepCommonLinesInOrderAndDistinguishDeletionFromClear()

#### method RepositoryTests.ConflictSectionEditsUseFileTerminatorsAndProtectExternalChanges
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:549
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ConflictSectionEditsUseFileTerminatorsAndProtectExternalChanges()

#### method RepositoryTests.ConflictStagingCanRetryALockedIndexWithoutOverwritingExternalEdits
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:446
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ConflictStagingCanRetryALockedIndexWithoutOverwritingExternalEdits()

#### method RepositoryTests.MoveCommitPreservesIdentityIndexAndUncommittedWork
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:254
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveCommitPreservesIdentityIndexAndUncommittedWork()
- Summary: Checks exact commit identity, independent upstream state, mixed staging and untracked files.
- Tags: test, move, commit, mixed index, master
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78)

#### method RepositoryTests.MoveRejectsPublishedDetachedAndOutdatedCommits
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:290
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveRejectsPublishedDetachedAndOutdatedCommits()
- Summary: Rejects root commits, remote descendants, detached HEAD and stale branch previews.
- Tags: test, move, remote, guard, detached
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78)

#### method RepositoryTests.MoveRejectsInvalidOrOccupiedBranchesAndMerges
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:315
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveRejectsInvalidOrOccupiedBranchesAndMerges()
- Summary: Checks branch validation, existing names, a pending merge and a merge tip.
- Tags: test, merge, move, branch, conflict
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78)

#### method RepositoryTests.MoveStopsIfCheckoutHookChangesEitherTipOrPublishesTheCommit
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:347
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveStopsIfCheckoutHookChangesEitherTipOrPublishesTheCommit(string changed)
- Summary: Uses real hooks to change the source, target or remote refs during checkout and verifies safe failure.
- Tags: test, hook, race, transaction, move
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78)

#### method RepositoryTests.MoveDoesNotRewindABranchCheckedOutInAnotherWorktree
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:367
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MoveDoesNotRewindABranchCheckedOutInAnotherWorktree()
- Summary: Checks that a second worktree blocks the move before a new branch is created.
- Tags: test, move, worktree, branch
- Calls: Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78)

#### method RepositoryTests.OutgoingCountsLocalHistoryUntilPublishedAndIgnoresDetachedHead
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:424
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task OutgoingCountsLocalHistoryUntilPublishedAndIgnoresDetachedHead()
- Summary: Checks the Push count before an origin exists and on detached HEAD.
- Tags: unpublished, outgoing, opushat

#### method RepositoryTests.PrefixReplacesPartialInputAndPreservesSummary
- Location: tests/JustAnotherGitGui.Tests/RepositoryTests.cs:442
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void PrefixReplacesPartialInputAndPreservesSummary(string current, string expected) =>
- Summary: Covers completing typed prefixes and retaining an existing commit subject.
- Tags: prefix, conventional commits, rubrik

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
- Calls: Repository.Branches (src/JustAnotherGitGui/Services/Branches.cs:9), Repository.StaleBranches (src/JustAnotherGitGui/Services/Branches.cs:104)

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
- Calls: Repository.Switch (src/JustAnotherGitGui/Services/Branches.cs:22), Repository.DeleteMerged (src/JustAnotherGitGui/Services/Branches.cs:128)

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
- Calls: MainWindow.Ask (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:369), MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338)
- Called-by: Welcome (src/JustAnotherGitGui/Views/MainWindow.axaml:290), MainWindow.Shortcut (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:147)

#### method MainWindow.CloneInto
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:15
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task CloneInto(string url, CancellationToken token)
- Summary: Confirms the parent and new directory before cloning and opening a repository.
- Tags: clone, destination, github, klona, mapp
- Calls: MainViewModel.Open (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:482)
- Called-by: MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61), WindowTests.WelcomeClonesALocalRepositoryUsingTheKeyboard (tests/JustAnotherGitGui.Tests/WelcomeTests.cs:95)

#### method MainWindow.Auth
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:30
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task<string?> Auth(Repository repo, bool push = false) => GitHub.GitToken(repo, VM.GitHubAccount, push);
- Summary: Selects GitHub credentials separately for fetch and push operations.
- Tags: pushurl, inloggning, konto
- Calls: GitHub.GitToken (src/JustAnotherGitGui/Services/GitHub.cs:38)
- Called-by: MainWindow.Pull (src/JustAnotherGitGui/Views/RepositoryActions.cs:33)

#### method MainWindow.Fetch
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:31
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Fetch(object? sender, RoutedEventArgs e) => await VM.Use("Fetch", async repo => await repo.Fetch(await Auth(repo)));

#### method MainWindow.Push
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:32
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Push(object? sender, RoutedEventArgs e) => await VM.Use("Push", repo => VM.Push(repo, github));
- Summary: Runs the toolbar push through the checked repository and refreshes the pull request action.
- Tags: push, origin, upstream
- Calls: Repository.Push (src/JustAnotherGitGui/Services/Branches.cs:167), MainViewModel.Push (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:110)

#### method MainWindow.Pull
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:33
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Pull(object? sender, RoutedEventArgs e) => await VM.Use("Pull", async repo =>
- Summary: Captures the displayed branch and HEAD before looking up credentials.
- Tags: hämta, grenbyte, inaktuell
- Calls: MainWindow.Auth (src/JustAnotherGitGui/Views/RepositoryActions.cs:30), Repository.Pull (src/JustAnotherGitGui/Services/Branches.cs:161)

#### method MainWindow.ResetRemote
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:39
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void ResetRemote(object? sender, RoutedEventArgs e) => await VM.Use("Reset", async repo =>

#### method MainWindow.Worktrees
- Location: src/JustAnotherGitGui/Views/RepositoryActions.cs:52
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void Worktrees(object? sender, RoutedEventArgs e) =>
- Summary: Opens the worktree and agent dialogs from the secondary repository menu.
- Tags: worktree, agent, more actions
- Calls: MainWindow.ManageWorktrees (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:14)

## src/JustAnotherGitGui/Views/ToolbarMenus.cs

### class RepositoryOption
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:11
- Namespace: JustAnotherGitGui.Views
- Anchor: public sealed record RepositoryOption(Tab Tab, bool Current);
- Summary: Identifies an open checkout and marks the active row in the repository picker.
- Tags: repo, sökväg

### class MainWindow
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:13
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Filters open repositories, offers signed-in GitHub and manual origin selection and manages the tag form.
- Tags: repository picker, repoväljare, trepunktsmeny, taggar, origin, meny, toolbar

#### method MainWindow.RepositoriesOpened
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:15
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RepositoriesOpened(object? sender, EventArgs e)

#### method MainWindow.FilterRepositories
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:22
- Namespace: JustAnotherGitGui.Views
- Anchor: private void FilterRepositories(object? sender, TextChangedEventArgs e) => UpdateRepositories();

#### method MainWindow.UpdateRepositories
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:24
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateRepositories()

#### method MainWindow.RepositoryKeyDown
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:35
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RepositoryKeyDown(object? sender, KeyEventArgs e)

#### method MainWindow.ChooseRepo
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:49
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ChooseRepo(object? sender, RoutedEventArgs e)
- Tags: repo
- Calls: MainWindow.PickRepository

#### method MainWindow.PickRepository
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:54
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void PickRepository(RepositoryOption option)
- Summary: Dismisses the picker before switching tabs.
- Tags: byt repo
- Calls: MainViewModel.SwitchTo

### enum ToolbarAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:59
- Namespace: JustAnotherGitGui.Views
- Anchor: private enum ToolbarAction { Tag, Origin }
- Stale: anchor not found in source

#### method MainWindow.TagRelease
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:63
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void TagRelease(object? sender, RoutedEventArgs e)
- Summary: Captures the tab and branch tip when the tag form opens and loads a version suggestion asynchronously.
- Tags: release, tagg, semver, taggförslag, git tag, grenväxling
- Calls: MainWindow.ShowAction, Repository.SuggestVersion (src/JustAnotherGitGui/Services/Branches.cs:195)

#### method MainWindow.AddOrigin
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:100
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void AddOrigin(object? sender, RoutedEventArgs e) => await VM.Use("Add origin", async repo =>
- Tags: remote
- Calls: MainWindow.ShowAction

#### method MainWindow.ShowAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:106
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ShowAction(ToolbarAction selected, string title, string placeholder, string hint, bool available)
- Stale: anchor not found in source

#### method MainWindow.ValidateAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:165
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ValidateAction(object? sender, TextChangedEventArgs e)
- Tags: version
- Calls: Repository.IsVersion

#### method MainWindow.MoreKeyDown
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:172
- Namespace: JustAnotherGitGui.Views
- Anchor: private void MoreKeyDown(object? sender, KeyEventArgs e)

#### method MainWindow.BackToActions
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:179
- Namespace: JustAnotherGitGui.Views
- Anchor: private void BackToActions(object? sender, RoutedEventArgs e)

#### method MainWindow.MoreClosed
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:185
- Namespace: JustAnotherGitGui.Views
- Anchor: private void MoreClosed(object? sender, EventArgs e)

#### method MainWindow.RunAction
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:195
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void RunAction(object? sender, RoutedEventArgs e)
- Summary: Checks the selected tab and offers confirmation before retrying a local tag for the same commit.
- Tags: tagg, origin, återförsök
- Calls: MainViewModel.Use, Repository.Tag, Repository.AddOrigin, MainWindow.Auth, Repository.Tag (src/JustAnotherGitGui/Services/Branches.cs:238), Repository.AddOrigin (src/JustAnotherGitGui/Services/Branches.cs:146)

#### method MainWindow.UseSuggestedVersion
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:93
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UseSuggestedVersion(object? sender, RoutedEventArgs e)
- Summary: Fills the proposed version on demand and leaves creation to the separate confirmation action.
- Tags: semver, taggförslag

#### method MainWindow.AskOrigin
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:107
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task<string?> AskOrigin() => Ask("Add origin", $"Remote URL for {VM.RepositoryName}");

#### method MainWindow.ChooseOrigin
- Location: src/JustAnotherGitGui/Views/ToolbarMenus.cs:109
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> ChooseOrigin(Account account)
- Summary: Searches accessible GitHub repositories and lets the user enter another remote manually even while loading.
- Tags: Add origin, GitHub, remote, sök
- Calls: GitHub.Repos (src/JustAnotherGitGui/Services/GitHub.cs:145)

## src/JustAnotherGitGui/Views/DemoHistory.axaml.cs

## src/JustAnotherGitGui/Views/HistoryView.axaml.cs

### class HistoryView
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:10
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class HistoryView : UserControl
- Summary: Shows commit history and changed files with one shared folder toggle.
- Tags: historik, graf, diff, file tree, trädvy, ändrade filer, history, folders, mappar

#### method HistoryView.HistoryView
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:12
- Namespace: JustAnotherGitGui.Views
- Anchor: public HistoryView()
- Summary: Connects the selected historical file to the shared diff renderer and commit selection.
- Calls: PatchVisuals.RenderRow (src/JustAnotherGitGui/Views/PatchVisuals.cs:31)

### class CommitGraph
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:50
- Namespace: JustAnotherGitGui.Views
- Anchor: public sealed class CommitGraph : Control
- Summary: Draws colored branches and merge nodes from the row's incoming and outgoing tracks.
- Tags: grenlinjer, historik, graph, merge

#### method CommitGraph.OnDataContextChanged
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:56
- Namespace: JustAnotherGitGui.Views
- Anchor: protected override void OnDataContextChanged(EventArgs e)

#### method CommitGraph.Render
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:62
- Namespace: JustAnotherGitGui.Views
- Anchor: public override void Render(DrawingContext context)

#### method HistoryView.ModelChanged
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:40
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ModelChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)

#### method HistoryView.ResetFolders
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:46
- Namespace: JustAnotherGitGui.Views
- Anchor: public void ResetFolders() => FileRows.ResetTree();

#### method HistoryView.UpdateFiles
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:47
- Namespace: JustAnotherGitGui.Views
- Anchor: private void UpdateFiles() => FileRows.Update(model?.Files ?? [], model?.TreeView == true, model?.SelectedFile);

#### method HistoryView.ExpandFiles
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:47
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ExpandFiles(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => FileRows.ExpandAll(true);
- Stale: anchor not found in source

#### method HistoryView.CollapseFiles
- Location: src/JustAnotherGitGui/Views/HistoryView.axaml.cs:48
- Namespace: JustAnotherGitGui.Views
- Anchor: private void CollapseFiles(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => FileRows.ExpandAll(false);
- Stale: anchor not found in source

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
- Called-by: HistoryViewModel.Load (src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:63)

#### method IHistorySource.CommitFiles
- Location: src/JustAnotherGitGui/Services/History.cs:9
- Namespace: JustAnotherGitGui.Services
- Anchor: Task<Change[]> CommitFiles(string id);

#### method IHistorySource.ShowCommit
- Location: src/JustAnotherGitGui/Services/History.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: Task<string> ShowCommit(string id, string file, bool preview = false);
- Called-by: HistoryViewModel.LoadPatch (src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:171)

### class Repository
- Location: src/JustAnotherGitGui/Services/History.cs:13
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository : IHistorySource
- Summary: Reads topological log pages and first-parent diffs from local Git.
- Tags: history, historik, graf

#### method Repository.History
- Location: src/JustAnotherGitGui/Services/History.cs:23
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<GraphCommit[]> History(int skip = 0, int count = 100)
- Summary: Reads NUL-delimited commits across refs with full hash, parents and decorations.
- Tags: history, historik, graf
- Calls: GitCli.Run, Repository.ParseRef

#### method Repository.ParseRef
- Location: src/JustAnotherGitGui/Services/History.cs:43
- Namespace: JustAnotherGitGui.Services
- Anchor: private static HistoryRef ParseRef(string value)

#### method Repository.CommitFiles
- Location: src/JustAnotherGitGui/Services/History.cs:55
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Change[]> CommitFiles(string id)
- Summary: Lists literal paths and statuses changed by a commit compared with its first parent.
- Tags: filer, merge
- Calls: GitCli.Run

#### method Repository.ShowCommit
- Location: src/JustAnotherGitGui/Services/History.cs:71
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task<string> ShowCommit(string id, string file, bool preview = false) =>
- Summary: Shows the chosen historical path without pulling in children of a replacement directory.
- Tags: diff, historik, history, commit, filhistorik, undermapp
- Calls: GitCli.Run, GitCli.Execute (src/JustAnotherGitGui/Services/GitCli.cs:25), PatchRow.ReadPreview (src/JustAnotherGitGui/Models/Patch.cs:10), Repository.ReadPatch (src/JustAnotherGitGui/Services/Repository.cs:106), Repository.TrackedPatch (src/JustAnotherGitGui/Services/Repository.cs:102)

#### method IHistorySource.IsInHistory
- Location: src/JustAnotherGitGui/Services/History.cs:8
- Namespace: JustAnotherGitGui.Services
- Anchor: Task<bool> IsInHistory(string id);
- Called-by: HistoryViewModel.Load (src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:63)

#### method Repository.IsInHistory
- Location: src/JustAnotherGitGui/Services/History.cs:15
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<bool> IsInHistory(string id)
- Summary: Checks if a target commit is reachable from log --all before loading further graph pages.
- Tags: amend, försvunnen commit, historik

## src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs

### class DemoHistorySource
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:6
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: internal sealed class DemoHistorySource(IList<DemoCommit> history) : IHistorySource
- Summary: Projects in-memory example commits into the same graph as live Git history.
- Tags: demo, historik

#### method DemoHistorySource.History
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:10
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task<GraphCommit[]> History(int skip, int count) =>

#### method DemoHistorySource.CommitFiles
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:30
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task<Change[]> CommitFiles(string id) =>

#### method DemoHistorySource.ShowCommit
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:33
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task<string> ShowCommit(string id, string file, bool preview = false) =>

#### method DemoHistorySource.IsInHistory
- Location: src/JustAnotherGitGui/ViewModels/DemoHistorySource.cs:8
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public Task<bool> IsInHistory(string id) => Task.FromResult(history.Any(commit => commit.Id == id));

## src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs

### class HistoryViewModel
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:9
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public sealed partial class HistoryViewModel : ObservableObject
- Summary: Loads commit pages and the selected historical patch while sharing the workspace view mode.
- Tags: graf, historik, diff, file tree, trädvy, ändrade filer

#### method HistoryViewModel.Show
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:35
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Show(Func<CancellationToken, IHistorySource> createSource, string? hash = null)

#### method HistoryViewModel.Close
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:42
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Close()
- Called-by: MainViewModel.Close (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:551)

#### method HistoryViewModel.Refresh
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:56
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: public void Refresh()

#### method HistoryViewModel.More
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:61
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] public Task More() => Load(true, null);

#### method HistoryViewModel.Load
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:63
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task Load(bool append, string? target)
- Summary: Checks overlapping history pages and retains the selected commit across page boundaries, with a clear message if it disappeared.
- Tags: historik, paginering, history, pagination, commit, amend, markering
- Calls: IHistorySource.History, HistoryGraph.Add, IHistorySource.History (src/JustAnotherGitGui/Services/History.cs:7), IHistorySource.IsInHistory (src/JustAnotherGitGui/Services/History.cs:8)

#### method HistoryViewModel.OnSelectedCommitChanged
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:128
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSelectedCommitChanged(GraphRow? value)

#### method HistoryViewModel.LoadFiles
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:143
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task LoadFiles(string hash, string? path)
- Tags: filval
- Calls: IHistorySource.CommitFiles

#### method HistoryViewModel.OnSelectedFileChanged
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:161
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSelectedFileChanged(Change? value)

#### method HistoryViewModel.LoadPatch
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:171
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: private async Task LoadPatch(string hash, string path)
- Summary: Reads a limited patch for the selected historical file with cancellation.
- Tags: diff, historik, förhandsvisning
- Calls: IHistorySource.ShowCommit, HistoryViewModel.Render, IHistorySource.ShowCommit (src/JustAnotherGitGui/Services/History.cs:10)

#### method HistoryViewModel.ToggleMode
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:188
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: [RelayCommand] private void ToggleMode() => Split = !Split;

#### method HistoryViewModel.OnSplitChanged
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:189
- Namespace: JustAnotherGitGui.ViewModels
- Anchor: partial void OnSplitChanged(bool value) { if (patch.Length > 0) Render(); }

#### method HistoryViewModel.Render
- Location: src/JustAnotherGitGui/ViewModels/HistoryViewModel.cs:191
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
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:39
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeListsRefsAndComparesWithFirstParent()

#### method HistoryTests.GraphPagesKeepTracksAndRejectMovingBoundaries
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:99
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task GraphPagesKeepTracksAndRejectMovingBoundaries()

#### method HistoryTests.WaitUntil
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:132
- Namespace: JustAnotherGitGui.Tests
- Anchor: internal static async Task WaitUntil(Func<bool> ready)
- Called-by: GitSafetyTests.CancellationDoesNotWaitForInheritedGitPipes (tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:282)

#### method HistoryTests.MissingSelectionAfterAmendKeepsLongHistoryPaged
- Location: tests/JustAnotherGitGui.Tests/HistoryTests.cs:11
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MissingSelectionAfterAmendKeepsLongHistoryPaged()
- Summary: Verifies that a replaced tip does not load every page and that selecting an older reachable commit still works.
- Tags: amend, paginering, historik

## src/JustAnotherGitGui/Models/Preferences.cs

### class Preferences
- Location: src/JustAnotherGitGui/Models/Preferences.cs:5
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record Preferences
- Summary: Controls tree view, commit validation, refresh, main branch warnings and optional failure retention.
- Tags: focus, settings, preferences, warn, main, master, commit, varning, inställningar, file tree, trädvy, ändrade filer, fellogg

### class Session
- Location: src/JustAnotherGitGui/Models/Preferences.cs:17
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class Session
- Summary: Restores active and open repositories with defaults for absent legacy fields and a token-free credential preference.
- Tags: restart, omstart, remember_github, tabs, restore, återställning, flikar

### class WorktreeInfo
- Location: src/JustAnotherGitGui/Models/Preferences.cs:25
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed record WorktreeInfo
- Summary: Keeps a checkout's task, agent, notes, base commit, start time and review and test states.
- Tags: worktrees, agent, metadata, uppgift

### class Metadata
- Location: src/JustAnotherGitGui/Models/Preferences.cs:59
- Namespace: JustAnotherGitGui.Models
- Anchor: public sealed class Metadata
- Summary: Stores task and review records by primary repository and checkout.
- Tags: worktree, metadata, arbetskopia

#### method WorktreeInfo.Limit
- Location: src/JustAnotherGitGui/Models/Preferences.cs:39
- Namespace: JustAnotherGitGui.Models
- Anchor: private static string Limit(string text, int bytes)

#### method WorktreeInfo.Normalized
- Location: src/JustAnotherGitGui/Models/Preferences.cs:51
- Namespace: JustAnotherGitGui.Models
- Anchor: public WorktreeInfo Normalized() => this with
- Summary: Preserves complete characters within the legacy UTF-8 byte limits and applies defaults to unknown states.
- Tags: legacy, utf8, review, test, anteckningar
- Called-by: Storage.SaveInfo (src/JustAnotherGitGui/Services/Storage.cs:92)

## src/JustAnotherGitGui/Services/Storage.cs

### class Storage
- Location: src/JustAnotherGitGui/Services/Storage.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class Storage(string folder)
- Summary: Reads legacy settings and writes session state in the .NET configuration directory.
- Tags: settings, migration

#### method Storage.Default
- Location: src/JustAnotherGitGui/Services/Storage.cs:18
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Storage Default()
- Called-by: App.OnFrameworkInitializationCompleted (src/JustAnotherGitGui/Program.cs:52)

#### method Storage.Read
- Location: src/JustAnotherGitGui/Services/Storage.cs:27
- Namespace: JustAnotherGitGui.Services
- Anchor: public T Read<T>(string name, T fallback)
- Summary: Imports legacy files only when the .NET copy is absent and rejects malformed collections or rulesets.
- Tags: json, settings, migration, inställningar

#### method Storage.Write
- Location: src/JustAnotherGitGui/Services/Storage.cs:60
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Write<T>(string name, T value)
- Summary: Replaces an individual .NET configuration file via a temporary sibling and preserves the original Rust files.
- Tags: migration, save, spara
- Called-by: MainViewModel.Save (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:558), MainViewModel.Configure (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:613)

#### method Storage.Info
- Location: src/JustAnotherGitGui/Services/Storage.cs:90
- Namespace: JustAnotherGitGui.Services
- Anchor: public WorktreeInfo Info(string root, string key) => WorktreeEntries(root).GetValueOrDefault(key)?.Normalized() ?? new();
- Summary: Reads one checkout's normalized task record or an empty record.
- Tags: worktree, metadata

#### method Storage.SaveInfo
- Location: src/JustAnotherGitGui/Services/Storage.cs:92
- Namespace: JustAnotherGitGui.Services
- Anchor: public void SaveInfo(string root, string key, WorktreeInfo? info, WorktreeInfo? expected = null)
- Summary: Serializes metadata read, stale edit check and atomic replacement across processes using a per-user mutex.
- Tags: worktree, metadata, agent, spara, samtidiga skrivningar, mutex
- Calls: WorktreeInfo.Normalized (src/JustAnotherGitGui/Models/Preferences.cs:51)
- Called-by: MainWindow.EditWorktree (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:143), Repository.SaveCheckoutMetadata (src/JustAnotherGitGui/Services/Worktrees.cs:254), Repository.SaveWorktreeInfo (src/JustAnotherGitGui/Services/Worktrees.cs:188)

### class StorageJson
- Location: src/JustAnotherGitGui/Services/Storage.cs:12
- Namespace: JustAnotherGitGui.Services
- Anchor: internal partial class StorageJson : JsonSerializerContext;
- Summary: Generates JSON metadata for settings, session and worktree data with the original snake case names.
- Tags: native aot, inställningar, session

#### method Storage.MetadataKey
- Location: src/JustAnotherGitGui/Services/Storage.cs:76
- Namespace: JustAnotherGitGui.Services
- Anchor: private static string MetadataKey(Metadata data, string root)
- Summary: Resolves the legacy Windows drive and UNC path prefixes in repository metadata keys.
- Tags: Windows, UNC, worktrees

#### method Storage.WorktreeEntries
- Location: src/JustAnotherGitGui/Services/Storage.cs:84
- Namespace: JustAnotherGitGui.Services
- Anchor: internal Dictionary<string, WorktreeInfo> WorktreeEntries(string root)
- Summary: Loads the main and linked checkout entries for one repository.
- Tags: worktrees, metadata
- Called-by: Repository.Worktrees (src/JustAnotherGitGui/Services/Worktrees.cs:55)

#### method Storage.Failures
- Location: src/JustAnotherGitGui/Services/Storage.cs:16
- Namespace: JustAnotherGitGui.Services
- Anchor: public FailureLog Failures(string repository) => new(Path.Combine(folder, "dotnet", "failures"), repository);
- Summary: Finds the separate failure history for the selected repository.
- Tags: logg, historik
- Calls: FailureLog.FailureLog (src/JustAnotherGitGui/Services/FailureLog.cs:14)
- Called-by: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainWindow.Activity (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:339)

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
- Summary: Checks the signed-in push target and branch tip before opening a PR from the toolbar.
- Tags: gren, compare, pr
- Calls: Repository.CheckHead (src/JustAnotherGitGui/Services/Branches.cs:14), GitHub.PullRequest (src/JustAnotherGitGui/Services/GitHub.cs:187), Tab.CheckedRepository (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:17), MainViewModel.PullRequestTarget (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:140)

#### method MainWindow.GitHubMenu
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:61
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void GitHubMenu(object? sender, RoutedEventArgs e) => await VM.Run("GitHub", async ct =>
- Summary: Offers device or saved sign-in, session persistence, cloning, publishing and sign-out.
- Tags: GitHub, account, menu, startsida, clone, logga in, dialog, inloggning, remember sign-in, utloggning
- Calls: MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15), MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainWindow.Choose (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:382), MainWindow.GitHubChoices (src/JustAnotherGitGui/Views/GitHubActions.cs:42), MainWindow.DeviceSignIn (src/JustAnotherGitGui/Views/GitHubActions.cs:27), MainViewModel.LoadSignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:566), MainViewModel.SignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:573), MainViewModel.SignOut (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:590)
- Called-by: Welcome (src/JustAnotherGitGui/Views/MainWindow.axaml:290)

#### method MainWindow.Publish
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:100
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task Publish(string folder, Account user, CancellationToken ct)
- Summary: Confirms destination, visibility, history and files, then publishes the verified commit or reports cancellation.
- Tags: publish folder, publicera, avbryt, origin, upstream, github
- Calls: GitHub.PublishTarget (src/JustAnotherGitGui/Services/GitHub.cs:57), Repository.ReviewPublication (src/JustAnotherGitGui/Services/Publication.cs:10), Repository.CommitForPublication (src/JustAnotherGitGui/Services/Publication.cs:25), GitHub.Create (src/JustAnotherGitGui/Services/GitHub.cs:161), Repository.PublishBranch (src/JustAnotherGitGui/Services/Publication.cs:56), Repository.Locate (src/JustAnotherGitGui/Services/Repository.cs:13), Repository.CheckLocation (src/JustAnotherGitGui/Services/Repository.cs:24)

#### method MainWindow.DeviceSignIn
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:27
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<Account> DeviceSignIn(CancellationToken ct)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61)

#### method MainWindow.GitHubChoices
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:42
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<string?> GitHubChoices(string title, string heading, params string[] actions)
- Summary: Shows direct account actions with up and down keyboard navigation.
- Tags: GitHub, dialog, piltangenter
- Calls: MainWindow.ActionDialog (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:409)
- Called-by: MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61)

#### method MainWindow.OpenPullRequest
- Location: src/JustAnotherGitGui/Views/GitHubActions.cs:21
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task OpenPullRequest() => VM.Run("Pull request", async ct =>
- Summary: Checks the branch tip before opening the GitHub pull request or comparison from the branch menu.
- Stale: anchor not found in source
- Tags: pull request, branch menu

## src/JustAnotherGitGui/Services/Conflict.cs

### class ConflictLine
- Location: src/JustAnotherGitGui/Services/Conflict.cs:9
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record ConflictLine(string Text, ConflictSide Side)

### class Conflict
- Location: src/JustAnotherGitGui/Services/Conflict.cs:112
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class Conflict
- Summary: Parses Git conflicts and diff3 markers, preserves file formatting and checks the file and index before staging a resolution.
- Tags: merge, conflict, diff3, conflict markers, konfliktlösning, konfliktmarkörer, radval

#### method Conflict.Conflict
- Location: src/JustAnotherGitGui/Services/Conflict.cs:133
- Namespace: JustAnotherGitGui.Services
- Anchor: public Conflict(string path)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41), Repository.OpenConflict (src/JustAnotherGitGui/Services/Conflict.cs:237)

#### method Conflict.Unsupported
- Location: src/JustAnotherGitGui/Services/Conflict.cs:180
- Namespace: JustAnotherGitGui.Services
- Anchor: private static InvalidDataException Unsupported() =>

#### method Conflict.ManualResult
- Location: src/JustAnotherGitGui/Services/Conflict.cs:183
- Namespace: JustAnotherGitGui.Services
- Anchor: public string ManualResult(string text)
- Called-by: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:139)

#### method Conflict.IsResolvedText
- Location: src/JustAnotherGitGui/Services/Conflict.cs:189
- Namespace: JustAnotherGitGui.Services
- Anchor: public static bool IsResolvedText(string text) =>
- Summary: Rejects NUL bytes and remaining conflict markers, including markers without branch labels.
- Tags: säkerhet, konfliktmarkörer, markers
- Called-by: Conflict.Save (src/JustAnotherGitGui/Services/Conflict.cs:199)

#### method Conflict.Read
- Location: src/JustAnotherGitGui/Services/Conflict.cs:192
- Namespace: JustAnotherGitGui.Services
- Anchor: private string Read()
- Called-by: Conflict.Save (src/JustAnotherGitGui/Services/Conflict.cs:199)

#### method Conflict.Save
- Location: src/JustAnotherGitGui/Services/Conflict.cs:199
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Save(string result)
- Calls: Conflict.Read (src/JustAnotherGitGui/Services/Conflict.cs:192), Conflict.IsResolvedText (src/JustAnotherGitGui/Services/Conflict.cs:189)
- Called-by: Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:215)

### class Repository
- Location: src/JustAnotherGitGui/Services/Conflict.cs:235
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository
- Summary: Loads a conflicted file with the index stages used to verify a resolution before saving.
- Tags: konflikt, git index, radslut

#### method Repository.ConflictStages
- Location: src/JustAnotherGitGui/Services/Conflict.cs:274
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> ConflictStages(string path)
- Called-by: Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:215), MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41), Repository.StageResolution (src/JustAnotherGitGui/Services/Conflict.cs:267), Repository.OpenConflict (src/JustAnotherGitGui/Services/Conflict.cs:237)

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
- Calls: ConflictSection.Align (src/JustAnotherGitGui/Services/Conflict.cs:81)

#### method ConflictSection.Clear
- Location: src/JustAnotherGitGui/Services/Conflict.cs:55
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Clear()

#### method ConflictSection.Take
- Location: src/JustAnotherGitGui/Services/Conflict.cs:63
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Take(ConflictSide side, bool incomingFirst = false)
- Called-by: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:139)

#### method ConflictSection.Replace
- Location: src/JustAnotherGitGui/Services/Conflict.cs:72
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Replace(string text)
- Called-by: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:139)

#### method ConflictSection.Align
- Location: src/JustAnotherGitGui/Services/Conflict.cs:81
- Namespace: JustAnotherGitGui.Services
- Anchor: private static IEnumerable<ConflictLine> Align(List<string> left, List<string> right)
- Called-by: ConflictSection (src/JustAnotherGitGui/Services/Conflict.cs:14)

#### method ConflictSection.IncomingFirst
- Location: src/JustAnotherGitGui/Services/Conflict.cs:38
- Namespace: JustAnotherGitGui.Services
- Anchor: private IEnumerable<ConflictLine> IncomingFirst()
- Called-by: ConflictSection.Ordered (src/JustAnotherGitGui/Services/Conflict.cs:36)

#### method Conflict.SaveAndStage
- Location: src/JustAnotherGitGui/Services/Conflict.cs:215
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task SaveAndStage(Repository repository, string stages, string result)
- Summary: Saves an explicitly resolved file and keeps a retry available if staging fails.
- Tags: merge, save, lös konflikt
- Calls: Repository.ConflictStages (src/JustAnotherGitGui/Services/Conflict.cs:274), Conflict.Save (src/JustAnotherGitGui/Services/Conflict.cs:199), Repository.Stage, Repository.Stage (src/JustAnotherGitGui/Services/Repository.cs:110), Repository.StageResolution (src/JustAnotherGitGui/Services/Conflict.cs:267)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method ConflictSection.TextFor
- Location: src/JustAnotherGitGui/Services/Conflict.cs:26
- Namespace: JustAnotherGitGui.Services
- Anchor: internal string TextFor(ConflictSide side, bool incomingFirst) =>
- Summary: Composes either side or both in click order without modifying the staged resolution.
- Tags: incoming, current, kombinera
- Calls: ConflictSection.Ordered (src/JustAnotherGitGui/Services/Conflict.cs:36)
- Called-by: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44)

#### method ConflictSection.Ordered
- Location: src/JustAnotherGitGui/Services/Conflict.cs:36
- Namespace: JustAnotherGitGui.Services
- Anchor: private IEnumerable<ConflictLine> Ordered(bool incomingFirst) => incomingFirst ? IncomingFirst() : Lines;
- Calls: ConflictSection.IncomingFirst (src/JustAnotherGitGui/Services/Conflict.cs:38)
- Called-by: ConflictSection.TextFor (src/JustAnotherGitGui/Services/Conflict.cs:26)

#### method Repository.StageResolution
- Location: src/JustAnotherGitGui/Services/Conflict.cs:267
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task StageResolution(string path, string stages)
- Summary: Rechecks the conflict stages just before adding a saved resolution to the index.
- Tags: conflict, merge, konflikt
- Calls: Repository.ConflictStages (src/JustAnotherGitGui/Services/Conflict.cs:274)
- Called-by: Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:215)

#### method ConflictSection.Render
- Location: src/JustAnotherGitGui/Services/Conflict.cs:29
- Namespace: JustAnotherGitGui.Services
- Anchor: private string Render(IEnumerable<ConflictLine> lines, ConflictSide side)
- Summary: Removes the newline added by conflict markers when the selected original ended mid-line.
- Tags: radslut, merge, eof

#### method Repository.OpenConflict
- Location: src/JustAnotherGitGui/Services/Conflict.cs:237
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task<(Conflict Conflict, string Stages)> OpenConflict(string path)
- Summary: Reads the original side endings only when the last conflict touches the end of the file.
- Tags: current, incoming, radbrytning
- Calls: Repository.ConflictStages (src/JustAnotherGitGui/Services/Conflict.cs:274), Repository.EndsMidLine (src/JustAnotherGitGui/Services/Conflict.cs:257), Conflict.Conflict (src/JustAnotherGitGui/Services/Conflict.cs:133)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method Repository.EndsMidLine
- Location: src/JustAnotherGitGui/Services/Conflict.cs:257
- Namespace: JustAnotherGitGui.Services
- Anchor: private static async Task<bool> EndsMidLine(StreamReader reader)
- Called-by: Repository.OpenConflict (src/JustAnotherGitGui/Services/Conflict.cs:237)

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
- Summary: Opens a verified resolution draft for the selected tab and stages a save only against the original conflict stages.
- Tags: stage, next file, konfliktlösning, spara, konflikt, resultat, radslut
- Calls: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338), MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:373), Repository.ConflictStages (src/JustAnotherGitGui/Services/Conflict.cs:274), Conflict.Conflict (src/JustAnotherGitGui/Services/Conflict.cs:133), MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42), MergeEditor.PrepareSave (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:24), Conflict.SaveAndStage (src/JustAnotherGitGui/Services/Conflict.cs:215), MainWindow.ShowConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:17), MainViewModel.Report (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:327), Repository.OpenConflict (src/JustAnotherGitGui/Services/Conflict.cs:237)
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
- Anchor: public sealed class AccountStore(string target = "justanothergitgui-dotnet") : IAccountStore
- Summary: Keeps the .NET GitHub sign-in separate from legacy credentials using the Linux keyring or Windows Credential Manager.
- Tags: GitHub, keyring, secret-tool, credential manager, inloggning, nyckelring

#### method AccountStore.Load
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:17
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Account?> Load(CancellationToken ct = default)
- Summary: Reads and validates the .NET credential, distinguishing missing entries from keyring errors.
- Tags: restore, saved sign-in
- Calls: AccountStore.ReadCredential (src/JustAnotherGitGui/Services/AccountStore.cs:74), LinuxKeyring.Load (src/JustAnotherGitGui/Services/LinuxKeyring.cs:12)

#### method AccountStore.Save
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:32
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Save(Account account, CancellationToken ct = default)
- Calls: AccountStore.WriteCredential (src/JustAnotherGitGui/Services/AccountStore.cs:89), LinuxKeyring.Save (src/JustAnotherGitGui/Services/LinuxKeyring.cs:22)

#### method AccountStore.Delete
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:40
- Namespace: JustAnotherGitGui.Services
- Anchor: public Task Delete(CancellationToken ct = default) => OperatingSystem.IsWindows()
- Calls: LinuxKeyring.Delete (src/JustAnotherGitGui/Services/LinuxKeyring.cs:31), AccountStore.DeleteCredential (src/JustAnotherGitGui/Services/AccountStore.cs:68)

### struct Credential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:45
- Namespace: JustAnotherGitGui.Services
- Anchor: private struct Credential

#### method AccountStore.CredWriteW
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:61
- Namespace: JustAnotherGitGui.Services
- Anchor: private static extern bool CredWriteW(ref Credential credential, uint flags);

#### method AccountStore.CredReadW
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:63
- Namespace: JustAnotherGitGui.Services
- Anchor: private static extern bool CredReadW(string target, uint type, uint flags, out IntPtr credential);

#### method AccountStore.CredDeleteW
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:65
- Namespace: JustAnotherGitGui.Services
- Anchor: private static extern bool CredDeleteW(string target, uint type, uint flags);
- Called-by: AccountStore.DeleteCredential (src/JustAnotherGitGui/Services/AccountStore.cs:68)

#### method AccountStore.CredFree
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:66
- Namespace: JustAnotherGitGui.Services
- Anchor: [DllImport("advapi32.dll")] private static extern void CredFree(IntPtr buffer);

#### method AccountStore.ReadCredential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:74
- Namespace: JustAnotherGitGui.Services
- Anchor: private string? ReadCredential()
- Called-by: AccountStore.Load (src/JustAnotherGitGui/Services/AccountStore.cs:17)

#### method AccountStore.WriteCredential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:89
- Namespace: JustAnotherGitGui.Services
- Anchor: private void WriteCredential(string json)
- Called-by: AccountStore.Save (src/JustAnotherGitGui/Services/AccountStore.cs:32)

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
- Called-by: MainViewModel.LoadSignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:566)

#### method IAccountStore.Save
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: Task Save(Account account, CancellationToken ct);
- Called-by: MainViewModel.SignIn (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:573)

#### method IAccountStore.Delete
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:11
- Namespace: JustAnotherGitGui.Services
- Anchor: Task Delete(CancellationToken ct);
- Called-by: MainViewModel.SignOut (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:590)

#### method AccountStore.DeleteCredential
- Location: src/JustAnotherGitGui/Services/AccountStore.cs:68
- Namespace: JustAnotherGitGui.Services
- Anchor: private void DeleteCredential()
- Calls: AccountStore.CredDeleteW (src/JustAnotherGitGui/Services/AccountStore.cs:65)
- Called-by: AccountStore.Delete (src/JustAnotherGitGui/Services/AccountStore.cs:40)

## tests/JustAnotherGitGui.Tests/GitHubTests.cs

### class GitHubTests
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:9
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class GitHubTests
- Summary: Tests device authorization, cancellation, private repository access and pull request links with simulated HTTP and local Git remotes.
- Tags: GitHub, OAuth, device flow, pull request, inloggning, enhetskod, privata repon

### class Mock
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:40
- Namespace: JustAnotherGitGui.Tests
- Anchor: internal sealed class Mock(params string[] replies) : HttpMessageHandler
- Summary: Supplies controlled GitHub HTTP responses without contacting a live account.
- Extends: HttpMessageHandler

#### method Mock.SendAsync
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:47
- Namespace: JustAnotherGitGui.Tests
- Anchor: protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)

#### method GitHubTests.DeviceAndPullRequests
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:84
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceAndPullRequests()
- Calls: GitHub.SignIn, GitHub.PullRequest

#### method GitHubTests.DeviceDenial
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:226
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceDenial()
- Calls: GitHub.SignIn

#### method GitHubTests.DevicePollingStopsOnCancellation
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:273
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DevicePollingStopsOnCancellation()
- Calls: GitHub.SignIn

#### method GitHubTests.PrivateListingAndSyncKeepCredentialsOutOfRepositoryConfig
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:175
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PrivateListingAndSyncKeepCredentialsOutOfRepositoryConfig()
- Calls: GitHub.Repos, Repository.Clone, Repository.Push, Repository.Fetch, Repository.Pull

#### method GitHubTests.DeviceErrorsDoNotPromptOrDiscloseResponse
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:248
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceErrorsDoNotPromptOrDiscloseResponse(string response, string expected)

#### method GitHubTests.DevicePollingStopsBeforeExpiredRequest
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:263
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DevicePollingStopsBeforeExpiredRequest(string response)

#### method GitHubTests.RejectedAccountSuggestsReconnectingWithoutDisclosingResponse
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:233
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RejectedAccountSuggestsReconnectingWithoutDisclosingResponse()

#### method GitHubTests.PrivateRepositoriesOnLaterPagesRemainSelectable
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:110
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PrivateRepositoriesOnLaterPagesRemainSelectable()

#### method GitHubTests.PullRequestRecognizesOriginsWithoutEnablingGitHubHttpAuth
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:126
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PullRequestRecognizesOriginsWithoutEnablingGitHubHttpAuth(string origin)

#### method GitHubTests.PublishRejectsMismatchedVisibilityOrDestination
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:140
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishRejectsMismatchedVisibilityOrDestination(string reply)

#### method GitHubTests.WindowsCredentialManagerRestoresAndRemovesAnIsolatedSignIn
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:12
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WindowsCredentialManagerRestoresAndRemovesAnIsolatedSignIn()
- Summary: Verifies restart and sign-out using a unique Windows credential target and a synthetic account.
- Tags: windows, credential manager, inloggning

#### method GitHubTests.PushUsesItsOwnAddressAndGitHubCredentials
- Location: tests/JustAnotherGitGui.Tests/GitHubTests.cs:150
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PushUsesItsOwnAddressAndGitHubCredentials()
- Summary: Checks that SSH and HTTPS addresses can differ between fetch and push, including a real local transfer.
- Tags: pushurl, inloggning, autentisering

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
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42), MergeEditor.PreviousConflict (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:305), MergeEditor.NextConflict (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:306), MergeEditor.NextUnresolved (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:307), SourceSide.Build (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52)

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
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42)

#### method MergeEditor.NextUnresolved
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:307
- Namespace: JustAnotherGitGui.Views
- Anchor: private void NextUnresolved(object? sender, RoutedEventArgs e)
- Calls: MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190)

#### method MergeEditor.PrepareSave
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:24
- Namespace: JustAnotherGitGui.Views
- Anchor: internal string PrepareSave() => draft.PrepareSave();
- Calls: MergeDraft.PrepareSave (src/JustAnotherGitGui/Views/MergeDraft.cs:139)
- Called-by: MainWindow.EditConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:41)

#### method MergeEditor.SetFileProgress
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:26
- Namespace: JustAnotherGitGui.Views
- Anchor: internal void SetFileProgress(int remaining, string? nextPath)
- Summary: Shows the file counter and switches the primary action between Save & Next and Save and stage.
- Tags: filnummer, nästa fil, save and next
- Called-by: MainWindow.ShowConflict (src/JustAnotherGitGui/Views/ConflictEditor.cs:17), MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42)

#### method MergeEditor.Configure
- Location: src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:103
- Namespace: JustAnotherGitGui.Views
- Anchor: private static void Configure(TextEditor editor)
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42), SourceSide.Build (src/JustAnotherGitGui/Views/MergeEditor.Rendering.cs:52)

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
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42), MergeEditor.Navigate (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:190), MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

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
- Calls: MergeDraft.Choose (src/JustAnotherGitGui/Views/MergeDraft.cs:50), MergeEditor.RevealBlock (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:160), MergeEditor.Refresh (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:201), MergeEditor.ScrollResult (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:180), MergeEditor.MatchLargeBlock (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:144)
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
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42)

#### method MergeDraft.Lf
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:42
- Namespace: JustAnotherGitGui.Views
- Anchor: private static string Lf(string text) => text.Replace("\r\n", "\n");
- Called-by: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44)

#### method MergeDraft.Render
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:44
- Namespace: JustAnotherGitGui.Views
- Anchor: private string Render(int index, BlockSpan span)
- Calls: ConflictSection.TextFor (src/JustAnotherGitGui/Services/Conflict.cs:26), MergeDraft.Lf (src/JustAnotherGitGui/Views/MergeDraft.cs:42)
- Called-by: MergeDraft.Choose (src/JustAnotherGitGui/Views/MergeDraft.cs:50), MergeDraft.OnChange (src/JustAnotherGitGui/Views/MergeDraft.cs:77)

#### method MergeDraft.Choose
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:50
- Namespace: JustAnotherGitGui.Views
- Anchor: internal void Choose(int index, ConflictSide pick, bool omit, bool replaceEdit)
- Calls: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44), MergeDraft.Record (src/JustAnotherGitGui/Views/MergeDraft.cs:127)
- Called-by: MergeEditor.Choose (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:262)

#### method MergeDraft.OnChange
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:77
- Namespace: JustAnotherGitGui.Views
- Anchor: private void OnChange(object? sender, DocumentChangeEventArgs e)
- Summary: Moves following blocks after typing and guards edits that span multiple conflicts.
- Tags: edit, klistra in, redigera
- Calls: MergeDraft.Render (src/JustAnotherGitGui/Views/MergeDraft.cs:44), MergeDraft.Record (src/JustAnotherGitGui/Views/MergeDraft.cs:127)

#### method MergeDraft.Record
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:127
- Namespace: JustAnotherGitGui.Views
- Anchor: private void Record(BlockSpan[] next)
- Called-by: MergeDraft.Choose (src/JustAnotherGitGui/Views/MergeDraft.cs:50), MergeDraft.OnChange (src/JustAnotherGitGui/Views/MergeDraft.cs:77)

### class RestoreSpans
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:133
- Namespace: JustAnotherGitGui.Views
- Anchor: private sealed class RestoreSpans(MergeDraft owner, BlockSpan[] before, BlockSpan[] after) : IUndoableOperation
- Summary: Restores block positions and selections in the same undo operation as the corresponding text change.
- Tags: ångra, historik
- Implements: IUndoableOperation (external)

#### method RestoreSpans.Undo
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:135
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Undo() => owner.spans = before;

#### method RestoreSpans.Redo
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:136
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Redo() => owner.spans = after;

#### method MergeDraft.PrepareSave
- Location: src/JustAnotherGitGui/Views/MergeDraft.cs:139
- Namespace: JustAnotherGitGui.Views
- Anchor: internal string PrepareSave()
- Calls: Conflict.ManualResult (src/JustAnotherGitGui/Services/Conflict.cs:183), ConflictSection.Replace (src/JustAnotherGitGui/Services/Conflict.cs:72), ConflictSection.Take (src/JustAnotherGitGui/Services/Conflict.cs:63)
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
- Called-by: MergeEditor.MergeEditor (src/JustAnotherGitGui/Views/MergeEditor.axaml.cs:42)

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
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:103), WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:332), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:243), WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:281)

#### method WindowTests.Press
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void Press(Control view, string name)
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:103), WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:332), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:243), WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:281)

#### method WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:103
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits()
- Calls: WindowTests.CreateConflicts (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:28), WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Idle (tests/JustAnotherGitGui.Tests/WindowTests.cs:1649)

#### method WindowTests.MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:332
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorKeepsLongBlockSelectorsVisibleAndProtectsTypedResult()
- Calls: WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Capture (tests/JustAnotherGitGui.Tests/WindowTests.cs:1656)

#### method WindowTests.CreateConflicts
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:28
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task CreateConflicts(Sandbox sandbox, params string[] files)
- Called-by: WindowTests.MergeEditorAdvancesToHiddenFileOnlyAfterStagingAndNeverCommits (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:103), WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:243)

#### method WindowTests.MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:243
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorKeepingCurrentCanFinishMergeWithNoStagedDifferences()
- Calls: WindowTests.CreateConflicts (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:28), WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Idle (tests/JustAnotherGitGui.Tests/WindowTests.cs:1649)

#### method WindowTests.MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:281
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MergeEditorProtectsUnresolvedRangesAndRestoresThemWithKeyboardUndo()
- Calls: WindowTests.Block (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:18), WindowTests.Press (tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:21), WindowTests.Capture (tests/JustAnotherGitGui.Tests/WindowTests.cs:1656)

#### method WindowTests.RefreshKeepsAnUnresolvedDraftAndRetiresExternallyResolvedEditors
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:46
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RefreshKeepsAnUnresolvedDraftAndRetiresExternallyResolvedEditors()

#### method WindowTests.FinalConflictUsesTheSelectedBlobEndingUnlessEdited
- Location: tests/JustAnotherGitGui.Tests/MergeEditorTests.cs:197
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FinalConflictUsesTheSelectedBlobEndingUnlessEdited(string ours, string theirs,
- Summary: Compares the visible result, saved file and staged blob after choosing a side or manually adding a final newline.
- Tags: git merge, radbrytning, redigera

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
- Location: src/JustAnotherGitGui/Services/GitHub.cs:29
- Namespace: JustAnotherGitGui.Services
- Anchor: public GitHub(HttpClient? client = null, Func<GitCli, string[], string, Task>? push = null)

#### method GitHub.IsHttps
- Location: src/JustAnotherGitGui/Services/GitHub.cs:35
- Namespace: JustAnotherGitGui.Services
- Anchor: public static bool IsHttps(string url) =>
- Summary: Limits app token use in Git to valid HTTPS GitHub repository URLs.
- Tags: credentials, token, säkerhet
- Calls: GitHub.RepositoryName (src/JustAnotherGitGui/Services/GitHub.cs:48)

#### method GitHub.Request
- Location: src/JustAnotherGitGui/Services/GitHub.cs:65
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<JsonElement> Request(string url, CancellationToken ct, HttpContent? body = null, Account? account = null)
- Called-by: GitHub.SignIn (src/JustAnotherGitGui/Services/GitHub.cs:80), GitHub.Repos (src/JustAnotherGitGui/Services/GitHub.cs:145), GitHub.Create (src/JustAnotherGitGui/Services/GitHub.cs:161), GitHub.PullRequest (src/JustAnotherGitGui/Services/GitHub.cs:187)

#### method GitHub.SignIn
- Location: src/JustAnotherGitGui/Services/GitHub.cs:80
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Account> SignIn(Func<string, Task> prompt, CancellationToken ct)
- Summary: Requests a device code, polls for authorization with expiry and backoff, then reads the GitHub login.
- Tags: device code, inloggning, GitHub, engångskod
- Calls: GitHub.Request (src/JustAnotherGitGui/Services/GitHub.cs:65)

#### method GitHub.Repos
- Location: src/JustAnotherGitGui/Services/GitHub.cs:145
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string[]> Repos(Account user, CancellationToken ct)
- Summary: Pages through accessible repositories and validates full names for cloning and Add origin.
- Tags: private, klona, pagination, privata repon
- Calls: GitHub.Request (src/JustAnotherGitGui/Services/GitHub.cs:65), GitHub.ValidName (src/JustAnotherGitGui/Services/GitHub.cs:45)
- Called-by: MainWindow.ChooseOrigin (src/JustAnotherGitGui/Views/ToolbarMenus.cs:109)

#### method GitHub.Create
- Location: src/JustAnotherGitGui/Services/GitHub.cs:161
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> Create(Account user, string name, bool hidden, CancellationToken ct)
- Summary: Creates a user or organization repository and checks remote visibility and URL before any upload.
- Tags: publish, publicera, synlighet, privat
- Calls: GitHub.PublishTarget (src/JustAnotherGitGui/Services/GitHub.cs:57), GitHub.Request (src/JustAnotherGitGui/Services/GitHub.cs:65)
- Called-by: MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:100)

#### method GitHub.PullRequest
- Location: src/JustAnotherGitGui/Services/GitHub.cs:187
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> PullRequest(Account? user, string origin, string branch, CancellationToken ct)
- Summary: Finds an open PR for the origin branch or builds a comparison to its default branch.
- Tags: PR, pull request, jämförelse, default branch
- Calls: GitHub.RepositoryName (src/JustAnotherGitGui/Services/GitHub.cs:48), GitHub.Request (src/JustAnotherGitGui/Services/GitHub.cs:65)
- Called-by: MainWindow.PullRequest (src/JustAnotherGitGui/Views/GitHubActions.cs:15)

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
- Location: src/JustAnotherGitGui/Services/GitHub.cs:125
- Namespace: JustAnotherGitGui.Services
- Anchor: private static InvalidDataException InvalidSignIn() => new("Invalid GitHub sign-in response. Try again.");

#### method GitHub.Expired
- Location: src/JustAnotherGitGui/Services/GitHub.cs:126
- Namespace: JustAnotherGitGui.Services
- Anchor: private static TimeoutException Expired() => new("GitHub code expired. Request a new code.");

#### method GitHub.SignInError
- Location: src/JustAnotherGitGui/Services/GitHub.cs:127
- Namespace: JustAnotherGitGui.Services
- Anchor: private static Exception SignInError(string error) => error switch

#### method GitHub.Field
- Location: src/JustAnotherGitGui/Services/GitHub.cs:136
- Namespace: JustAnotherGitGui.Services
- Anchor: private static string Field(JsonElement data, string key) =>

#### method GitHub.Seconds
- Location: src/JustAnotherGitGui/Services/GitHub.cs:141
- Namespace: JustAnotherGitGui.Services
- Anchor: private static int Seconds(JsonElement data, string key) =>

#### method GitHub.ValidName
- Location: src/JustAnotherGitGui/Services/GitHub.cs:45
- Namespace: JustAnotherGitGui.Services
- Anchor: private static bool ValidName(string name) =>
- Called-by: GitHub.PublishTarget (src/JustAnotherGitGui/Services/GitHub.cs:57), GitHub.Repos (src/JustAnotherGitGui/Services/GitHub.cs:145)

#### method GitHub.RepositoryName
- Location: src/JustAnotherGitGui/Services/GitHub.cs:48
- Namespace: JustAnotherGitGui.Services
- Anchor: internal static string? RepositoryName(string origin)
- Called-by: GitHub.IsHttps (src/JustAnotherGitGui/Services/GitHub.cs:35), GitHub.PullRequest (src/JustAnotherGitGui/Services/GitHub.cs:187)

#### method GitHub.PublishTarget
- Location: src/JustAnotherGitGui/Services/GitHub.cs:57
- Namespace: JustAnotherGitGui.Services
- Anchor: public static string PublishTarget(Account user, string input)
- Summary: Validates personal and organization publication destinations before initializing or committing a folder.
- Tags: publish, organization, publicering, namn
- Calls: GitHub.ValidName (src/JustAnotherGitGui/Services/GitHub.cs:45)
- Called-by: GitHub.Create (src/JustAnotherGitGui/Services/GitHub.cs:161), MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:100)

#### method GitHub.GitToken
- Location: src/JustAnotherGitGui/Services/GitHub.cs:38
- Namespace: JustAnotherGitGui.Services
- Anchor: public static async Task<string?> GitToken(Repository repo, Account? account, bool push = false)
- Summary: Selects the signed-in account token according to the actual HTTPS fetch or push URL.
- Tags: autentisering, konto, pushurl
- Calls: Repository.HasOrigin (src/JustAnotherGitGui/Services/Branches.cs:149), Repository.Origin (src/JustAnotherGitGui/Services/Branches.cs:147), Repository.PushUrls (src/JustAnotherGitGui/Services/Branches.cs:148)
- Called-by: MainWindow.Auth (src/JustAnotherGitGui/Views/RepositoryActions.cs:30)

#### method GitHub.DefaultBranch
- Location: src/JustAnotherGitGui/Services/GitHub.cs:179
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task<string> DefaultBranch(Account? user, string repository, CancellationToken ct)
- Summary: Reads the default branch for a GitHub repository for PR visibility and comparison links.
- Tags: GitHub, PR, standardbranch
- Called-by: MainViewModel.Push (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:110)

## src/JustAnotherGitGui/App.axaml

### module ApplicationStyles
- Location: src/JustAnotherGitGui/App.axaml:1
- Summary: Loads the Fluent styles, editor theme and workspace resources.
- Tags: theme, tema, avalonia

## src/JustAnotherGitGui/JustAnotherGitGui.csproj

### module DesktopProject
- Location: src/JustAnotherGitGui/JustAnotherGitGui.csproj:1
- Summary: Builds the .NET 10 desktop client, sets the executable and Avalonia window icon and selects an up-to-date native compiler.
- Tags: aot, publish, publicering, release, icon, ikon, Windows, Linux, dependencies, Native AOT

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
- Summary: Hosts the workspace with repository, branch and More actions menus and a Last commit menu beside history.
- Tags: layout, arbetsyta, konflikt, avalonia, UI, history, toolbar, commit, context menu, högerklick, welcome, startsida, settings, inställningar, more actions, file tree, trädvy, ändrade filer, unpublished commits, push, opushat, arbetskopia, filter, small screen, meny, last commit
- Calls: MainWindow.Settings (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:312)

### module Welcome
- Location: src/JustAnotherGitGui/Views/MainWindow.axaml:290
- Summary: Shows the Git illustration, open and clone actions, folder drop target and inline errors.
- Tags: start, empty state, startsida, välkomstsida, dra och släpp, GitHub, clone, file tree, trädvy, ändrade filer
- Calls: MainWindow.OpenFolder (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:193), MainWindow.Clone (src/JustAnotherGitGui/Views/RepositoryActions.cs:9), MainWindow.GitHubMenu (src/JustAnotherGitGui/Views/GitHubActions.cs:61)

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
- Summary: Offers move and undo on the current local tip in both history views.
- Tags: context menu, history, graph, right click, högerklick
- Calls: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63), MainWindow.UndoCommit (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:304)
- Called-by: WindowTests.MoveFromHistoryKeepsTheDraftAndRefreshesBothBranches (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:152)

#### method MainWindow.MoveLastCommit
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:58
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void MoveLastCommit(object? sender, RoutedEventArgs e)
- Summary: Opens the latest commit from More actions.
- Tags: move, toolbar, last commit, senaste commit
- Calls: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63)

#### method MainWindow.MoveCommit
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:63
- Namespace: JustAnotherGitGui.Views
- Anchor: private Task MoveCommit(CommitInfo commit, Snapshot state) => VM.Use("Move commit", async repo =>
- Summary: Shows the original commit and destination of the old branch before creating a new branch.
- Tags: move commit, branch, preview, flytta, opushad
- Calls: MainViewModel.Use (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:373), Repository.MoveParent (src/JustAnotherGitGui/Services/Branches.cs:61), Repository.MoveCommitToNewBranch (src/JustAnotherGitGui/Services/Branches.cs:78), MainWindow.BranchDialog (src/JustAnotherGitGui/Views/CommitActions.cs:94), MainWindow.CommitSummary (src/JustAnotherGitGui/Views/CommitActions.cs:87)
- Called-by: MainWindow.CommitContext (src/JustAnotherGitGui/Views/CommitActions.cs:13), MainWindow.MoveLastCommit (src/JustAnotherGitGui/Views/CommitActions.cs:58), WindowTests.MoveFromHistoryKeepsTheDraftAndRefreshesBothBranches (tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:152)

#### method MainWindow.ConfirmMainCommit
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:76
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<(bool Confirmed, string? NewBranch)> ConfirmMainCommit(Snapshot state)
- Summary: Offers a new branch or a direct commit on main and master and handles pending merges separately.
- Tags: main, master, commit anyway, branch, warning, varning
- Calls: MainWindow.BranchDialog (src/JustAnotherGitGui/Views/CommitActions.cs:94), MainWindow.CommitSummary (src/JustAnotherGitGui/Views/CommitActions.cs:87)

#### method MainWindow.CommitSummary
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:87
- Namespace: JustAnotherGitGui.Views
- Anchor: private static Border CommitSummary(string text) => new()
- Summary: Highlights the subject of the commit under review in a bounded preview.
- Tags: commit, summary, dialog, preview
- Called-by: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63), MainWindow.ConfirmMainCommit (src/JustAnotherGitGui/Views/CommitActions.cs:76)

#### method MainWindow.BranchDialog
- Location: src/JustAnotherGitGui/Views/CommitActions.cs:94
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<(bool Confirmed, string? NewBranch)> BranchDialog(string title, string action, string? alternative,
- Summary: Prompts for a new branch with an optional direct commit alternative and safe keyboard defaults.
- Tags: branch, dialog, choice, name, input, ny gren
- Calls: MainWindow.ActionDialog (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:409)
- Called-by: MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63), MainWindow.ConfirmMainCommit (src/JustAnotherGitGui/Views/CommitActions.cs:76)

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
- Calls: MainWindow.CommitContext (src/JustAnotherGitGui/Views/CommitActions.cs:13), MainWindow.MoveCommit (src/JustAnotherGitGui/Views/CommitActions.cs:63)

#### method WindowTests.CommitWarningSupportsCancellationAndBothDestinations
- Location: tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:20
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningSupportsCancellationAndBothDestinations(string branch, bool direct)
- Summary: Checks the saved preference, shortcut cancellation, button confirmation, staged contents and follow-up commits.
- Tags: test, commit, main, master, cancel, branch, staged
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387)

#### method WindowTests.CommitWarningKeepsAPendingMergeOnItsOwnBranch
- Location: tests/JustAnotherGitGui.Tests/CommitWindowTests.cs:111
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitWarningKeepsAPendingMergeOnItsOwnBranch()
- Summary: Verifies explicit merge completion without offering a branch switch.
- Tags: test, merge, warning, commit, main
- Calls: MainViewModel.Commit (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:387)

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
- Calls: MainWindow.Shortcut (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:147), MainWindow.Settings (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:312)

#### method WindowTests.WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles
- Location: tests/JustAnotherGitGui.Tests/WelcomeTests.cs:138
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WelcomeAcceptsOneLocalFolderWithoutMovingOrImportingFiles()
- Summary: Exercises folder drag feedback, rejected file and multiple drops, error recovery and opening from a subfolder.
- Tags: drag, drop, files, folder, test, startsida, dra, släpp
- Calls: MainWindow.WelcomeDrop (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:218), MainWindow.WelcomeDragOver (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:209)

#### method WindowTests.WelcomeClonesALocalRepositoryUsingTheKeyboard
- Location: tests/JustAnotherGitGui.Tests/WelcomeTests.cs:95
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WelcomeClonesALocalRepositoryUsingTheKeyboard()
- Summary: Confirms focus, replacing a proposed directory name and opening a fresh local clone through the start page shortcut.
- Tags: test, clone, folder, keyboard, genväg, startsida, klona
- Calls: MainWindow.Ask (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:369), MainWindow.CloneInto (src/JustAnotherGitGui/Views/RepositoryActions.cs:15)

## tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:14
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Exercises GitHub menu navigation, sign-in, publish review and modal sizes with mock HTTP.
- Tags: dialog, GitHub, test

#### method WindowTests.OpenGitHub
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:55
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void OpenGitHub(MainWindow view)

#### method WindowTests.Answer
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:62
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task Answer(MainWindow view, string title, string action,

#### method WindowTests.DeviceLoginClearsCodesAndSupportsSessionSignOut
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:243
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DeviceLoginClearsCodesAndSupportsSessionSignOut(string outcome)

#### method WindowTests.PublishReviewsInitialCommitAndVisibility
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:611
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishReviewsInitialCommitAndVisibility(bool hidden, bool changeAfterReview, bool cleanHead)
- Summary: Checks private and public visibility, clean HEAD, stale changes, ignored files, PR links and safe repository configuration.
- Tags: GitHub, publish, publicering, PR

### class TestAccounts
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:16
- Namespace: JustAnotherGitGui.Tests
- Anchor: private sealed class TestAccounts : IAccountStore
- Summary: Simulates the keyring in memory without touching desktop credentials.
- Tags: keyring, nyckelring

#### method TestAccounts.Load
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:22
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task<Account?> Load(CancellationToken ct)

#### method TestAccounts.Save
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:29
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task Save(Account account, CancellationToken ct)

#### method TestAccounts.Delete
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:36
- Namespace: JustAnotherGitGui.Tests
- Anchor: public Task Delete(CancellationToken ct)

#### method WindowTests.CheckSignInPrivacy
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:44
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void CheckSignInPrivacy(Sandbox sandbox, MainViewModel vm)

#### method WindowTests.RememberedGitHubSignInSurvivesRestartUntilSignOut
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:319
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RememberedGitHubSignInSurvivesRestartUntilSignOut()
- Summary: Checks device login, restart, sign-out and privacy of configuration and activity logs.
- Tags: GitHub, restart, omstart, sekretess

#### method WindowTests.LockedKeyringAllowsLocalWorkAndRetry
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:410
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LockedKeyringAllowsLocalWorkAndRetry()

#### method WindowTests.LoadSavedGitHubSignInCanRetryAfterMissingCredential
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:368
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LoadSavedGitHubSignInCanRetryAfterMissingCredential()

#### method WindowTests.PublishRejectsInvalidInputBeforeCreatingOrCommitting
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:564
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishRejectsInvalidInputBeforeCreatingOrCommitting(string name, string summary, bool origin, string error)

#### method WindowTests.PullChecksTheDisplayedBranchAndCommit
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:463
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PullChecksTheDisplayedBranchAndCommit(bool switchBranch)
- Summary: Exercises the toolbar after an external branch change or a new commit.
- Tags: hämta, regression, inaktuell

#### method WindowTests.PullRequestDistinguishesDetachedHeadFromLiteralBranchName
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:507
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PullRequestDistinguishesDetachedHeadFromLiteralBranchName(bool detached)
- Summary: Ensures a real branch named (detached) can open a pull request while detached HEAD cannot.
- Tags: frikopplad, gren, github

#### method WindowTests.LocalGitHubPush
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:156
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task LocalGitHubPush(Sandbox sandbox)

#### method WindowTests.PullRequestRequiresSuccessfulSignedInPushToCurrentGitHubTarget
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:165
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PullRequestRequiresSuccessfulSignedInPushToCurrentGitHubTarget()
- Summary: Checks toolbar visibility and layout using local pushes with an SSH transport redirected to a bare test repository.
- Tags: PR, GitHub, toolbar

#### method WindowTests.SignedInAddOriginOffersSearchAndManualUrls
- Location: tests/JustAnotherGitGui.Tests/GitHubWindowTests.cs:81
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SignedInAddOriginOffersSearchAndManualUrls(string mode)
- Summary: Checks GitHub origin selection, cancellation and manual fallback when the repository list is empty or unavailable.
- Tags: GitHub, Add origin, repository search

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
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:78
- Namespace: JustAnotherGitGui.Views
- Anchor: public void ResetTree() => tree = new();

#### method FileList.Update
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:80
- Namespace: JustAnotherGitGui.Views
- Anchor: public void Update(Change[] files, bool showTree, Change? selected, string? filter = null)
- Summary: Synchronizes the projected rows and selected file.
- Tags: file tree, trädvy, ändrade filer
- Calls: FileTree.Update (src/JustAnotherGitGui/Models/FileTree.cs:91)

#### method FileList.ExpandAll
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:91
- Namespace: JustAnotherGitGui.Views
- Anchor: public void ExpandAll(bool expand)

#### method FileList.RefreshRows
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:97
- Namespace: JustAnotherGitGui.Views
- Anchor: private void RefreshRows(IFileRow? folder)

#### method FileList.ToggleFolder
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:119
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ToggleFolder(object? sender, RoutedEventArgs e)

#### method FileList.FolderKey
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:129
- Namespace: JustAnotherGitGui.Views
- Anchor: private void FolderKey(object? sender, KeyEventArgs e)

#### method FileList.HandledTap
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:141
- Namespace: JustAnotherGitGui.Views
- Anchor: private void HandledTap(object? sender, TappedEventArgs e) => e.Handled = true;

#### method FileList.ToggleFile
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:143
- Namespace: JustAnotherGitGui.Views
- Anchor: private void ToggleFile(object? sender, RoutedEventArgs e)

#### method FileList.ConnectFolderToggle
- Location: src/JustAnotherGitGui/Views/FileList.axaml.cs:51
- Namespace: JustAnotherGitGui.Views
- Anchor: internal static void ConnectFolderToggle(Button button, params FileList[] lists)
- Summary: Uses one folder button for one or more file lists, tracking manual expansion, visibility and accessibility labels.
- Tags: history, folders, mappar, historik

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
- Location: src/JustAnotherGitGui/Models/FileTree.cs:91
- Namespace: JustAnotherGitGui.Models
- Anchor: public void Update(Change[] visible, bool showTree, string? query = null)
- Called-by: FileList.Update (src/JustAnotherGitGui/Views/FileList.axaml.cs:80)

#### method FileTree.Toggle
- Location: src/JustAnotherGitGui/Models/FileTree.cs:114
- Namespace: JustAnotherGitGui.Models
- Anchor: public void Toggle(IFileRow row)

#### method FileTree.ExpandAll
- Location: src/JustAnotherGitGui/Models/FileTree.cs:129
- Namespace: JustAnotherGitGui.Models
- Anchor: public void ExpandAll(bool expand)

#### method FileTree.Render
- Location: src/JustAnotherGitGui/Models/FileTree.cs:145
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
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:50
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FolderSkipsConflictsAndNestedRepositoriesAndReportsGitErrors()

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:87
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests

#### method WindowTests.FileTreeSelectionAndDoubleClick
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:92
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FileTreeSelectionAndDoubleClick(bool tree)

#### method WindowTests.FileTreeWorkspaceAndHistory
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:188
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FileTreeWorkspaceAndHistory()
- Summary: Checks folder toggle visibility, manual expansion, staging and history with filtered and large trees.
- Tags: file tree, folders

#### method WindowTests.CompactListsLeaveBothSectionsAndCommitControlsAccessible
- Location: tests/JustAnotherGitGui.Tests/FileTreeTests.cs:136
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CompactListsLeaveBothSectionsAndCommitControlsAccessible()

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
- Called-by: AccountStore.Load (src/JustAnotherGitGui/Services/AccountStore.cs:17)

#### method LinuxKeyring.Save
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:22
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Task Save(string target, string json, CancellationToken ct) =>
- Called-by: AccountStore.Save (src/JustAnotherGitGui/Services/AccountStore.cs:32)

#### method LinuxKeyring.Delete
- Location: src/JustAnotherGitGui/Services/LinuxKeyring.cs:31
- Namespace: JustAnotherGitGui.Services
- Anchor: public static Task Delete(string target, CancellationToken ct) =>
- Called-by: AccountStore.Delete (src/JustAnotherGitGui/Services/AccountStore.cs:40)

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

## tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs

### class GitHubCloneEnvironment
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:15
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class GitHubCloneEnvironment;
- Summary: Serializes tests that temporarily set the child Git configuration and allow only file transport.
- Tags: integration, Git config, local remotes

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:17
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Runs private cloning and publishing with a headless client, fake GitHub and an isolated Git environment.
- Tags: GitHub, kloning, publicera

### class GitHubCloneTests
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:20
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class GitHubCloneTests : IDisposable
- Summary: Routes GitHub URLs to local repositories and restores the original Git environment after each case.
- Tags: private, clone, kloning, GitHub

#### method GitHubCloneTests.PrivateCloneOpensOnlyTheSelectedRepository
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:137
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PrivateCloneOpensOnlyTheSelectedRepository(string? invalidName)
- Summary: Checks selection, clone destination validation and opening the private checkout.
- Tags: GitHub, clone, privat, klona

#### method GitHubCloneTests.GitHubCloneTests
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:28
- Namespace: JustAnotherGitGui.Tests
- Anchor: public GitHubCloneTests()

#### method GitHubCloneTests.Dispose
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:34
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void Dispose()

#### method GitHubCloneTests.GitAuthorizationHeaderOnlyMatchesGitHubHttps
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:62
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task GitAuthorizationHeaderOnlyMatchesGitHubHttps()
- Summary: Checks Git header scoping by URL, including HTTP, lookalike domains and unauthenticated commands.
- Tags: credentials, token, git config

#### method GitHubCloneTests.PublishNewFolderRequiresExplicitConfirmation
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:79
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishNewFolderRequiresExplicitConfirmation(bool confirm, bool conventional)
- Summary: Verifies initialization, review, cancellation and confirmed publication to a simulated organization.
- Tags: publish folder, publicera, avbryt

#### method GitHubCloneTests.CloneRequiresANewDirectoryAndNeverFollowsDestinationLinks
- Location: tests/JustAnotherGitGui.Tests/GitHubCloneTests.cs:42
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CloneRequiresANewDirectoryAndNeverFollowsDestinationLinks()
- Summary: Rejects existing directories, symlink destinations and dangling links before clone.
- Tags: symlänk, klona, katalog

## tests/JustAnotherGitGui.Tests/TagSuggestionTests.cs

### class TagSuggestionTests
- Location: tests/JustAnotherGitGui.Tests/TagSuggestionTests.cs:10
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class TagSuggestionTests
- Summary: Tests numeric release ranking, legacy versions, annotation dates, prefix handling and collision avoidance using Git.
- Tags: semver, git tags

#### method TagSuggestionTests.SuggestionDefaultsToFirstReleaseAndOrdersNumericVersions
- Location: tests/JustAnotherGitGui.Tests/TagSuggestionTests.cs:13
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SuggestionDefaultsToFirstReleaseAndOrdersNumericVersions()

#### method TagSuggestionTests.SuggestionUsesLatestTaggedCommitAndSkipsExistingNames
- Location: tests/JustAnotherGitGui.Tests/TagSuggestionTests.cs:38
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SuggestionUsesLatestTaggedCommitAndSkipsExistingNames()

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/TagSuggestionTests.cs:62
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Exercises the release tag form and protects against a branch or commit change while the form is open.
- Tags: tagg, release, huvudgren

#### method WindowTests.TagSuggestionRequiresExplicitSelectionAndConfirmation
- Location: tests/JustAnotherGitGui.Tests/TagSuggestionTests.cs:105
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task TagSuggestionRequiresExplicitSelectionAndConfirmation()
- Summary: Checks cancellation, preserved text and explicit selection before confirming a new tag in the toolbar.
- Tags: release, git tags, taggförslag

#### method WindowTests.TagRequiresTheCommitShownInTheForm
- Location: tests/JustAnotherGitGui.Tests/TagSuggestionTests.cs:65
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task TagRequiresTheCommitShownInTheForm()

## src/JustAnotherGitGui/Services/Worktrees.cs

### class Checkout
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:6
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed record Checkout(string Path, string Root, string Key, string Branch, string Head, WorktreeInfo Info)
- Summary: Summarizes checkout identity, changes, lock and removal blockers alongside task metadata.
- Tags: worktrees, dirty, status, låst

#### method Checkout.Matches
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:50
- Namespace: JustAnotherGitGui.Services
- Anchor: public bool Matches(string path) => Path.Equals(path, PathComparison);

### class Repository
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:53
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository
- Summary: Manages Git worktrees and reads per-file changes relative to a saved base or fork point.
- Tags: worktrees, review, agent, granska

#### method Repository.Worktrees
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:55
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<List<Checkout>> Worktrees(Storage storage)
- Summary: Loads each checkout after validating Git's effective folder and administrative directory and reports hidden operations or staged changes in missing worktrees.
- Tags: worktrees, locked, missing, status, checkout, arbetskopior, saknad
- Calls: Storage.WorktreeEntries (src/JustAnotherGitGui/Services/Storage.cs:84), Repository.CheckoutDirectory (src/JustAnotherGitGui/Services/Worktrees.cs:118), Repository.HasPendingOperation (src/JustAnotherGitGui/Services/Worktrees.cs:143), Repository.CountStagedPaths (src/JustAnotherGitGui/Services/Worktrees.cs:149)
- Called-by: Repository.AddWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:153), Repository.RemoveWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:198), MainWindow.ManageWorktrees (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:14)

#### method Repository.AddWorktree
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:153
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<Checkout> AddWorktree(string directory, string branch, Storage storage, string? baseBranch = null)
- Summary: Creates a branch at a selected commit or reuses a free branch, then records the base and start time.
- Tags: worktrees, branch, checkout, skapa
- Calls: Repository.Worktrees (src/JustAnotherGitGui/Services/Worktrees.cs:55), Repository.SaveCheckoutMetadata (src/JustAnotherGitGui/Services/Worktrees.cs:254)
- Called-by: MainWindow.NewWorktree (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:97)

#### method Repository.RemoveWorktree
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:198
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task RemoveWorktree(Checkout tree, Storage storage)
- Summary: Checks the confirmed checkout, retained commits, index flags, physical files and pending operations before removing the checkout without force.
- Tags: worktrees, remove, dirty, ta bort, R1, remove checkout, borttagning, dataförlust
- Calls: Repository.Worktrees (src/JustAnotherGitGui/Services/Worktrees.cs:55), Repository.SaveCheckoutMetadata (src/JustAnotherGitGui/Services/Worktrees.cs:254), Repository.CheckWorktreeFiles (src/JustAnotherGitGui/Services/Worktrees.cs:228), Repository.CountStagedPaths (src/JustAnotherGitGui/Services/Worktrees.cs:149), Repository.HasPendingOperation (src/JustAnotherGitGui/Services/Worktrees.cs:143)
- Called-by: MainWindow.ManageWorktrees (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:14)

#### method Repository.IsCommitId
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:264
- Namespace: JustAnotherGitGui.Services
- Anchor: private static bool IsCommitId(string value) => Regex.IsMatch(value, @"\A[a-f0-9]{40}(?:[a-f0-9]{24})?\z");

#### method Repository.ReviewBase
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:266
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> ReviewBase(Checkout tree)
- Summary: Uses a valid recorded commit or computes the common ancestor with the main checkout.
- Tags: worktree, fork, merge-base
- Called-by: MainWindow.ReviewWorktree (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:189)

#### method Repository.ReviewFiles
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:283
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string[]> ReviewFiles(string start)
- Summary: Lists tracked and untracked paths changed since the review base, excluding ignored files.
- Tags: worktree, changes, diff, granskning
- Called-by: MainWindow.ReviewWorktree (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:189)

#### method Repository.ReviewLineCounts
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:291
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<(long Added, long Removed)> ReviewLineCounts(string start)
- Summary: Sums Git line deltas for tracked and new text files on demand without editing the index.
- Tags: worktree, numstat, additions, deletions
- Called-by: WorktreeReview.CountLines (src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:60)

#### method Repository.ReviewDiff
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:318
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task<string> ReviewDiff(string start, string file, bool preview = false)
- Summary: Combines a tracked deletion with a new untracked file at the same path and excludes descendant diffs.
- Tags: worktree, diff, preview, granska, review, untracked, granskning
- Called-by: WorktreeReview.LoadFile (src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:35)

#### method Repository.SaveCheckoutMetadata
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:254
- Namespace: JustAnotherGitGui.Services
- Anchor: private static void SaveCheckoutMetadata(Storage storage, Checkout tree, WorktreeInfo? created)
- Summary: Reports successful Git changes separately if creating or clearing task metadata fails.
- Tags: worktree, metadata, recovery
- Calls: Storage.SaveInfo (src/JustAnotherGitGui/Services/Storage.cs:92)
- Called-by: Repository.AddWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:153), Repository.RemoveWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:198)

#### method Repository.CheckoutDirectory
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:118
- Namespace: JustAnotherGitGui.Services
- Anchor: private static async Task<string> CheckoutDirectory(GitCli other, string common, bool main)
- Summary: Checks the effective working tree and the identity of its main or linked Git directory before reading metadata.
- Tags: gitdir, core.worktree, checkout identity, arbetskatalog
- Calls: Repository.PointsToCheckout (src/JustAnotherGitGui/Services/Worktrees.cs:130)
- Called-by: Repository.Worktrees (src/JustAnotherGitGui/Services/Worktrees.cs:55)

#### method Repository.PointsToCheckout
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:130
- Namespace: JustAnotherGitGui.Services
- Anchor: private static bool PointsToCheckout(string admin, string path)
- Summary: Verifies the backlink from a linked Git directory to the listed checkout, including relative gitdir paths.
- Tags: symlink, föräldralänk, gitdir
- Called-by: Repository.CheckoutDirectory (src/JustAnotherGitGui/Services/Worktrees.cs:118)

#### method Repository.MissingWorktreeDirectory
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:138
- Namespace: JustAnotherGitGui.Services
- Anchor: private static string MissingWorktreeDirectory(string common, string path) =>
- Summary: Locates the unique per-worktree directory when the checkout has moved or is unavailable.
- Tags: gitdir, missing checkout

#### method Repository.HasPendingOperation
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:143
- Namespace: JustAnotherGitGui.Services
- Anchor: private static bool HasPendingOperation(string admin) =>
- Summary: Checks per-worktree merge, autostash, rebase, bisect, sequencer and Git lock markers.
- Tags: MERGE_AUTOSTASH, bisect, rebase, pågående operation
- Called-by: Repository.Worktrees (src/JustAnotherGitGui/Services/Worktrees.cs:55), Repository.RemoveWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:198)

#### method Repository.CheckWorktreeFiles
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:228
- Namespace: JustAnotherGitGui.Services
- Anchor: private void CheckWorktreeFiles(string root, HashSet<string> tracked)
- Summary: Compares physical paths with the index using exact case, blocks nested Git data and skips traversing symlinks and junctions.
- Tags: nested repository, core.ignorecase, ignorerade filer
- Called-by: Repository.RemoveWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:198)

#### method Repository.SaveWorktreeInfo
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:188
- Namespace: JustAnotherGitGui.Services
- Anchor: public async Task SaveWorktreeInfo(Checkout tree, Storage storage, WorktreeInfo? info)
- Summary: Rechecks the checkout identity after editing and saves only against the metadata the dialog originally showed.
- Tags: metadata, task, agent, anteckningar
- Calls: Storage.SaveInfo (src/JustAnotherGitGui/Services/Storage.cs:92)
- Called-by: MainWindow.EditWorktree (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:143)

#### method Repository.CountStagedPaths
- Location: src/JustAnotherGitGui/Services/Worktrees.cs:149
- Namespace: JustAnotherGitGui.Services
- Anchor: private async Task<int> CountStagedPaths(string admin) =>
- Summary: Checks the per-worktree index for staged changes without requiring the working directory to exist.
- Tags: index, missing, stagad
- Called-by: Repository.Worktrees (src/JustAnotherGitGui/Services/Worktrees.cs:55), Repository.RemoveWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:198)

## src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs

### class WorktreeReview
- Location: src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:9
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class WorktreeReview : UserControl
- Summary: Displays the changed file list, virtualized unified diff and optional line totals for a selected worktree.
- Tags: worktree, review, diff, granskning

#### method WorktreeReview.WorktreeReview
- Location: src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:16
- Namespace: JustAnotherGitGui.Views
- Anchor: public WorktreeReview()

#### method WorktreeReview.ShowFiles
- Location: src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:23
- Namespace: JustAnotherGitGui.Views
- Anchor: public void ShowFiles(string path, string basis, string[] files, CancellationToken ct)
- Called-by: MainWindow.ReviewWorktree (src/JustAnotherGitGui/Views/WorktreeDialogs.cs:189)

#### method WorktreeReview.LoadFile
- Location: src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:35
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task LoadFile()
- Summary: Replaces stale file requests with a bounded preview for the latest selection.
- Tags: worktree, preview, cancellation
- Calls: Repository.ReviewDiff (src/JustAnotherGitGui/Services/Worktrees.cs:318)

#### method WorktreeReview.CountLines
- Location: src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:60
- Namespace: JustAnotherGitGui.Views
- Anchor: private async void CountLines(object? sender, RoutedEventArgs e)
- Summary: Shows aggregate additions and deletions when requested in the review dialog.
- Tags: worktree, numstat
- Calls: Repository.ReviewLineCounts (src/JustAnotherGitGui/Services/Worktrees.cs:291)

## src/JustAnotherGitGui/Views/WorktreeDialogs.cs

### class MainWindow
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:12
- Namespace: JustAnotherGitGui.Views
- Anchor: public partial class MainWindow
- Summary: Hosts worktree management, task editing and review in modal dialogs.
- Tags: worktree, agent, metadata, arbetskopia

#### method MainWindow.ManageWorktrees
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:14
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task ManageWorktrees(CancellationToken ct)
- Summary: Shows each checkout's branch, task and state and guards removal of checked-out or open tabs.
- Tags: worktrees, agents, dialog
- Calls: Repository.Worktrees (src/JustAnotherGitGui/Services/Worktrees.cs:55), Repository.RemoveWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:198)
- Called-by: MainWindow.Worktrees (src/JustAnotherGitGui/Views/RepositoryActions.cs:52)

#### method MainWindow.WorktreeAction
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:67
- Namespace: JustAnotherGitGui.Views
- Anchor: private static Button WorktreeAction(string label)

#### method MainWindow.CheckoutRow
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:74
- Namespace: JustAnotherGitGui.Views
- Anchor: private static Control CheckoutRow(Checkout tree)
- Summary: Distinguishes detached HEAD from a literal branch name and identifies ongoing operations in the list.
- Tags: worktree, detached, branch

#### method MainWindow.NewWorktree
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:97
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task<Checkout?> NewWorktree(Repository repo)
- Summary: Suggests a checkout folder for a branch and lets the user choose a local base.
- Tags: worktree, branch, new, skapa
- Calls: Repository.AddWorktree (src/JustAnotherGitGui/Services/Worktrees.cs:153)

#### method MainWindow.ReviewLabel
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:136
- Namespace: JustAnotherGitGui.Views
- Anchor: private static string ReviewLabel(string value) => char.ToUpperInvariant(value[0]) + value[1..].Replace('_', ' ');

#### method MainWindow.EditWorktree
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:143
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task EditWorktree(Repository repo, Checkout tree)
- Summary: Edits task, agent, notes and review or test states with byte limits and rechecks the selected checkout before saving or clearing metadata.
- Tags: worktree, metadata, notes, uppgift, worktrees, redigera
- Calls: Storage.SaveInfo (src/JustAnotherGitGui/Services/Storage.cs:92), Repository.SaveWorktreeInfo (src/JustAnotherGitGui/Services/Worktrees.cs:188)

#### method MainWindow.ReviewWorktree
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:189
- Namespace: JustAnotherGitGui.Views
- Anchor: private async Task ReviewWorktree(Checkout tree, CancellationToken ct)
- Summary: Builds the file review dialog and cancels outstanding reads when it closes.
- Tags: worktree, diff, granska
- Calls: Repository.ReviewBase (src/JustAnotherGitGui/Services/Worktrees.cs:266), Repository.ReviewFiles (src/JustAnotherGitGui/Services/Worktrees.cs:283), WorktreeReview.ShowFiles (src/JustAnotherGitGui/Views/WorktreeReview.axaml.cs:23)

#### method MainWindow.TaskField
- Location: src/JustAnotherGitGui/Views/WorktreeDialogs.cs:138
- Namespace: JustAnotherGitGui.Views
- Anchor: private static DockPanel TaskField(string name, TextBox input) => new()

## tests/JustAnotherGitGui.Tests/RegressionTests.cs

### class RegressionTests
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:11
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class RegressionTests : IDisposable
- Summary: Exercises archived edge cases for Git status, history, tag rollback, non-UTF-8 data, symlinks, cleanup, conflict output and diff alignment.
- Tags: migration, git, t16

#### method RegressionTests.Dispose
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:16
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void Dispose() => box.Dispose();

#### method RegressionTests.StageAllTracksAddEditAndDeleteAndHistoryReportsTheDeletion
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:19
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task StageAllTracksAddEditAndDeleteAndHistoryReportsTheDeletion()

#### method RegressionTests.DiffDisplaysNonUtf8TextAndDiscardChecksTheSelectedFileKind
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:54
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DiffDisplaysNonUtf8TextAndDiscardChecksTheSelectedFileKind()

#### method RegressionTests.StagingThroughALinkPreservesTheIndexAndStagingALinkReportsTypeChange
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:102
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task StagingThroughALinkPreservesTheIndexAndStagingALinkReportsTypeChange()

#### method RegressionTests.DetachedHeadRejectsUndoAndTagsAndAnEmptyReleaseNameIsInvalid
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:123
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DetachedHeadRejectsUndoAndTagsAndAnEmptyReleaseNameIsInvalid()

#### method RegressionTests.RejectedPushReportsRollbackFailureAndProtectsTheReplacementTag
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:137
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RejectedPushReportsRollbackFailureAndProtectsTheReplacementTag()
- Summary: Uses a pre-push hook to replace a local tag and verifies the aggregate error and preservation of the newer tag.
- Tags: git refs, race, git tag

#### method RegressionTests.ConflictsKeepBlankLinesAndAllowExplicitlyEmptyResults
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:158
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void ConflictsKeepBlankLinesAndAllowExplicitlyEmptyResults()

#### method RegressionTests.LargeConflictsKeepBothSourcesWithoutQuadraticAlignment
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:179
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void LargeConflictsKeepBothSourcesWithoutQuadraticAlignment()

#### method RegressionTests.ResetReportsTheFileThatCouldNotBeCleaned
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:76
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ResetReportsTheFileThatCouldNotBeCleaned()

#### method RegressionTests.AdjacentPatchReplacementsStaySeparateAndHeadersResetLineNumbers
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:190
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void AdjacentPatchReplacementsStaySeparateAndHeadersResetLineNumbers()

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:203
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests

#### method WindowTests.SettingsAcceptDistinctScopesAndRejectInvalidInputWithoutSaving
- Location: tests/JustAnotherGitGui.Tests/RegressionTests.cs:206
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SettingsAcceptDistinctScopesAndRejectInvalidInputWithoutSaving()
- Summary: Verifies plain prefixes, trimmed unique custom scopes and rejection of an invalid settings edit without persisting it.
- Tags: conventional commits, preferences, inställningar

## tests/JustAnotherGitGui.Tests/WorktreeTests.cs

### class WorktreeTests
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:7
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class WorktreeTests : IDisposable
- Summary: Exercises checkout lifecycle, operation and file protection, concurrent metadata saves and read-only review in temporary repositories.
- Tags: worktree, tests, metadata, regression, R1, borttagning, review

#### method WorktreeTests.Dispose
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:13
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void Dispose() => box.Dispose();

#### method WorktreeTests.Start
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:15
- Namespace: JustAnotherGitGui.Tests
- Anchor: private async Task<string> Start()

#### method WorktreeTests.Add
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:25
- Namespace: JustAnotherGitGui.Tests
- Anchor: private Task<Checkout> Add() => Repo.AddWorktree(Linked, "feature/task", Store);

#### method WorktreeTests.Listed
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:26
- Namespace: JustAnotherGitGui.Tests
- Anchor: private async Task<Checkout> Listed() => (await Repo.Worktrees(Store)).Single(t => t.Path == Linked);

#### method WorktreeTests.AddFromChosenBranchReuseFreeBranchAndOpenFromLinkedCheckout
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:29
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task AddFromChosenBranchReuseFreeBranchAndOpenFromLinkedCheckout()

#### method WorktreeTests.RejectBusyAndInvalidBranchesDuplicateNamesAndOccupiedPaths
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:71
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RejectBusyAndInvalidBranchesDuplicateNamesAndOccupiedPaths()

#### method WorktreeTests.RemovalRechecksContentAndLocksAfterConfirmation
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:101
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalRechecksContentAndLocksAfterConfirmation(string state)

#### method WorktreeTests.MixedStateShowsEveryNonzeroCount
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:306
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MixedStateShowsEveryNonzeroCount()

#### method WorktreeTests.RemovalProtectsHiddenLocalEdits
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:324
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalProtectsHiddenLocalEdits(string flag)

#### method WorktreeTests.LinkTargetsAreNeverRemoved
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:337
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LinkTargetsAreNeverRemoved()

#### method WorktreeTests.MissingWorktreeCanBeRemovedOnlyWhileAbsent
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:354
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MissingWorktreeCanBeRemovedOnlyWhileAbsent()

#### method WorktreeTests.ChangedTipMetadataOrDetachedCommitBlocksRemoval
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:377
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ChangedTipMetadataOrDetachedCommitBlocksRemoval()

#### method WorktreeTests.MetadataKeysLimitsReviewStatesAndClearingStayIndependent
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:449
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MetadataKeysLimitsReviewStatesAndClearingStayIndependent()

#### method WorktreeTests.MetadataFromNewerVersionsKeepsNotesAndDefaultsUnknownStates
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:498
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void MetadataFromNewerVersionsKeepsNotesAndDefaultsUnknownStates()

#### method WorktreeTests.ReviewUsesRecordedBaseOrForkAndReportsMissingCommits
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:514
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReviewUsesRecordedBaseOrForkAndReportsMissingCommits()

#### method WorktreeTests.ReviewShowsFullChangesExactPathsBinaryAndUntrackedWithoutTouchingTheIndex
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:564
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReviewShowsFullChangesExactPathsBinaryAndUntrackedWithoutTouchingTheIndex()

#### method WorktreeTests.ReusingAnExternallyRemovedCheckoutKeepsExistingMetadataAndReportsCreation
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:400
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReusingAnExternallyRemovedCheckoutKeepsExistingMetadataAndReportsCreation()

#### method WorktreeTests.RemovalReportsGitSuccessIfMetadataCannotBeWritten
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:415
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalReportsGitSuccessIfMetadataCannotBeWritten()

#### method WorktreeTests.MetadataKeepsAnySingleNonDefaultFieldAndDropsAnEmptyEntry
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:480
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void MetadataKeepsAnySingleNonDefaultFieldAndDropsAnEmptyEntry()

#### method WorktreeTests.RemovalProtectsNestedGitHistoryEvenWhenFilesMatch
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:140
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalProtectsNestedGitHistoryEvenWhenFilesMatch()

#### method WorktreeTests.RemovalProtectsPendingMergeAutostash
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:159
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalProtectsPendingMergeAutostash()

#### method WorktreeTests.MissingWorktreeKeepsAnActiveBisect
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:177
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MissingWorktreeKeepsAnActiveBisect()

#### method WorktreeTests.RemovalProtectsIndexWhenDirectoryMovedOutsideGit
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:191
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalProtectsIndexWhenDirectoryMovedOutsideGit()

#### method WorktreeTests.RemovalChecksPhysicalWorktreeEvenWithCoreWorktreeOverride
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:210
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalChecksPhysicalWorktreeEvenWithCoreWorktreeOverride()

#### method WorktreeTests.RemovalProtectsDistinctLocalFileOnCaseSensitiveFileSystem
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:224
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalProtectsDistinctLocalFileOnCaseSensitiveFileSystem()

#### method WorktreeTests.EmptyCheckoutWithEmptyDirectoriesCanBeRemoved
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:238
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task EmptyCheckoutWithEmptyDirectoriesCanBeRemoved()

#### method WorktreeTests.RemovalDoesNotTraverseTrackedDirectoryLinks
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:250
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RemovalDoesNotTraverseTrackedDirectoryLinks()

#### method WorktreeTests.ParentSymlinkCannotBorrowAnotherCheckoutsMetadata
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:267
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ParentSymlinkCannotBorrowAnotherCheckoutsMetadata()
- Summary: Replaces a parent directory with a link to another checkout and verifies that metadata and removal stay isolated.
- Tags: symlink, identitet

#### method WorktreeTests.DetachedHeadAndLiteralBranchNameRemainDistinct
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:293
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task DetachedHeadAndLiteralBranchNameRemainDistinct()

#### method WorktreeTests.ConcurrentMetadataSavesKeepEveryCheckout
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:433
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ConcurrentMetadataSavesKeepEveryCheckout()
- Summary: Starts independent writers together and verifies that each checkout keeps its notes.
- Tags: concurrency, mutex, metadata

#### method WorktreeTests.ReviewReportsBothSidesWhenUntrackingAReplacedFile
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:537
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReviewReportsBothSidesWhenUntrackingAReplacedFile()
- Summary: Checks that both removed and added lines are visible when a staged deletion and untracked file share a path.
- Tags: worktree review, granskning

#### method WorktreeTests.ReviewOfDeletedFileDoesNotIncludeNewChildren
- Location: tests/JustAnotherGitGui.Tests/WorktreeTests.cs:551
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReviewOfDeletedFileDoesNotIncludeNewChildren()

## tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs:13
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Verifies worktree dialogs, task edits, destructive confirmations, file review and tab drafts in Avalonia Headless.
- Tags: worktree, agents, review, tests, headless

#### method WindowTests.ShowWorktrees
- Location: tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs:15
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static void ShowWorktrees(MainWindow view)

#### method WindowTests.Checkouts
- Location: tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs:23
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static ListBox Checkouts(Window dialog) => Assert.Single(dialog.GetLogicalDescendants().OfType<ListBox>());

#### method WindowTests.WorktreeButton
- Location: tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs:24
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static Button WorktreeButton(Window dialog, string label) =>

#### method WindowTests.WorktreeDialogAddsEditsReviewsAndOpensTheSelectedCheckout
- Location: tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs:28
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WorktreeDialogAddsEditsReviewsAndOpensTheSelectedCheckout()

#### method WindowTests.WorktreeDialogConfirmsClearingAndRemovingSeparately
- Location: tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs:192
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WorktreeDialogConfirmsClearingAndRemovingSeparately()

#### method WindowTests.WorktreeDialogIdentifiesDetachedCheckoutByShortCommitId
- Location: tests/JustAnotherGitGui.Tests/WorktreeWindowTests.cs:160
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task WorktreeDialogIdentifiesDetachedCheckoutByShortCommitId()

## src/JustAnotherGitGui/Views/WorktreeReview.axaml

### module WorktreeReview
- Location: src/JustAnotherGitGui/Views/WorktreeReview.axaml:2
- Namespace: JustAnotherGitGui.Views
- Anchor: x:Class="JustAnotherGitGui.Views.WorktreeReview">
- Summary: Lays out a worktree file list, diff preview and count controls in the review dialog.
- Tags: worktree, review, dialog, Avalonia

## src/JustAnotherGitGui/Services/FailureLog.cs

### class FailureLog
- Location: src/JustAnotherGitGui/Services/FailureLog.cs:9
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed class FailureLog
- Summary: Stores up to 250 failure summaries per repository under a hash of the normalized path.
- Tags: failure history, saved failures, fellogg, aktivitetslogg

#### method FailureLog.FailureLog
- Location: src/JustAnotherGitGui/Services/FailureLog.cs:14
- Namespace: JustAnotherGitGui.Services
- Anchor: internal FailureLog(string folder, string repository)
- Called-by: Storage.Failures (src/JustAnotherGitGui/Services/Storage.cs:16)

#### method FailureLog.Read
- Location: src/JustAnotherGitGui/Services/FailureLog.cs:28
- Namespace: JustAnotherGitGui.Services
- Anchor: public string[] Read() => Exists
- Called-by: FailureLog.Record (src/JustAnotherGitGui/Services/FailureLog.cs:32), MainWindow.Activity (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:339)

#### method FailureLog.Record
- Location: src/JustAnotherGitGui/Services/FailureLog.cs:32
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Record(string operation)
- Summary: Persists only timestamps and allowlisted actions via a temporary file.
- Tags: failed operation, historik
- Calls: FailureLog.Read (src/JustAnotherGitGui/Services/FailureLog.cs:28)
- Called-by: MainViewModel.Run (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:338)

#### method FailureLog.Clear
- Location: src/JustAnotherGitGui/Services/FailureLog.cs:54
- Namespace: JustAnotherGitGui.Services
- Anchor: public void Clear() => File.Delete(file);
- Summary: Deletes just this checkout's saved failure log.
- Tags: clear log, rensa logg
- Called-by: MainWindow.Activity (src/JustAnotherGitGui/Views/MainWindow.axaml.cs:339)

#### method FailureLog.Redact
- Location: src/JustAnotherGitGui/Services/FailureLog.cs:24
- Namespace: JustAnotherGitGui.Services
- Anchor: public static string Redact(string message) => Regex.Replace(message,
- Summary: Masks common credentials and URL user information in error messages before display.
- Tags: redaction, secret, token, lösenord
- Called-by: MainViewModel.Report (src/JustAnotherGitGui/ViewModels/MainViewModel.cs:327)

## tests/JustAnotherGitGui.Tests/FailureLogTests.cs

### class FailureLogTests
- Location: tests/JustAnotherGitGui.Tests/FailureLogTests.cs:9
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class FailureLogTests
- Summary: Checks per-repository isolation, opt-in storage, redaction and write failures.
- Tags: activity, saved failures, fellogg

#### method FailureLogTests.FailureFilesAreStableSeparateAndSafeToClear
- Location: tests/JustAnotherGitGui.Tests/FailureLogTests.cs:12
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void FailureFilesAreStableSeparateAndSafeToClear()

#### method FailureLogTests.FailureHistoryRequiresOptInAndNeverWritesCommandOutput
- Location: tests/JustAnotherGitGui.Tests/FailureLogTests.cs:36
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task FailureHistoryRequiresOptInAndNeverWritesCommandOutput()

#### method FailureLogTests.UnavailableLogKeepsTheOriginalFailureInMemory
- Location: tests/JustAnotherGitGui.Tests/FailureLogTests.cs:64
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task UnavailableLogKeepsTheOriginalFailureInMemory()

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/FailureLogTests.cs:79
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Exercises viewing and clearing saved failures after restart in the real log dialog.
- Tags: activity, saved failures, logg

#### method WindowTests.SavedFailuresSurviveRestartAndClearOnlyAfterConfirmation
- Location: tests/JustAnotherGitGui.Tests/FailureLogTests.cs:82
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task SavedFailuresSurviveRestartAndClearOnlyAfterConfirmation()
- Summary: Ensures cancellation retains saved history and explicit confirmation clears it.
- Tags: clear, confirmation, rensa

## .github/smoke-linux.sh

### module LinuxStartupCheck
- Location: .github/smoke-linux.sh:1
- Anchor: #!/usr/bin/env bash
- Summary: Starts the unpacked Linux client in an isolated profile and checks the visible X11 window and owning process.
- Tags: CI, Linux, startup, Xvfb, startkontroll
- Called-by: DesktopBuild (.github/workflows/build.yml:1)

### function cleanup
- Location: .github/smoke-linux.sh:6
- Anchor: cleanup() {
- Summary: Stops the test process and removes the isolated temporary repository and profile.
- Tags: CI, cleanup, städning

## .github/smoke-windows.ps1

### module WindowsStartupCheck
- Location: .github/smoke-windows.ps1:1
- Anchor: param([Parameter(Mandatory)][string]$Executable)
- Summary: Checks the packaged Windows window, clean exit and selected temporary repository in an isolated profile.
- Tags: CI, windows, startup, startkontroll
- Called-by: DesktopBuild (.github/workflows/build.yml:1)

## .github/workflows/build.yml

### module DesktopBuild
- Location: .github/workflows/build.yml:1
- Anchor: name: Desktop
- Summary: Builds, downloads and tests the Linux tarball, Explorer-compatible Windows ZIP and per-user NSIS installer.
- Tags: CI, build, GitHub Actions, test, paket, Windows, Linux, release, artifacts, privacy, PDB, paketering, explorer, zip, utforskaren, packaging, installer, NSIS, Utforskaren
- Calls: LinuxStartupCheck (.github/smoke-linux.sh:1), WindowsStartupCheck (.github/smoke-windows.ps1:1)

## src/JustAnotherGitGui/Views/DemoWindow.axaml

### module DemoLayout
- Location: src/JustAnotherGitGui/Views/DemoWindow.axaml:1
- Anchor: <Window xmlns="https://github.com/avaloniaui" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
- Summary: Displays the sample file list, commit form and history with the same window size limits as the client.
- Tags: demo, layout, compact, liten skärm

## packaging/windows/BuildInstaller.cs

### module BuildInstaller
- Location: packaging/windows/BuildInstaller.cs:1
- Summary: Validates the Windows x64 ZIP, writes exact uninstall instructions from its files and invokes NSIS in a temporary directory.
- Tags: installer, NSIS, Windows, setup.exe, installera, bygg, zip

## packaging/windows/Installer.nsi

### module WindowsInstaller
- Location: packaging/windows/Installer.nsi:1
- Summary: Stages the payload before replacing a previous installation and registers an exact uninstaller before the final file copy.
- Tags: installer, NSIS, Windows, Start menu, avinstallation, installation, genväg, nsis, uppdatering, avbrott, windows

## .github/smoke-installer.ps1

### module WindowsInstallerCheck
- Location: .github/smoke-installer.ps1:1
- Summary: Checks install, update, repair of an incomplete copy, hashes, registration, startup and preservation of personal files on removal.
- Tags: NSIS, Windows, installer, smoke test, avinstallation, installation, nsis, återställning, windows

## src/JustAnotherGitGui/Services/Publication.cs

### class Repository
- Location: src/JustAnotherGitGui/Services/Publication.cs:5
- Namespace: JustAnotherGitGui.Services
- Anchor: public sealed partial class Repository
- Summary: Binds a GitHub publication to the reviewed branch, commit and destination and verifies upstream tracking.
- Tags: publish folder, privat, publicering, origin, granskning

#### method Repository.ReviewPublication
- Location: src/JustAnotherGitGui/Services/Publication.cs:10
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task<ChangeReview> ReviewPublication()
- Summary: Checks publication eligibility before showing branch history and changed paths for review.
- Tags: merge, nästlat repo, detached head
- Calls: Repository.HasOrigin (src/JustAnotherGitGui/Services/Branches.cs:149), Repository.ReviewChanges (src/JustAnotherGitGui/Services/Repository.cs:211), Repository.NestedCheckout (src/JustAnotherGitGui/Services/Publication.cs:7)
- Called-by: MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:100)

#### method Repository.CommitForPublication
- Location: src/JustAnotherGitGui/Services/Publication.cs:25
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task<Snapshot> CommitForPublication(ChangeReview review, string summary, bool conventional)
- Summary: Stages only approved paths and verifies the resulting tree and parent before any upload.
- Tags: staging, hooks, förhandsgranskning, borttagning
- Calls: Repository.VerifyChanges (src/JustAnotherGitGui/Services/Repository.cs:218), Repository.Stage (src/JustAnotherGitGui/Services/Repository.cs:99), Repository.ChangedContents (src/JustAnotherGitGui/Services/Repository.cs:230), Repository.Commit (src/JustAnotherGitGui/Services/Repository.cs:162), Repository.NestedCheckout (src/JustAnotherGitGui/Services/Publication.cs:7)
- Called-by: MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:100)

#### method Repository.PublishBranch
- Location: src/JustAnotherGitGui/Services/Publication.cs:56
- Namespace: JustAnotherGitGui.Services
- Anchor: internal async Task PublishBranch(Snapshot confirmed, string url, string auth, Func<GitCli, string[], string, Task> push)
- Summary: Checks all effective push URLs, pushes only the approved object ID and verifies the upstream commit.
- Tags: privat, mottagare, pushurl, upstream, taggar
- Calls: Repository.CheckWorkspace (src/JustAnotherGitGui/Services/Branches.cs:34), Repository.AddOrigin (src/JustAnotherGitGui/Services/Branches.cs:146), Repository.PushUrls (src/JustAnotherGitGui/Services/Branches.cs:148)
- Called-by: MainWindow.Publish (src/JustAnotherGitGui/Views/GitHubActions.cs:100)

#### method Repository.NestedCheckout
- Location: src/JustAnotherGitGui/Services/Publication.cs:7
- Namespace: JustAnotherGitGui.Services
- Anchor: private bool NestedCheckout(Change file) =>
- Summary: Detects untracked nested repositories and nested checkouts that already have a staged path.
- Tags: gitlink, underkatalog, nästlat repo
- Called-by: Repository.ReviewPublication (src/JustAnotherGitGui/Services/Publication.cs:10), Repository.CommitForPublication (src/JustAnotherGitGui/Services/Publication.cs:25)

## tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:14
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Covers the commit shortcut, branch changes during undo confirmation, interrupted startup and invalid launch paths.
- Tags: undo, commit, session, headless

#### method WindowTests.CommitShortcutRejectsExternalCheckoutWithWarningOff
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:17
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitShortcutRejectsExternalCheckoutWithWarningOff()

#### method WindowTests.UndoChecksTheConfirmedBranchEvenWhenTipsMatch
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:57
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task UndoChecksTheConfirmedBranchEvenWhenTipsMatch()

#### method WindowTests.InterruptedRestoreAndInvalidStartFolderKeepSessionAndLoginPreference
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:105
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task InterruptedRestoreAndInvalidStartFolderKeepSessionAndLoginPreference(bool cancel)

### class WorkspaceSafetyTests
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:128
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class WorkspaceSafetyTests
- Summary: Checks stale commit inputs, saved roots, refresh cancellation and history selection against temporary repositories.
- Tags: regression, index, merge, history, tests

#### method WorkspaceSafetyTests.CommitDetectsRestagedContentsAndModesBeforeConfirmation
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:155
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitDetectsRestagedContentsAndModesBeforeConfirmation(bool warn, bool modeOnly)

#### method WorkspaceSafetyTests.CommitAndUndoProtectAResolvedMergeAndItsParent
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:204
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitAndUndoProtectAResolvedMergeAndItsParent()

#### method WorkspaceSafetyTests.RestoreRequiresCheckoutRootsButExplicitOpenAllowsSubfolders
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:230
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RestoreRequiresCheckoutRootsButExplicitOpenAllowsSubfolders()

#### method WorkspaceSafetyTests.RefreshCancellationInterruptsRunningDiffAndAllowsRetry
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:255
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RefreshCancellationInterruptsRunningDiffAndAllowsRetry(bool afterStage)
- Summary: Delays only the diff with a repository-local clean filter to check cancellation on refresh and after staging.
- Tags: git, cancellation, diff, avbryt

#### method WorkspaceSafetyTests.HistoryKeepsTheSelectedCommitAndFileAcrossAPageBoundary
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:304
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task HistoryKeepsTheSelectedCommitAndFileAcrossAPageBoundary()
- Summary: Advances HEAD past a page boundary and verifies the selected historical commit and file survive refresh.
- Tags: history, pagination, historik

#### method WorkspaceSafetyTests.HistoryDoesNotSubstituteANewCommitAfterAmend
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:339
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task HistoryDoesNotSubstituteANewCommitAfterAmend()

#### method WorkspaceSafetyTests.CommitProtectsTheDisplayedParentEvenWhenTheIndexIsUnchanged
- Location: tests/JustAnotherGitGui.Tests/WorkspaceSafetyTests.cs:131
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CommitProtectsTheDisplayedParentEvenWhenTheIndexIsUnchanged()

## tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs

### class WindowTests
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:9
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed partial class WindowTests
- Summary: Tests reviewed uploads to local Git destinations and rejection of changed history, recipients, nested checkouts and unexpected hooks.
- Tags: publicering, integritet, regression, github

#### method WindowTests.LocalPublisher
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:16
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static GitHub LocalPublisher(HttpClient http, string expected, string remote) =>
- Summary: Checks the actual GitHub push URL and refspec before routing the final Git transfer to a local bare repository.
- Tags: filtransport, privat, origin, regression

#### method WindowTests.PublishFromMenu
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:31
- Namespace: JustAnotherGitGui.Tests
- Anchor: private static async Task<MainViewModel> PublishFromMenu(Sandbox box, GitHub github)

#### method WindowTests.PublishHandlesStagedDeletionAndExcludesAnnotatedTags
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:59
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishHandlesStagedDeletionAndExcludesAnnotatedTags(bool unstaged)

#### method WindowTests.PublishStopsWhenDestinationOrHeadChanges
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:90
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishStopsWhenDestinationOrHeadChanges(string change)
- Summary: Checks late commits, merges, replaced checkouts, URL rewrites, additional destinations and whether a subsequent push is blocked.
- Tags: publicering, avbryt, spegel, pushurl

#### method WindowTests.PublishLeavesPendingMergeUncommitted
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:142
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishLeavesPendingMergeUncommitted()

#### method WindowTests.PublishRefusesNestedCheckoutBeforeStaging
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:171
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishRefusesNestedCheckoutBeforeStaging(bool staged)
- Summary: Verifies that publishing a nested checkout preserves its staged or untracked state without creating a remote.
- Tags: gitlink, nästlat repo

#### method WindowTests.PublishRefusesAnUnexpectedTreeCreatedByACommitHook
- Location: tests/JustAnotherGitGui.Tests/GitHubPublishTests.cs:194
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task PublishRefusesAnUnexpectedTreeCreatedByACommitHook()
- Summary: Verifies that a hook adding files during commit prevents the unexpected tree from being uploaded.
- Tags: förändrat innehåll, regression

## tests/JustAnotherGitGui.Tests/GitSafetyTests.cs

### class GitSafetyTests
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:9
- Namespace: JustAnotherGitGui.Tests
- Anchor: public sealed class GitSafetyTests : IDisposable
- Summary: Exercises repository identity, exact staging, long literal paths, ambiguous refs and tag recovery using disposable repositories.
- Tags: regression, filurval, grennamn, avbruten taggning

#### method GitSafetyTests.Dispose
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:12
- Namespace: JustAnotherGitGui.Tests
- Anchor: public void Dispose() => box.Dispose();

#### method GitSafetyTests.Start
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:14
- Namespace: JustAnotherGitGui.Tests
- Anchor: private async Task<string> Start(string name = "guide", string contents = "base\n")

#### method GitSafetyTests.AddRemote
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:23
- Namespace: JustAnotherGitGui.Tests
- Anchor: private async Task<GitCli> AddRemote()

#### method GitSafetyTests.OnlyOpeningAFolderMayDiscoverAParentRepository
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:32
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task OnlyOpeningAFolderMayDiscoverAParentRepository()

#### method GitSafetyTests.StageAndUnstageRespectBothSidesOfAFileToDirectoryChange
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:89
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task StageAndUnstageRespectBothSidesOfAFileToDirectoryChange()

#### method GitSafetyTests.ReplacingDirectoryCannotSilentlyRemoveStagedChild
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:123
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task ReplacingDirectoryCannotSilentlyRemoveStagedChild()

#### method GitSafetyTests.LongLiteralSelectionsWorkOnAnUnbornBranch
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:141
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task LongLiteralSelectionsWorkOnAnUnbornBranch()

#### method GitSafetyTests.BranchNamedDetachedIsDifferentFromADetachedHead
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:157
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task BranchNamedDetachedIsDifferentFromADetachedHead()

#### method GitSafetyTests.MalformedRefCannotSelectTheValidReplacementCharacterBranch
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:176
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task MalformedRefCannotSelectTheValidReplacementCharacterBranch()

#### method GitSafetyTests.CancelledTagCanBeRetriedOnlyAfterConfirmationAtTheSameCommit
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:253
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CancelledTagCanBeRetriedOnlyAfterConfirmationAtTheSameCommit()

#### method GitSafetyTests.RepointingALinkedCheckoutDoesNotRedirectItsTab
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:63
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task RepointingALinkedCheckoutDoesNotRedirectItsTab()

#### method GitSafetyTests.NonUtf8ContentIsReadableInTrackedPreviewsAndHistory
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:221
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task NonUtf8ContentIsReadableInTrackedPreviewsAndHistory()

#### method GitSafetyTests.UnreachableTagDestinationPreservesLocalTagAndRejectsRetryOnANewerCommit
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:234
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task UnreachableTagDestinationPreservesLocalTagAndRejectsRetryOnANewerCommit()

#### method GitSafetyTests.CancellationDoesNotWaitForInheritedGitPipes
- Location: tests/JustAnotherGitGui.Tests/GitSafetyTests.cs:282
- Namespace: JustAnotherGitGui.Tests
- Anchor: public async Task CancellationDoesNotWaitForInheritedGitPipes()
- Summary: Checks that cancellation returns while a detached Git helper still holds the output pipes open.
- Tags: Git, cancellation, hook, timeout, avbrott
- Calls: GitCli.Run (src/JustAnotherGitGui/Services/GitCli.cs:25), HistoryTests.WaitUntil (tests/JustAnotherGitGui.Tests/HistoryTests.cs:132)
