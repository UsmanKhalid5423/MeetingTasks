using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MeetingTasks;

/// <summary>Keeps tasks, activity and settings as JSON files under %APPDATA%\MeetingTasks.</summary>
public sealed class Store
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public static string Folder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MeetingTasks");

    private static string DataPath => Path.Combine(Folder, "data.json");
    private static string SettingsPath => Path.Combine(Folder, "settings.json");

    public AppData Data { get; private set; } = new();
    public AppSettings Settings { get; private set; } = new();

    public event Action? Changed;
    public event Action? SettingsChanged;

    public void Load()
    {
        Directory.CreateDirectory(Folder);
        Data = ReadOrDefault<AppData>(DataPath);
        Settings = ReadOrDefault<AppSettings>(SettingsPath);
    }

    public void Save()
    {
        Write(DataPath, Data);
        Changed?.Invoke();
    }

    public void SaveSettings()
    {
        Write(SettingsPath, Settings);
        SettingsChanged?.Invoke();
    }

    public void Log(string kind, string message, Guid? taskId = null)
    {
        Data.Activity.Add(new ActivityEntry { Kind = kind, Message = message, TaskId = taskId });
    }

    public TaskItem? RunningTask => Data.Tasks.FirstOrDefault(t => t.IsTimerRunning);

    public void StartTimer(TaskItem task)
    {
        if (RunningTask is { } running && running != task) StopTimer(running);
        if (task.IsTimerRunning) return;
        task.Sessions.Add(new TimeSession { Start = DateTime.Now });
        if (task.Status == WorkStatus.ToDo) SetStatus(task, WorkStatus.InProgress, save: false);
        Log("Timer", $"Started working on \"{task.Title}\"", task.Id);
        Save();
    }

    public void StopTimer(TaskItem task)
    {
        var open = task.Sessions.FirstOrDefault(s => s.End is null);
        if (open is null) return;
        open.End = DateTime.Now;
        Log("Timer", $"Stopped \"{task.Title}\" after {Format.Duration(open.End.Value - open.Start)}", task.Id);
        Save();
    }

    public void SetStatus(TaskItem task, WorkStatus status, bool save = true)
    {
        if (task.Status == status) return;
        var old = task.Status;
        task.Status = status;
        task.CompletedAt = status == WorkStatus.Done ? DateTime.Now : null;
        if (status == WorkStatus.Done && task.IsTimerRunning) StopTimer(task);
        Log(status == WorkStatus.Done ? "Completed" : "Status",
            $"\"{task.Title}\": {Format.Status(old)} → {Format.Status(status)}", task.Id);
        if (save) Save();
    }

    private static T ReadOrDefault<T>(string path) where T : new()
    {
        if (!File.Exists(path)) return new T();
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Json) ?? new T();
        }
        catch (JsonException)
        {
            // Keep the unreadable file for the user instead of overwriting it.
            File.Copy(path, path + $".corrupt-{DateTime.Now:yyyyMMddHHmmss}", overwrite: true);
            return new T();
        }
    }

    private static void Write<T>(string path, T value)
    {
        Directory.CreateDirectory(Folder);
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(value, Json));
        File.Move(tmp, path, overwrite: true);
    }
}

/// <summary>Encrypts secrets for the current Windows user (DPAPI), so tokens are never stored in plain text.</summary>
public static class Secret
{
    public static string Protect(string plain) =>
        string.IsNullOrEmpty(plain) ? "" :
        Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), null, DataProtectionScope.CurrentUser));

    public static string Unprotect(string protectedValue)
    {
        if (string.IsNullOrEmpty(protectedValue)) return "";
        try
        {
            return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(protectedValue), null, DataProtectionScope.CurrentUser));
        }
        catch (Exception e) when (e is CryptographicException or FormatException)
        {
            return "";
        }
    }
}

public static class Format
{
    public static string Duration(TimeSpan t) =>
        t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes:00}m" : $"{t.Minutes}m {t.Seconds:00}s";

    public static string Clock(TimeSpan t) => $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}";

    public static string Status(WorkStatus s) => s switch
    {
        WorkStatus.ToDo => "To Do",
        WorkStatus.InProgress => "In Progress",
        _ => "Done",
    };
}
