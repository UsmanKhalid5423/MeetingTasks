namespace MeetingTasks;

public enum WorkStatus { ToDo, InProgress, Done }

/// <summary>
/// Which AI extracts the tasks. Local engines use an AI app installed on this PC (and its existing sign-in) or a local
/// model server; API engines use a key. Auto picks the first one that is ready, in the order listed here.
/// </summary>
public enum AiEngine
{
    Auto,
    // Installed on this PC
    ClaudeCode,
    CodexCli,
    GeminiCli,
    Ollama,
    // With an API key
    ClaudeApi,
    OpenAiApi,
    GeminiApi,
    /// <summary>Any server with an OpenAI-style chat completions API: LM Studio, OpenRouter, Groq, Mistral, DeepSeek, Azure…</summary>
    OpenAiCompatible,
}

public sealed class TimeSession
{
    public DateTime Start { get; set; }
    public DateTime? End { get; set; }

    /// <summary>Time this session overlaps [from, to). A running session counts up to now.</summary>
    public TimeSpan Overlap(DateTime from, DateTime to)
    {
        var s = Start > from ? Start : from;
        var endValue = End ?? DateTime.Now;
        var e = endValue < to ? endValue : to;
        return e > s ? e - s : TimeSpan.Zero;
    }
}

public sealed class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Owner { get; set; } = "";
    public DateTime? DueDate { get; set; }
    public string Priority { get; set; } = "Medium";
    public WorkStatus Status { get; set; } = WorkStatus.ToDo;
    public string Source { get; set; } = "Manual";
    public string? JiraKey { get; set; }
    public string? JiraUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
    public List<TimeSession> Sessions { get; set; } = [];

    public bool IsTimerRunning => Sessions.Any(s => s.End is null);

    public TimeSpan TotalTime => Sessions.Aggregate(TimeSpan.Zero, (acc, s) => acc + s.Overlap(DateTime.MinValue, DateTime.MaxValue));

    public bool IsOverdue => Status != WorkStatus.Done && DueDate is { } d && d.Date < DateTime.Today;
}

public sealed class ActivityEntry
{
    public DateTime At { get; set; } = DateTime.Now;
    public string Kind { get; set; } = "";
    public string Message { get; set; } = "";
    public Guid? TaskId { get; set; }
}

public sealed class AppData
{
    public List<TaskItem> Tasks { get; set; } = [];
    public List<ActivityEntry> Activity { get; set; } = [];
}

public sealed class AppSettings
{
    /// <summary>Your name as it appears in meetings; used for the "Me" filter.</summary>
    public string MyName { get; set; } = Environment.UserName;

    /// <summary>Which AI does the extraction. Auto = the first AI app found on this PC, then Ollama, then any API key.</summary>
    public AiEngine AiEngine { get; set; } = AiEngine.Auto;

    // Installed AI apps: optional full paths for when they aren't in a standard place.
    public string ClaudeCodePath { get; set; } = "";
    public string CodexPath { get; set; } = "";
    public string GeminiCliPath { get; set; } = "";

    // Ollama (local models)
    public string OllamaUrl { get; set; } = "http://localhost:11434";
    /// <summary>Empty = the first model installed in Ollama.</summary>
    public string OllamaModel { get; set; } = "";

    // API keys are DPAPI-protected. Empty means use the provider's environment variable.
    /// <summary>Empty also allows `ant auth login`.</summary>
    public string AnthropicApiKeyProtected { get; set; } = "";
    public string AnthropicModel { get; set; } = "claude-opus-5-5";
    public string OpenAiApiKeyProtected { get; set; } = "";
    public string OpenAiModel { get; set; } = "gpt-5-mini";
    public string GeminiApiKeyProtected { get; set; } = "";
    public string GeminiModel { get; set; } = "gemini-2.5-flash";

    // OpenAI-compatible server
    /// <summary>Base URL ending in /v1, e.g. http://localhost:1234/v1 (LM Studio) or https://openrouter.ai/api/v1.</summary>
    public string CompatBaseUrl { get; set; } = "";
    public string CompatApiKeyProtected { get; set; } = "";
    public string CompatModel { get; set; } = "";

    public string JiraBaseUrl { get; set; } = "";
    public string JiraEmail { get; set; } = "";
    public string JiraTokenProtected { get; set; } = "";
    public string JiraProjectKey { get; set; } = "";
    public string JiraIssueType { get; set; } = "Task";

    public bool SendToLocalByDefault { get; set; } = true;
    public bool SendToJiraByDefault { get; set; }

    // Recording & background
    /// <summary>Whisper model: base (fast), small (better), medium (best on a fast PC), turbo (large-v3-turbo).</summary>
    public string WhisperModel { get; set; } = "base";
    /// <summary>"auto" or a language code such as "en", "ur", "ar".</summary>
    public string TranscriptLanguage { get; set; } = "auto";
    /// <summary>Offer to record when a meeting app or browser starts using the microphone.</summary>
    public bool DetectMeetings { get; set; } = true;
    /// <summary>Start recording without asking when a meeting is detected.</summary>
    public bool AutoRecord { get; set; }
    /// <summary>Stop recording when the meeting app releases the microphone.</summary>
    public bool AutoStop { get; set; } = true;
    /// <summary>Run the AI on the transcript as soon as it's ready.</summary>
    public bool AutoExtract { get; set; } = true;
    /// <summary>Keep the .wav files after transcription.</summary>
    public bool KeepAudio { get; set; }
    /// <summary>Closing the window keeps the app running in the system tray.</summary>
    public bool RunInBackground { get; set; } = true;
    public bool StartWithWindows { get; set; }
    public bool TrayHintShown { get; set; }

    public bool JiraConfigured =>
        !string.IsNullOrWhiteSpace(JiraBaseUrl) && !string.IsNullOrWhiteSpace(JiraEmail) &&
        !string.IsNullOrWhiteSpace(JiraTokenProtected) && !string.IsNullOrWhiteSpace(JiraProjectKey);
}

/// <summary>One action item extracted from a transcript, before the user reviews it.</summary>
public sealed record ExtractedTask(string Title, string Description, string Owner, string DueDate, string Priority, string Evidence);

public sealed record ExtractionResult(string MeetingTitle, string Summary, List<ExtractedTask> Tasks);

/// <summary>Stages a recording goes through after it stops.</summary>
public enum RecordingStatus
{
    Recording,
    Transcribing,
    Extracting,
    /// <summary>Tasks were extracted and wait for review.</summary>
    Ready,
    /// <summary>Transcript only: auto-extract is off, or extraction failed (see Error).</summary>
    Transcribed,
    /// <summary>No transcript (see Error).</summary>
    Failed,
    /// <summary>The user reviewed and sent the tasks.</summary>
    Sent,
}

public sealed class RecordingInfo
{
    public string Id { get; set; } = "";
    public string App { get; set; } = "";
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public RecordingStatus Status { get; set; }
    public string StatusText { get; set; } = "";
    public double Progress { get; set; }
    public string Transcript { get; set; } = "";
    public ExtractionResult? Extraction { get; set; }
    public string? Engine { get; set; }
    public string? Error { get; set; }
    public bool HasAudio { get; set; }
}
