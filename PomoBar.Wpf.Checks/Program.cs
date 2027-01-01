using System.Diagnostics;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PomoBar.Wpf;

internal static class Program
{
    private static int passed;

    [STAThread] // WPF controls must live on a Windows UI thread.
    public static int Main(string[] args)
    {
        try
        {
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            if (args.Contains("--protocol"))
            {
                Task.Run(() => ProtocolChecks.RunAsync(Check)).GetAwaiter().GetResult();
                app.Shutdown();
                Console.WriteLine($"ALL {passed} PROTOCOL CHECKS PASSED"); return 0;
            }
            if (args.Contains("--phase3-docking"))
            {
                Phase3DockingChecks.Run(Check, Pump); app.Shutdown();
                Console.WriteLine($"ALL {passed} PHASE 3 DOCKING CHECKS PASSED"); return 0;
            }
            if (args.Contains("--phase3"))
            {
                Phase3Checks.Run(Check, Pump);
                app.Shutdown();
                Console.WriteLine($"ALL {passed} PHASE 3 CHECKS PASSED"); return 0;
            }
            if (args.Contains("--settings"))
            {
                SettingsChecks.Run(Check);
                app.Shutdown();
                Console.WriteLine($"ALL {passed} SETTINGS CHECKS PASSED");
                return 0;
            }
            if (args.Contains("--docking"))
            {
                DockingChecks.Run(Check, Pump);
                app.Shutdown();
                Console.WriteLine($"ALL {passed} DOCKING CHECKS PASSED");
                return 0;
            }
            if (args.Contains("--live"))
            {
                var live = new MainWindow();
                live.Show();
                Pump(2500);
                Console.WriteLine($"LIVE: {live.Timer.Connection}, {live.Timer.Session}, {live.Timer.Remaining}, {live.Timer.Status}");
                bool connected = live.Timer.Connection == "Connected";
                live.Close();
                var stopWatch = Stopwatch.StartNew();
                while (live.IsVisible && stopWatch.Elapsed < TimeSpan.FromSeconds(7)) Pump(30);
                Check(!live.IsVisible, "live window closes");
                app.Shutdown();
                return connected ? 0 : 2;
            }
            var model = new TimerViewModel();
            model.Apply(State());
            Check(model.RemainingFraction == 1 && model.Remaining == "25:00", "full new session");
            model.Apply(State(elapsed: 750));
            Check(model.RemainingFraction == 0.5 && model.Remaining == "12:30", "exact half");
            model.Apply(State(elapsed: 2000));
            Check(model.RemainingFraction == 0 && model.Remaining == "00:00", "negative remaining clamped");
            model.Apply(State(total: 0));
            Check(model.RemainingFraction == 0 && double.IsFinite(model.RemainingFraction), "zero duration");
            model.Apply(State(total: 7200));
            Check(model.Remaining == "120:00", "minutes beyond one hour");
            foreach (var (kind, colour) in new[]
            {
                ("work", "#FF4E4D"), ("short-break", "#05EC8C"), ("long-break", "#0BBDDB")
            })
            {
                model.Apply(State(kind: kind));
                Check(model.SessionColour == colour, kind + " colour");
            }
            model.Apply(State(elapsed: 50, paused: true));
            Check(model.Status == "Paused" && model.Remaining == "24:10", "paused label and time");
            Check(model.ProgressOpacity == 0.45 && model.TimeLabel == "Paused  24:10",
                "pause has text and visual distinction");
            model.SetUnavailable("test disconnect");
            Check(model.Remaining == "--:--" && model.RemainingFraction == 0 &&
                model.Status == "Unavailable", "unavailable clears live display");
            Check(model.TimeLabel == "Offline  --:--", "disconnected label is explicit");
            model.Apply(State(elapsed: 100));
            Check(!model.Progress.Animate, "reconnected reading snaps");
            model.Apply(State(elapsed: 101));
            Check(model.Progress.Animate, "ordinary one-second decrease may smooth");
            model.Apply(State(elapsed: 101, paused: true));
            Check(!model.Progress.Animate, "pause stops transition");
            model.Apply(State(elapsed: 102));
            Check(!model.Progress.Animate, "resume snaps to fresh reading");
            model.Apply(State());
            Check(!model.Progress.Animate && model.RemainingFraction == 1, "restart snaps full");
            model.Apply(State(elapsed: 1, kind: "short-break"));
            Check(!model.Progress.Animate, "session change snaps");
            model.Apply(State(elapsed: 749));
            model.Apply(State(elapsed: 750));
            Check(!model.Progress.Animate && model.Progress.Fraction == 0.5, "half boundary snaps");
            model.Apply(State(elapsed: 1499));
            model.Apply(State(elapsed: 1500));
            Check(!model.Progress.Animate && model.Progress.Fraction == 0, "finished boundary snaps");

            // Open a real WPF window and exercise its bindings and template layout.
            // Controlled rendering states must not race a real connection-refused callback.
            var window = new MainWindow(65534, dock: false, sharedTimer: new TimerViewModel());
            window.Show();
            Pump(30);
            var bar = (ProgressBar)window.FindName("TimerProgress");
            var uiFont = (FontFamily)window.FindResource("UiFont");
            var timerFont = (FontFamily)window.FindResource("TimerFont");
            Check(new Typeface(uiFont, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal)
                .TryGetGlyphTypeface(out var uiGlyph) && uiGlyph.FontUri.OriginalString.Contains(
                    "MonaSans-Regular.ttf", StringComparison.OrdinalIgnoreCase), "bundled Mona Sans font loads");
            Check(new Typeface(timerFont, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal)
                .TryGetGlyphTypeface(out var timerGlyph) && timerGlyph.FontUri.OriginalString.Contains(
                    "MonaSansMono-Regular.ttf", StringComparison.OrdinalIgnoreCase), "bundled Mona Sans Mono font loads");
            foreach (var (elapsed, expected) in new[] { (0u, 1.0), (750u, 0.5), (1500u, 0.0) })
            {
                window.Timer.Apply(State(elapsed: elapsed));
                Pump(30);
                Check(bar.Value == expected, "bound bar value " + expected);
                var track = (FrameworkElement)bar.Template.FindName("PART_Track", bar);
                var fill = (FrameworkElement)bar.Template.FindName("PART_Indicator", bar);
                Check(Math.Abs(fill.ActualWidth - track.ActualWidth * expected) < 0.5,
                    "rendered fill width " + expected);
            }
            window.Timer.SetUnavailable("test disconnect");
            Pump(30);
            Check(bar.Value == 0, "bound disconnected bar is empty");
            window.Timer.Apply(State(elapsed: 100));
            Pump(20);
            double before = bar.Value;
            window.Timer.Apply(State(elapsed: 101));
            Pump(70);
            if (SystemParameters.ClientAreaAnimation)
                Check(bar.Value < before && bar.Value > window.Timer.RemainingFraction,
                    "real animation moves between received values");
            else
                Check(bar.Value == window.Timer.RemainingFraction, "reduced motion snaps");
            Pump(250);
            Check(bar.Value == window.Timer.RemainingFraction, "animation settles on exact source value");
            window.Timer.Apply(State(elapsed: 102));
            Pump(40);
            window.Timer.Apply(State(elapsed: 102, paused: true));
            Check(bar.Value == window.Timer.RemainingFraction, "pause immediately cancels in-flight animation");
            double frozen = bar.Value;
            Pump(250);
            Check(bar.Value == frozen, "paused bar stays frozen");
            window.Timer.Apply(State());
            Check(bar.Value == 1, "restart immediately full in rendered control");
            window.Timer.Apply(State(elapsed: 1));
            Pump(40);
            window.Timer.SetUnavailable("test disconnect mid-animation");
            Check(bar.Value == 0, "disconnect cancels in-flight animation immediately");
            Pump(250);
            Check(bar.Value == 0, "old animation cannot restore disconnected progress");
            window.Timer.Apply(State(elapsed: 750));
            Pump(30);
            Directory.CreateDirectory("artifacts");
            var bitmap = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight,
                96, 96, PixelFormats.Pbgra32);
            bitmap.Render(window);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var output = File.Create("artifacts/wpf-preview.png")) encoder.Save(output);
            var stripRoot = (FrameworkElement)window.Content;
            ((MenuItem)stripRoot.ContextMenu.Items[0]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            var timeout = Stopwatch.StartNew();
            while (window.IsVisible && timeout.Elapsed < TimeSpan.FromSeconds(7)) Pump(30);
            Check(!window.IsVisible, "controlled render window closes cleanly");
            IntegrationCheck();
            app.Shutdown();
            Console.WriteLine($"ALL {passed} WPF CHECKS PASSED");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static TimerState State(uint elapsed = 0, uint total = 1500, string kind = "work",
        bool paused = false) => new()
    {
        ElapsedSeconds = elapsed, TotalSeconds = total, RoundType = kind,
        IsRunning = !paused, IsPaused = paused, WorkRoundNumber = 1,
        WorkRoundsTotal = 4, SessionWorkCount = 1
    };

    private static void IntegrationCheck()
    {
        // A local fake Pomotroid exercises the real client -> monitor -> bindings path.
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var server = builder.Build();
        server.UseWebSockets();
        int connections = 0;
        server.Map("/ws", async context =>
        {
            using var socket = await context.WebSockets.AcceptWebSocketAsync();
            bool first = Interlocked.Increment(ref connections) == 1;
            var states = first
                ? new[] { State(), State(elapsed: 750, paused: true), State(kind: "short-break") }
                : new[] { State(kind: "long-break") };
            try
            {
                foreach (var state in states)
                {
                    byte[] buffer = new byte[1024];
                    var request = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                    if (request.MessageType == WebSocketMessageType.Close) return;
                    if (Encoding.UTF8.GetString(buffer, 0, request.Count) != "{\"type\":\"getState\"}")
                        throw new InvalidOperationException("App sent a command other than getState.");
                    string json = JsonSerializer.Serialize(new { type = "state", payload = state });
                    await socket.SendAsync(Encoding.UTF8.GetBytes(json), WebSocketMessageType.Text, true, CancellationToken.None);
                }
                if (first)
                    await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "simulate disconnect", CancellationToken.None);
                else
                    await socket.ReceiveAsync(new ArraySegment<byte>(new byte[1024]), CancellationToken.None);
            }
            catch (WebSocketException) { }
        });
        Task.Run(() => server.StartAsync()).GetAwaiter().GetResult();
        var window = new MainWindow(new Uri(server.Urls.Single()).Port, dock: false);
        try
        {
            window.Show();
            WaitFor(() => window.Timer.Connection == "Connected", "GUI receives live fake-server state");
            WaitFor(() => window.Timer.Status == "Paused", "GUI receives paused state");
            Check(window.Timer.Remaining == "12:30" && window.Timer.RemainingFraction == 0.5,
                "GUI paused snapshot matches server");
            WaitFor(() => window.Timer.Session == "Short break", "GUI receives new round");
            Check(window.Timer.SessionColour == "#05EC8C", "GUI changes round colour");
            WaitFor(() => window.Timer.Status == "Unavailable", "GUI detects disconnect");
            Check(window.Timer.Remaining == "--:--" && window.Timer.RemainingFraction == 0,
                "GUI clears disconnected progress");
            WaitFor(() => window.Timer.Session == "Long break", "GUI reconnects without restart");
        }
        finally
        {
            window.Close();
            WaitFor(() => !window.IsVisible, "connected GUI shuts down cleanly");
            Task.Run(async () => { await server.StopAsync(); await server.DisposeAsync(); }).GetAwaiter().GetResult();
        }
    }

    private static void WaitFor(Func<bool> condition, string name)
    {
        var watch = Stopwatch.StartNew();
        while (!condition() && watch.Elapsed < TimeSpan.FromSeconds(8)) Pump(20);
        Check(condition(), name);
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("FAIL " + name);
        passed++;
        Console.WriteLine("PASS " + name);
    }

    private static void Pump(int milliseconds)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(milliseconds) };
        timer.Tick += (_, _) => { timer.Stop(); frame.Continue = false; };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }
}
