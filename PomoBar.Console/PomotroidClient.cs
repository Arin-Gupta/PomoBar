using System.IO;
using System.Net.WebSockets;
using System.Text.Json;

// No console or WPF references: either kind of application can use this client.
// One caller should await each operation before starting the next one.
public sealed class PomotroidClient : IAsyncDisposable
{
    private readonly ClientWebSocket socket = new();
    private readonly Uri address;

    public PomotroidClient(int port = 1314)
    {
        if (port is < 1 or > 65535)
            throw new ArgumentOutOfRangeException(nameof(port));

        address = new Uri($"ws://127.0.0.1:{port}/ws");
        socket.Options.Proxy = null;
    }

    public async Task ConnectAsync(CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        await socket.ConnectAsync(address, timeout.Token);
    }

    public async Task<TimerState> GetStateAsync(CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        await socket.SendAsync("{\"type\":\"getState\"}"u8.ToArray(),
            WebSocketMessageType.Text, true, timeout.Token);

        while (true)
        {
            using var message = await ReadMessageAsync(timeout.Token);
            var root = message.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("type", out var type) ||
                type.ValueKind != JsonValueKind.String)
                throw new InvalidDataException("Expected a JSON message with a string 'type'.");

            if (type.GetString() == "error")
                throw new InvalidDataException("Pomotroid returned a WebSocket error.");
            if (type.GetString() != "state")
                continue; // Broadcasts may arrive before the reply.
            if (!root.TryGetProperty("payload", out var payload))
                throw new InvalidDataException("The state message has no 'payload'.");

            var state = payload.Deserialize<TimerState>()
                ?? throw new InvalidDataException("The timer state was null.");
            if (state.RoundType is not ("work" or "short-break" or "long-break"))
                throw new InvalidDataException("The timer state has an unsupported round type.");
            return state;
        }
    }

    private async Task<JsonDocument> ReadMessageAsync(CancellationToken token)
    {
        var buffer = new byte[4096];
        using var message = new MemoryStream();
        WebSocketReceiveResult result;
        do
        {
            result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), token);
            if (result.MessageType == WebSocketMessageType.Close)
                throw new WebSocketException("Pomotroid closed the connection.");
            if (result.MessageType != WebSocketMessageType.Text)
                throw new InvalidDataException("Expected a text WebSocket message.");
            if (message.Length + result.Count > 64 * 1024)
                throw new InvalidDataException("Timer message exceeds the 64 KB limit.");
            message.Write(buffer, 0, result.Count);
        } while (!result.EndOfMessage);
        return JsonDocument.Parse(message.ToArray());
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                try
                {
                    await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "Goodbye", timeout.Token);
                }
                catch (Exception error) when (error is WebSocketException or OperationCanceledException)
                {
                    // The server may already be gone; disposal still releases the socket.
                }
            }
        }
        finally
        {
            socket.Dispose();
        }
    }
}
