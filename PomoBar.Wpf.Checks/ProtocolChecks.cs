using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

// A local fake server tests the real network reader without touching Pomotroid.
internal static class ProtocolChecks
{
    private const string Snapshot = """
        {"elapsed_secs":750,"total_secs":1500,"is_running":true,"is_paused":false,
        "round_type":"work","work_round_number":1,"work_rounds_total":4,"session_work_count":1}
        """;
    private static string Reply(string payload) => "{\"type\":\"state\",\"payload\":" + payload + "}";

    internal static async Task RunAsync(Action<bool, string> check)
    {
        foreach (int port in new[] { 0, -1, 65536 })
        {
            bool rejected = false;
            try { await using var client = new PomotroidClient(port); }
            catch (ArgumentOutOfRangeException) { rejected = true; }
            check(rejected, $"invalid port {port} rejected before connection");
        }

        await using (var server = await FakeServer.StartAsync(async (socket, token) =>
        {
            for (int i = 0; i < 2; i++)
            {
                await RequestAsync(socket, token);
                await SendAsync(socket, "{\"type\":\"timer-event\"}", token);
                byte[] bytes = Encoding.UTF8.GetBytes(Reply(Snapshot));
                await socket.SendAsync(bytes.AsMemory(0, 10), WebSocketMessageType.Text, false, token);
                await socket.SendAsync(bytes.AsMemory(10), WebSocketMessageType.Text, true, token);
            }
        }))
        {
            await using var client = new PomotroidClient(server.Port);
            await client.ConnectAsync(CancellationToken.None);
            for (int i = 0; i < 2; i++)
            {
                var state = await client.GetStateAsync(CancellationToken.None);
                check(state.RemainingSeconds == 750 && state.CompletedOrSkippedWorkRounds == 0,
                    "repeated fragmented state reply skips unrelated broadcasts");
            }
        }

        foreach (var (name, json) in new[]
        {
            ("invalid JSON", "not JSON"), ("non-object message", "[]"),
            ("missing message type", "{}"), ("wrong type field", "{\"type\":1}"),
            ("server error", "{\"type\":\"error\"}"),
            ("missing payload", "{\"type\":\"state\"}"), ("null payload", Reply("null")),
            ("missing required fields", Reply("{}")),
            ("unknown round", Reply(Snapshot.Replace("\"work\"", "\"unknown\""))),
            ("null round", Reply(Snapshot.Replace("\"work\"", "null"))),
            ("negative time", Reply(Snapshot.Replace("750", "-1"))),
            ("fractional seconds", Reply(Snapshot.Replace("750", "0.5"))),
            ("wrong boolean", Reply(Snapshot.Replace("true", "\"yes\""))),
            ("oversized message", new string(' ', 65537))
        })
        {
            await using var server = await FakeServer.StartAsync(async (socket, token) =>
            {
                await RequestAsync(socket, token); await SendAsync(socket, json, token);
            });
            check(await RejectedAsync(server.Port), name + " rejected without a live reading");
        }

        await using (var server = await FakeServer.StartAsync(async (socket, token) =>
        {
            await RequestAsync(socket, token);
            await socket.SendAsync(new byte[] { 1 }, WebSocketMessageType.Binary, true, token);
        }))
            check(await RejectedAsync(server.Port), "binary reply rejected");

        foreach (var (name, duration, callerCancels) in new[]
        {
            ("silent server hits five-second operation timeout", 8000, false),
            ("caller can cancel a pending reply promptly", 150, true)
        })
        {
            await using var server = await FakeServer.StartAsync(async (socket, token) =>
            {
                await RequestAsync(socket, token); await Task.Delay(Timeout.Infinite, token);
            });
            await using var client = new PomotroidClient(server.Port);
            await client.ConnectAsync(CancellationToken.None);
            using var stop = new CancellationTokenSource(duration);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            bool cancelled = false;
            try { await client.GetStateAsync(stop.Token); }
            catch (OperationCanceledException) { cancelled = true; }
            check(cancelled && (callerCancels ? stop.IsCancellationRequested && watch.Elapsed.TotalSeconds < 3
                : !stop.IsCancellationRequested && watch.Elapsed.TotalSeconds >= 4.5 && watch.Elapsed.TotalSeconds < 8), name);
        }

        int connections = 0;
        await using (var server = await FakeServer.StartAsync(async (socket, token) =>
        {
            await RequestAsync(socket, token);
            await SendAsync(socket, Interlocked.Increment(ref connections) == 1 ? "{}" : Reply(Snapshot), token);
        }))
        {
            using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            var watch = System.Diagnostics.Stopwatch.StartNew();
            TimeSpan? unavailable = null;
            bool recovered = false;
            try
            {
                await new PomotroidMonitor(server.Port).RunAsync(state =>
                {
                    recovered = state.RemainingSeconds == 750;
                    stop.Cancel();
                }, _ => unavailable ??= watch.Elapsed, stop.Token);
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
            check(recovered && connections == 2 && unavailable is not null,
                "monitor marks malformed state unavailable and recovers with a fresh connection");
            check(unavailable is not null && watch.Elapsed - unavailable.Value >= TimeSpan.FromSeconds(2.8),
                "reconnection respects retry delay rather than spinning");
        }

        var counter = JsonSerializer.Deserialize<TimerState>(Snapshot)!;
        check(counter.RemainingSeconds == 750 && counter.CompletedOrSkippedWorkRounds == 0,
            "work counter excludes current round");
        foreach (string kind in new[] { "short-break", "long-break" })
        {
            var state = JsonSerializer.Deserialize<TimerState>(Snapshot.Replace("\"work\"", "\"" + kind + "\""))!;
            check(state.CompletedOrSkippedWorkRounds == 1, kind + " counter includes preceding work");
        }
    }

    private static async Task<bool> RejectedAsync(int port)
    {
        await using var client = new PomotroidClient(port);
        await client.ConnectAsync(CancellationToken.None);
        try { await client.GetStateAsync(CancellationToken.None); return false; }
        catch (Exception error) when (error is JsonException or InvalidDataException) { return true; }
    }

    private static async Task RequestAsync(WebSocket socket, CancellationToken token)
    {
        var bytes = new byte[128];
        var result = await socket.ReceiveAsync(bytes.AsMemory(), token);
        if (!result.EndOfMessage || result.MessageType != WebSocketMessageType.Text ||
            Encoding.UTF8.GetString(bytes, 0, result.Count) != "{\"type\":\"getState\"}")
            throw new InvalidOperationException("Expected only a getState request.");
    }

    private static Task SendAsync(WebSocket socket, string text, CancellationToken token) =>
        socket.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text, true, token);

