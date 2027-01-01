using System.ComponentModel;

namespace PomoBar.Wpf;

// Properties describe the screen; PropertyChanged tells WPF to refresh its bindings.
public sealed class TimerViewModel : INotifyPropertyChanged
{
    private TimerState? previous;
    private TimerState? latest;
    private AppSettings settings = new();
    public bool IsConnected => Connection == "Connected";
    public bool ShowTime => settings.ShowTime;
    public string BackgroundColour => settings.BackgroundColour;
    public string TrackColour => settings.BackgroundColour == PomotroidPalette.Background
        ? PomotroidPalette.Track : settings.BackgroundColour;
    public string TextColour
    {
        get
        {
            var colour = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(settings.BackgroundColour);
            return (0.299 * colour.R + 0.587 * colour.G + 0.114 * colour.B) > 150 ? "#111111" : PomotroidPalette.Foreground;
        }
    }

    public void Configure(AppSettings value)
    {
        value.Validate(); settings = value; previous = null;
        if (latest is not null) Apply(latest);
        else PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Session { get; private set; } = "Waiting for Pomotroid";
    public string Remaining { get; private set; } = "--:--";
    public string Status { get; private set; } = "Unavailable";
    public string Connection { get; private set; } = "Connecting";
    public string Details { get; private set; } = "Enable Pomotroid's WebSocket server to see live time.";
    public string SessionColour { get; private set; } = PomotroidPalette.Muted;
    public double RemainingFraction { get; private set; }
    public ProgressUpdate Progress { get; private set; } = new(0, false);
    public double ProgressOpacity => Status == "Paused" ? 0.45 : 1;
    public string TimeLabel => Connection == "Connected"
        ? Status == "Paused" ? $"Paused  {Remaining}" : Remaining
        : Connection == "Connecting" ? "Connecting  --:--" : "Offline  --:--";

    public void Apply(TimerState state)
    {
        Session = state.RoundType switch
        {
            "work" => "Work",
            "short-break" => "Short break",
            "long-break" => "Long break",
            _ => "Unknown session"
        };
        SessionColour = state.RoundType switch
        {
            "work" => settings.WorkColour,
            "short-break" => settings.ShortBreakColour,
            "long-break" => settings.LongBreakColour,
            _ => PomotroidPalette.Muted
        };
        Remaining = $"{state.RemainingSeconds / 60:00}:{state.RemainingSeconds % 60:00}";
        RemainingFraction = state.TotalSeconds == 0 ? 0 :
            state.RemainingSeconds / (double)state.TotalSeconds;
        // Smooth only ordinary small decreases within the same running round.
        // Important state changes and exact boundaries must be visible immediately.
        bool animate = previous is not null &&
            previous.IsRunning && !previous.IsPaused && state.IsRunning && !state.IsPaused &&
            previous.RoundType == state.RoundType && previous.TotalSeconds == state.TotalSeconds &&
            previous.WorkRoundNumber == state.WorkRoundNumber && previous.SessionWorkCount == state.SessionWorkCount &&
            state.ElapsedSeconds > previous.ElapsedSeconds &&
            state.ElapsedSeconds - previous.ElapsedSeconds <= 5 &&
            RemainingFraction is > 0 and < 1 && RemainingFraction != 0.5 &&
            previous.TotalSeconds > 0 &&
            previous.RemainingSeconds / (double)previous.TotalSeconds - RemainingFraction <= 0.05;
        Progress = new ProgressUpdate(settings.Shrink || state.TotalSeconds == 0
            ? RemainingFraction : 1 - RemainingFraction, animate);
        latest = state;
        previous = state;
        Status = state.IsPaused ? "Paused" : state.IsRunning ? "Running" : "Stopped";
        Connection = "Connected";
        Details = $"Round {state.WorkRoundNumber}/{state.WorkRoundsTotal} · Pomotroid supplies the time";
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }

    public void SetUnavailable(string reason)
    {
        Session = "Waiting for Pomotroid";
        Remaining = "--:--";
        RemainingFraction = 0;
        Progress = new ProgressUpdate(0, false);
        previous = null;
        latest = null;
        Status = "Unavailable";
        Connection = "Unavailable — retrying";
        SessionColour = PomotroidPalette.Muted;
        Details = reason;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }
}

// One immutable update keeps the target and animation decision together in a binding.
public sealed record ProgressUpdate(double Fraction, bool Animate);
