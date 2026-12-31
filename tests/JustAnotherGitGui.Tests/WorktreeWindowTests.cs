using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using Xunit;

namespace JustAnotherGitGui.Tests;

public sealed partial class WindowTests
{
    private static void ShowWorktrees(MainWindow view)
    {
        var menu = view.FindControl<Button>("Repositories")!;
        menu.Flyout!.ShowAt(menu);
        Assert.True(view.FindControl<Button>("WorktreesAction")!.IsVisible);
        Press(view, "WorktreesAction");
    }

    private static ListBox Checkouts(Window dialog) => Assert.Single(dialog.GetLogicalDescendants().OfType<ListBox>());
    private static Button WorktreeButton(Window dialog, string label) =>
        dialog.GetLogicalDescendants().OfType<Button>().Single(b => Equals(b.Content, label));

    [Fact]
    public async Task WorktreeDialogAddsEditsReviewsAndOpensTheSelectedCheckout()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        sandbox.Write("readme.md", "Project\n");
        await sandbox.Repo.Stage();
        await sandbox.Repo.Commit("initial", "", false);
        await sandbox.Git.Run("branch", "available");
        var basis = (await sandbox.Repo.Status()).Head;
        var path = Path.Combine(sandbox.Folder, "feature-search");
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow(new GitHub(), _ => throw new InvalidOperationException("Unexpected browser"),
                _ => Task.FromResult<string?>(sandbox.Folder)) { DataContext = vm, Width = 1050, Height = 620 };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                vm.Summary = "Keep main draft";
                ShowWorktrees(view);
                await Answer(view, "Worktrees & agents", "Add worktree", dialog =>
                {
                    Assert.True(((Checkout)Checkouts(dialog).SelectedItem!).Main);
                    Assert.False(WorktreeButton(dialog, "Remove checkout").IsEnabled);
                });
                await Until(() => view.OwnedWindows.Any(w => w.Title == "New worktree") || !vm.Busy);
                Assert.False(vm.Failed, vm.Message);
                var add = Assert.Single(view.OwnedWindows);
                var input = add.GetLogicalDescendants().OfType<TextBox>().ToArray();
                var create = WorktreeButton(add, "Add worktree");
                Assert.False(create.IsEnabled);
                var start = Assert.Single(add.GetLogicalDescendants().OfType<ComboBox>());
                input[0].Text = "available";
                await Until(() => !start.IsEnabled);
                Assert.Contains(add.GetLogicalDescendants().OfType<TextBlock>(),
                    label => label.Text?.Contains("existing local branch") == true);
                input[0].Text = "feature/search";
                await Until(() => input[1].Text == "feature-search" && create.IsEnabled);
                Assert.True(start.IsEnabled);
                Capture(add, "worktree-add");
                create.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Answer(view, "Worktrees & agents", "Task & agent", dialog =>
                {
                    var trees = Checkouts(dialog);
                    Assert.Equal(2, trees.ItemCount);
                    var current = (Checkout)trees.SelectedItem!;
                    Assert.Equal(path, current.Path);
                    Assert.Equal(basis, current.Info.BaseCommit);
                    Assert.True(current.Info.Started > 0);
                });
                await Answer(view, "Task & agent", "Save", dialog =>
                {
                    var controls = dialog.GetLogicalDescendants().ToArray();
                    var fields = controls.OfType<TextBox>().ToArray();
                    fields[0].Text = "Add search to the branch picker";
                    fields[1].Text = "Alex";
                    fields[2].Text = "Check Unicode\nand empty input.";
                    var combos = controls.OfType<ComboBox>().ToArray();
                    combos[0].SelectedIndex = 1;
                    combos[1].SelectedIndex = 1;
                    Assert.Contains(controls.OfType<TextBlock>(), t => t.Text?.Contains(basis) == true);
                    Capture(dialog, "worktree-task");
                });
                await Answer(view, "Worktrees & agents", "Close", dialog =>
                {
                    var tree = (Checkout)Checkouts(dialog).SelectedItem!;
                    Assert.Equal("Alex", tree.Info.Agent);
                    Assert.Equal("Add search to the branch picker", tree.Info.Task);
                    Assert.Equal("Check Unicode\nand empty input.", tree.Info.Notes.ReplaceLineEndings("\n"));
                    Assert.Equal("needs_review", tree.Info.Review);
                    Assert.Equal("passing", tree.Info.Test);
                    Assert.Equal(basis, tree.Info.BaseCommit);
                    Capture(dialog, "worktrees");
                });
                await Idle(vm);

