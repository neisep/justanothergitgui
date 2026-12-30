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
        var repo = new Repository(VM.Root, ct);
        openUrl(await github.PullRequest(VM.GitHubAccount, await repo.Origin(), VM.State.Branch, ct));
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
        var name = Input("Repository name", Path.GetFileName(folder));
        var summary = Input("Initial commit", VM.Conventional ? "chore: initial commit" : "Initial commit");
        var hidden = new CheckBox { Content = "Private", IsChecked = true };
        if (!await Dialog("Publish " + folder, "Review", DialogSize.Medium, name, hidden, summary,
            Label("Initialize Git if needed and review all non-ignored changes before creating the remote."))) return;
        Repository.ValidateMessage(summary.Text ?? "", VM.Conventional);
        if (!Path.Exists(Path.Combine(folder, ".git"))) await git.Run("init", "-b", "main");
        if (await repo.HasOrigin()) throw new InvalidOperationException("This folder already has an origin.");
        var review = await repo.ReviewChanges();
        var state = review.State;
        if (state.Changes.Any(x => x.Code == 'U')) throw new InvalidOperationException("Resolve conflicts first.");
        var visibility = hidden.IsChecked == true ? "private" : "PUBLIC";
        var files = new ListBox { ItemsSource = state.Changes.Select(x => x.Path).Distinct().ToArray(), MaxHeight = 320 };
        if (!await Dialog($"Publish {user.Login}/{name.Text} · {visibility}", "Commit all and publish", DialogSize.Large, DialogAction.Explicit,
            Label("Review for secrets. All listed changes and existing branch history will be uploaded."), files)) return;
        state = await repo.VerifyChanges(review);
        if (await repo.HasOrigin()) throw new InvalidOperationException("This folder already has an origin.");
        if (state.Changes.Count > 0)
        {
            await repo.Stage(state.Changes.Select(c => c.Path).Distinct().ToArray());
            await repo.Commit(summary.Text!, "", VM.Conventional);
        }
        else if (state.Head == "(initial)") throw new InvalidOperationException("The folder is empty.");
        var url = await github.Create(user, name.Text!, hidden.IsChecked == true, ct);
        if (!GitHub.IsHttps(url)) throw new InvalidDataException("Invalid GitHub clone URL.");
        await repo.AddOrigin(url);
        await repo.Push(user.Token);
        await VM.Open(folder, ct);
    }
}
