using System.Windows;

namespace PomoBar.Wpf;

public partial class App : Application
{
    private SingleInstance? instance;
    private DesktopHost? host;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        instance = SingleInstance.TryAcquire();
        if (instance is null) { Shutdown(); return; }
        var store = new SettingsStore();
        var loaded = store.Load();
        var settings = loaded.Settings;
        int port = settings.Port;
        if (e.Args.Length > 1 || (e.Args.Length == 1 &&
            (!int.TryParse(e.Args[0], out port) || port is < 1 or > 65535)))
        {
            MessageBox.Show("Use no arguments for the saved port, or supply one port from 1 to 65535.", "PomoBar");
            Shutdown(1); return;
        }
        try
        {
            host = new DesktopHost(store, settings with { Port = port }); host.Start();
            if (loaded.Warning is not null) MessageBox.Show(loaded.Warning, "PomoBar settings");
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "PomoBar — cannot start", MessageBoxButton.OK, MessageBoxImage.Warning);
            _ = StopAfterFailureAsync();
        }
    }
    private async Task StopAfterFailureAsync()
    {
        if (host is not null) await host.DisposeAsync();
        Shutdown(1);
    }
    protected override void OnExit(ExitEventArgs e)
    {
        instance?.Dispose(); base.OnExit(e);
    }
}
