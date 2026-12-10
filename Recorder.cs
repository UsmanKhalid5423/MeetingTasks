using NAudio.CoreAudioApi;
using NAudio.Wave;

// NAudio 3 marks these WASAPI classes obsolete in favour of its new builder API; they still work and are the
// ones this recorder was tested with.
#pragma warning disable CS0618

namespace MeetingTasks;

/// <summary>
/// Records a meeting from any app (desktop or browser) as two tracks:
/// mic.wav (your microphone) and system.wav (what your computer plays: everyone else).
/// </summary>
public sealed class Recorder : IDisposable
{
    private WasapiLoopbackCapture? _loop;
    private WasapiCapture? _mic;
    private WaveFileWriter? _loopWriter, _micWriter;
    private WasapiOut? _silence;
    private TaskCompletionSource? _loopStopped, _micStopped;
    private readonly object _lock = new();

    public bool IsRecording { get; private set; }
    public bool HasMicrophone { get; private set; }
    public DateTime StartedAt { get; private set; }

    /// <summary>Recent peak levels, 0..1, for the level meters.</summary>
    public float MicLevel { get; private set; }
    public float SystemLevel { get; private set; }

    public void Start(string folder)
    {
        if (IsRecording) return;
        Directory.CreateDirectory(folder);

        // Loopback capture only receives data while something is playing. Playing silence keeps the
        // system track continuous, so it stays in time with the microphone track.
        try
        {
            _silence = new WasapiOut(AudioClientShareMode.Shared, 200);
            _silence.Init(new SilenceProvider(WaveFormat.CreateIeeeFloatWaveFormat(48000, 2)));
            _silence.Play();
        }
        catch (Exception)
        {
            _silence?.Dispose();
            _silence = null; // not fatal: the system track may just have gaps
        }

        _loop = new WasapiLoopbackCapture();
        _loopWriter = new WaveFileWriter(Path.Combine(folder, "system.wav"), _loop.WaveFormat);
        _loopStopped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _loop.DataAvailable += (_, e) =>
        {
            lock (_lock) _loopWriter?.Write(e.Buffer, 0, e.BytesRecorded);
            SystemLevel = Peak(e.Buffer, e.BytesRecorded, _loop.WaveFormat);
        };
        _loop.RecordingStopped += (_, _) => _loopStopped.TrySetResult();

        try
        {
            _mic = new WasapiCapture();
            _micWriter = new WaveFileWriter(Path.Combine(folder, "mic.wav"), _mic.WaveFormat);
            _micStopped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _mic.DataAvailable += (_, e) =>
            {
                lock (_lock) _micWriter?.Write(e.Buffer, 0, e.BytesRecorded);
                MicLevel = Peak(e.Buffer, e.BytesRecorded, _mic.WaveFormat);
            };
            _mic.RecordingStopped += (_, _) => _micStopped.TrySetResult();
            HasMicrophone = true;
        }
        catch (Exception)
        {
            // No microphone: still record everyone else.
            _mic?.Dispose();
            _mic = null;
            HasMicrophone = false;
        }

        StartedAt = DateTime.Now;
        _loop.StartRecording();
        _mic?.StartRecording();
        IsRecording = true;
    }

    public async Task StopAsync()
    {
        if (!IsRecording) return;
        IsRecording = false;
        _loop?.StopRecording();
        _mic?.StopRecording();
        var waits = new List<Task>();
        if (_loopStopped is not null) waits.Add(_loopStopped.Task);
        if (_micStopped is not null) waits.Add(_micStopped.Task);
        await Task.WhenAny(Task.WhenAll(waits), Task.Delay(3000));
        Cleanup();
        MicLevel = SystemLevel = 0;
    }

    private void Cleanup()
    {
        lock (_lock)
        {
            _loopWriter?.Dispose();
            _micWriter?.Dispose();
            _loopWriter = _micWriter = null;
        }
        _loop?.Dispose();
        _mic?.Dispose();
        _silence?.Stop();
        _silence?.Dispose();
        _loop = null;
        _mic = null;
        _silence = null;
    }

    private static float Peak(byte[] buffer, int bytes, WaveFormat format)
    {
        float max = 0;
        if (format.Encoding == WaveFormatEncoding.IeeeFloat ||
            (format.Encoding == WaveFormatEncoding.Extensible && format.BitsPerSample == 32))
        {
            for (int i = 0; i + 4 <= bytes; i += 4) max = Math.Max(max, Math.Abs(BitConverter.ToSingle(buffer, i)));
        }
        else if (format.BitsPerSample == 16)
        {
            for (int i = 0; i + 2 <= bytes; i += 2) max = Math.Max(max, Math.Abs(BitConverter.ToInt16(buffer, i) / 32768f));
        }
        return Math.Min(1f, max);
    }

    public void Dispose() => Cleanup();
}
