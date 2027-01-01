using System.Windows;

namespace PomoBar.Wpf;

public partial class App : Application
{
    private SingleInstance? instance;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        instance = SingleInstance.TryAcquire();
        if (instance is null) { Shutdown(); return; }
        int port = 1314;
        if (e.Args.Length > 1 || (e.Args.Length == 1 &&
            (!int.TryParse(e.Args[0], out port) || port is < 1 or > 65535)))
        {
            MessageBox.Show("Use no arguments for port 1314, or supply one port from 1 to 65535.",
                "PomoBar — invalid port", MessageBoxButton.OK, MessageBoxImage.Information);
            Shutdown(1);
            return;
        }
        MainWindow? window = null;
        try { window = new MainWindow(port); window.Show(); }
        catch (Exception error)
        {
            window?.Close();
            MessageBox.Show(error.Message, "PomoBar — cannot dock", MessageBoxButton.OK, MessageBoxImage.Warning);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        instance?.Dispose();
        base.OnExit(e);
    }
}
