using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using PomoBar.Wpf;
using static PomoBar.Wpf.AppBarNative;

internal static class DockingChecks
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmGetWindowAttribute(nint window, uint attribute,
        out AppBarNative.Rect value, int size);
    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint window, uint message, nint wParam, nint lParam);
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsIconic(nint window);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(nint window, int index);

    internal static void Run(Action<bool, string> check, Action<int> pump)
    {
        check(Marshal.SizeOf<AppBarData>() == (IntPtr.Size == 8 ? 48 : 36), "native APPBARDATA layout");
        foreach (var (dpi, pixels) in new[] { (96u, 18), (120u, 23), (144u, 27), (192u, 36) })
            check(AppBarService.HeightPixels(dpi) == pixels, $"18 DIP height at {dpi} DPI");

        string lockName = @"Local\PomoBar.Checks." + Guid.NewGuid();
        using (var first = SingleInstance.TryAcquire(lockName))
        {
            check(first is not null, "first instance acquires lock");
            using var second = SingleInstance.TryAcquire(lockName);
            check(second is null, "duplicate instance refused");
        }
        using (var reopened = SingleInstance.TryAcquire(lockName))
            check(reopened is not null, "instance lock released on exit");

        var baseline = PrimaryMonitor();
        Console.WriteLine($"BASELINE monitor={baseline.Monitor} work={baseline.Work}");
        for (int attempt = 0; attempt < 3; attempt++)
        {
            var strip = new Window
            {
                Title = "PomoBar docking check", WindowStyle = WindowStyle.None,
                ResizeMode = ResizeMode.NoResize, Width = 600, Height = 18,
                Left = 0, Top = 0, ShowInTaskbar = false, ShowActivated = false
            };
            AppBarService? service = null;
            Window? maximized = null;
            Exception? error = null;
            try
            {
                strip.Show();
                service = new AppBarService(strip, failure => error = failure);
                service.Start();
                pump(500);
                check(error is null && service.IsRegistered, "registered docking attempt " + attempt);
                var reserved = service.ReservedBounds!.Value;
                var work = PrimaryMonitor().Work;
                var handle = new WindowInteropHelper(strip).Handle;
                Console.WriteLine($"DOCKED rect={reserved} work={work} dpi={GetDpiForWindow(handle)}");
                check(GetWindowRect(handle, out var actual) && actual.Equals(reserved), "window matches approved native rectangle");
                check(reserved.Height == AppBarService.HeightPixels(GetDpiForWindow(handle)), "actual strip height matches DPI");
                check(reserved.Left == baseline.Work.Left && reserved.Right == baseline.Work.Right,
                    "strip spans available primary width");
                check(reserved.Bottom == baseline.Work.Bottom, "strip directly above original taskbar work edge");
                check(work.Bottom == reserved.Top && work.Bottom < baseline.Work.Bottom,
                    "Windows actually reduces usable desktop area");
                if (attempt == 0)
                {
                    maximized = new Window { Title = "PomoBar maximization check", Width = 400, Height = 300 };
                    maximized.Show();
                    maximized.WindowState = WindowState.Maximized;
                    pump(400);
                    int result = DwmGetWindowAttribute(new WindowInteropHelper(maximized).Handle, 9,
                        out var visible, Marshal.SizeOf<AppBarNative.Rect>());
                    check(result == 0 && visible.Bottom <= reserved.Top,
                        "real maximized window stops above strip");
                    // Repeated notifications must not reserve additional strips or drift upward.
                    for (int i = 0; i < 5; i++) { service.Start(); pump(30); }
                    check(PrimaryMonitor().Work.Equals(work), "repeated layout negotiation does not accumulate space");
                    uint notification = RegisterWindowMessage("PomoBar.AppBar.Callback.v1");
                    for (int i = 0; i < 10; i++) SendMessage(handle, notification, 1, 0);
                    pump(200);
                    check(PrimaryMonitor().Work.Equals(work), "queued AppBar notifications do not drift");
                    SendMessage(handle, 0x0112, 0xF020, 0); // SC_MINIMIZE on our own test strip
                    pump(100);
                    check(!IsIconic(handle) && PrimaryMonitor().Work.Equals(work),
                        "minimize command cannot leave an invisible reservation");
                    SendMessage(handle, notification, 2, 1); // Simulate fullscreen opening notification.
                    pump(50);
                    check((GetWindowLong(handle, -20) & 8) == 0, "fullscreen notification removes topmost stacking");
                    SendMessage(handle, notification, 2, 0);
                    pump(50);
                    check((GetWindowLong(handle, -20) & 8) != 0, "fullscreen close notification restores stacking");
                    maximized.Close(); maximized = null;
                }
            }
            finally
            {
                maximized?.Close();
                if (attempt == 2)
                {
                    strip.Close(); // Exercise WM_DESTROY fallback without explicitly disposing first.
                    pump(100);
                    check(service is null || !service.IsRegistered, "destroying window unregisters reservation");
                }
                service?.Dispose();
                service?.Dispose(); // Cleanup must be safe to call twice.
                strip.Close();
                pump(400);
            }
            check(PrimaryMonitor().Work.Equals(baseline.Work), "desktop area restored after exit " + attempt);
        }

        // Verify the production window's SourceInitialized registration, not only the service.
        var production = new MainWindow(65534);
        try
        {
            production.Show();
            pump(400);
            var handle = new WindowInteropHelper(production).Handle;
            check(GetWindowRect(handle, out var bounds) &&
                bounds.Bottom == baseline.Work.Bottom && bounds.Top == PrimaryMonitor().Work.Bottom,
                "production window uses the approved reserved strip");
            check(bounds.Height == AppBarService.HeightPixels(GetDpiForWindow(handle)),
                "production window has correct native height");
        }
        finally
        {
            production.Close();
            var wait = System.Diagnostics.Stopwatch.StartNew();
            while (production.IsVisible && wait.Elapsed < TimeSpan.FromSeconds(7)) pump(30);
        }
        check(!production.IsVisible, "production window closes during pending connection");
        check(PrimaryMonitor().Work.Equals(baseline.Work), "production close restores original work area");
    }
}
