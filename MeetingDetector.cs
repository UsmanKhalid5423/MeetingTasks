using Microsoft.Win32;

namespace MeetingTasks;

/// <summary>
/// Notices when a meeting starts or ends by watching which apps use the microphone. Windows records this in
/// CapabilityAccessManager (the same data behind the microphone icon in the taskbar): an app whose
/// LastUsedTimeStop is 0 is using the mic right now. Works for desktop apps and for meetings in a browser.
/// </summary>
public sealed class MeetingDetector : IDisposable
{
    private const string MicKey = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone";
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 3000 };
    private int _missedPolls;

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
        var app = FindMeetingApp();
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
        // Wait for two quiet polls (~6 s) so a muted mic toggle doesn't end the meeting.
        if (ActiveApp is not null && ++_missedPolls >= 2)
        {
            var ended = ActiveApp;
            ActiveApp = null;
            MeetingEnded?.Invoke(ended);
        }
    }

    public static string? FindMeetingApp()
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