    private sealed class FakeServer : IAsyncDisposable
    {
        private readonly WebApplication app;
        private readonly CancellationTokenSource stop = new();
        private FakeServer(WebApplication app) => this.app = app;
        internal int Port => new Uri(app.Urls.Single()).Port;

        internal static async Task<FakeServer> StartAsync(Func<WebSocket, CancellationToken, Task> handler)
        {
            var builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders(); builder.WebHost.UseUrls("http://127.0.0.1:0");
            var result = new FakeServer(builder.Build());
            result.app.UseWebSockets();
            result.app.Map("/ws", async context =>
            {
                using var socket = await context.WebSockets.AcceptWebSocketAsync();
                try
                {
                    await handler(socket, result.stop.Token);
                    // Keep the connection alive until the client disposes or the fixture stops.
                    await socket.ReceiveAsync(new byte[128].AsMemory(), result.stop.Token);
                }
                catch (OperationCanceledException) when (result.stop.IsCancellationRequested) { }
                catch (WebSocketException) { } // Client abort after timeout/invalid reply is expected.
            });
            await result.app.StartAsync(); return result;
        }

        public async ValueTask DisposeAsync()
        {
            stop.Cancel();
            await app.StopAsync(); await app.DisposeAsync(); stop.Dispose();
        }
    }
}
