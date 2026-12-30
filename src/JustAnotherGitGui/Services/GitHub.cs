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
    public GitHub(HttpClient? client = null) => this.client = client ?? DefaultClient;

    public static bool IsHttps(string url) => Regex.IsMatch(url, @"^https://github\.com/[\w.-]+/[\w.-]+/?$", RegexOptions.IgnoreCase);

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
            names.AddRange(batch.EnumerateArray().Select(x => x.GetProperty("full_name").GetString()!));
            if (batch.GetArrayLength() < 100) return [.. names];
        }
    }

    public async Task<string> Create(Account user, string name, bool hidden, CancellationToken ct)
    {
        var result = await Request("https://api.github.com/user/repos", ct,
            System.Net.Http.Json.JsonContent.Create(new CreateRepository(name, hidden), GitHubJson.Default.CreateRepository), user);
        return result.GetProperty("clone_url").GetString()!;
    }

    public async Task<string> PullRequest(Account? user, string origin, string branch, CancellationToken ct)
    {
        var match = Regex.Match(origin, @"^(?:https://github\.com/|git@github\.com:)([\w.-]+)/([\w.-]+?)(?:\.git)?/?$");
        if (!match.Success || branch == "(detached)") throw new ArgumentException("Select a branch with a GitHub origin.");
        var owner = match.Groups[1].Value;
        var repo = owner + "/" + match.Groups[2].Value;
        var head = Uri.EscapeDataString(branch);
        var list = await Request($"https://api.github.com/repos/{repo}/pulls?head={owner}:{head}", ct, account: user);
        return list.GetArrayLength() > 0 ? $"https://github.com/{repo}/pull/{list[0].GetProperty("number").GetInt32()}"
            : $"https://github.com/{repo}/compare/{head}?expand=1";
    }
}
