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

// The monitor handles connection recovery; this entry point handles the console.
var monitor = new PomotroidMonitor(port);
try
{
    await monitor.RunAsync(
        state =>
        {
            Console.WriteLine();
            Console.WriteLine(ConsoleDisplay.Format(state));
        },
        reason =>
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine("Connection: Unavailable");
            Console.Error.WriteLine(reason);
            Console.Error.WriteLine("Live remaining time is unavailable; earlier readings are historical.");
            Console.Error.WriteLine($"Check Pomotroid's WebSocket server and port {port}. Retrying in 3 seconds. Ctrl+C to stop.");
        },
        shutdown.Token);
}
catch (OperationCanceledException) when (shutdown.IsCancellationRequested)
{
    Console.WriteLine("Connection: Disconnected\nStopped.");
}

return 0;
