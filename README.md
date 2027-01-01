# PomoBar

PomoBar is a planned Windows desktop application: a thin horizontal progress bar above the Windows taskbar showing the remaining Pomodoro session time from Pomotroid.

This is a beginner learning project using **C# and .NET 10**, with WPF planned later. The first prototype is a console app that reads Pomotroid's timer. There is no GUI yet.

## Run the console prototype

1. Open Pomotroid. The installed version checked for this prototype is **1.7.1**.
2. In Pomotroid, open **Settings > Advanced > WebSocket Server** and enable it. Leave its port at **1314**, or note your custom port. This lets another program on this computer read timer state.
3. In VS Code, open the PomoBar folder, then choose **Terminal > New Terminal**. In PowerShell, run:

   ```powershell
   dotnet run --project .\PomoBar.Console\PomoBar.Console.csproj
   ```

   Run this command from the project root (the folder containing this README). `dotnet run` builds the C# files and starts the console app. No extra NuGet packages are needed.

4. You should see a version header followed by a fresh block once per second, such as:

   ```text
   PomoBar v0.1

   Connection: Connected
   Session: Work
   Remaining: 18:42
   Status: Running
   Round: 1/4
   Pomos completed/skipped: 0 (since reset)
   ```

   This is an example, not a recorded reading from your timer. The header appears once; the readings below it repeat. Try starting, pausing, resuming, and resetting Pomotroid. Check that remaining time matches its display within about one second, stays still when paused, and returns to the session duration after reset. Before starting a fresh timer, status is `Stopped`.
5. Press **Ctrl+C** in the terminal to stop the console app. Pomotroid keeps running.

For a custom port, for example 1414:

```powershell
dotnet run --project .\PomoBar.Console\PomoBar.Console.csproj -- 1414
```

The `--` passes the port to our app rather than to `dotnet`. The app always connects to `127.0.0.1` (this computer). It sends only `getState` requests; it does not start, pause, reset, or change Pomotroid.

If the connection fails, check that Pomotroid is open, its WebSocket server is enabled, and the ports match. If your Pomotroid has no such setting, check its version: older releases may not offer this API. A connection failure, five-second timeout, or invalid timer reply ends the app with an explanation; run the command again after fixing the problem. Closing Pomotroid should produce a connection-lost message, not a continuing countdown. Automatic reconnection is deliberately left for a later step.

### How the files work

- `PomoBar.Console/PomoBar.Console.csproj` is the project recipe: build a console executable targeting .NET 10, with nullable-reference checks enabled. It has no external package dependencies.
- `PomoBar.Console/Program.cs` is the entry point. It asks the client for a fresh state once per second and prints the display. It handles Ctrl+C and shows connection/protocol errors. `await` lets it wait for an operation without blocking a thread; a cancellation token is a stop signal passed to those operations.
- `PomoBar.Console/PomotroidClient.cs` owns .NET's `ClientWebSocket`, sends `{"type":"getState"}`, reads complete messages, and parses replies. It has no console or WPF code. A future WPF app can use the same `ConnectAsync` and `GetStateAsync` operations; call one operation at a time. `IAsyncDisposable` and `await using` mean the connection gets cleaned up when its owner finishes, including after errors.
- `PomoBar.Console/ConsoleDisplay.cs` formats a snapshot into the labeled text block. Keeping formatting separate means a future GUI can display the same data differently.
- `PomoBar.Console/TimerState.cs` describes the fields we read from JSON. The attributes map Pomotroid's names (such as `elapsed_secs`) to C# names (such as `ElapsedSeconds`). Remaining seconds are total minus elapsed, clamped at zero; the display uses minutes and seconds. For durations over an hour, minutes can exceed 59.

Building also generates `bin/` (compiled app) and `obj/` (intermediate build files) inside the console folder. Git ignores both; you do not need to edit them.

### Round and Pomodoro counts

`Round` is Pomotroid's work-round position in the current cycle, not a lifetime total. Breaks show the associated work round. A short break replacing a disabled long break can report round `0`; the app shows the server's value rather than inventing a different one.

