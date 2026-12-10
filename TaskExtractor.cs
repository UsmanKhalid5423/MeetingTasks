using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace MeetingTasks;

/// <summary>Turns a meeting transcript into action items with the AI engine chosen in Settings.</summary>
public static class TaskExtractor
{
    private const string DefaultClaudeModel = "claude-opus-5-5";

    private const string SystemPrompt = """
        You read meeting transcripts and pull out the action items: concrete things someone agreed to do,
        was asked to do, or that the group decided must happen. Your output becomes tasks in a tracker,
        so each one must make sense to someone who was not in the meeting.

        For each action item:
        - title: a short imperative phrase (under 80 characters), e.g. "Send revised pricing to Acme".
        - description: one to three sentences of context from the meeting: why it matters, any details agreed.
        - owner: the name of the person responsible, as it is spoken in the transcript. If someone says "I'll do it",
          the owner is that speaker. If nobody took it on, use an empty string. Never guess a name.
        - due_date: YYYY-MM-DD if a deadline was stated or clearly implied ("by Friday", "next week" -> that Friday).
          Resolve relative dates against the meeting date you are given. Empty string if no deadline came up.
        - priority: "High" if it blocks others, is urgent or was stressed as important; "Low" if optional or
          "nice to have"; otherwise "Medium".
        - evidence: a short quote (under 150 characters) from the transcript showing where the item came from.

        Only include real commitments. Skip ideas that were discussed but not agreed, status updates about work
        already finished, and small talk. Merge repeats of the same item into one. If there are no action items,
        return an empty list.

        Also give the meeting a short title and a two-to-four-sentence summary of what was decided.
        """;

    /// <summary>
    /// Extracts with the engine chosen in Settings. Auto uses the first AI app found on this PC (Claude Code, Codex CLI,
    /// Gemini CLI), then Ollama, then whichever API key is set, and as a last resort the Claude API's `ant auth login`.
    /// </summary>
    public static async Task<(ExtractionResult Result, string Engine)> ExtractAsync(
        string transcript, DateTime meetingDate, AppSettings settings, CancellationToken ct)
    {
        var userMessage = $"Meeting date: {meetingDate:yyyy-MM-dd} ({meetingDate:dddd})\n\n<transcript>\n{transcript}\n</transcript>";
        var schema = SchemaElement();
        var s = settings;

        var engine = await AiEngines.ResolveAsync(s, ct) ?? AiEngine.ClaudeApi;
        switch (engine)
        {
            case AiEngine.ClaudeCode:
            {
                var exe = ClaudeCode.Find(s.ClaudeCodePath) ?? throw NotInstalled("Claude Code", "https://claude.com/claude-code");
                return (Parse(await ClaudeCode.RunAsync(exe, SystemPrompt, userMessage, schema.GetRawText(), ct)), "installed Claude Code");
            }
            case AiEngine.CodexCli:
            {
                var exe = CodexCli.Find(s.CodexPath) ?? throw NotInstalled("Codex CLI", "https://github.com/openai/codex");
                return (Parse(await CodexCli.RunAsync(exe, SystemPrompt, userMessage, schema.GetRawText(), ct)), "installed Codex CLI");
            }
            case AiEngine.GeminiCli:
            {
                var exe = GeminiCli.Find(s.GeminiCliPath) ?? throw NotInstalled("Gemini CLI", "https://github.com/google-gemini/gemini-cli");
                return (Parse(await GeminiCli.RunAsync(exe, HttpEngines.WithSchemaHint(SystemPrompt, schema), userMessage, ct)), "installed Gemini CLI");
            }
            case AiEngine.Ollama:
            {
                var (json, model) = await HttpEngines.OllamaAsync(s.OllamaUrl, s.OllamaModel, SystemPrompt, userMessage, schema, ct);
                return (Parse(json), $"Ollama ({model})");
            }
            case AiEngine.OpenAiApi:
            {
                var key = AiEngines.OpenAiKey(s);
                if (key.Length == 0) throw new ExtractionException("Add your OpenAI API key in Settings, or set OPENAI_API_KEY.");
                var json = await HttpEngines.ChatCompletionsAsync(HttpEngines.OpenAiBaseUrl, key, s.OpenAiModel, SystemPrompt, userMessage, schema, "The OpenAI API", ct);
                return (Parse(json), $"OpenAI API ({s.OpenAiModel})");
            }
            case AiEngine.GeminiApi:
            {
                var key = AiEngines.GeminiKey(s);
                if (key.Length == 0) throw new ExtractionException("Add your Gemini API key in Settings, or set GEMINI_API_KEY.");
                var json = await HttpEngines.GeminiAsync(HttpEngines.GeminiBaseUrl, key, s.GeminiModel, SystemPrompt, userMessage, schema, ct);
                return (Parse(json), $"Gemini API ({s.GeminiModel})");
            }
            case AiEngine.OpenAiCompatible:
            {
                if (string.IsNullOrWhiteSpace(s.CompatBaseUrl)) throw new ExtractionException("Set the server URL for the OpenAI-compatible engine in Settings.");
                var json = await HttpEngines.ChatCompletionsAsync(s.CompatBaseUrl, AiEngines.CompatKey(s), s.CompatModel, SystemPrompt, userMessage, schema,
                    new Uri(s.CompatBaseUrl).Host, ct);
                return (Parse(json), $"{s.CompatModel} ({new Uri(s.CompatBaseUrl).Host})");
            }
            default:
                return (await ExtractWithApiAsync(userMessage, AiEngines.AnthropicKey(s), s.AnthropicModel, ct), $"Claude API ({s.AnthropicModel})");
        }
    }

    private static ExtractionException NotInstalled(string name, string url) => new(
        $"{name} isn't installed on this PC (or wasn't found). Install it from {url}, set its path in Settings, or choose another AI engine.");

