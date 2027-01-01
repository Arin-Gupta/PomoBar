using System.Net.WebSockets;
using System.Text.Json;

// An optional port lets you match a custom port in Pomotroid's settings.
int port = 1314;
if (args.Length > 1 ||
    (args.Length == 1 && (!int.TryParse(args[0], out port) || port is < 1 or > 65535)))
{
    Console.Error.WriteLine("Usage: dotnet run --project PomoBar.Console -- [port]");
    return 1;
}

using var shutdown = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    shutdown.Cancel();
};

using var socket = new ClientWebSocket();
// This app only connects to this computer, and does not use a system proxy.
socket.Options.Proxy = null;
var address = new Uri($"ws://127.0.0.1:{port}/ws");

try
{
    Console.WriteLine($"Connecting to {address} ...");
    using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(shutdown.Token))
    {
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        await socket.ConnectAsync(address, timeout.Token);
    }

    Console.WriteLine("Connected. Reading once per second. Press Ctrl+C to stop.");
    while (!shutdown.IsCancellationRequested)
    {
        // Give each request a deadline, including any unrelated broadcast events.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(shutdown.Token);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        await socket.SendAsync("{\"type\":\"getState\"}"u8.ToArray(),
            WebSocketMessageType.Text, true, timeout.Token);

        TimerState? state = null;
        while (state is null)
        {
            using var message = await ReadMessageAsync(socket, timeout.Token);
            var root = message.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("type", out var type) ||
                type.ValueKind != JsonValueKind.String)
                throw new InvalidDataException("Expected a JSON message with a string 'type'.");

            if (type.GetString() == "error")
                throw new InvalidDataException("Pomotroid returned a WebSocket error.");

            // Events such as paused and roundChange may arrive before our reply.
            if (type.GetString() != "state")
                continue;

            if (!root.TryGetProperty("payload", out var payload))
                throw new InvalidDataException("The state message has no 'payload'.");

            state = payload.Deserialize<TimerState>()
                ?? throw new InvalidDataException("The timer state was null.");
            if (string.IsNullOrWhiteSpace(state.RoundType))
                throw new InvalidDataException("The timer state has no round type.");
        }

        Console.WriteLine(state);
        await Task.Delay(TimeSpan.FromSeconds(1), shutdown.Token);
    }
}
catch (OperationCanceledException) when (shutdown.IsCancellationRequested)
{
    Console.WriteLine("Stopped.");
}
catch (OperationCanceledException)
{
    Console.Error.WriteLine("Timed out after 5 seconds. Live remaining time is unavailable.");
    return 1;
}
catch (WebSocketException)
{
    Console.Error.WriteLine("Connection failed or was lost. Live remaining time is unavailable.");
    Console.Error.WriteLine("Open Pomotroid, enable Settings > Advanced > WebSocket Server,");
    Console.Error.WriteLine($"and check that its port is {port}. Then run this app again.");
    return 1;
}
catch (Exception error) when (error is JsonException or InvalidDataException)
{
    Console.Error.WriteLine($"Cannot read Pomotroid's timer state: {error.Message}");
    Console.Error.WriteLine("Live remaining time is unavailable. This app targets Pomotroid 1.7.1's protocol.");
    return 1;
}
finally
{
    // A cancelled receive can abort the socket; only close a still-open one.
    if (socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(1));
        try
        {
            await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "Goodbye", timeout.Token);
        }
        catch (Exception error) when (error is WebSocketException or OperationCanceledException)
        {
            // Disposing the socket below still releases the connection.
        }
    }
}

return 0;

static async Task<JsonDocument> ReadMessageAsync(ClientWebSocket socket, CancellationToken token)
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

    // A WebSocket message can span multiple frames; parse only when complete.
    return JsonDocument.Parse(message.ToArray());
}