Pomotroid's `session_work_count` starts at 1 for the first work round and increments when entering another work round. During work we subtract the current round; during breaks we use the counter directly. This gives the number of work rounds completed **or skipped** since Pomotroid's last full reset, continuing across long breaks. Restarting only the current round does not reset the sequence counter. The WebSocket snapshot cannot distinguish skipped rounds from fully completed Pomodoros, and does not expose daily/lifetime completion statistics. See the version's [round sequence implementation](https://github.com/Splode/pomotroid/blob/v1.7.1/src-tauri/src/timer/sequence.rs).

Manual checks for this new display:

- Compare `Round` with Pomotroid's current round indicator and configured rounds per long break.
- Check `Work`, `Short Break`, and `Long Break`, plus `Running`, `Paused`, and `Stopped`.
- During the first work round, the completed/skipped count should be 0. After that work finishes or is skipped into a break, it should be 1. The next work round should keep that count at 1.
- After a long break, the cycle round should restart at 1 while the completed/skipped session count continues. A full sequence reset should return that count to 0.
- Close Pomotroid: the app should report disconnection and stop producing live readings. Reopen Pomotroid and rerun the command. Press Ctrl+C to check shutdown without stopping Pomotroid.

### Connection contract and checks

The [Pomotroid 1.7.1 WebSocket implementation](https://github.com/Splode/pomotroid/blob/v1.7.1/src-tauri/src/websocket/mod.rs) registers **`/ws`**, so this prototype uses `ws://127.0.0.1:1314/ws`. The general README omits that path. A reply is an object with `type: "state"` and a `payload` containing `elapsed_secs`, `total_secs`, `is_running`, `is_paused`, `round_type`, `work_round_number`, `work_rounds_total`, and `session_work_count`. Times are whole seconds. Extra fields are ignored; required fields must be present and valid.

The server broadcasts changes, but does not broadcast a continuous countdown. We request fresh state once per second and skip unrelated broadcast messages while waiting for a state reply. We do not invent a local countdown between replies. Messages can span multiple WebSocket frames; the reader assembles them before parsing, with a 64 KB limit.

Verified for the expanded display: .NET 10 build with zero warnings/errors and 14 temporary local-server checks covering repeated requests, unrelated events, fragmented replies, paused/clamped time, zero duration, invalid replies, timeout, invalid port, connection refusal, work/break labels, round counts, cycle rollover, reset, and cancellation while awaiting a reply. The test harness is under ignored `obj/` build output, not part of the app. The assistant's live endpoint check could not connect, but the user subsequently confirmed the expanded console works against Pomotroid.

The user confirmed that both the initial console prototype and the expanded display with reusable client work against their Pomotroid, and authorized committing and pushing both stages. Specific unreported manual checks should not be assumed to have passed.

## Goals

- Display remaining session time and progress, including work and break sessions.
- Reserve desktop space through the Windows AppBar API so maximized windows leave room for the bar.
- Reflect Pomotroid's timer state without modifying Pomotroid.
- Build in small steps, learning and checking each step before continuing.

Initial scope: one monitor with a bottom taskbar. Multiple monitors, taskbar auto-hide, and fullscreen behavior require later investigation. Persistent placement means while PomoBar is running; automatic startup is a separate future choice.

## Development environment

Checked on this computer during initial setup:

| Component | Result |
| --- | --- |
| .NET SDK | 10.0.405 installed and available through `dotnet` |
| .NET Windows Desktop runtime | 10.0.16 installed |
| Windows Desktop reference pack | 10.0.16 installed; used when compiling WPF apps |
| WPF templates | .NET 10 WPF project-template package present |
| Git | 2.56.1.windows.2 installed; author name and email already configured |

Initial setup encountered sandbox restrictions with `dotnet --info` and WPF template listing. The console prototype is a separate build check; no WPF application has been built yet. No external packages were added.

Useful commands to try in your own PowerShell terminal:

```powershell
dotnet --version
dotnet --list-sdks
dotnet --list-runtimes
dotnet new list wpf
git --version
git status
```

An SDK contains the tools that compile code into an application. A runtime runs the compiled application. WPF supplies Windows windows and controls; C# describes behavior, while XAML describes appearance. An editor or IDE can be chosen when we create the first window; its setup has not been verified here.

## Proposed architecture

Start with one application project. The following are responsibilities to introduce gradually, not projects or files already created:

1. **Pomotroid connection:** read timer information over a local WebSocket, a connection through which two programs exchange messages on this computer. Use .NET's built-in WebSocket and JSON support initially.
2. **Timer state:** keep a small description of the session: elapsed time, total duration, session type, and running/paused status. Pomotroid remains the authority for time. Calculate remaining time as total minus elapsed, clamped to the valid range.
3. **Display logic (view model):** turn that state into text such as `12:34` and a progress value. Define the bar as the fraction of time remaining. Clearly show disconnected or unavailable state instead of presenting stale time as live.
4. **WPF view:** draw the thin bar and time label in XAML. WPF data binding connects displayed values to the view model. This separation is often called MVVM: Model, View, ViewModel. Learn it gradually without an extra framework.
5. **AppBar service:** a small C# wrapper calls Windows' native AppBar functions. Register the window, negotiate its bottom-edge position, respond to layout changes, and unregister on exit so Windows releases the reserved space.

Data flows from Pomotroid to timer state to display logic to the WPF view. The AppBar service handles placement separately. Start with sample timer data so the display can be learned and checked independently of integration.

The console prototype above explores the optional WebSocket API before GUI work. Both the initial reader and expanded round/count display are user-confirmed. If a different installed release lacks this interface, investigate compatibility rather than modifying Pomotroid.

Windows' [AppBar documentation](https://learn.microsoft.com/en-us/windows/win32/shell/application-desktop-toolbars) explains how an app reserves desktop space and shares an edge with the taskbar. This will require more care than setting a window to stay on top. Fullscreen, scaling, auto-hide, and display changes need explicit testing.

## Learning and Git

Git records local snapshots called commits. GitHub is a separate online hosting service; a local repository does not publish anything.

The repository uses branch `main`. A commit saves a snapshot locally; pushing copies saved commits to GitHub. For future changes:

The private GitHub repository is [Arin-Gupta/PomoBar](https://github.com/Arin-Gupta/PomoBar), connected locally as `origin`. The initial project plan has been committed and pushed.

```powershell
git status
git add README.md ROADMAP.md .gitignore
git diff --cached
git commit -m "Describe what you changed"
git push
```

`git add` chooses the content for the next snapshot; `git diff --cached` lets you review it; `git commit` saves it locally. Only `git push` uploads those commits to the configured GitHub remote. Saving a file in your editor does not automatically commit or upload it.

Use `git status` to see unsaved changes in Git and `git remote -v` to see the online repository address. Keep the GitHub repository private while learning. Never commit passwords, access tokens, or real `.env` files. Ignore rules help prevent accidental uploads but do not detect every secret.

GitHub provides a copy of pushed history so earlier versions can be recovered. It does not guarantee that code is secure, and uncommitted or unpushed changes are not backed up there.

## Files

- `README.md`: project introduction, environment findings, architecture, and local Git guidance.
- `PomoBar.Console/`: the .NET 10 console prototype described above.
- `ROADMAP.md`: small milestones, learning goals, and completion checks.
- `AGENTS.md`: persistent instructions for coding agents, including beginner-friendly explanations, milestone scope, testing honesty, and permission before commits or uploads.
- `.gitignore`: tells Git to leave generated build output, editor caches, and local settings out of future commits. It does not delete files or protect files already tracked by Git.
- `.git/`: Git's internal history and configuration directory, generated by `git init`. Let Git manage its contents.

See [ROADMAP.md](ROADMAP.md) for the next steps. No Pomotroid source has been copied or modified.

## References

- [Pomotroid repository](https://github.com/Splode/pomotroid)
- [Microsoft WPF overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/)
- [Windows AppBar guide](https://learn.microsoft.com/en-us/windows/win32/shell/application-desktop-toolbars)
