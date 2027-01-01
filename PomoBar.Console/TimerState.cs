using System.Text.Json.Serialization;

// These JSON names match Pomotroid 1.7.1's timer snapshot. Times are in seconds.
internal sealed class TimerState
{
    [JsonPropertyName("elapsed_secs")]
    public required uint ElapsedSeconds { get; init; }

    [JsonPropertyName("total_secs")]
    public required uint TotalSeconds { get; init; }

    [JsonPropertyName("is_running")]
    public required bool IsRunning { get; init; }

    [JsonPropertyName("is_paused")]
    public required bool IsPaused { get; init; }

    [JsonPropertyName("round_type")]
    public required string RoundType { get; init; }

    // Clamp before subtracting so an elapsed value beyond the total gives zero.
    public uint RemainingSeconds => TotalSeconds - Math.Min(ElapsedSeconds, TotalSeconds);

    public string Status => IsPaused ? "paused" : IsRunning ? "running" : "stopped";

    public override string ToString() =>
        $"{RoundType} | {Status} | Remaining: {RemainingSeconds / 60:00}:{RemainingSeconds % 60:00}";
}
