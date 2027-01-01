using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace PomoBar.Wpf;

// One application lifetime, one timer connection, and any selected display windows.
internal sealed class DesktopHost : IAsyncDisposable
{
    private readonly SettingsStore store;
    private readonly Func<bool> processRunning;
    private readonly Forms.NotifyIcon tray;
    private readonly Forms.ToolStripMenuItem status = new("Connecting") { Enabled = false };
    private readonly DispatcherTimer watch = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly List<MainWindow> bars = new();
    private readonly SemaphoreSlim changes = new(1, 1);
    private CancellationTokenSource readStop = new();
    private Task reading = Task.CompletedTask;
    private Task? disposal;
    private SettingsWindow? editor;
    private string? layoutKey;
    private bool userHidden, stopping, busy;
    internal AppSettings Settings { get; private set; }
    internal TimerViewModel Timer { get; } = new();

    internal DesktopHost(SettingsStore store, AppSettings settings, Func<bool>? processProbe = null)
    {
        this.store = store;
        processRunning = processProbe ?? PomotroidRunning;
        Settings = settings;
        Timer.Configure(settings);
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Show / hide PomoBar", null, (_, _) => ToggleVisibility());
        menu.Items.Add(status);
        menu.Items.Add("Settings…", null, (_, _) => OpenSettings());
        menu.Items.Add("Reconnect to Pomotroid", null, async (_, _) =>
        {
            try { await ReconnectAsync(); } catch (Exception error) { Report(error); }
        });
        menu.Items.Add("Exit", null, async (_, _) => await ExitAsync());
        tray = new Forms.NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Information, Text = "PomoBar", ContextMenuStrip = menu, Visible = true
        };
        tray.DoubleClick += (_, _) => OpenSettings();
        watch.Tick += (_, _) => Refresh();
        Timer.PropertyChanged += (_, _) => Refresh();
    }

    internal void Start() { reading = ReadAsync(readStop.Token); watch.Start(); Refresh(); }
    internal void ToggleVisibility() { userHidden = !userHidden; Refresh(); }

    internal static bool PomotroidRunning()
    {
        using var current = Process.GetCurrentProcess();
        int session = current.SessionId;
        bool found = false;
        foreach (var process in Process.GetProcessesByName("pomotroid"))
        {
            using (process)
                try { found |= process.SessionId == session && !process.HasExited; }
                catch (Exception error) when (error is InvalidOperationException or System.ComponentModel.Win32Exception)
                { } // Process exited or cannot be inspected in this user's session.
        }
        return found;
    }

    internal static bool ShouldShow(AppSettings settings, bool hidden, bool running, bool connected) =>
        !hidden && (!settings.FollowPomotroid || running) && (!settings.HideWhenDisconnected || connected);

    private async Task ReadAsync(CancellationToken token)
    {
        try
        {
            await new PomotroidMonitor(Settings.Port).RunAsync(
                state => Application.Current.Dispatcher.Invoke(() => { if (!stopping) Timer.Apply(state); }),
                reason => Application.Current.Dispatcher.Invoke(() => { if (!stopping) Timer.SetUnavailable(reason); }), token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { if (!stopping) Timer.SetUnavailable(error.Message); }
    }

    private void CloseBars()
    {
        foreach (var bar in bars) bar.CloseStrip(); // Releases reservations synchronously before network cleanup.
        bars.Clear();
    }

    private void Refresh()
    {
        if (stopping || busy) return;
        status.Text = Timer.Connection;
        tray.Text = "PomoBar — " + Timer.Connection;
        try
        {
            bool visible = ShouldShow(Settings, userHidden, !Settings.FollowPomotroid || processRunning(), Timer.IsConnected);
            string key = visible ? DisplayCatalog.Signature(Settings) : "hidden";
            if (key == layoutKey) return;
            layoutKey = key;
            CloseBars();
            if (!visible) return;
            foreach (string device in DisplayCatalog.Select(Settings))
            {
                var bar = new MainWindow(Settings.Port, sharedTimer: Timer, settings: Settings, device: device,
                    exit: () => _ = ExitAsync());
                bar.SettingsRequested += OpenSettings;
                bars.Add(bar);
                bar.Show();
            }
        }
        catch (Exception error) { CloseBars(); Report(error); }
    }

    private void Report(Exception error) => MessageBox.Show(error.Message, "PomoBar", MessageBoxButton.OK, MessageBoxImage.Warning);

    internal void OpenSettings()
    {
        if (editor is not null) { editor.Activate(); return; }
        editor = new SettingsWindow(Settings, ApplyAsync);
        editor.Closed += (_, _) => editor = null;
        editor.Show();
    }

    internal async Task ApplyAsync(AppSettings candidate)
    {
        candidate.Validate();
        await changes.WaitAsync();
        var old = Settings;
        bool startupChanged = old.LaunchAtStartup != candidate.LaunchAtStartup;
        try
        {
            if (stopping) throw new InvalidOperationException("PomoBar is exiting.");
            busy = true;
            CloseBars();
            Settings = candidate;
            Timer.Configure(candidate);
            // Verify new layout before saving. Placement failures roll back the previous layout.
            busy = false; layoutKey = null;
            RefreshOrThrow();
            busy = true;
            if (startupChanged) StartupRegistration.Set(candidate.LaunchAtStartup);
            try { store.Save(candidate); }
            catch { if (startupChanged) StartupRegistration.Set(old.LaunchAtStartup); throw; }
            if (old.Port != candidate.Port) await RestartReaderAsync();
        }
        catch
        {
            Settings = old; Timer.Configure(old); CloseBars(); layoutKey = null;
            throw;
        }
        finally { busy = false; Refresh(); changes.Release(); }
    }

    private void RefreshOrThrow()
    {
        // Create directly so a placement failure is propagated to the settings transaction.
        if (!ShouldShow(Settings, userHidden, !Settings.FollowPomotroid || processRunning(), Timer.IsConnected))
        { layoutKey = "hidden"; return; }
        layoutKey = DisplayCatalog.Signature(Settings);
        foreach (string device in DisplayCatalog.Select(Settings))
        {
            var bar = new MainWindow(Settings.Port, sharedTimer: Timer, settings: Settings, device: device,
                exit: () => _ = ExitAsync());
            bar.SettingsRequested += OpenSettings; bars.Add(bar); bar.Show();
        }
    }

    private async Task RestartReaderAsync()
    {
        readStop.Cancel(); await reading; readStop.Dispose();
        if (stopping) return;
        readStop = new CancellationTokenSource();
        Timer.SetUnavailable("Reconnecting to Pomotroid…");
        reading = ReadAsync(readStop.Token);
    }

    internal async Task ReconnectAsync()
    {
        await changes.WaitAsync();
        try { if (!stopping) await RestartReaderAsync(); }
        finally { changes.Release(); }
    }

    private async Task ExitAsync() { await DisposeAsync(); Application.Current.Shutdown(); }

    public ValueTask DisposeAsync() => new(disposal ??= DisposeCoreAsync());

    private async Task DisposeCoreAsync()
    {
        if (stopping) return;
        stopping = true; watch.Stop(); tray.Visible = false; tray.ContextMenuStrip?.Dispose(); tray.Dispose();
        editor?.Close(); CloseBars(); readStop.Cancel();
        await changes.WaitAsync();
        try { await reading; readStop.Dispose(); }
        finally { changes.Release(); }
    }
}
