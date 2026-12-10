using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MeetingTasks;

/// <summary>
/// Connects the web UI (wwwroot) to the app's logic. The page sends {id, method, args};
/// the bridge answers {id, ok, result | error} and pushes {event: "state"} whenever data changes.
/// </summary>
public sealed class Bridge(Store store, AppForm owner, WebView2 web, RecordingService recordings, Func<string?> detectedApp)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private CancellationTokenSource? _extractCts;

    public void PushState() => Post(new { @event = "state", data = State() });

    /// <summary>Live recording status (time and level meters), pushed several times a second while recording.</summary>
    public void PushRecorder() => Post(new { @event = "recorder", data = RecorderState() });

    private object RecorderState()
    {
        var r = recordings.Recorder;
        return new
        {
            recording = recordings.IsRecording,
            app = recordings.Current?.App,
            startedAt = recordings.IsRecording ? r.StartedAt : (DateTime?)null,
            micLevel = r.MicLevel,
            systemLevel = r.SystemLevel,
            hasMic = r.HasMicrophone,
            detectedApp = detectedApp(),
        };
    }

    public async void OnMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        int id;
        string method;
        JsonElement args;
        try
        {
            using var doc = JsonDocument.Parse(e.WebMessageAsJson);
            var root = doc.RootElement;
            id = root.GetProperty("id").GetInt32();
            method = root.GetProperty("method").GetString() ?? "";
            args = root.TryGetProperty("args", out var a) ? a.Clone() : default;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return; // not one of our messages
        }

        try
        {
            var result = await DispatchAsync(method, args);
            Post(new { id, ok = true, result });
        }
        catch (OperationCanceledException)
        {
            Post(new { id, ok = false, cancelled = true, error = "Cancelled or timed out." });
        }
        catch (Exception ex) when (ex is ExtractionException or JiraException or BridgeException or HttpRequestException
                                       or IOException or UnauthorizedAccessException or UriFormatException)
        {
            Post(new { id, ok = false, error = ex.Message });
        }
        catch (Exception ex)
        {
            Post(new { id, ok = false, error = $"Unexpected error: {ex.Message}" });
        }
    }

    private async Task<object?> DispatchAsync(string method, JsonElement a)
    {
        switch (method)
        {
            case "getState": return State();
            case "openTranscript": return OpenTranscript();
            case "extract": return await ExtractAsync(Str(a, "transcript"), Date(a, "date") ?? DateTime.Today);
            case "cancelExtract": _extractCts?.Cancel(); return null;
            case "send": return await SendAsync(a);
            case "saveTask": return SaveTask(a);
            case "deleteTask": DeleteTask(Id(a)); return null;
            case "setStatus": store.SetStatus(Task(Id(a)), Enum.Parse<WorkStatus>(Str(a, "status"))); return null;
            case "startTimer": store.StartTimer(Task(Id(a))); return null;
            case "stopTimer":
                if (store.RunningTask is { } running) store.StopTimer(running);
                return null;
            case "sendTaskToJira": return await SendTaskToJiraAsync(Task(Id(a)));
            case "saveSettings": SaveSettings(a); return State();
            case "testJira": return await TestJiraAsync();
            case "browseExe": return BrowseExe(Str(a, "name"));
            case "detectEngines": return await AiEngines.DetectAsync(PreviewSettings(a));
            case "saveCsv": return SaveCsv(Str(a, "fileName"), Str(a, "content"));
            case "openDataFolder": Shell(Store.Folder); return null;
            case "recStart": owner.StartRecording(detectedApp() ?? "Meeting"); return RecorderState();
            case "recStop": await owner.StopRecordingAsync(); return null;
            case "recGet": return recordings.Find(Str(a, "id"));
            case "recRetry": recordings.Retry(Str(a, "id")); return null;
            case "recDelete": recordings.Delete(Str(a, "id")); return null;
            case "recMarkSent": recordings.MarkSent(Str(a, "id")); return null;
            case "recOpenFolder":
                Shell(RecordingService.Dir(recordings.Find(Str(a, "id"))));
                return null;
            case "openUrl":
                var url = Str(a, "url");
                if (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) Shell(url);
                return null;
            default: throw new BridgeException($"Unknown action: {method}");
        }
    }

    // ───────────────────────────── State ─────────────────────────────

    private object State()
    {
        var s = store.Settings;
        return new
        {
            tasks = store.Data.Tasks.Select(t => new
            {
                t.Id, t.Title, t.Description, t.Owner,
                due = t.DueDate?.ToString("yyyy-MM-dd"),
                t.Priority, t.Status, t.Source, t.JiraKey, t.JiraUrl, t.CreatedAt, t.CompletedAt,
                sessions = t.Sessions.Select(x => new { x.Start, x.End }),
            }),
            activity = store.Data.Activity.TakeLast(5000),
            settings = new
            {
                s.MyName, s.AiEngine,
                s.ClaudeCodePath, s.CodexPath, s.GeminiCliPath, s.OllamaUrl, s.OllamaModel,
                s.AnthropicModel, s.OpenAiModel, s.GeminiModel, s.CompatBaseUrl, s.CompatModel,
                hasAnthropicKey = s.AnthropicApiKeyProtected.Length > 0,
                hasOpenAiKey = s.OpenAiApiKeyProtected.Length > 0,
                hasGeminiKey = s.GeminiApiKeyProtected.Length > 0,
                hasCompatKey = s.CompatApiKeyProtected.Length > 0,
                s.JiraBaseUrl, s.JiraEmail,
                hasJiraToken = s.JiraTokenProtected.Length > 0,
                s.JiraProjectKey, s.JiraIssueType, s.SendToLocalByDefault, s.SendToJiraByDefault,
                s.WhisperModel, s.TranscriptLanguage, s.DetectMeetings, s.AutoRecord, s.AutoStop, s.AutoExtract,
                s.KeepAudio, s.RunInBackground, s.StartWithWindows,
                jiraConfigured = s.JiraConfigured,
            },
            ai = AiEngines.Describe(s),
            recorder = RecorderState(),
            // The list stays light: full transcripts are fetched with recGet.
            recordings = recordings.Recordings.Take(50).Select(r => new
            {
                r.Id, r.App, r.StartedAt, r.EndedAt, r.Status, r.StatusText, r.Progress, r.Error, r.HasAudio,
                taskCount = r.Extraction?.Tasks.Count,
                hasTranscript = r.Transcript.Length > 0,
            }),
            whisperModels = Transcriber.Models.Select(m => new { name = m, downloaded = File.Exists(Transcriber.ModelPath(m)) }),
            dataFolder = Store.Folder,
        };
    }

    // ───────────────────────────── Meetings ─────────────────────────────

    private object? OpenTranscript()
    {
        using var dlg = new OpenFileDialog { Filter = "Transcripts|*.txt;*.vtt;*.srt;*.md|All files|*.*" };
        if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
        return new
        {
            name = Path.GetFileNameWithoutExtension(dlg.FileName),
            text = File.ReadAllText(dlg.FileName),
            date = File.GetLastWriteTime(dlg.FileName).ToString("yyyy-MM-dd"),
        };
    }

    private async Task<object> ExtractAsync(string transcript, DateTime date)
    {
        if (transcript.Trim().Length < 20) throw new BridgeException("Paste or open a meeting transcript first.");
        _extractCts?.Cancel();
        using var cts = _extractCts = new CancellationTokenSource();
        try
        {
            var (result, engine) = await TaskExtractor.ExtractAsync(transcript, date, store.Settings, cts.Token);
            return new { result.MeetingTitle, result.Summary, result.Tasks, engine };
        }
        finally
        {
            _extractCts = null;
        }
    }

    private async Task<object> SendAsync(JsonElement a)
    {
        bool toLocal = Bool(a, "toLocal"), toJira = Bool(a, "toJira");
        if (!toLocal && !toJira) throw new BridgeException("Choose where to send the tasks: your task tracker, Jira, or both.");
        if (toJira && !store.Settings.JiraConfigured)
            throw new BridgeException("Jira isn't set up yet. Add your Jira details in Settings, or send only to your task tracker.");

        var meeting = Str(a, "meetingTitle").Trim() is { Length: > 0 } m ? m : "Meeting";
        var date = Date(a, "date") ?? DateTime.Today;
        var source = $"Meeting: {meeting} ({date:yyyy-MM-dd})";

        var items = a.GetProperty("tasks").EnumerateArray().Select(t => new TaskItem
        {
            Title = Str(t, "title").Trim(),
            Description = Str(t, "description").Trim(),
            Owner = Str(t, "owner").Trim(),
            DueDate = Date(t, "due"),
            Priority = Str(t, "priority") is "High" or "Low" ? Str(t, "priority") : "Medium",
            Source = source,
        }).ToList();
        if (items.Count == 0 || items.Any(t => t.Title.Length == 0)) throw new BridgeException("Every task needs a title.");

        var sent = new List<int>();
        var notes = new List<string>();
        int jiraCreated = 0;
        using (var jira = toJira ? JiraClient.FromSettings(store.Settings) : null)
        {
            for (int i = 0; i < items.Count; i++)
            {
                var task = items[i];
                bool jiraFailed = false;
                if (jira is not null)
                {
                    try
                    {
                        var (key, url, warning) = await jira.CreateIssueAsync(store.Settings.JiraProjectKey, store.Settings.JiraIssueType, task);
                        task.JiraKey = key;
                        task.JiraUrl = url;
                        jiraCreated++;
                        store.Log("Jira", $"Created {key}: \"{task.Title}\"", toLocal ? task.Id : null);
                        if (warning is not null) notes.Add($"{key}: {warning}");
                    }
                    catch (Exception e) when (e is JiraException or HttpRequestException or TaskCanceledException)
                    {
                        jiraFailed = true;
                        notes.Add($"\"{task.Title}\" wasn't created in Jira: {e.Message}");
                    }
                }
                if (toLocal)
                {
                    store.Data.Tasks.Add(task);
                    store.Log("Created", $"\"{task.Title}\"{(task.Owner.Length > 0 ? $" for {task.Owner}" : "")} from {meeting}", task.Id);
                }
                // A task counts as sent if it landed somewhere; Jira-only failures stay on screen to retry.
                if (toLocal || !jiraFailed) sent.Add(i);
            }
        }

        var where = string.Join(" and ", new[] { toLocal ? "your task tracker" : null, toJira ? "Jira" : null }.OfType<string>());
        store.Log("Meeting", $"Processed \"{meeting}\": {sent.Count} task(s) sent to {where}");
        store.Save();
        return new { sent, jiraCreated, notes, where };
    }

    // ───────────────────────────── Tasks ─────────────────────────────

    private object SaveTask(JsonElement a)
    {
        var title = Str(a, "title").Trim();
        if (title.Length == 0) throw new BridgeException("A task needs a title.");
        var isNew = !a.TryGetProperty("id", out var idEl) || idEl.ValueKind != JsonValueKind.String;
        var task = isNew ? new TaskItem() : Task(idEl.GetGuid());

        task.Title = title;
        task.Description = Str(a, "description").Trim();
        task.Owner = Str(a, "owner").Trim();
        task.DueDate = Date(a, "due");
        task.Priority = Str(a, "priority") is "High" or "Low" ? Str(a, "priority") : "Medium";
        var status = Enum.TryParse<WorkStatus>(Str(a, "status"), out var st) ? st : WorkStatus.ToDo;

        if (isNew)
        {
            task.Status = status;
            if (status == WorkStatus.Done) task.CompletedAt = DateTime.Now;
            store.Data.Tasks.Add(task);
            store.Log("Created", $"\"{task.Title}\" (added manually)", task.Id);
        }
        else
        {
            store.Log("Edited", $"\"{task.Title}\"", task.Id);
            store.SetStatus(task, status, save: false);
        }
        store.Save();
        return task.Id;
    }

    private void DeleteTask(Guid id)
    {
        var t = Task(id);
        if (t.IsTimerRunning) store.StopTimer(t);
        store.Data.Tasks.Remove(t);
        store.Log("Deleted", $"\"{t.Title}\"", t.Id);
        store.Save();
    }

    private async Task<object> SendTaskToJiraAsync(TaskItem t)
    {
        if (!store.Settings.JiraConfigured) throw new BridgeException("Jira isn't set up yet. Add your Jira details in Settings.");
        if (t.JiraKey is not null) throw new BridgeException($"This task is already {t.JiraKey} in Jira.");
        using var jira = JiraClient.FromSettings(store.Settings);
        var (key, url, warning) = await jira.CreateIssueAsync(store.Settings.JiraProjectKey, store.Settings.JiraIssueType, t);
        t.JiraKey = key;
        t.JiraUrl = url;
        store.Log("Jira", $"Created {key}: \"{t.Title}\"", t.Id);
        store.Save();
        return new { key, url, warning };
    }

    // ───────────────────────────── Settings ─────────────────────────────

    private void SaveSettings(JsonElement a)
    {
        var s = store.Settings;
        s.MyName = Str(a, "myName").Trim();
        ApplyAiSettings(s, a);
        s.JiraBaseUrl = Str(a, "jiraBaseUrl").Trim();
        s.JiraEmail = Str(a, "jiraEmail").Trim();
        if (Str(a, "jiraToken") is { Length: > 0 } token) s.JiraTokenProtected = Secret.Protect(token.Trim());
        s.JiraProjectKey = Str(a, "jiraProjectKey").Trim().ToUpperInvariant();
        s.JiraIssueType = Str(a, "jiraIssueType").Trim() is { Length: > 0 } it ? it : "Task";
        s.SendToLocalByDefault = Bool(a, "sendToLocalByDefault");
        s.SendToJiraByDefault = Bool(a, "sendToJiraByDefault");
        s.WhisperModel = Transcriber.Models.Contains(Str(a, "whisperModel")) ? Str(a, "whisperModel") : "base";
        s.TranscriptLanguage = Str(a, "transcriptLanguage") is { Length: > 0 } lang ? lang : "auto";
        s.DetectMeetings = Bool(a, "detectMeetings");
        s.AutoRecord = Bool(a, "autoRecord");
        s.AutoStop = Bool(a, "autoStop");
        s.AutoExtract = Bool(a, "autoExtract");
        s.KeepAudio = Bool(a, "keepAudio");
        s.RunInBackground = Bool(a, "runInBackground");
        s.StartWithWindows = Bool(a, "startWithWindows");
        store.SaveSettings();
    }

    private async Task<string> TestJiraAsync()
    {
        if (!store.Settings.JiraConfigured) throw new BridgeException("Fill in the site URL, email, API token and project key first.");
        using var jira = JiraClient.FromSettings(store.Settings);
        var who = await jira.TestAsync(store.Settings.JiraProjectKey);
        return $"Connected as {who}. Project {store.Settings.JiraProjectKey} found.";
    }

    /// <summary>Copies the AI engine fields from the settings form. Keys are only replaced when a new one is typed.</summary>
    private static void ApplyAiSettings(AppSettings s, JsonElement a)
    {
        s.AiEngine = Enum.TryParse<AiEngine>(Str(a, "aiEngine"), out var eng) ? eng : AiEngine.Auto;
        s.ClaudeCodePath = PathArg(a, "claudeCodePath");
        s.CodexPath = PathArg(a, "codexPath");
        s.GeminiCliPath = PathArg(a, "geminiCliPath");
        s.OllamaUrl = Str(a, "ollamaUrl").Trim() is { Length: > 0 } ou ? ou.TrimEnd('/') : "http://localhost:11434";
        s.OllamaModel = Str(a, "ollamaModel").Trim();
        s.AnthropicModel = Str(a, "anthropicModel").Trim() is { Length: > 0 } am ? am : "claude-opus-5-5";
        s.OpenAiModel = Str(a, "openAiModel").Trim() is { Length: > 0 } om ? om : "gpt-5-mini";
        s.GeminiModel = Str(a, "geminiModel").Trim() is { Length: > 0 } gm ? gm : "gemini-2.5-flash";
        s.CompatBaseUrl = Str(a, "compatBaseUrl").Trim().TrimEnd('/');
        s.CompatModel = Str(a, "compatModel").Trim();
        if (s.CompatBaseUrl.Length > 0 && !Uri.TryCreate(s.CompatBaseUrl, UriKind.Absolute, out _))
            throw new BridgeException("The OpenAI-compatible server URL isn't valid. Use something like http://localhost:1234/v1.");

        SetKey(a, "anthropicKey", v => s.AnthropicApiKeyProtected = v);
        SetKey(a, "openAiKey", v => s.OpenAiApiKeyProtected = v);
        SetKey(a, "geminiKey", v => s.GeminiApiKeyProtected = v);
        SetKey(a, "compatKey", v => s.CompatApiKeyProtected = v);
        switch (Str(a, "clearKey"))
        {
            case "anthropic": s.AnthropicApiKeyProtected = ""; break;
            case "openAi": s.OpenAiApiKeyProtected = ""; break;
            case "gemini": s.GeminiApiKeyProtected = ""; break;
            case "compat": s.CompatApiKeyProtected = ""; break;
        }
    }

    private static string PathArg(JsonElement a, string name) => Str(a, name).Trim().Trim('"');

    private static void SetKey(JsonElement a, string name, Action<string> set)
    {
        if (Str(a, name).Trim() is { Length: > 0 } key) set(Secret.Protect(key));
    }

    /// <summary>The saved settings with the unsaved AI fields from the form, so Settings can show status as you type.</summary>
    private AppSettings PreviewSettings(JsonElement a)
    {
        var json = JsonSerializer.Serialize(store.Settings);
        var copy = JsonSerializer.Deserialize<AppSettings>(json)!;
        if (a.ValueKind == JsonValueKind.Object && a.TryGetProperty("aiEngine", out _))
        {
            try { ApplyAiSettings(copy, a); } catch (BridgeException) { }
        }
        return copy;
    }

    private string? BrowseExe(string name)
    {
        var label = string.IsNullOrWhiteSpace(name) ? "Program" : name;
        using var dlg = new OpenFileDialog
        {
            Title = $"Find {label}",
            Filter = $"{label}|{name}.exe;{name}.cmd;{name}.bat|Programs|*.exe;*.cmd;*.bat",
        };
        return dlg.ShowDialog(owner) == DialogResult.OK ? dlg.FileName : null;
    }

    private string? SaveCsv(string fileName, string content)
    {
        using var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = fileName };
        if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
        File.WriteAllText(dlg.FileName, content);
        return dlg.FileName;
    }

    // ───────────────────────────── Helpers ─────────────────────────────

    private TaskItem Task(Guid id) =>
        store.Data.Tasks.FirstOrDefault(t => t.Id == id) ?? throw new BridgeException("That task no longer exists.");

    private static Guid Id(JsonElement a) => a.GetProperty("id").GetGuid();

    private static string Str(JsonElement a, string name) =>
        a.ValueKind == JsonValueKind.Object && a.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static bool Bool(JsonElement a, string name) =>
        a.ValueKind == JsonValueKind.Object && a.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

    private static DateTime? Date(JsonElement a, string name) =>
        DateTime.TryParseExact(Str(a, name), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

    private static void Shell(string target) => Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });

    public void Post(object message)
    {
        if (web.CoreWebView2 is null) return;
        web.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(message, Json));
    }
}

public sealed class BridgeException(string message) : Exception(message);
