using Microsoft.Win32;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace MeetingTasks;

/// <summary>
/// Notices when a meeting starts or ends by watching which apps are using the microphone, every 3 seconds.
/// Works for desktop meeting apps and for meetings in a browser.
/// </summary>
public sealed class MeetingDetector : IDisposable
{
    private const string MicKey = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone";
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 3000 };
    private int _missedPolls;
    private bool _polling;

    /// <summary>The meeting app using the microphone right now, or null.</summary>
    public string? ActiveApp { get; private set; }

    public event Action<string>? MeetingStarted;
    public event Action<string>? MeetingEnded;

    public MeetingDetector()
    {
        _timer.Tick += (_, _) => Poll();
    }

    public bool Enabled
    {
        get => _timer.Enabled;
        set
        {
            _timer.Enabled = value;
            if (!value) ActiveApp = null;
        }
    }

    private void Poll()
    {
        if (_polling) return;
        _polling = true;
        // Audio sessions are COM objects: read them off the UI thread, then raise the events back on it.
        Task.Run(FindMeetingApp).ContinueWith(t =>
        {
            _polling = false;
            Update(t.IsCompletedSuccessfully ? t.Result : null);
        }, TaskScheduler.FromCurrentSynchronizationContext());
    }

    private void Update(string? app)
    {
        if (app is not null)
        {
            _missedPolls = 0;
            if (ActiveApp is null)
            {
                ActiveApp = app;
                MeetingStarted?.Invoke(app);
            }
            return;
        }
        // Wait for a few quiet polls (~9 s) so a short mic toggle doesn't end the meeting.
        if (ActiveApp is not null && ++_missedPolls >= 3)
        {
            var ended = ActiveApp;
            ActiveApp = null;
            MeetingEnded?.Invoke(ended);
        }
    }

    /// <summary>The meeting app using the microphone right now, or null.</summary>
    public static string? FindMeetingApp() => FromAudioSessions() ?? FromPrivacyRegistry();

    /// <summary>
    /// Main check: the apps with an active capture session on any microphone, straight from the Windows audio engine.
    /// This works on every Windows build, including ones that no longer update the privacy registry below.
    /// </summary>
    private static string? FromAudioSessions()
    {
        try
        {
            using var devices = new MMDeviceEnumerator();
            foreach (var device in devices.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
            {
                using (device)
                {
                    var sessions = device.AudioSessionManager.Sessions;
                    for (var i = 0; i < sessions.Count; i++)
                    {
                        using var s = sessions[i];
                        if (s.IsSystemSoundsSession || s.State != AudioSessionState.AudioSessionStateActive) continue;
                        if (s.GetProcessID == (uint)Environment.ProcessId) continue; // our own recording
                        if (Recognize(ExePath(s)) is { } app) return app;
                    }
                }
            }
        }
        catch (Exception e) when (e is System.Runtime.InteropServices.COMException or InvalidCastException or UnauthorizedAccessException) { }
        return null;
    }

    /// <summary>The exe path inside a session id such as "{…}|\Device\…\ms-teams.exe%b{…}", or the process name.</summary>
    private static string ExePath(AudioSessionControl s)
    {
        var id = s.GetSessionIdentifier ?? "";
        var start = id.IndexOf('|');
        var end = id.IndexOf("%b", StringComparison.Ordinal);
        if (start >= 0 && end > start) return id[(start + 1)..end];
        try { return System.Diagnostics.Process.GetProcessById((int)s.GetProcessID).ProcessName + ".exe"; }
        catch (ArgumentException) { return ""; }
    }

    /// <summary>
    /// Backup check: Windows' microphone privacy log (CapabilityAccessManager, the data behind the taskbar mic icon).
    /// An app whose LastUsedTimeStop is 0 is using the mic right now.
    /// </summary>
    private static string? FromPrivacyRegistry()
    {
        try
        {
            using var root = Registry.CurrentUser.OpenSubKey(MicKey);
            if (root is null) return null;
            foreach (var name in AppsUsingMic(root))
            {
                if (Recognize(name) is { } app) return app;
            }
        }
        catch (Exception e) when (e is System.Security.SecurityException or UnauthorizedAccessException or IOException) { }
        return null;
    }

    private static IEnumerable<string> AppsUsingMic(RegistryKey root)
    {
        foreach (var sub in root.GetSubKeyNames())
        {
            if (sub == "NonPackaged")
            {
                using var np = root.OpenSubKey(sub);
                if (np is null) continue;
                foreach (var exe in np.GetSubKeyNames())
                    if (InUse(np, exe)) yield return exe;
            }
            else if (InUse(root, sub))
            {
                yield return sub;
            }
        }
    }

    private static bool InUse(RegistryKey parent, string name)
    {
        using var k = parent.OpenSubKey(name);
        if (k is null) return false;
        var start = k.GetValue("LastUsedTimeStart") as long? ?? 0;
        var stop = k.GetValue("LastUsedTimeStop") as long? ?? -1;
        return start > 0 && stop == 0;
    }

    /// <summary>Maps a registry entry (package name or exe path with # for \) to a meeting app name.</summary>
    internal static string? Recognize(string entry)
    {
        var e = entry.ToLowerInvariant();
        if (e.Contains("meetingtasks")) return null; // our own recording
        if (e.Contains("teams")) return "Microsoft Teams";
        if (e.Contains("zoom")) return "Zoom";
        if (e.Contains("slack")) return "Slack";
        if (e.Contains("webex") || e.Contains("ciscocollab")) return "Webex";
        if (e.Contains("discord")) return "Discord";
        if (e.Contains("skype")) return "Skype";
        if (e.Contains("whatsapp")) return "WhatsApp";
        if (e.Contains("gotomeeting") || e.Contains("#goto#")) return "GoTo Meeting";
        if (e.EndsWith("chrome.exe") || e.EndsWith("msedge.exe") || e.EndsWith("firefox.exe") ||
            e.EndsWith("brave.exe") || e.EndsWith("opera.exe") || e.EndsWith("vivaldi.exe") || e.Contains("arc.exe"))
            return "Browser meeting";
        return null;
    }

    public void Dispose() => _timer.Dispose();
}