                File.WriteAllText(Path.Combine(path, "readme.md"), "Project\nSearch by branch name\n");
                File.WriteAllText(Path.Combine(path, "new.md"), "New file\n");
                ShowWorktrees(view);
                await Answer(view, "Worktrees & agents", "Review", dialog =>
                {
                    Checkouts(dialog).SelectedIndex = 1;
                    Assert.False(WorktreeButton(dialog, "Remove checkout").IsEnabled);
                });
                await Until(() => view.OwnedWindows.Any(w => w.Title == "Review · feature/search") || !vm.Busy);
                Assert.False(vm.Failed, vm.Message);
                var review = Assert.Single(view.OwnedWindows);
                Assert.Contains(review.GetLogicalDescendants().OfType<TextBlock>(),
                    label => label.Text?.Contains($"Recorded at creation   ·   {basis[..8]}") == true);
                var panel = Assert.Single(review.GetLogicalDescendants().OfType<WorktreeReview>());
                var files = panel.FindControl<ListBox>("Files")!;
                var preview = panel.FindControl<ListBox>("Preview")!;
                Assert.Equal(2, files.ItemCount);
                await Until(() => preview.Items.OfType<PatchRow>().Any(r => r.Left.Contains("Search by branch name")));
                Press(panel, "Total");
                await Until(() => panel.FindControl<TextBlock>("Totals")!.Text?.Contains("+2") == true);
                Assert.Equal("All files   +2   −0", panel.FindControl<TextBlock>("Totals")!.Text);
                Capture(review, "worktree-review");
                files.SelectedItem = "new.md";
                files.SelectedItem = "readme.md";
                files.SelectedItem = "new.md";
                await Until(() => preview.Items.OfType<PatchRow>().Any(r => r.Left.Contains("New file")));
                Assert.DoesNotContain(preview.Items.OfType<PatchRow>(), r => r.Left.Contains("Search by branch name"));
                await Answer(view, "Review · feature/search", "Back");
                await Answer(view, "Worktrees & agents", "Open");
                await Idle(vm);
                Assert.Equal(path, vm.Root);
                Assert.Equal("feature/search", vm.Branch);
                Assert.Equal(2, vm.Pending.Length);
                Assert.Equal(2, vm.Tabs.Count);
                Assert.Empty(vm.Summary);
                vm.Summary = "Worktree draft";
                ShowWorktrees(view);
                await Answer(view, "Worktrees & agents", "Open", dialog =>
                {
                    var list = Checkouts(dialog);
                    Assert.Equal("Alex", ((Checkout)list.SelectedItem!).Info.Agent);
                    list.SelectedIndex = 0;
                    Assert.False(WorktreeButton(dialog, "Remove checkout").IsEnabled);
                });
                await Idle(vm);
                Assert.Equal(sandbox.Root, vm.Root);
                Assert.Equal("Keep main draft", vm.Summary);
                Assert.Equal("Worktree draft", vm.Tabs.Single(t => t.Path == path).Summary);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(35));
    }

    [Fact]
    public async Task WorktreeDialogIdentifiesDetachedCheckoutByShortCommitId()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
        var path = Path.Combine(sandbox.Folder, "detached");
        await sandbox.Git.Run("worktree", "add", "--detach", "--", path, "HEAD");
        var hash = (await sandbox.Repo.Status()).Head;
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                ShowWorktrees(view);
                await Answer(view, "Worktrees & agents", "Close", dialog =>
                {
                    var list = Checkouts(dialog);
                    dialog.UpdateLayout();
                    Assert.Contains(list.GetVisualDescendants().OfType<TextBlock>(),
                        label => label.Text == $"Detached {hash[..8]}");
                });
                await Idle(vm);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(25));
    }

    [Fact]
    public async Task WorktreeDialogConfirmsClearingAndRemovingSeparately()
    {
        using var sandbox = new Sandbox();
        await sandbox.Init();
        await sandbox.Git.Run("commit", "--allow-empty", "-m", "base");
        var path = Path.Combine(sandbox.Folder, "linked");
        var linked = await sandbox.Repo.AddWorktree(path, "feature", sandbox.Storage);
        sandbox.Storage.SaveInfo(linked.Root, linked.Key, linked.Info with { Task = "Temporary task" });
        await Session.Value.Dispatch(async () =>
        {
            var vm = new MainViewModel(sandbox.Storage);
            var view = new MainWindow { DataContext = vm };
            view.Show();
            try
            {
                await vm.Start(sandbox.Root);
                ShowWorktrees(view);
                await Answer(view, "Worktrees & agents", "Task & agent", dialog => Checkouts(dialog).SelectedIndex = 1);
                await Answer(view, "Task & agent", "Clear metadata");
                await Answer(view, "Clear metadata", "Cancel");
                await Answer(view, "Worktrees & agents", "Task & agent", dialog =>
                    Assert.Equal("Temporary task", ((Checkout)Checkouts(dialog).SelectedItem!).Info.Task));
                await Answer(view, "Task & agent", "Clear metadata");
                await Answer(view, "Clear metadata", "Clear metadata", dialog =>
                    Assert.False(WorktreeButton(dialog, "Clear metadata").IsDefault));
                await Answer(view, "Worktrees & agents", "Task & agent");
                await Answer(view, "Task & agent", "Cancel", dialog =>
                    Assert.Contains(dialog.GetLogicalDescendants().OfType<TextBlock>(),
                        label => label.Text?.Contains("Base commit   Not recorded") == true));
                await Answer(view, "Worktrees & agents", "Review");
                await Answer(view, "Review · feature", "Back", dialog =>
                    Assert.Contains(dialog.GetLogicalDescendants().OfType<TextBlock>(),
                        label => label.Text?.Contains($"Fork point with main worktree   ·   {linked.Head[..8]}") == true));
                await Answer(view, "Worktrees & agents", "Remove checkout", dialog =>
                {
                    Assert.Equal(new WorktreeInfo(), ((Checkout)Checkouts(dialog).SelectedItem!).Info);
                    Assert.True(WorktreeButton(dialog, "Remove checkout").IsEnabled);
                    Assert.True(Directory.Exists(path));
                });
                await Answer(view, "Remove checkout", "Cancel");
                await Answer(view, "Worktrees & agents", "Remove checkout", _ => Assert.True(Directory.Exists(path)));
                await Answer(view, "Remove checkout", "Remove checkout", dialog =>
                    Assert.False(WorktreeButton(dialog, "Remove checkout").IsDefault));
                await Answer(view, "Worktrees & agents", "Close", dialog => Assert.Equal(1, Checkouts(dialog).ItemCount));
                await Idle(vm);
                Assert.False(Directory.Exists(path));
                Assert.Contains("feature", await sandbox.Repo.Branches());
                Assert.Equal(sandbox.Root, vm.Root);
            }
            finally { view.Close(); }
            return true;
        }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(30));
    }
}
