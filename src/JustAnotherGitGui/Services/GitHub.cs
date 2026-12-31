using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace JustAnotherGitGui.Services;

public sealed class Account(string token, string login)
{
    public string Token { get; } = token;
    public string Login { get; } = login;
}

internal sealed record CreateRepository(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("private")] bool Private);

[JsonSerializable(typeof(Account))]
[JsonSerializable(typeof(CreateRepository))]
internal partial class GitHubJson : JsonSerializerContext;

public sealed class GitHub
{
    private const string ClientId = "Ov23liRh81zsShRFaA4r";
    private static readonly HttpClient DefaultClient = new(new HttpClientHandler { AllowAutoRedirect = false });
    private readonly HttpClient client;
    internal Func<GitCli, string[], string, Task> Push { get; }

    public GitHub(HttpClient? client = null, Func<GitCli, string[], string, Task>? push = null)
    {
        this.client = client ?? DefaultClient;
        Push = push ?? ((git, args, token) => git.Execute(args, githubToken: token));
    }

    public static bool IsHttps(string url) =>
        url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && RepositoryName(url) != null;

    public static async Task<string?> GitToken(Repository repo, Account? account, bool push = false)
    {
        if (account == null || !await repo.HasOrigin()) return null;
        var github = push ? (await repo.PushUrls()).Any(IsHttps) : IsHttps(await repo.Origin());
        return github ? account.Token : null;
    }

    private static bool ValidName(string name) =>
        Regex.IsMatch(name, @"\A[A-Za-z0-9_-]+/(?!\.{1,2}\z)[A-Za-z0-9_.-]+\z");

