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
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"GitHub returned {response.StatusCode}. Check access and try again.");
        return JsonElement.Parse(await response.Content.ReadAsStringAsync(ct));
    }

    public async Task<Account> SignIn(Func<string, Task> prompt, CancellationToken ct)
    {
        var device = await Request("https://github.com/login/device/code", ct,
            new FormUrlEncodedContent(new Dictionary<string, string> { ["client_id"] = ClientId, ["scope"] = "repo workflow" }));
        var interval = device.GetProperty("interval").GetInt32();
        var expires = DateTime.UtcNow.AddSeconds(device.GetProperty("expires_in").GetInt32());
        await prompt(device.GetProperty("user_code").GetString()!);
        while (DateTime.UtcNow < expires)
        {
            await Task.Delay(TimeSpan.FromSeconds(interval), ct);
            var result = await Request("https://github.com/login/oauth/access_token", ct,
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = ClientId, ["device_code"] = device.GetProperty("device_code").GetString()!,
                    ["grant_type"] = "urn:ietf:params:oauth:grant-type:device_code"
                }));
            if (result.TryGetProperty("access_token", out var value))
            {
                var token = value.GetString()!;
                var user = await Request("https://api.github.com/user", ct, account: new(token, ""));
                return new(token, user.GetProperty("login").GetString()!);
            }
            switch (result.GetProperty("error").GetString())
            {
                case "authorization_pending": break;
                case "slow_down": interval += 5; break;
                default: throw new InvalidOperationException("GitHub sign-in denied or expired.");
            }
        }
        throw new TimeoutException("GitHub code expired.");
    }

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
