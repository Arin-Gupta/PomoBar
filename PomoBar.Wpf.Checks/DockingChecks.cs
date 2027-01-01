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
                    maximized.Close(); maximized = null;
                }
            }
            finally
            {
                maximized?.Close();
                service?.Dispose();
                service?.Dispose(); // Cleanup must be safe to call twice.
                strip.Close();
                pump(400);
            }
            check(PrimaryMonitor().Work.Equals(baseline.Work), "desktop area restored after exit " + attempt);
        }
    }
}
