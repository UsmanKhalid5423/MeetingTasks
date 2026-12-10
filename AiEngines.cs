namespace MeetingTasks;

/// <summary>
/// Knows every AI engine: whether it's ready on this PC, what Auto picks, and how to describe it in the UI.
/// </summary>
public static class AiEngines
{
    /// <summary>The order Auto tries them in: apps on this PC first (no key, nothing to pay), then API keys.</summary>
    public static readonly AiEngine[] AutoOrder =
    [
        AiEngine.ClaudeCode, AiEngine.CodexCli, AiEngine.GeminiCli, AiEngine.Ollama,
        AiEngine.ClaudeApi, AiEngine.OpenAiApi, AiEngine.GeminiApi, AiEngine.OpenAiCompatible,
    ];

    public static string Name(AiEngine e) => e switch
    {
        AiEngine.ClaudeCode => "Claude Code",
        AiEngine.CodexCli => "Codex CLI",
        AiEngine.GeminiCli => "Gemini CLI",
        AiEngine.Ollama => "Ollama",
        AiEngine.ClaudeApi => "Claude API",
        AiEngine.OpenAiApi => "OpenAI API",
        AiEngine.GeminiApi => "Gemini API",
        AiEngine.OpenAiCompatible => "OpenAI-compatible",
        _ => "Auto",
    };

    public static bool IsLocal(AiEngine e) => e is AiEngine.ClaudeCode or AiEngine.CodexCli or AiEngine.GeminiCli or AiEngine.Ollama;

    // API keys: the one saved in Settings, otherwise the provider's usual environment variable.
    public static string AnthropicKey(AppSettings s) => Key(s.AnthropicApiKeyProtected, "ANTHROPIC_API_KEY");
    public static string OpenAiKey(AppSettings s) => Key(s.OpenAiApiKeyProtected, "OPENAI_API_KEY");
    public static string GeminiKey(AppSettings s) => Key(s.GeminiApiKeyProtected, "GEMINI_API_KEY", "GOOGLE_API_KEY");
    public static string CompatKey(AppSettings s) => Secret.Unprotect(s.CompatApiKeyProtected);

    private static string Key(string saved, params string[] envVars) =>
        Secret.Unprotect(saved) is { Length: > 0 } k ? k
        : envVars.Select(Environment.GetEnvironmentVariable).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? "";

    /// <summary>What Ollama looked like at the last check, so the sidebar can show it without a network call.</summary>
    private static bool _ollamaSeen;

    public sealed record Status(string Id, string Name, bool Local, bool Ready, string Detail);

    /// <summary>Checks every engine. Ollama gets a quick request to see whether it's running.</summary>
    public static async Task<List<Status>> DetectAsync(AppSettings s, CancellationToken ct = default)
    {
        var list = new List<Status>();
        foreach (var e in AutoOrder)
        {
            var (ready, detail) = e switch
            {
                AiEngine.ClaudeCode => Cli(ClaudeCode.Find(s.ClaudeCodePath), s.ClaudeCodePath, "Install Claude Code and sign in."),
                AiEngine.CodexCli => Cli(CodexCli.Find(s.CodexPath), s.CodexPath, "Install Codex CLI (npm i -g @openai/codex) and run codex login."),
                AiEngine.GeminiCli => Cli(GeminiCli.Find(s.GeminiCliPath), s.GeminiCliPath, "Install Gemini CLI (npm i -g @google/gemini-cli) and sign in."),
                AiEngine.Ollama => await OllamaStatusAsync(s, ct),
                AiEngine.ClaudeApi => ApiStatus(AnthropicKey(s), s.AnthropicApiKeyProtected, "ANTHROPIC_API_KEY", s.AnthropicModel),
                AiEngine.OpenAiApi => ApiStatus(OpenAiKey(s), s.OpenAiApiKeyProtected, "OPENAI_API_KEY", s.OpenAiModel),
                AiEngine.GeminiApi => ApiStatus(GeminiKey(s), s.GeminiApiKeyProtected, "GEMINI_API_KEY", s.GeminiModel),
                _ => CompatStatus(s),
            };
            list.Add(new Status(e.ToString(), Name(e), IsLocal(e), ready, detail));
        }
        return list;
    }

    private static (bool, string) Cli(string? found, string overridePath, string install) =>
        found is not null ? (true, found)
        : !string.IsNullOrWhiteSpace(overridePath) ? (false, "Not found at that location.")
        : (false, $"Not installed. {install}");

