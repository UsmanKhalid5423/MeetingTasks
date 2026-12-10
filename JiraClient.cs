using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MeetingTasks;

/// <summary>Minimal Jira Cloud REST v3 client: email + API token (basic auth).</summary>
public sealed class JiraClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private readonly Dictionary<string, string?> _accountCache = new(StringComparer.OrdinalIgnoreCase);

    public JiraClient(string baseUrl, string email, string apiToken)
    {
        _baseUrl = baseUrl.Trim().TrimEnd('/');
        if (!_baseUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase)) _baseUrl = "https://" + _baseUrl;
        _http = new HttpClient { BaseAddress = new Uri(_baseUrl + "/"), Timeout = TimeSpan.FromSeconds(30) };
        var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email.Trim()}:{apiToken.Trim()}"));
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public static JiraClient FromSettings(AppSettings s) =>
        new(s.JiraBaseUrl, s.JiraEmail, Secret.Unprotect(s.JiraTokenProtected));

    /// <summary>Returns the display name of the signed-in Jira user, and checks that the project exists.</summary>
    public async Task<string> TestAsync(string projectKey)
    {
        var me = await GetJsonAsync("rest/api/3/myself");
        await GetJsonAsync($"rest/api/3/project/{Uri.EscapeDataString(projectKey.Trim())}");
        return me["displayName"]?.GetValue<string>() ?? "(unknown)";
    }

    /// <summary>Creates the issue and returns its key (e.g. "PROJ-123") plus any warning.</summary>
    public async Task<(string Key, string Url, string? Warning)> CreateIssueAsync(string projectKey, string issueType, TaskItem task)
    {
        var accountId = string.IsNullOrWhiteSpace(task.Owner) ? null : await FindAccountIdAsync(task.Owner);
        var fields = BuildFields(projectKey, issueType, task, accountId, includeOptional: true);

        var (ok, body) = await PostIssueAsync(fields);
        string? warning = null;
        if (!ok)
        {
            // Projects often hide priority/due date/assignee from the create screen. Retry with only the required
            // fields and keep the rest of the details in the description, so nothing is lost.
            var firstError = Describe(body);
            var minimal = BuildFields(projectKey, issueType, task, accountId, includeOptional: false);
            (ok, body) = await PostIssueAsync(minimal);
            if (!ok) throw new JiraException($"Jira rejected \"{task.Title}\": {Describe(body)}");
            warning = $"Created without priority/due date/assignee fields ({firstError}); those details are in the description.";
        }
        else if (!string.IsNullOrWhiteSpace(task.Owner) && accountId is null)
        {
            warning = $"No Jira user matched \"{task.Owner}\", so the issue is unassigned.";
        }

        var key = JsonNode.Parse(body)?["key"]?.GetValue<string>() ?? "";
        return (key, $"{_baseUrl}/browse/{key}", warning);
    }

    private async Task<(bool Ok, string Body)> PostIssueAsync(JsonObject fields)
    {
        var payload = new JsonObject { ["fields"] = fields }.ToJsonString();
        using var resp = await _http.PostAsync("rest/api/3/issue", new StringContent(payload, Encoding.UTF8, "application/json"));
        var body = await resp.Content.ReadAsStringAsync();
        if (resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new JiraException("Jira refused the credentials. Check the email and API token in Settings.");
        return (resp.IsSuccessStatusCode, body);
    }

    internal static JsonObject BuildFields(string projectKey, string issueType, TaskItem task, string? accountId, bool includeOptional)
    {
        var lines = new List<string>();
        if (!string.IsNullOrWhiteSpace(task.Description)) lines.Add(task.Description);
        if (!includeOptional)
        {
            if (!string.IsNullOrWhiteSpace(task.Owner)) lines.Add($"Owner: {task.Owner}");
            if (task.DueDate is { } d) lines.Add($"Due: {d:yyyy-MM-dd}");
            lines.Add($"Priority: {task.Priority}");
        }
        lines.Add($"Source: {task.Source}");

        var fields = new JsonObject
        {
            ["project"] = new JsonObject { ["key"] = projectKey.Trim() },
            ["summary"] = task.Title.Length > 250 ? task.Title[..250] : task.Title,
            ["issuetype"] = new JsonObject { ["name"] = issueType.Trim() },
            ["description"] = ToAdf(lines),
        };
        if (includeOptional)
        {
            if (accountId is not null) fields["assignee"] = new JsonObject { ["accountId"] = accountId };
            if (task.DueDate is { } due) fields["duedate"] = due.ToString("yyyy-MM-dd");
            fields["priority"] = new JsonObject { ["name"] = task.Priority };
        }
        return fields;
    }

    /// <summary>Jira v3 needs descriptions in Atlassian Document Format: one paragraph per line.</summary>
    private static JsonObject ToAdf(IEnumerable<string> lines)
    {
        var content = new JsonArray();
        foreach (var line in lines.SelectMany(l => l.Split('\n')).Select(l => l.TrimEnd()).Where(l => l.Length > 0))
        {
            content.Add(new JsonObject
            {
                ["type"] = "paragraph",
                ["content"] = new JsonArray { new JsonObject { ["type"] = "text", ["text"] = line } },
            });
        }
        return new JsonObject { ["type"] = "doc", ["version"] = 1, ["content"] = content };
    }

    private async Task<string?> FindAccountIdAsync(string name)
    {
        if (_accountCache.TryGetValue(name, out var cached)) return cached;
        string? id = null;
        try
        {
            var users = await GetJsonAsync($"rest/api/3/user/search?query={Uri.EscapeDataString(name)}&maxResults=5");
            id = users.AsArray()
                .Where(u => u?["accountType"]?.GetValue<string>() == "atlassian" && u?["active"]?.GetValue<bool>() == true)
                .Select(u => u!["accountId"]?.GetValue<string>())
                .FirstOrDefault();
        }
        catch (JiraException)
        {
            // User search can be restricted; the issue is then created unassigned.
        }
        _accountCache[name] = id;
        return id;
    }

    private async Task<JsonNode> GetJsonAsync(string path)
    {
        using var resp = await _http.GetAsync(path);
        var body = await resp.Content.ReadAsStringAsync();
        if (resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new JiraException("Jira refused the credentials. Check the email and API token in Settings.");
        if (resp.StatusCode == HttpStatusCode.NotFound)
            throw new JiraException($"Not found: {path.Split('?')[0]}. Check the site URL and project key.");
        if (!resp.IsSuccessStatusCode)
            throw new JiraException($"Jira returned {(int)resp.StatusCode}: {Describe(body)}");
        return JsonNode.Parse(body) ?? new JsonObject();
    }

    private static string Describe(string body)
    {
        try
        {
            var node = JsonNode.Parse(body);
            var parts = new List<string>();
            if (node?["errorMessages"] is JsonArray msgs) parts.AddRange(msgs.Select(m => m?.ToString() ?? ""));
            if (node?["errors"] is JsonObject errs) parts.AddRange(errs.Select(kv => $"{kv.Key}: {kv.Value}"));
            if (parts.Count > 0) return string.Join("; ", parts.Where(p => p.Length > 0));
        }
        catch (JsonException) { }
        return body.Length > 300 ? body[..300] : body;
    }

    public void Dispose() => _http.Dispose();
}

public sealed class JiraException(string message) : Exception(message);
