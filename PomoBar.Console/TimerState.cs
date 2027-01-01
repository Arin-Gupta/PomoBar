using System.Text.Json.Serialization;

// These JSON names match Pomotroid 1.7.1's timer snapshot. Times are in seconds.
public sealed class TimerState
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

    [JsonPropertyName("work_round_number")]
    public required uint WorkRoundNumber { get; init; }

    [JsonPropertyName("work_rounds_total")]
    public required uint WorkRoundsTotal { get; init; }

    [JsonPropertyName("session_work_count")]
    public required uint SessionWorkCount { get; init; }

    // Clamp before subtracting so an elapsed value beyond the total gives zero.
    public uint RemainingSeconds => TotalSeconds - Math.Min(ElapsedSeconds, TotalSeconds);

    // The session counter includes the current work round, even before it starts.
    // Breaks follow a finished/skipped work round. The API cannot distinguish the two.
    public uint? CompletedOrSkippedWorkRounds => RoundType switch
    {
        "work" => SessionWorkCount - Math.Min(SessionWorkCount, 1u),
        "short-break" or "long-break" => SessionWorkCount,
        _ => null
    };
}
