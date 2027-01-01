// Keep presentation separate from the connection and timer data.
internal static class ConsoleDisplay
{
    public static string Format(TimerState state)
    {
        string session = state.RoundType switch
        {
            "work" => "Work",
            "short-break" => "Short Break",
            "long-break" => "Long Break",
            _ => "Unknown"
        };
        string status = state.IsPaused ? "Paused" : state.IsRunning ? "Running" : "Stopped";
        string count = state.CompletedOrSkippedWorkRounds?.ToString() ?? "Unavailable";
        return $"""
            Connection: Connected
            Session: {session}
            Remaining: {state.RemainingSeconds / 60:00}:{state.RemainingSeconds % 60:00}
            Status: {status}
            Round: {state.WorkRoundNumber}/{state.WorkRoundsTotal}
            Pomos completed/skipped: {count} (since reset)
            """;
    }
}
