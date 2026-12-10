using System.Text.Json;
using System.Text.Json.Serialization;

namespace MeetingTasks;

/// <summary>
/// Runs the whole pipeline in the background: record → transcribe on this PC → extract tasks with the chosen AI.
/// Each recording lives in %APPDATA%\MeetingTasks\recordings\{id} with meta.json, transcript.txt and the audio.
/// Create it on the UI thread: events and store updates are raised there.
/// </summary>
public sealed class RecordingService : IDisposable
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
    private readonly Store _store;
    private readonly SynchronizationContext _ui;
    private readonly Recorder _recorder = new();
    private readonly SemaphoreSlim _processing = new(1, 1);
    private readonly CancellationTokenSource _shutdown = new();
    private DateTime _lastProgressPost;

    public static string Folder => Path.Combine(Store.Folder, "recordings");

    public List<RecordingInfo> Recordings { get; } = [];
    public RecordingInfo? Current { get; private set; }
    public Recorder Recorder => _recorder;
    public bool IsRecording => _recorder.IsRecording;
    public bool IsBusy => IsRecording || Recordings.Any(r => r.Status is RecordingStatus.Transcribing or RecordingStatus.Extracting);

    /// <summary>The list or a status changed.</summary>
    public event Action? Changed;
    /// <summary>Tasks (or at least a transcript) are ready for review.</summary>
    public event Action<RecordingInfo>? Ready;

    public RecordingService(Store store)
    {
        _store = store;
        _ui = SynchronizationContext.Current ?? throw new InvalidOperationException("Create RecordingService on the UI thread.");
        Load();
    }

    private void Load()
    {
        Directory.CreateDirectory(Folder);
        foreach (var dir in Directory.GetDirectories(Folder))
        {
            var meta = Path.Combine(dir, "meta.json");
            if (!File.Exists(meta)) continue;
            try
            {
                var info = JsonSerializer.Deserialize<RecordingInfo>(File.ReadAllText(meta), Json);
                if (info is null) continue;
                // The app closed while this one was being recorded or processed.
                if (info.Status is RecordingStatus.Recording or RecordingStatus.Transcribing or RecordingStatus.Extracting)
                {
                    info.EndedAt ??= File.GetLastWriteTime(meta);
                    info.Status = info.Transcript.Length > 0 ? RecordingStatus.Transcribed : RecordingStatus.Failed;
                    info.Error = "Interrupted when the app closed. Click Retry.";
                    Save(info);
                }
                Recordings.Add(info);
            }
            catch (JsonException) { }
        }
        Recordings.Sort((a, b) => b.StartedAt.CompareTo(a.StartedAt));
    }

    public RecordingInfo Start(string app)
    {
        if (IsRecording) return Current!;
        var info = new RecordingInfo
        {
            Id = DateTime.Now.ToString("yyyyMMdd-HHmmss"),
            App = string.IsNullOrWhiteSpace(app) ? "Meeting" : app,
            StartedAt = DateTime.Now,
            Status = RecordingStatus.Recording,
            StatusText = "Recording",
            HasAudio = true,
        };
        _recorder.Start(Dir(info));
        Current = info;
        Recordings.Insert(0, info);
        Save(info);
        _store.Log("Recording", $"Started recording ({info.App})");
        _store.Save();
        Changed?.Invoke();
        return info;
    }

    public async Task StopAsync()
    {
        if (!IsRecording || Current is null) return;
        var info = Current;
        await _recorder.StopAsync();
        Current = null;
        info.EndedAt = DateTime.Now;
        info.Status = RecordingStatus.Transcribing;
        info.StatusText = "Waiting to transcribe…";
        Save(info);
        _store.Log("Recording", $"Recorded {Format.Duration(info.EndedAt.Value - info.StartedAt)} ({info.App})");
        _store.Save();
        Changed?.Invoke();
        _ = ProcessAsync(info, transcribe: true);
    }

    public void Retry(string id)
    {
        var info = Find(id);
        if (info.Status is RecordingStatus.Recording or RecordingStatus.Transcribing or RecordingStatus.Extracting) return;
        bool transcribe = info.HasAudio && (info.Transcript.Length == 0 || info.Status == RecordingStatus.Failed);
        if (!transcribe && info.Transcript.Length == 0)
            throw new BridgeException("This recording has no audio left to transcribe.");
        info.Error = null;
        info.Status = transcribe ? RecordingStatus.Transcribing : RecordingStatus.Extracting;
        Changed?.Invoke();
        _ = ProcessAsync(info, transcribe, forceExtract: true);
    }

    private async Task ProcessAsync(RecordingInfo info, bool transcribe, bool forceExtract = false)
    {
        await _processing.WaitAsync(); // one at a time: Whisper uses all CPU cores
        var ct = _shutdown.Token;
        try
        {
            if (transcribe)
            {
                info.Status = RecordingStatus.Transcribing;
                info.Progress = 0;
                var settings = _store.Settings;
                var dir = Dir(info);
                // Heavy work off the UI thread; progress comes back through the UI context.
                var transcript = await Task.Run(() => Transcriber.TranscribeAsync(dir, settings.MyName, settings.WhisperModel,
                    settings.TranscriptLanguage,
                    status => Post(() => { info.StatusText = status; Changed?.Invoke(); }),
                    p => { info.Progress = p; PostProgress(); }, ct), ct);

                info.Transcript = transcript;
                File.WriteAllText(Path.Combine(dir, "transcript.txt"), transcript);
                if (!_store.Settings.KeepAudio) DeleteAudio(info);
                if (transcript.Length == 0)
                {
                    info.Status = RecordingStatus.Failed;
                    info.Error = "No speech was found in the recording.";
                    return;
                }
                _store.Log("Recording", $"Transcribed the {info.App} recording");
                _store.Save();
            }

            if (_store.Settings.AutoExtract || forceExtract)
            {
                info.Status = RecordingStatus.Extracting;
                info.StatusText = "Finding tasks with AI…";
                Changed?.Invoke();
                try
                {
                    var (result, engine) = await TaskExtractor.ExtractAsync(info.Transcript, info.StartedAt.Date, _store.Settings, ct);
                    info.Extraction = result;
                    info.Engine = engine;
                    info.Status = RecordingStatus.Ready;
                    info.StatusText = $"{result.Tasks.Count} task(s) found";
                }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    // Keep the transcript: the user can still extract by hand.
                    info.Status = RecordingStatus.Transcribed;
                    info.Error = $"Couldn't extract tasks: {e.Message}";
                }
            }
            else
            {
                info.Status = RecordingStatus.Transcribed;
                info.StatusText = "Transcript ready";
            }
            Ready?.Invoke(info);
        }
        catch (OperationCanceledException)
        {
            info.Status = info.Transcript.Length > 0 ? RecordingStatus.Transcribed : RecordingStatus.Failed;
            info.Error = "Stopped before it finished. Click Retry.";
        }
        catch (Exception e)
        {
            info.Status = info.Transcript.Length > 0 ? RecordingStatus.Transcribed : RecordingStatus.Failed;
            info.Error = e.Message;
        }
        finally
        {
            info.Progress = 0;
            Save(info);
            Changed?.Invoke();
            _processing.Release();
        }
    }

    public RecordingInfo Find(string id) =>
        Recordings.FirstOrDefault(r => r.Id == id) ?? throw new BridgeException("That recording no longer exists.");

    public void MarkSent(string id)
    {
        var info = Find(id);
        info.Status = RecordingStatus.Sent;
        info.Error = null;
        Save(info);
        Changed?.Invoke();
    }

    public void Delete(string id)
    {
        var info = Find(id);
        if (info == Current) throw new BridgeException("Stop the recording first.");
        if (info.Status is RecordingStatus.Transcribing or RecordingStatus.Extracting) throw new BridgeException("Wait until it finishes processing.");
        Directory.Delete(Dir(info), recursive: true);
        Recordings.Remove(info);
        Changed?.Invoke();
    }

    public static string Dir(RecordingInfo info) => Path.Combine(Folder, info.Id);

    private static void DeleteAudio(RecordingInfo info)
    {
        foreach (var f in new[] { "mic.wav", "system.wav" })
        {
            var p = Path.Combine(Dir(info), f);
            if (File.Exists(p)) File.Delete(p);
        }
        info.HasAudio = false;
    }

    private static void Save(RecordingInfo info)
    {
        Directory.CreateDirectory(Dir(info));
        var path = Path.Combine(Dir(info), "meta.json");
        File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(info, Json));
        File.Move(path + ".tmp", path, overwrite: true);
    }

    private void Post(Action a) => _ui.Post(_ => a(), null);

    private void PostProgress()
    {
        if ((DateTime.UtcNow - _lastProgressPost).TotalMilliseconds < 400) return;
        _lastProgressPost = DateTime.UtcNow;
        Post(() => Changed?.Invoke());
    }

    public void Dispose()
    {
        _shutdown.Cancel();
        _recorder.Dispose();
    }
}
