using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using System.Text;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

public partial class MainWindow
{
    private async Task ManageWorktrees(CancellationToken ct)
    {
        var repo = await VM.Active!.CheckedRepository(ct);
        var selected = VM.Root;
        while (true)
        {
            var trees = await repo.Worktrees(VM.Storage);
            var list = new ListBox
            {
                ItemsSource = trees, MaxHeight = 310,
                ItemTemplate = new FuncDataTemplate<Checkout>((tree, _) => tree == null ? null : CheckoutRow(tree)),
                SelectedItem = trees.FirstOrDefault(t => t.Matches(selected)) ?? trees.FirstOrDefault()
            };
            var open = new Button { Content = "Open", IsDefault = true };
            var review = new Button { Content = "Review" };
            var edit = WorktreeAction("Task & agent");
            var add = WorktreeAction("Add worktree");
            var remove = WorktreeAction("Remove checkout");
            var path = Label("");
            var reason = Label("");
            reason.Classes.Add("subtle");
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { edit, add, remove } };
            void Selection()
            {
                if (list.SelectedItem is not Checkout item) return;
                path.Text = item.Path;
                open.IsEnabled = review.IsEnabled = item.Error == null && !item.Missing;
                edit.IsEnabled = item.Key.Length > 0;
                var blocker = item.RemovalBlocker ?? (VM.Tabs.Any(t => item.Matches(t.Path)) ? "Close this tab before removal." : null);
                remove.IsEnabled = blocker == null;
                reason.Text = blocker ?? "Removing a checkout keeps its branch and commits.";
            }
            list.SelectionChanged += (_, _) => Selection();
            Selection();
            var choice = await ActionDialog("Worktrees & agents", DialogSize.Large,
                [list, path, actions, reason], open, review, cancelText: "Close");
            if (choice == null) return;
            if (choice == add)
            {
                if (await NewWorktree(repo) is { } created) selected = created.Path;
                continue;
            }
            if (list.SelectedItem is not Checkout tree) return;
            selected = tree.Path;
            if (choice == open) { await VM.Open(tree.Path, ct); return; }
            if (choice == edit) await EditWorktree(repo, tree);
            if (choice == review) await ReviewWorktree(tree, ct);
            if (choice == remove && await Confirm("Remove checkout",
                $"Remove {tree.Path} and its task metadata? The branch and commits will stay in the repository.", DialogAction.Destructive))
                await repo.RemoveWorktree(tree, VM.Storage);
        }
    }

    private static Button WorktreeAction(string label)
    {
        var button = new Button { Content = label };
        button.Click += (_, _) => ((Window)TopLevel.GetTopLevel(button)!).Close(button);
        return button;
    }

    private static Control CheckoutRow(Checkout tree)
    {
        var branch = tree.IsDetached ? "Detached " + tree.Head[..Math.Min(tree.Head.Length, 8)] : tree.Branch;
        var state = tree.LockReason == null ? tree.State : "Locked · " + tree.State;
        var status = new TextBlock { Text = state, MaxWidth = 315, TextTrimming = TextTrimming.CharacterEllipsis,
            FontSize = 12, Foreground = Brush.Parse(tree.Dirty || tree.OperationInProgress || tree.LockReason != null || tree.Error != null || tree.Missing
                ? "#F4C478" : "#72DFB3") };
        DockPanel.SetDock(status, Dock.Right);
        var title = new TextBlock { Classes = { "title" },
            Text = branch + (tree.Main ? "   ·   Main worktree" : "") + (tree.Current ? "   ·   Current" : "") };
        var states = new TextBlock { FontSize = 12, Margin = new Thickness(12, 0, 0, 0),
            Text = ReviewLabel(tree.Info.Review) + "   ·   Tests " + tree.Info.Test };
        DockPanel.SetDock(states, Dock.Right);
        var detail = new TextBlock { FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis,
            Text = (tree.Info.Agent.Length == 0 ? "Unassigned" : tree.Info.Agent)
                + (tree.Info.Task.Length == 0 ? "" : "   ·   " + tree.Info.Task) };
        return new StackPanel
        {
            Spacing = 4, Margin = new Thickness(4),
            Children = { new DockPanel { Children = { status, title } }, new DockPanel { Children = { states, detail } } }
        };
    }

    private async Task<Checkout?> NewWorktree(Repository repo)
    {
        if (await chooseFolder("Choose parent folder") is not { } parent) return null;
        var branches = await repo.Branches();
        var branch = Input("New or existing branch");
        var folder = Input("Checkout folder name");
        var start = new ComboBox { ItemsSource = new[] { "HEAD (current commit)" }.Concat(branches).ToArray(),
            SelectedIndex = 0, HorizontalAlignment = HorizontalAlignment.Stretch };
        var message = Label("");
        var add = new Button { Content = "Add worktree", IsDefault = true };
        string suggested = "";
        void Validate()
        {
            var name = folder.Text?.Trim() ?? "";
            var reuse = branches.Contains(branch.Text?.Trim());
            start.IsEnabled = !reuse;
            message.Text = reuse ? "The existing local branch will be checked out at its current tip."
                : "A new local branch will start at the selected base.";
            add.IsEnabled = !string.IsNullOrWhiteSpace(branch.Text) && name.Length > 0 && name is not ("." or "..")
                && !name.Equals(".git", StringComparison.OrdinalIgnoreCase) && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }
        branch.TextChanged += (_, _) =>
        {
            if (folder.Text == suggested)
                folder.Text = suggested = branch.Text?.Trim().Replace('/', '-') ?? "";
            Validate();
        };
        branch.Loaded += (_, _) => branch.Focus();
        folder.TextChanged += (_, _) => Validate();
        Validate();
        if (await ActionDialog("New worktree", DialogSize.Medium,
            [Label("Branch"), branch, Label("Base branch"), start, message, Label("New folder in " + parent), folder], add) == null)
            return null;
        return await repo.AddWorktree(Path.Combine(parent, folder.Text!.Trim()), branch.Text!.Trim(), VM.Storage,
            start.IsEnabled && start.SelectedIndex > 0 ? (string)start.SelectedItem! : null);
    }

    private static readonly string[] ReviewStates = ["unreviewed", "needs_review", "changes_requested", "approved"];
    private static readonly string[] TestStates = ["unknown", "passing", "failing"];
    private static string ReviewLabel(string value) => char.ToUpperInvariant(value[0]) + value[1..].Replace('_', ' ');

    private static DockPanel TaskField(string name, TextBox input) => new()
    {
        Children = { new TextBlock { Text = name, Width = 62, Margin = new Thickness(0, 7, 0, 0) }, input }
    };

    private async Task EditWorktree(Repository repo, Checkout tree)
    {
        var info = tree.Info;
        var task = Input("Task", info.Task);
        var agent = Input("Agent", info.Agent);
        var notes = Input("Notes", info.Notes);
        task.MaxLength = WorktreeInfo.TaskLimit;
        agent.MaxLength = WorktreeInfo.AgentLimit;
        notes.MaxLength = WorktreeInfo.NotesLimit;
        notes.AcceptsReturn = true;
        notes.Height = 90;
        var reviews = new ComboBox { ItemsSource = ReviewStates.Select(ReviewLabel).ToArray(), SelectedIndex = Array.IndexOf(ReviewStates, info.Review) };
        var tests = new ComboBox { ItemsSource = TestStates.Select(ReviewLabel).ToArray(), SelectedIndex = Array.IndexOf(TestStates, info.Test) };
        var states = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12,
            Children = { Label("Review"), reviews, Label("Tests"), tests } };
        var started = info.Started is > 0 and <= 253402300799
            ? DateTimeOffset.FromUnixTimeSeconds(info.Started).ToLocalTime().ToString("g") : "Not recorded";
        var basis = info.BaseCommit.Length > 0 ? info.BaseCommit : "Not recorded";
        var save = new Button { Content = "Save" };
        var clear = new Button { Content = "Clear metadata", IsEnabled = info != new WorktreeInfo() };
        var warning = Label("");
        warning.IsVisible = false;
        var inputs = new[] { task, agent, notes };
        foreach (var input in inputs)
            input.TextChanged += (_, _) =>
            {
                var longField = inputs.FirstOrDefault(field => Encoding.UTF8.GetByteCount(field.Text ?? "") > field.MaxLength);
                warning.IsVisible = longField != null;
                save.IsEnabled = longField == null;
                if (longField != null) warning.Text = $"Shorten {longField.PlaceholderText} to {longField.MaxLength} UTF-8 bytes.";
            };
        var action = await ActionDialog("Task & agent", DialogSize.Medium,
            [Label(tree.Branch + "   ·   " + tree.Path), TaskField("Task", task), TaskField("Agent", agent),
                TaskField("Notes", notes), states, Label($"Base commit   {basis}\nStarted   {started}"), warning],
            save, clear);
        if (action == clear && await Confirm("Clear metadata",
            $"Remove the task, agent, notes, review, test state and recorded base and start time for {tree.Path}?", DialogAction.Destructive))
            await repo.SaveWorktreeInfo(tree, VM.Storage, null);
        if (action == save)
        {
            var updated = info with { Task = task.Text ?? "", Agent = agent.Text ?? "", Notes = notes.Text ?? "",
                Review = ReviewStates[reviews.SelectedIndex], Test = TestStates[tests.SelectedIndex] };
            await repo.SaveWorktreeInfo(tree, VM.Storage, updated);
        }
    }

    private async Task ReviewWorktree(Checkout tree, CancellationToken ct)
    {
        var repo = new Repository(tree.Path, ct);
        var start = await repo.ReviewBase(tree);
        var files = await repo.ReviewFiles(start);
        var source = start == tree.Info.BaseCommit ? "Recorded at creation" : "Fork point with main worktree";
        var review = new WorktreeReview();
        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(ct);
        review.ShowFiles(tree.Path, start, files, lifetime.Token);
        try
        {
            await ActionDialog("Review · " + tree.Branch, DialogSize.Large,
                [Label($"{source}   ·   {start[..8]}   ·   {tree.State}"), review], cancelText: "Back");
        }
        finally { lifetime.Cancel(); }
    }
}
