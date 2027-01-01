using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using PomoBar.Wpf;

internal static class Phase3Checks
{
    internal static void Run(Action<bool, string> check, Action<int> pump)
    {
        var defaults = new AppSettings();
        check(!defaults.LaunchAtStartup && defaults.FollowPomotroid, "startup opt-in; following enabled by default");
        foreach (bool hidden in new[] { false, true })
        foreach (bool running in new[] { false, true })
        foreach (bool connected in new[] { false, true })
            check(DesktopHost.ShouldShow(defaults with { HideWhenDisconnected = true }, hidden, running, connected)
                == (!hidden && running && connected), "visibility combines user, process and connection state");
        check(DesktopHost.ShouldShow(defaults with { FollowPomotroid = false }, false, false, false),
            "manual mode works without Pomotroid process or connection");
        var screens = new[] { new DisplayCatalog.Choice("primary", true), new DisplayCatalog.Choice("left", false) };
        check(DisplayCatalog.Select(defaults, screens).SequenceEqual(new[] { "primary" }), "primary selection");
        check(DisplayCatalog.Select(defaults with { Displays = DisplayMode.Secondary }, screens).SequenceEqual(new[] { "left" }), "secondary selection");
        check(DisplayCatalog.Select(defaults with { Displays = DisplayMode.Both }, screens).SequenceEqual(new[] { "primary", "left" }), "both selection");
        check(DisplayCatalog.Select(defaults with { Displays = DisplayMode.Secondary, SecondaryDevice = "removed" }, screens.Take(1).ToArray())
            .SequenceEqual(new[] { "primary" }), "removed secondary falls back to primary");
        check(DisplayCatalog.Select(defaults with { Displays = DisplayMode.Secondary, SecondaryDevice = "removed" }, screens)
            .SequenceEqual(new[] { "primary" }), "missing saved secondary does not switch to a different secondary");
        check(DisplayCatalog.Select(defaults with { Displays = DisplayMode.Both, SecondaryDevice = "removed" }, screens)
            .SequenceEqual(new[] { "primary" }), "both mode avoids duplicate primary when saved secondary is missing");
        check(DisplayCatalog.Select(defaults with { Displays = DisplayMode.Both, SecondaryDevice = "left" }, screens)
            .SequenceEqual(new[] { "primary", "left" }), "saved secondary is restored when available again");
        var model = new TimerViewModel();
        var state = new TimerState
        {
            TotalSeconds = 100, ElapsedSeconds = 25, IsRunning = true, IsPaused = false,
            RoundType = "work", WorkRoundNumber = 1, WorkRoundsTotal = 4, SessionWorkCount = 1
        };
        model.Apply(state);
        model.Configure(defaults with { Shrink = false, WorkColour = "#123456", ShowTime = false });
        check(model.Progress.Fraction == 0.25 && model.SessionColour == "#123456" && !model.ShowTime,
            "live appearance and direction reformat last authoritative reading");
        model.SetUnavailable("test");
        check(model.Progress.Fraction == 0, "fill mode never shows stale progress while disconnected");
        model.Configure(defaults with { Shrink = false });
        check(model.Progress.Fraction == 0, "editing offline state does not restore stale reading");
        model.Configure(defaults with { BackgroundColour = "#FFFFFF" });
        check(model.TextColour == "#111111", "light backgrounds use dark readable text");
        int exits = 0;
        MainWindow? closingBar = null;
        closingBar = new MainWindow(dock: false, sharedTimer: model,
            exit: () => { exits++; closingBar!.CloseStrip(); });
        closingBar.Show(); pump(30); closingBar.Close(); pump(60);
        check(exits == 1 && !closingBar.IsVisible, "user window close requests whole-host exit without reentrancy");
        var edited = defaults with { Height = 30, Edge = DockEdge.Top, Displays = DisplayMode.Both,
            SecondaryDevice = "left", FollowPomotroid = false, Port = 1, HideWhenDisconnected = true };
        var store = new SettingsStore(Path.GetFullPath(Path.Combine("artifacts", "phase3-checks", Guid.NewGuid().ToString("N"), "settings.json")));
        store.Save(edited);
        check(store.Load().Settings == edited, "new lifecycle/display preferences round-trip");
        bool invalid = false;
        try { (defaults with { Displays = (DisplayMode)10 }).Validate(); } catch (InvalidDataException) { invalid = true; }
        check(invalid, "invalid display option rejected");
        AppSettings? received = null;
        var editor = new SettingsWindow(edited, value => { received = value; return Task.CompletedTask; });
        editor.Show(); pump(50);
        var panel = (StackPanel)((ScrollViewer)editor.Content).Content;
        var buttons = panel.Children.OfType<StackPanel>().Last();
        var save = (Button)buttons.Children[0];
        var height = panel.Children.OfType<TextBox>().First();
        height.Text = "0"; save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); pump(30);
        check(received is null && editor.IsVisible, "settings UI rejects invalid edit without applying");
        height.Text = "30"; save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); pump(30);
        check(received is not null && received.Height == 30 && !editor.IsVisible, "settings UI validates and submits Save");
        received = null;
        var cancelled = new SettingsWindow(edited, value => { received = value; return Task.CompletedTask; });
        cancelled.Show(); pump(30);
        var draft = (StackPanel)((ScrollViewer)cancelled.Content).Content;
        var draftButtons = draft.Children.OfType<StackPanel>().Last();
        ((Button)draftButtons.Children[2]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        check(received is null, "Restore Defaults does not apply before Save");
        check(draft.Children.OfType<TextBox>().First().Text == "18", "Restore Defaults fills default form values");
        ((Button)draftButtons.Children[1]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        check(received is null && !cancelled.IsVisible, "Cancel discards draft settings");

        // Hidden-host tests do not reserve space or touch real settings/startup registration.
        var host = new DesktopHost(store, edited);
        try
        {
            host.Start(); pump(50);
            var changed = edited with { WorkColour = "#AABBCC" };
            Await(host.ApplyAsync(changed), pump);
            check(store.Load().Settings == changed && host.Settings == changed, "host applies and persists validated settings");
            Await(host.ReconnectAsync(), pump);
            check(host.Timer.Status == "Unavailable", "manual reconnect clears stale connection state");
        }
        finally { Await(host.DisposeAsync().AsTask(), pump); }
        check(true, "hidden tray host cancels and disposes cleanly");
    }

    private static void Await(Task task, Action<int> pump)
    {
        var deadline = System.Diagnostics.Stopwatch.StartNew();
        while (!task.IsCompleted && deadline.Elapsed < TimeSpan.FromSeconds(12)) pump(20);
        if (!task.IsCompleted) throw new TimeoutException("Phase 3 operation did not complete.");
        task.GetAwaiter().GetResult();
    }
}