    internal static string? RepositoryName(string origin)
    {
        var match = Regex.Match(origin,
            @"\A(?:https?://github\.com/|git@github\.com:|ssh://git@github\.com/)([^/]+/[^/]+?)(?:\.git)?/?\z",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var name = match.Groups[1].Value;
        return ValidName(name) ? name : null;
    }

    public static string PublishTarget(Account user, string input)
    {
        var name = input.Trim();
        if (!name.Contains('/')) name = user.Login + "/" + name;
        if (!ValidName(name)) throw new ArgumentException("Enter a repository name or organization/name.");
        return name;
    }

    private async Task<JsonElement> Request(string url, CancellationToken ct, HttpContent? body = null, Account? account = null)
    {
        using var request = new HttpRequestMessage(body == null ? HttpMethod.Get : HttpMethod.Post, url);
        request.Content = body;
        request.Headers.UserAgent.ParseAdd("JustAnotherGitGui");
        request.Headers.Accept.ParseAdd("application/json");
        if (account != null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", account.Token);
        using var response = await client.SendAsync(request, ct);
        if (account != null && response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            throw new InvalidOperationException("GitHub rejected the sign-in. Request a new device code.");
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"GitHub returned {response.StatusCode}. Check access and try again.");
        try { return JsonElement.Parse(await response.Content.ReadAsStringAsync(ct)); }
        catch (JsonException) { throw new InvalidDataException("Invalid GitHub response. Try again."); }
    }

    public async Task<Account> SignIn(Func<string, Task> prompt, CancellationToken ct)
    {
        var device = await Request("https://github.com/login/device/code", ct,
            new FormUrlEncodedContent(new Dictionary<string, string> { ["client_id"] = ClientId, ["scope"] = "repo workflow" }));
        if (device.ValueKind != JsonValueKind.Object) throw InvalidSignIn();
        if (device.TryGetProperty("error", out _)) throw SignInError(Field(device, "error"));
        var code = Field(device, "device_code");
        var interval = device.TryGetProperty("interval", out _) ? Math.Max(1, Seconds(device, "interval")) : 5;
        var expires = DateTime.UtcNow.AddSeconds(Seconds(device, "expires_in"));
        if (DateTime.UtcNow >= expires) throw Expired();
        await prompt(Field(device, "user_code"));
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            if (DateTime.UtcNow.AddSeconds(interval) >= expires) throw Expired();
            await Task.Delay(TimeSpan.FromSeconds(interval), ct);
            if (DateTime.UtcNow >= expires) throw Expired();
            var result = await Request("https://github.com/login/oauth/access_token", ct,
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = ClientId, ["device_code"] = code,
                    ["grant_type"] = "urn:ietf:params:oauth:grant-type:device_code"
                }));
            if (result.ValueKind != JsonValueKind.Object) throw InvalidSignIn();
            if (result.TryGetProperty("access_token", out _))
            {
                var token = Field(result, "access_token");
                var user = await Request("https://api.github.com/user", ct, account: new(token, ""));
                ct.ThrowIfCancellationRequested();
                return new(token, Field(user, "login"));
            }
            var error = Field(result, "error");
            switch (error)
            {
                case "authorization_pending": break;
                case "slow_down":
                    interval += 5;
                    if (result.TryGetProperty("interval", out _)) interval = Math.Max(interval, Seconds(result, "interval"));
                    break;
                default: throw SignInError(error);
            }
        }
    }

    // Never pass tokens, device codes or error descriptions from the response to the activity log.
    private static InvalidDataException InvalidSignIn() => new("Invalid GitHub sign-in response. Try again.");
    private static TimeoutException Expired() => new("GitHub code expired. Request a new code.");
    private static Exception SignInError(string error) => error switch
    {
        "expired_token" => Expired(),
        "access_denied" => new InvalidOperationException("GitHub sign-in denied."),
        "device_flow_disabled" or "incorrect_client_credentials" =>
            new InvalidOperationException("GitHub device sign-in is unavailable. Check the OAuth app configuration."),
        _ => new InvalidOperationException("GitHub sign-in failed. Request a new code.")
    };

    private static string Field(JsonElement data, string key) =>
        data.ValueKind == JsonValueKind.Object && data.TryGetProperty(key, out var value) &&
        value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text &&
        !text.Any(c => char.IsWhiteSpace(c) || char.IsControl(c)) ? text : throw InvalidSignIn();

    private static int Seconds(JsonElement data, string key) =>
        data.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.Number &&
        value.TryGetInt32(out var seconds) && seconds >= 0 ? seconds : throw InvalidSignIn();

    public async Task<string[]> Repos(Account user, CancellationToken ct)
    {
        var names = new List<string>();
        for (int page = 1; ; page++)
        {
            var batch = await Request($"https://api.github.com/user/repos?sort=updated&per_page=100&page={page}", ct, account: user);
            foreach (var item in batch.EnumerateArray())
            {
                if (!item.TryGetProperty("full_name", out var field) || field.GetString() is not { } name || !ValidName(name))
                    throw new InvalidDataException("Invalid GitHub repository name.");
                names.Add(name);
            }
            if (batch.GetArrayLength() < 100) return [.. names];
        }
    }

    public async Task<string> Create(Account user, string name, bool hidden, CancellationToken ct)
    {
        var target = PublishTarget(user, name);
        var parts = target.Split('/');
        var endpoint = parts[0].Equals(user.Login, StringComparison.OrdinalIgnoreCase)
            ? "https://api.github.com/user/repos" : $"https://api.github.com/orgs/{parts[0]}/repos";
        var result = await Request(endpoint, ct,
            System.Net.Http.Json.JsonContent.Create(new CreateRepository(parts[1], hidden), GitHubJson.Default.CreateRepository), user);
        // Check the actual destination and visibility before uploading any local history.
        if (!result.TryGetProperty("private", out var visibility) ||
            visibility.ValueKind != (hidden ? JsonValueKind.True : JsonValueKind.False))
            throw new InvalidDataException("Check the new repository's visibility on GitHub. Nothing was pushed.");
        var url = result.GetProperty("clone_url").GetString();
        if (url == null || !url.Equals($"https://github.com/{target}.git", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Unexpected GitHub repository URL. Nothing was pushed.");
        return url;
    }

    internal async Task<string> DefaultBranch(Account? user, string repository, CancellationToken ct)
    {
        var info = await Request($"https://api.github.com/repos/{repository}", ct, account: user);
        if (!info.TryGetProperty("default_branch", out var value) || string.IsNullOrWhiteSpace(value.GetString()))
            throw new InvalidDataException("Missing default branch on GitHub.");
        return value.GetString()!;
    }

    public async Task<string> PullRequest(Account? user, string origin, string branch, CancellationToken ct)
    {
        var repo = RepositoryName(origin);
        if (repo == null || branch.Length == 0) throw new ArgumentException("Select a branch with a GitHub origin.");
        var api = $"https://api.github.com/repos/{repo}";
        var head = Uri.EscapeDataString(repo.Split('/')[0] + ":" + branch);
        var list = await Request($"{api}/pulls?state=open&head={head}", ct, account: user);
        if (list.GetArrayLength() > 0) return $"https://github.com/{repo}/pull/{list[0].GetProperty("number").GetInt32()}";
        var target = await DefaultBranch(user, repo, ct);
        if (target == branch) throw new InvalidOperationException("This is already the default branch on GitHub.");
        return $"https://github.com/{repo}/compare/{Uri.EscapeDataString(target)}...{Uri.EscapeDataString(branch)}?quick_pull=1";
    }
}
