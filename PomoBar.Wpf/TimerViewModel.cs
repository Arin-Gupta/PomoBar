using System.ComponentModel;

namespace PomoBar.Wpf;

// Properties describe the screen; PropertyChanged tells WPF to refresh its bindings.
public sealed class TimerViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Session { get; private set; } = "Waiting for Pomotroid";
    public string Remaining { get; private set; } = "--:--";
    public string Status { get; private set; } = "Unavailable";
    public string Connection { get; private set; } = "Connecting";
    public string Details { get; private set; } = "Enable Pomotroid's WebSocket server to see live time.";
    public string SessionColour { get; private set; } = "#808080";
    public double RemainingFraction { get; private set; }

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
            "work" => "#FF5C5C",
            "short-break" => "#4ADE80",
            "long-break" => "#60A5FA",
            _ => "#808080"
        };
        Remaining = $"{state.RemainingSeconds / 60:00}:{state.RemainingSeconds % 60:00}";
        RemainingFraction = state.TotalSeconds == 0 ? 0 :
            state.RemainingSeconds / (double)state.TotalSeconds;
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
        Status = "Unavailable";
        Connection = "Unavailable — retrying";
        SessionColour = "#808080";
        Details = reason;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }
}
