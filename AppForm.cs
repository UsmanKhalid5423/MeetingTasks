using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

namespace MeetingTasks;

/// <summary>
/// The window and the background app: hosts the web UI (wwwroot) in WebView2, lives in the system tray,
/// records meetings (Ctrl+Alt+R or when a meeting is detected) and keeps running when the window is closed.
/// </summary>
public sealed class AppForm : Form
{
    private const string Host = "app.meetingtasks";
    private const int HotkeyId = 0xB001;
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    private readonly Store _store;
    private readonly WebView2 _web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.FromArgb(245, 246, 250) };
    private readonly NotifyIcon _tray = new();
    private readonly ToolStripMenuItem _recordMenu = new("Start recording\tCtrl+Alt+R");
    private readonly System.Windows.Forms.Timer _levels = new() { Interval = 200 };
    private readonly Icon _appIcon = MakeIcon(recording: false);
    private readonly Icon _recIcon = MakeIcon(recording: true);
    private Bridge? _bridge;
    private RecordingService? _recordings;
    private MeetingDetector? _detector;
    private bool _allowShow;
    private bool _quitting;
    private Action? _balloonAction;

    public AppForm(Store store, bool startHidden)
    {
        _store = store;
        _allowShow = !startHidden;
        Text = "Meeting Tasks";
        Icon = _appIcon;
        Size = new Size(1320, 860);
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 246, 250);
        Controls.Add(_web);

        BuildTray();
        FormClosing += OnClosing;
        _levels.Tick += (_, _) => _bridge?.PushRecorder();
    }

    // Lets the app start hidden in the tray (with --background) while still creating its window and web view.
    protected override void SetVisibleCore(bool value)
    {
        if (!_allowShow)
        {
            value = false;
            if (!IsHandleCreated) CreateHandle();
        }
        base.SetVisibleCore(value);
    }

    protected override async void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RegisterHotKey(Handle, HotkeyId, 0x0002 | 0x0001 | 0x4000 /* Ctrl+Alt, no repeat */, (uint)Keys.R);
        if (_recordings is not null) return;

        _recordings = new RecordingService(_store);
        _detector = new MeetingDetector();
        _bridge = new Bridge(_store, this, _web, _recordings, () => _detector.ActiveApp);
        _recordings.Changed += OnRecordingsChanged;
        _recordings.Ready += OnRecordingReady;
        _detector.MeetingStarted += OnMeetingStarted;
        _detector.MeetingEnded += OnMeetingEnded;
        _detector.Enabled = _store.Settings.DetectMeetings;
        _store.Changed += () => _bridge.PushState();
        _store.SettingsChanged += OnSettingsChanged;
        ApplyStartWithWindows();
        await InitWebAsync();
    }

    private async Task InitWebAsync()
    {
        try
        {
            var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(Store.Folder, "WebView2"));
            await _web.EnsureCoreWebView2Async(env);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            MessageBox.Show(this,
                "Meeting Tasks needs the Microsoft Edge WebView2 Runtime, which is missing on this PC.\n\n" +
                "Install it from https://developer.microsoft.com/microsoft-edge/webview2 and start the app again.",
                "Meeting Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Quit();
            return;
        }

        var core = _web.CoreWebView2;
        core.Settings.IsStatusBarEnabled = false;
        core.Settings.IsZoomControlEnabled = false;
#if !DEBUG
        core.Settings.AreDevToolsEnabled = false;
#endif
        core.SetVirtualHostNameToFolderMapping(Host, Path.Combine(AppContext.BaseDirectory, "wwwroot"),
            CoreWebView2HostResourceAccessKind.Deny);
        core.WebMessageReceived += _bridge!.OnMessage;
        core.NavigationStarting += (_, e) =>
        {
            if (e.Uri.StartsWith($"https://{Host}/", StringComparison.OrdinalIgnoreCase)) return;
            e.Cancel = true;
            OpenExternal(e.Uri);
        };
        core.NewWindowRequested += (_, e) =>
        {
            e.Handled = true;
            OpenExternal(e.Uri);
        };
        _web.Source = new Uri($"https://{Host}/index.html");
    }

    // ───────────────────────────── Recording ─────────────────────────────

    public async Task ToggleRecordingAsync()
    {
        if (_recordings is null) return;
        if (_recordings.IsRecording) await StopRecordingAsync();
        else StartRecording(_detector?.ActiveApp ?? "Meeting");
    }

    public void StartRecording(string app)
    {
        if (_recordings is null || _recordings.IsRecording) return;
        try
        {
            _recordings.Start(app);
        }
        catch (Exception e)
        {
            Balloon("Couldn't start recording", e.Message, ToolTipIcon.Error);
            return;
        }
        _levels.Start();
        UpdateTray();
        Balloon("Recording started", $"Recording {app}. Let everyone know they're being recorded. Press Ctrl+Alt+R to stop.");
    }

    public async Task StopRecordingAsync()
    {
        if (_recordings is null || !_recordings.IsRecording) return;
        _levels.Stop();
        await _recordings.StopAsync();
        UpdateTray();
        Balloon("Recording saved", "Transcribing on this PC. You'll get a notification when the tasks are ready.");
    }

    private void OnMeetingStarted(string app)
    {
        _bridge?.PushState();
        if (_recordings is null || _recordings.IsRecording) return;
        if (_store.Settings.AutoRecord)
        {
            StartRecording(app);
            return;
        }
        Balloon($"{app} meeting detected", "Click here to record it and turn it into tasks.", ToolTipIcon.Info,
            () => StartRecording(app));
    }

    private async void OnMeetingEnded(string app)
    {
        _bridge?.PushState();
        if (_recordings?.Current is { } current && _store.Settings.AutoStop && current.App == app)
            await StopRecordingAsync();
    }

    private void OnRecordingsChanged()
    {
        UpdateTray();
        _bridge?.PushState();
    }

    private void OnRecordingReady(RecordingInfo info)
    {
        var title = info.Status == RecordingStatus.Ready
            ? $"{info.Extraction?.Tasks.Count ?? 0} task(s) found in your {info.App} meeting"
            : $"Transcript ready: {info.App} meeting";
        var body = info.Error ?? "Click to review them before they're sent anywhere.";
        Balloon(title, body, info.Error is null ? ToolTipIcon.Info : ToolTipIcon.Warning, () =>
        {
            ShowFromTray();
            _bridge?.Post(new { @event = "review", id = info.Id });
        });
    }

    // ───────────────────────────── Tray ─────────────────────────────

    private void BuildTray()
    {
        var menu = new ContextMenuStrip();
        var open = new ToolStripMenuItem("Open Meeting Tasks", null, (_, _) => ShowFromTray()) { Font = new Font(SystemFonts.MenuFont!, FontStyle.Bold) };
        _recordMenu.Click += async (_, _) => await ToggleRecordingAsync();
        menu.Items.AddRange([open, _recordMenu, new ToolStripSeparator(), new ToolStripMenuItem("Quit", null, (_, _) => Quit())]);
        _tray.ContextMenuStrip = menu;
        _tray.Icon = _appIcon;
        _tray.Text = "Meeting Tasks";
        _tray.Visible = true;
        _tray.DoubleClick += (_, _) => ShowFromTray();
        _tray.BalloonTipClicked += (_, _) =>
        {
            var action = _balloonAction;
            _balloonAction = null;
            action?.Invoke();
        };
    }

    private void UpdateTray()
    {
        var recording = _recordings?.IsRecording == true;
        _tray.Icon = recording ? _recIcon : _appIcon;
        Icon = recording ? _recIcon : _appIcon;
        _recordMenu.Text = recording ? "Stop recording\tCtrl+Alt+R" : "Start recording\tCtrl+Alt+R";
        var busy = _recordings?.Recordings.FirstOrDefault(r => r.Status is RecordingStatus.Transcribing or RecordingStatus.Extracting);
        _tray.Text = recording ? $"Meeting Tasks: recording {_recordings!.Current?.App}"
            : busy is not null ? "Meeting Tasks: processing a recording…"
            : "Meeting Tasks";
    }

    private void Balloon(string title, string text, ToolTipIcon icon = ToolTipIcon.Info, Action? onClick = null)
    {
        _balloonAction = onClick;
        _tray.ShowBalloonTip(8000, title, text, icon);
    }

    public void ShowFromTray()
    {
        _allowShow = true;
        Show();
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        Activate();
        BringToFront();
    }

    // ───────────────────────────── Lifecycle ─────────────────────────────

    private void OnClosing(object? sender, FormClosingEventArgs e)
    {
        bool windowsShuttingDown = e.CloseReason is CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing;
        if (!_quitting && !windowsShuttingDown && _store.Settings.RunInBackground)
        {
            e.Cancel = true;
            Hide();
            if (!_store.Settings.TrayHintShown)
            {
                _store.Settings.TrayHintShown = true;
                _store.SaveSettings();
                Balloon("Meeting Tasks is still running", "It keeps listening for meetings in the tray. Right-click the icon to quit.");
            }
            return;
        }

        if (!windowsShuttingDown && _recordings?.IsRecording == true)
        {
            var answer = MessageBox.Show(this, "A meeting is being recorded. Stop and save it before quitting?\n\n" +
                    "It will be transcribed the next time you open the app (click Retry).",
                "Recording in progress", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) { e.Cancel = true; _quitting = false; return; }
            _recordings.Recorder.StopAsync().GetAwaiter().GetResult();
        }

        if (!windowsShuttingDown && _store.RunningTask is { } t)
        {
            var answer = MessageBox.Show(this,
                $"The timer for \"{t.Title}\" is still running.\n\nYes: stop it now.\nNo: keep it running while the app is closed.",
                "Timer running", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) { e.Cancel = true; _quitting = false; return; }
            if (answer == DialogResult.Yes) _store.StopTimer(t);
        }

        _tray.Visible = false;
        _recordings?.Dispose();
        _detector?.Dispose();
    }

    public void Quit()
    {
        _quitting = true;
        Close();
        if (_quitting) Application.Exit();
    }

    private void OnSettingsChanged()
    {
        if (_detector is not null) _detector.Enabled = _store.Settings.DetectMeetings;
        ApplyStartWithWindows();
    }

    private void ApplyStartWithWindows()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
        if (key is null) return;
        if (_store.Settings.StartWithWindows)
            key.SetValue("MeetingTasks", $"\"{Environment.ProcessPath}\" --background");
        else if (key.GetValue("MeetingTasks") is not null)
            key.DeleteValue("MeetingTasks");
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312 /* WM_HOTKEY */ && m.WParam == HotkeyId) _ = ToggleRecordingAsync();
        base.WndProc(ref m);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnregisterHotKey(Handle, HotkeyId);
        base.OnHandleDestroyed(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tray.Dispose();
            _levels.Dispose();
            _appIcon.Dispose();
            _recIcon.Dispose();
        }
        base.Dispose(disposing);
    }

    private static void OpenExternal(string uri)
    {
        if (uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || uri.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
    }

    /// <summary>Draws the tray icon: a purple tile with a check mark, plus a red dot while recording.</summary>
    private static Icon MakeIcon(bool recording)
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = new GraphicsPath();
            const int r = 9;
            path.AddArc(1, 1, r * 2, r * 2, 180, 90);
            path.AddArc(31 - r * 2, 1, r * 2, r * 2, 270, 90);
            path.AddArc(31 - r * 2, 31 - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(1, 31 - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            using var fill = new LinearGradientBrush(new Rectangle(0, 0, 32, 32), Color.FromArgb(109, 109, 250), Color.FromArgb(155, 92, 246), 45f);
            g.FillPath(fill, path);
            using var pen = new Pen(Color.White, 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(pen, [new PointF(9, 16.5f), new PointF(14, 21.5f), new PointF(23.5f, 11)]);
            if (recording)
            {
                g.FillEllipse(Brushes.White, 17, 17, 15, 15);
                using var red = new SolidBrush(Color.FromArgb(230, 40, 40));
                g.FillEllipse(red, 19, 19, 11, 11);
            }
        }
        var handle = bmp.GetHicon();
        using var temp = Icon.FromHandle(handle);
        var icon = (Icon)temp.Clone();
        DestroyIcon(handle);
        return icon;
    }

    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint vk);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr handle);
}
