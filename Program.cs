namespace MeetingTasks;

static class Program
{
    private const string MutexName = "MeetingTasks.SingleInstance";
    private const string ShowEventName = "MeetingTasks.ShowWindow";

    [STAThread]
    static void Main(string[] args)
    {
        // One copy only: a second launch just brings the running one to the front.
        using var mutex = new Mutex(true, MutexName, out bool first);
        if (!first)
        {
            try { EventWaitHandle.OpenExisting(ShowEventName).Set(); } catch (WaitHandleCannotBeOpenedException) { }
            return;
        }

        ApplicationConfiguration.Initialize();
        var store = new Store();
        store.Load();
        var startHidden = args.Contains("--background", StringComparer.OrdinalIgnoreCase);
        using var form = new AppForm(store, startHidden);

        using var showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        var listener = new Thread(() =>
        {
            while (showEvent.WaitOne())
            {
                if (form.IsDisposed) return;
                try { form.BeginInvoke(form.ShowFromTray); } catch (InvalidOperationException) { return; }
            }
        }) { IsBackground = true };
        listener.Start();

        Application.Run(form);
    }
}
