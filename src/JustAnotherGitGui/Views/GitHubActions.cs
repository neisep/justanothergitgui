using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

public partial class MainWindow
{
    private readonly GitHub github;
    private readonly Action<string> openUrl;
    private static void Browse(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

    private async void PullRequest(object? sender, RoutedEventArgs e) => await VM.Run("Pull request", async ct =>
    {
        var state = VM.State;
        if (state.IsDetached) throw new InvalidOperationException("Switch to a local branch to open a pull request.");
        if (!VM.CanOpenPullRequest) throw new InvalidOperationException("Sign in and push this branch to GitHub first.");
        var repo = await VM.Active!.CheckedRepository(ct);
        await repo.CheckHead(state);
        var url = await VM.PullRequestTarget(repo) ??
            throw new InvalidOperationException("Push destination changed. Push this branch to GitHub again.");
        openUrl(await github.PullRequest(VM.GitHubAccount, url, state.Branch, ct));
    });

    private async Task<Account> DeviceSignIn(CancellationToken ct)
    {
        var previous = VM.Message;
        try { return await github.SignIn(Prompt, ct); }
        finally { VM.Message = previous; }

        async Task Prompt(string code)
        {
            if (!await Confirm("Open GitHub", $"Enter {code} at github.com/login/device. GitHub will ask for repo and workflow access."))
                throw new OperationCanceledException();
            VM.Message = $"GitHub device code: {code}";
            openUrl("https://github.com/login/device");
        }
    }

    private async Task<string?> GitHubChoices(string title, string heading, params string[] actions)
    {
        var choices = actions.Select(action => new Button { Content = action, Classes = { "dialogChoice" } }).ToArray();
        foreach (var choice in choices)
        {
            choice.KeyDown += (_, e) =>
            {
                if (e.Key is not (Key.Up or Key.Down)) return;
                var next = Array.IndexOf(choices, choice) + (e.Key == Key.Down ? 1 : -1);
                if (next >= 0 && next < choices.Length)
                    choices[next].Focus(NavigationMethod.Directional);
                e.Handled = true;
            };
        }
        choices[0].Loaded += (_, _) => choices[0].Focus();
        var selected = await ActionDialog(title, DialogSize.Medium, [], choices: choices, heading: heading);
        return selected?.Content as string;
    }

    private async void GitHubMenu(object? sender, RoutedEventArgs e) => await VM.Run("GitHub", async ct =>
    {
        if (VM.GitHubAccount == null)
        {
            switch (await GitHubChoices("GitHub", "Connect your GitHub account",
                "Sign in with device code", "Load saved sign-in"))
            {
                case "Load saved sign-in":
                    await VM.LoadSignIn(ct);
                    break;
                case "Sign in with device code":
                    var user = await DeviceSignIn(ct);
                    var remember = await ActionDialog("Remember sign-in", DialogSize.Small,
                        [Label($"Save the sign-in for {user.Login} in your system keyring and reconnect when the app starts?")],
                        new Button { Content = "Remember sign-in" }, cancelText: "This session only");
                    await VM.SignIn(user, remember != null, ct);
                    break;
                default: VM.Report("GitHub cancelled"); return;
            }
        }
        var account = VM.GitHubAccount!;
        switch (await GitHubChoices("GitHub · " + account.Login, "Signed in as " + account.Login,
            "Clone a repository", "Publish folder", "Sign out"))
        {
            case "Clone a repository":
                if (await Choose("Repositories", await github.Repos(account, ct)) is { } name)
                    await CloneInto("https://github.com/" + name + ".git", ct);
                break;
            case "Publish folder":
                if (await chooseFolder("Folder to publish") is { } folder) await Publish(folder, account, ct);
                else VM.Report("Publish cancelled");
                break;
            case "Sign out":
                await VM.SignOut(ct);
                VM.Report("Signed out of GitHub");
                break;
        }
    });

    private async Task Publish(string folder, Account user, CancellationToken ct)
    {
        var repo = new Repository(folder, ct);
        var git = new GitCli(folder, ct);
        var name = Input("Repository name or organization/name", Path.GetFileName(folder));
        var summary = Input("Initial commit", VM.Conventional ? "chore: initial commit" : "Initial commit");
        var hidden = new CheckBox { Content = "Private", IsChecked = true };
        if (!await Dialog("Publish " + folder, "Review", DialogSize.Medium, name, hidden, summary,
            Label("Initialize Git if needed and review all non-ignored changes before creating the remote.")))
        { VM.Report("Publish cancelled"); return; }
        var target = GitHub.PublishTarget(user, name.Text ?? "");
        var message = summary.Text ?? "";
        var isPrivate = hidden.IsChecked == true;
        Repository.ValidateMessage(message, VM.Conventional);
        if (!Path.Exists(Path.Combine(folder, ".git"))) await git.Run("init", "-b", "main");
        var (_, admin) = await Repository.Locate(git, true);
        var review = await repo.ReviewPublication();
        var state = review.State;
        var visibility = isPrivate ? "private" : "PUBLIC";
        var files = new ListBox { ItemsSource = state.Changes.Select(x => x.Path).Distinct().ToArray(), MaxHeight = 320 };
        if (!await Dialog($"Publish {target} · {visibility}", "Commit all and publish", DialogSize.Large, DialogAction.Explicit,
            Label($"{state.Branch}   ·   {state.Head}"),
            Label("Review for secrets. All listed changes and existing branch history will be uploaded."), files))
        { VM.Report("Publish cancelled"); return; }

        await repo.CheckLocation(admin);
        var confirmed = await repo.CommitForPublication(review, message, VM.Conventional);
        var url = await github.Create(user, target, isPrivate, ct);
        await repo.CheckLocation(admin);
        await repo.PublishBranch(confirmed, url, user.Token, github.Push);
        await VM.Open(folder, ct);
    }
}
