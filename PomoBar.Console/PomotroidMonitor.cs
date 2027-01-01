using System.IO;
using System.Net.WebSockets;
using System.Text.Json;

// Owns the read/retry loop without depending on a console or a graphical window.
public sealed class PomotroidMonitor
{
    private readonly int port;

    public PomotroidMonitor(int port = 1314)
    {
        if (port is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(port));
        this.port = port;
    }

    // Callbacks receive fresh readings or an unavailable reason, never a cached countdown.
    // Run one loop per monitor; callbacks should return promptly without throwing.
    public async Task RunAsync(Action<TimerState> onState, Action<string> onUnavailable,
        CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(onState);
        ArgumentNullException.ThrowIfNull(onUnavailable);

        while (true)
        {
            token.ThrowIfCancellationRequested();
            string reason;
            // A failed ClientWebSocket cannot reconnect. Dispose it and create a new one.
            await using (var client = new PomotroidClient(port))
            {
                try
                {
                    await client.ConnectAsync(token);
                    while (true)
                    {
                        TimerState state = await client.GetStateAsync(token);
                        onState(state);
                        await Task.Delay(TimeSpan.FromSeconds(1), token);
                    }
                }
                catch (OperationCanceledException) when (!token.IsCancellationRequested)
                {
                    reason = "Timed out after 5 seconds waiting for Pomotroid.";
                }
                catch (WebSocketException) when (!token.IsCancellationRequested)
                {
                    reason = "Connection failed or was lost.";
                }
                catch (Exception error) when (!token.IsCancellationRequested &&
                    error is JsonException or InvalidDataException)
                {
                    reason = $"Cannot read Pomotroid's timer state: {error.Message}";
                }
            }

            token.ThrowIfCancellationRequested();
            onUnavailable(reason);
            // Delay also listens for Ctrl+C, so shutdown needn't wait for the next attempt.
            await Task.Delay(TimeSpan.FromSeconds(3), token);
        }
    }
}
