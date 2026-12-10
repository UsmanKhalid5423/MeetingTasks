using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MeetingTasks;

/// <summary>
/// AI engines reached over HTTP: Ollama on this PC, the OpenAI API, the Gemini API, and any server with an
/// OpenAI-style chat completions API (LM Studio, OpenRouter, Groq, Mistral, DeepSeek, Azure OpenAI, vLLM…).
/// Each asks for JSON that matches the schema, and falls back to plain JSON mode when a server doesn't support schemas.
/// </summary>
public static class HttpEngines
{
    public const string OpenAiBaseUrl = "https://api.openai.com/v1";
    public const string GeminiBaseUrl = "https://generativelanguage.googleapis.com/v1beta";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(10) };

    // ───────────────────────────── Ollama ─────────────────────────────

    /// <summary>The models installed in Ollama, or null when Ollama isn't running at <paramref name="baseUrl"/>.</summary>
    public static async Task<List<string>?> OllamaModelsAsync(string baseUrl, TimeSpan timeout, CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeout);
        try
        {
            using var resp = await Http.GetAsync($"{Trim(baseUrl)}/api/tags", cts.Token);
            if (!resp.IsSuccessStatusCode) return null;
            var json = JsonNode.Parse(await resp.Content.ReadAsStringAsync(cts.Token));
            return json?["models"]?.AsArray().Select(m => m?["name"]?.GetValue<string>() ?? "").Where(n => n.Length > 0).ToList() ?? [];
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or JsonException or InvalidOperationException)
        {
            if (ct.IsCancellationRequested) throw;
            return null;
        }
    }

    public static async Task<(string Json, string Model)> OllamaAsync(string baseUrl, string model, string system, string user,
        JsonElement schema, CancellationToken ct)
    {
        baseUrl = Trim(baseUrl);
        if (string.IsNullOrWhiteSpace(model))
        {
            var models = await OllamaModelsAsync(baseUrl, TimeSpan.FromSeconds(5), ct)
                ?? throw new ExtractionException($"Ollama isn't running at {baseUrl}. Start Ollama, or choose another AI engine in Settings.");
            model = models.FirstOrDefault()
                ?? throw new ExtractionException("Ollama has no models yet. Open a terminal and run `ollama pull llama3.2` (or any model), then try again.");
        }

        var body = new JsonObject
        {
            ["model"] = model,
            ["stream"] = false,
            ["format"] = JsonNode.Parse(schema.GetRawText()),
            ["options"] = new JsonObject { ["temperature"] = 0 },
            ["messages"] = Messages(system, user),
        };
        var json = await PostAsync($"{baseUrl}/api/chat", body, null, "Ollama", ct, notFound: $"Ollama doesn't have the model \"{model}\". Run `ollama pull {model}`.");
        var content = json["message"]?["content"]?.GetValue<string>();
        return (content ?? throw new ExtractionException("Ollama returned an empty answer."), model);
    }

    // ───────────────────────────── OpenAI and compatible servers ─────────────────────────────

    /// <summary>Chat completions with a strict JSON schema; retries with JSON mode, then plain text, for servers that don't support it.</summary>
    public static async Task<string> ChatCompletionsAsync(string baseUrl, string? apiKey, string model, string system, string user,
        JsonElement schema, string displayName, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(model)) throw new ExtractionException($"Set the model name for {displayName} in Settings.");
        var url = $"{Trim(baseUrl)}/chat/completions";
        var formats = new JsonNode?[]
        {
            new JsonObject
            {
                ["type"] = "json_schema",
                ["json_schema"] = new JsonObject { ["name"] = "meeting_tasks", ["strict"] = true, ["schema"] = JsonNode.Parse(schema.GetRawText()) },
            },
            new JsonObject { ["type"] = "json_object" },
            null,
        };

        for (var i = 0; ; i++)
        {
            var body = new JsonObject
            {
                ["model"] = model,
                // Without a schema the model needs to be told the JSON shape.
                ["messages"] = Messages(i == 0 ? system : WithSchemaHint(system, schema), user),
            };
            if (formats[i] is { } format) body["response_format"] = format;

            JsonNode json;
            try
            {
                json = await PostAsync(url, body, apiKey, displayName, ct, notFound: $"{displayName} doesn't know the model \"{model}\". Check the model name in Settings.");
            }
            catch (UnsupportedFormatException) when (i < formats.Length - 1)
            {
                continue;
            }

            var choice = json["choices"]?[0];
            var message = choice?["message"];
            if (message?["refusal"]?.GetValue<string>() is { Length: > 0 } refusal)
                throw new ExtractionException($"{displayName} declined to process this transcript: {refusal}");
            if (choice?["finish_reason"]?.GetValue<string>() == "length")
                throw new ExtractionException("The answer was cut off because the transcript has too many items. Split it into parts.");
            return message?["content"]?.GetValue<string>() ?? throw new ExtractionException($"{displayName} returned an empty answer.");
        }
    }

    // ───────────────────────────── Gemini API ─────────────────────────────

    public static async Task<string> GeminiAsync(string baseUrl, string apiKey, string model, string system, string user,
        JsonElement schema, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(model)) throw new ExtractionException("Set the Gemini model name in Settings.");
        var url = $"{Trim(baseUrl)}/models/{Uri.EscapeDataString(model.Trim())}:generateContent";

        for (var withSchema = true; ; withSchema = false)
        {
            var config = new JsonObject { ["responseMimeType"] = "application/json" };
            if (withSchema) config["responseJsonSchema"] = JsonNode.Parse(schema.GetRawText());
            var body = new JsonObject
            {
                ["systemInstruction"] = new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["text"] = withSchema ? system : WithSchemaHint(system, schema) }) },
                ["contents"] = new JsonArray(new JsonObject { ["role"] = "user", ["parts"] = new JsonArray(new JsonObject { ["text"] = user }) }),
                ["generationConfig"] = config,
            };

            JsonNode json;
            try
            {
                json = await PostAsync(url, body, null, "The Gemini API", ct, notFound: $"The Gemini API doesn't know the model \"{model}\". Check the model name in Settings.",
                    headers: new() { ["x-goog-api-key"] = apiKey });
            }
            catch (UnsupportedFormatException) when (withSchema)
            {
                continue;
            }

            if (json["promptFeedback"]?["blockReason"]?.GetValue<string>() is { } blocked)
                throw new ExtractionException($"Gemini declined to process this transcript ({blocked}).");
            var candidate = json["candidates"]?[0];
            if (candidate?["finishReason"]?.GetValue<string>() == "MAX_TOKENS")
                throw new ExtractionException("The answer was cut off because the transcript has too many items. Split it into parts.");
            var text = string.Concat(candidate?["content"]?["parts"]?.AsArray().Select(p => p?["text"]?.GetValue<string>() ?? "") ?? []);
            return text.Length > 0 ? text : throw new ExtractionException("Gemini returned an empty answer.");
        }
    }

    // ───────────────────────────── Shared ─────────────────────────────

    private sealed class UnsupportedFormatException : Exception;

    private static JsonArray Messages(string system, string user) => new(
        new JsonObject { ["role"] = "system", ["content"] = system },
        new JsonObject { ["role"] = "user", ["content"] = user });

    internal static string WithSchemaHint(string system, JsonElement schema) =>
        $"{system}\n\nReply with only a JSON object (no markdown, no other text) that matches this JSON Schema:\n{schema.GetRawText()}";

    private static string Trim(string url) => url.Trim().TrimEnd('/');

    private static async Task<JsonNode> PostAsync(string url, JsonObject body, string? bearer, string displayName, CancellationToken ct,
        string notFound, Dictionary<string, string>? headers = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
        };
        if (!string.IsNullOrWhiteSpace(bearer)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer.Trim());
        foreach (var (k, v) in headers ?? []) request.Headers.TryAddWithoutValidation(k, v);

        HttpResponseMessage resp;
        try
        {
            resp = await Http.SendAsync(request, ct);
        }
        catch (HttpRequestException e)
        {
            throw new ExtractionException($"Could not reach {displayName} at {new Uri(url).GetLeftPart(UriPartial.Authority)}: {e.Message}");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new ExtractionException($"{displayName} took more than 10 minutes and was stopped.");
        }

        using (resp)
        {
            var text = await resp.Content.ReadAsStringAsync(ct);
            if (resp.IsSuccessStatusCode)
            {
                try
                {
                    return JsonNode.Parse(text) ?? throw new ExtractionException($"{displayName} returned an empty answer.");
                }
                catch (JsonException)
                {
                    throw new ExtractionException($"{displayName} returned something that isn't JSON: {Short(text)}");
                }
            }

            var message = ErrorMessage(text);
            if (resp.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity &&
                (message.Contains("response_format", StringComparison.OrdinalIgnoreCase) || message.Contains("json_schema", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("responseJsonSchema", StringComparison.OrdinalIgnoreCase) || message.Contains("response_json_schema", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("schema", StringComparison.OrdinalIgnoreCase) || message.Contains("json mode", StringComparison.OrdinalIgnoreCase)))
                throw new UnsupportedFormatException();

            throw new ExtractionException(resp.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                    $"{displayName} rejected the API key. Check it in Settings. ({message})",
                HttpStatusCode.NotFound => notFound,
                HttpStatusCode.TooManyRequests => $"{displayName}'s rate limit or quota was reached. Wait a minute and try again. ({message})",
                HttpStatusCode.RequestEntityTooLarge => "The transcript is too large for one request. Split it into parts and extract each one.",
                _ => $"{displayName} returned an error ({(int)resp.StatusCode}): {message}",
            });
        }
    }

    /// <summary>Error text from OpenAI/Gemini ({"error":{"message"}}) or Ollama ({"error":"..."}) responses.</summary>
    private static string ErrorMessage(string body)
    {
        try
        {
            var error = JsonNode.Parse(body)?["error"];
            if (error is JsonValue v) return v.ToString();
            if (error?["message"]?.GetValue<string>() is { } m) return m;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException) { }
        return Short(body);
    }

    private static string Short(string text)
    {
        text = text.Trim();
        return text.Length > 300 ? text[..300] + "…" : text;
    }
}