    private static async Task<(bool, string)> OllamaStatusAsync(AppSettings s, CancellationToken ct)
    {
        var models = await HttpEngines.OllamaModelsAsync(s.OllamaUrl, TimeSpan.FromSeconds(1.5), ct);
        _ollamaSeen = models is { Count: > 0 };
        if (models is null) return (false, $"Not running at {s.OllamaUrl}. Install it from ollama.com and start it.");
        if (models.Count == 0) return (false, "Running, but no models yet. Run: ollama pull llama3.2");
        var model = string.IsNullOrWhiteSpace(s.OllamaModel) ? models[0] : s.OllamaModel;
        if (!models.Contains(model) && !models.Contains(model + ":latest")) return (false, $"No model \"{model}\". Run: ollama pull {model}");
        return (true, $"Model {model} ({models.Count} installed)");
    }

    private static (bool, string) ApiStatus(string key, string saved, string envVar, string model) =>
        key.Length == 0 ? (false, $"Add an API key, or set {envVar}.")
        : (true, $"{(saved.Length > 0 ? "Key set" : $"Key from {envVar}")} · {model}");

    private static (bool, string) CompatStatus(AppSettings s) =>
        string.IsNullOrWhiteSpace(s.CompatBaseUrl) || string.IsNullOrWhiteSpace(s.CompatModel)
            ? (false, "Set the server URL and model.")
            : (true, $"{s.CompatModel} at {s.CompatBaseUrl}");

    /// <summary>
    /// The engine an extraction would use right now, without network calls (Ollama uses the last check).
    /// Null when nothing is set up.
    /// </summary>
    public static AiEngine? Resolve(AppSettings s, bool ollamaRunning)
    {
        if (s.AiEngine != AiEngine.Auto) return s.AiEngine;
        foreach (var e in AutoOrder)
        {
            var ready = e switch
            {
                AiEngine.ClaudeCode => ClaudeCode.Find(s.ClaudeCodePath) is not null,
                AiEngine.CodexCli => CodexCli.Find(s.CodexPath) is not null,
                AiEngine.GeminiCli => GeminiCli.Find(s.GeminiCliPath) is not null,
                AiEngine.Ollama => ollamaRunning,
                AiEngine.ClaudeApi => AnthropicKey(s).Length > 0,
                AiEngine.OpenAiApi => OpenAiKey(s).Length > 0,
                AiEngine.GeminiApi => GeminiKey(s).Length > 0,
                _ => CompatStatus(s).Item1,
            };
            if (ready) return e;
        }
        return null;
    }

    /// <summary>Like <see cref="Resolve"/>, but checks whether Ollama is running when Auto gets that far.</summary>
    public static async Task<AiEngine?> ResolveAsync(AppSettings s, CancellationToken ct)
    {
        var withoutOllama = Resolve(s, ollamaRunning: false);
        if (s.AiEngine != AiEngine.Auto || withoutOllama is { } e && Array.IndexOf(AutoOrder, e) < Array.IndexOf(AutoOrder, AiEngine.Ollama))
            return withoutOllama;
        var models = await HttpEngines.OllamaModelsAsync(s.OllamaUrl, TimeSpan.FromSeconds(1.5), ct);
        _ollamaSeen = models is { Count: > 0 };
        return Resolve(s, _ollamaSeen);
    }

    /// <summary>For the sidebar: which AI will be used, and whether it's ready.</summary>
    public static object Describe(AppSettings s)
    {
        var e = Resolve(s, _ollamaSeen);
        if (e is null) return new { name = "AI not set up", ready = false };
        var ready = s.AiEngine == AiEngine.Auto || e switch
        {
            AiEngine.ClaudeCode => ClaudeCode.Find(s.ClaudeCodePath) is not null,
            AiEngine.CodexCli => CodexCli.Find(s.CodexPath) is not null,
            AiEngine.GeminiCli => GeminiCli.Find(s.GeminiCliPath) is not null,
            AiEngine.Ollama => true, // checked when it runs
            AiEngine.ClaudeApi => true, // can also use `ant auth login`
            AiEngine.OpenAiApi => OpenAiKey(s).Length > 0,
            AiEngine.GeminiApi => GeminiKey(s).Length > 0,
            _ => CompatStatus(s).Item1,
        };
        var name = IsLocal(e.Value) && e != AiEngine.Ollama ? $"installed {Name(e.Value)}" : Name(e.Value);
        return new { name = ready ? $"AI: {name}" : $"{Name(e.Value)} not set up", ready };
    }
}