    private static async Task<ExtractionResult> ExtractWithApiAsync(string userMessage, string? apiKey, string model, CancellationToken ct)
    {
        AnthropicClient client = string.IsNullOrWhiteSpace(apiKey) ? new() : new() { ApiKey = apiKey };

        var request = new MessageCreateParams
        {
            Model = string.IsNullOrWhiteSpace(model) ? DefaultClaudeModel : model.Trim(),
            MaxTokens = 16000,
            // If a safety classifier declines, the API retries on a recommended fallback model in the same call.
            Betas = ["server-side-fallback-2026-07-01"],
            Fallbacks = new Default(),
            System = SystemPrompt,
            OutputConfig = new BetaOutputConfig
            {
                Effort = Effort.Medium,
                Format = new BetaJsonOutputFormat { Schema = BuildSchema() },
            },
            Messages =
            [
                new BetaUserMessageParam
                {
                    Content = userMessage,
                },
            ],
        };

        BetaMessage response;
        try
        {
            response = await client.Beta.Messages.Create(request, ct);
        }
        catch (AnthropicUnauthorizedException)
        {
            throw new ExtractionException(
                "No AI is set up yet, or the Claude API rejected the credentials. In Settings, choose an AI installed on this PC " +
                "(Claude Code, Codex CLI, Gemini CLI or Ollama) or add an API key (Claude, OpenAI, Gemini or any OpenAI-compatible server).");
        }
        catch (AnthropicRateLimitException)
        {
            throw new ExtractionException("Claude's rate limit was reached. Wait a minute and try again.");
        }
        catch (AnthropicContentTooLargeException)
        {
            throw new ExtractionException("The transcript is too large for one request. Split it into parts and extract each one.");
        }
        catch (AnthropicIOException e)
        {
            throw new ExtractionException($"Could not reach the Claude API: {e.Message}");
        }

        switch (response.StopReason?.ToString())
        {
            case "refusal":
                throw new ExtractionException("Claude declined to process this transcript.");
            case "max_tokens":
                throw new ExtractionException("The answer was cut off because the transcript has too many items. Split it into parts.");
        }

        var json = string.Concat(response.Content
            .Select(b => b.TryPickText(out BetaTextBlock? t) ? t.Text : ""));
        return Parse(json);
    }

    /// <summary>
    /// Reads the AI's answer. Schema-enforcing engines return clean JSON; others may wrap it in a code block or text,
    /// use camelCase, or leave fields out, so this is forgiving.
    /// </summary>
    internal static ExtractionResult Parse(string answer)
    {
        var text = answer.Trim();
        var start = text.IndexOf('{');
        var end = text.LastIndexOf('}');
        if (start < 0 || end <= start)
            throw new ExtractionException($"The AI didn't return the tasks as JSON. It said: {Short(text)}");

        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(text[start..(end + 1)], new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
        }
        catch (JsonException)
        {
            throw new ExtractionException($"The AI's answer wasn't valid JSON. Try again, or choose a stronger model. It said: {Short(text)}");
        }

        using (doc)
        {
            var root = doc.RootElement;
            var tasks = new List<ExtractedTask>();
            if (Get(root, "tasks", "action_items", "actionItems") is { ValueKind: JsonValueKind.Array } list)
            {
                foreach (var t in list.EnumerateArray().Where(t => t.ValueKind == JsonValueKind.Object))
                {
                    var title = Str(t, "title", "task");
                    if (title.Length == 0) continue;
                    tasks.Add(new ExtractedTask(title, Str(t, "description", "details"), Str(t, "owner", "assignee"),
                        Date(Str(t, "due_date", "dueDate", "due")), Priority(Str(t, "priority")), Str(t, "evidence", "quote")));
                }
            }
            return new ExtractionResult(Str(root, "meeting_title", "meetingTitle", "title"), Str(root, "summary"), tasks);
        }
    }

    private static JsonElement? Get(JsonElement obj, params string[] names)
    {
        foreach (var p in obj.EnumerateObject())
            if (names.Any(n => string.Equals(n, p.Name, StringComparison.OrdinalIgnoreCase))) return p.Value;
        return null;
    }

    private static string Str(JsonElement obj, params string[] names) =>
        Get(obj, names) is { ValueKind: JsonValueKind.String } v ? (v.GetString() ?? "").Trim() : "";

    private static string Date(string s) =>
        DateTime.TryParse(s, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d)
            ? d.ToString("yyyy-MM-dd") : "";

    private static string Priority(string s) => s.ToLowerInvariant() switch
    {
        "high" or "urgent" or "critical" => "High",
        "low" => "Low",
        _ => "Medium",
    };

    private static string Short(string text) => text.Length > 300 ? text[..300] + "…" : text;

    internal static JsonElement SchemaElement() => JsonSerializer.SerializeToElement(BuildSchema());

    internal static Dictionary<string, JsonElement> BuildSchema()
    {
        var str = new { type = "string" };
        var task = new
        {
            type = "object",
            additionalProperties = false,
            required = new[] { "title", "description", "owner", "due_date", "priority", "evidence" },
            properties = new
            {
                title = str,
                description = str,
                owner = str,
                due_date = str,
                priority = new { type = "string", @enum = new[] { "High", "Medium", "Low" } },
                evidence = str,
            },
        };
        var schema = new
        {
            type = "object",
            additionalProperties = false,
            required = new[] { "meeting_title", "summary", "tasks" },
            properties = new
            {
                meeting_title = str,
                summary = str,
                tasks = new { type = "array", items = task },
            },
        };
        return JsonSerializer.SerializeToElement(schema).EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value.Clone());
    }
}

public sealed class ExtractionException(string message) : Exception(message);
