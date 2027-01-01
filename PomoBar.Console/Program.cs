using System.Net.WebSockets;
using System.Text.Json;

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

Console.WriteLine("PomoBar v0.1");
Console.WriteLine("Press Ctrl+C to stop. Readings refresh once per second.");
Console.WriteLine($"Connecting to ws://127.0.0.1:{port}/ws ...");

// The client knows about WebSockets; only this entry point knows about the console.
await using var client = new PomotroidClient(port);
try
{
    await client.ConnectAsync(shutdown.Token);
    while (!shutdown.IsCancellationRequested)
    {
        TimerState state = await client.GetStateAsync(shutdown.Token);
        Console.WriteLine();
        Console.WriteLine(ConsoleDisplay.Format(state));
        await Task.Delay(TimeSpan.FromSeconds(1), shutdown.Token);
    }
}
catch (OperationCanceledException) when (shutdown.IsCancellationRequested)
{
    Console.WriteLine("Connection: Disconnected\nStopped.");
}
catch (OperationCanceledException)
{
    Console.Error.WriteLine("Connection: Unavailable");
    Console.Error.WriteLine("Timed out after 5 seconds. Live remaining time is unavailable.");
    return 1;
}
catch (WebSocketException)
{
    Console.Error.WriteLine("Connection: Disconnected");
    Console.Error.WriteLine("Connection failed or was lost. Live remaining time is unavailable.");
    Console.Error.WriteLine("Open Pomotroid, enable Settings > Advanced > WebSocket Server,");
    Console.Error.WriteLine($"and check that its port is {port}. Then run this app again.");
    return 1;
}
catch (Exception error) when (error is JsonException or InvalidDataException)
{
    Console.Error.WriteLine("Connection: Unavailable");
    Console.Error.WriteLine($"Cannot read Pomotroid's timer state: {error.Message}");
    Console.Error.WriteLine("Live remaining time is unavailable. This app targets Pomotroid 1.7.1's protocol.");
    return 1;
}

return 0;
