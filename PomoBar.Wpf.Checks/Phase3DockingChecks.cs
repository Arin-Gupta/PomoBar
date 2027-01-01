using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using PomoBar.Wpf;
using static PomoBar.Wpf.AppBarNative;

internal static class Phase3DockingChecks
{
    private static MonitorInfo Info(string device)
    {
        var rect = DisplayCatalog.Bounds(device);
        var monitor = MonitorFromPoint(new AppBarNative.Point { X = rect.Left + rect.Width / 2, Y = rect.Top + rect.Height / 2 }, 1);
        var info = new MonitorInfo { Size = (uint)Marshal.SizeOf<MonitorInfo>() };
        if (!GetMonitorInfo(monitor, ref info)) throw new InvalidOperationException("Cannot inspect display.");
        return info;
    }

    internal static void Run(Action<bool, string> check, Action<int> pump)
    {
        var devices = DisplayCatalog.Select(new AppSettings { Displays = DisplayMode.Both });
        Console.WriteLine("Physical displays tested: " + string.Join(", ", devices));
        foreach (var (edge, height) in new[] { (DockEdge.Bottom, 18), (DockEdge.Top, 32), (DockEdge.Bottom, 5) })
        {
            var before = devices.ToDictionary(d => d, d => Info(d).Work);
            var bars = new List<MainWindow>();
            var model = new TimerViewModel();
            var settings = new AppSettings { Edge = edge, Height = height, FollowPomotroid = false };
            model.Configure(settings);
            try
            {
                foreach (var device in devices)
                {
                    var bar = new MainWindow(sharedTimer: model, settings: settings, device: device);
                    bars.Add(bar); bar.Show();
                }
                pump(600);
                for (int i = 0; i < devices.Length; i++)
                {
                    string device = devices[i];
                    var handle = new WindowInteropHelper(bars[i]).Handle;
                    GetWindowRect(handle, out var rect);
                    var work = Info(device).Work;
                    Console.WriteLine($"{device} {edge}/{height}: baseline={before[device]}, window={rect}, reserved={bars[i].DockBounds}, work={work}, dpi={GetDpiForWindow(handle)}");
                    check(rect.Height == (int)Math.Round(height * GetDpiForWindow(handle) / 96.0, MidpointRounding.AwayFromZero),
                        $"{device}: {height} DIP native height");
                    check(edge == DockEdge.Bottom ? rect.Bottom == before[device].Bottom && rect.Top == work.Bottom
                        : rect.Top == before[device].Top && rect.Bottom == work.Top, $"{device}: {edge} reserves correct work edge");
                    check(ReferenceEquals(bars[i].Timer, model), "display shares the single timer view model");
                }
            }
            finally
            {
                foreach (var bar in bars) bar.Close();
                pump(300);
            }
            foreach (var device in devices)
                check(Info(device).Work.Equals(before[device]), device + ": changed layout releases all space");
        }

        var original = devices.ToDictionary(d => d, d => Info(d).Work);
        bool running = false;
        var options = new AppSettings { Displays = DisplayMode.Both, FollowPomotroid = true, Port = 1 };
        var store = new SettingsStore(System.IO.Path.GetFullPath("artifacts/unused-host-settings.json"));
        var host = new DesktopHost(store, options, () => running);
        bool Restored() => devices.All(d => Info(d).Work.Equals(original[d]));
        bool Reserved() => devices.All(d => Info(d).Work.Bottom < original[d].Bottom);
        void Until(Func<bool> condition, string name)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            while (!condition() && watch.Elapsed < TimeSpan.FromSeconds(8)) pump(40);
            check(condition(), name);
        }
        try
        {
            host.Start(); pump(100); check(Restored(), "following host starts without bars while engine absent");
            running = true; Until(Reserved, "simulated engine launch reserves selected displays");
            host.ToggleVisibility(); Until(Restored, "tray hide releases every selected display");
            host.ToggleVisibility(); Until(Reserved, "tray show restores every selected display");
            running = false; Until(Restored, "simulated engine exit releases every display");
            running = true; Until(Reserved, "resident host detects next engine launch");
        }
        finally
        {
            var task = host.DisposeAsync().AsTask();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            while (!task.IsCompleted && watch.Elapsed < TimeSpan.FromSeconds(8)) pump(40);
            if (!task.IsCompleted) throw new TimeoutException("Host did not exit.");
            task.GetAwaiter().GetResult();
        }
        check(Restored(), "whole-host exit releases every reservation");
    }
}
