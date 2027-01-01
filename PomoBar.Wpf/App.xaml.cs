using System.Windows;

namespace PomoBar.Wpf;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        int port = 1314;
        if (e.Args.Length > 1 || (e.Args.Length == 1 &&
            (!int.TryParse(e.Args[0], out port) || port is < 1 or > 65535)))
        {
            MessageBox.Show("Use no arguments for port 1314, or supply one port from 1 to 65535.",
                "PomoBar — invalid port", MessageBoxButton.OK, MessageBoxImage.Information);
            Shutdown(1);
            return;
        }
        new MainWindow(port).Show();
    }
}
