# Historical console and learning notes

This is the original README, retained as development history. For the current
v1.0.0 graphical app, installation, settings and limitations, use README.md.
Historical status labels below are not the current release checklist.
# PomoBar

**Current interface:** settings, tray controls, Pomotroid-following and primary/secondary/both-display support are implemented. Start with [PHASE_3_GUIDE.md](PHASE_3_GUIDE.md) for current usage and verification; older milestone notes below retain learning history.

PomoBar is a Windows desktop application: a thin horizontal progress bar above the Windows taskbar showing the remaining Pomodoro session time from Pomotroid.

This is a beginner learning project using **C# and .NET 10**, with a WPF graphical app and the original console reader. See [WPF_GUIDE.md](WPF_GUIDE.md) for GUI run instructions, file explanations, and verification.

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

If the connection fails, check that Pomotroid is open, its WebSocket server is enabled, and the ports match. If your Pomotroid has no such setting, check its version: older releases may not offer this API. A connection failure, five-second timeout, or invalid timer reply shows `Connection: Unavailable` and an explanation. Earlier readings in terminal history are no longer live. The app disposes the old connection, waits three seconds, and tries again automatically. You can start PomoBar before Pomotroid or close and reopen Pomotroid without restarting PomoBar. Press Ctrl+C to stop, including while it is waiting to reconnect.

### How the files work

- `PomoBar.Console/PomoBar.Console.csproj` is the project recipe: build a console executable targeting .NET 10, with nullable-reference checks enabled. It has no external package dependencies.
- `PomoBar.Console/Program.cs` is the entry point. It starts the monitor and prints fresh readings or unavailable messages. It handles Ctrl+C. `await` lets it wait for an operation without blocking a thread; a cancellation token is a stop signal passed to those operations.
- `PomoBar.Console/PomotroidMonitor.cs` manages the read/retry loop. It creates a fresh client for each attempt, polls once per second while connected, and waits three seconds after a failure. `Action<T>` is a callback: a method supplied by the caller to receive each reading or connection problem. It has no console or WPF dependencies; a future WPF caller must arrange its UI updates on the UI thread.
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
- Close Pomotroid: the app should report unavailable and stop producing live readings. Reopen Pomotroid and wait for the next automatic connection attempt. Press Ctrl+C to check shutdown without stopping Pomotroid.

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

Initial setup encountered sandbox restrictions with `dotnet --info` and WPF template listing. The console prototype is a separate build check; the WPF build and real-window checks have now passed (see WPF_GUIDE.md). No external packages were added.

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
- `DEVELOPMENT_GUIDE.md`: the supplied development prompts, current stage mapping, and Objective 1 scope corrections. Follow its milestone order one stage at a time.
- `VISION.md`: long-term objectives and scope boundaries.
- `AGENTS.md`: persistent instructions for coding agents, including beginner-friendly explanations, milestone scope, testing honesty, and permission before commits or uploads.
- `.gitignore`: tells Git to leave generated build output, editor caches, and local settings out of future commits. It does not delete files or protect files already tracked by Git.
- `.git/`: Git's internal history and configuration directory, generated by `git init`. Let Git manage its contents.

See [ROADMAP.md](ROADMAP.md) for the next steps. No Pomotroid source has been copied or modified.

## References

- [Pomotroid repository](https://github.com/Splode/pomotroid)
- [Microsoft WPF overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/)
- [Windows AppBar guide](https://learn.microsoft.com/en-us/windows/win32/shell/application-desktop-toolbars)

## Reliability stage: user-confirmed

The console reliability stage (guide milestone 4) is user-confirmed. The graphical stage is user-confirmed. Current work is docking and visual refinement (guide milestones 6 and 7). A WPF window has since been implemented; see WPF_GUIDE.md. Automatic recovery uses the existing five-second operation timeout and a three-second retry delay. Invalid or incompatible replies also trigger retries with an explanation; retries cannot fix an incompatible protocol or incorrect port. Unknown session types are rejected rather than displayed as a valid live reading.

`async` and `await` allow operations such as waiting for a reply or retry delay to pause the method without tying up a thread. The cancellation token carries the Ctrl+C stop signal through connections, reads, and delays. `try`/`catch` handles expected failures; `await using` releases each connection before another is created. The monitor never creates its own countdown: every displayed reading comes from Pomotroid. Zero durations already produce `00:00`; elapsed values beyond the total clamp to zero. There is no progress division yet, so this stage introduces no division-by-zero path.

Manual verification (run from the project root):

```powershell
dotnet run --project .\PomoBar.Console\PomoBar.Console.csproj
```

1. Start PomoBar while Pomotroid is closed. Expect unavailable and a retry message approximately every three seconds (a non-responsive connection can add the five-second timeout).
2. Open Pomotroid with its WebSocket server enabled. Without restarting PomoBar, expect fresh readings on the next successful attempt.
3. Start, pause, resume, and restart a session. Compare time with Pomotroid within about one second. Paused time should stay still; restart should restore the duration.
4. Advance through work, short break, long break, and the next work cycle. Compare session, status, round, and completed/skipped count. A full sequence reset should clear the count.
5. Close Pomotroid while readings are appearing. Within the next poll or five-second timeout, expect unavailable and no new live readings. Reopen it and verify automatic recovery. Repeat once.
6. Press Ctrl+C while connected, then rerun and press it during a retry delay. Both should print `Stopped.` and exit without affecting Pomotroid. Also try shutdown while a connection is still pending.
7. Run with `-- 1414` (assuming nothing is serving that port). Expect retries and a port reminder. Ctrl+C, then rerun on the correct port. Run with `-- 0`: expect usage help and immediate exit.

Terminal output is an append-only history; old timer blocks remain visible, but unavailable messages explicitly mark them as historical. This is still a console prototype. The user confirmed live recovery works.

Verification for the reliability implementation: `dotnet build PomoBar.Console/PomoBar.Console.csproj --no-restore` succeeded with zero warnings and zero errors. A temporary simulated-server harness was created under ignored `PomoBar.Console/obj/ReliabilityChecks/` to exercise unavailable startup, disconnect/malformed/timeout recovery, retry delays, timer transitions, invalid snapshots, and cancellation. Execution was blocked before any check ran by Windows Application Control (`0x800711C7`, loading the compiled PomoBar.Console assembly), including a run outside the sandbox. No simulated checks or live Pomotroid recovery checks are claimed as passed for this stage. The harness is local build output, will not be committed, and is not a permanent test suite. On this machine, if application execution is permitted, it can be run with:

```powershell
dotnet run --project .\PomoBar.Console\obj\ReliabilityChecks\ReliabilityChecks.csproj
```

If the regular app command also reports an Application Control error, retain that error for troubleshooting; runtime verification remains blocked until the machine allows the built app to run.


## Graphical interface — Prompts 5A and 5B

Implemented a normal WPF window with live time, session, progress, and connection state. See [WPF_GUIDE.md](WPF_GUIDE.md) for all new files, concepts, tests, and Smart App Control research. Initial automated verification: 18 WPF checks passed, including real rendered full/half/empty widths and closing during a pending connection. User GUI verification remains pending.

Prompt 5B adds bounded visual transitions between received running values. Important changes and exact progress boundaries snap immediately; unavailable clears the display. See WPF_GUIDE.md for the formula, animation policy, manual checklist, and Smart App Control re-enabling guidance. User confirmation of live graphical behaviour remains pending.

Final verification for prompts 5A/5B: both console and WPF builds passed with zero warnings/errors; all 42 WPF checks and 15 console reliability checks passed. Live GUI user verification remains pending. No push was performed.

## Docked desktop strip — current interface

The graphical milestone is user-confirmed. The WPF app now reserves an 18-DIP strip above the primary monitor's visible bottom taskbar using Windows' AppBar API. Normal maximized windows leave room for it. It uses Pomotroid's default dark palette and Mona Sans typography; Pomotroid remains the timer engine.

```powershell
dotnet run --project .\PomoBar.Wpf\PomoBar.Wpf.csproj
```

Right-click the strip and choose Exit PomoBar. You may also select its taskbar entry and press Alt+F4. Hover for session/connection details. Pause shows Paused; unavailable time shows Offline --:-- and an empty fill. A duplicate launch exits without reserving another strip.

Read [DOCKING_GUIDE.md](DOCKING_GUIDE.md) for the 6A plan, all native/appearance files, checks, supported layout, safe testing, editable appearance values, and recovery steps. [WPF_GUIDE.md](WPF_GUIDE.md) retains the earlier learning notes; its normal-window screenshots/instructions describe milestone 5, not the current docked layout. [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) records the bundled fonts and license.

Auto-hidden/non-bottom taskbars and secondary-monitor docking are unsupported in this milestone. Real scaling/resolution changes, Explorer restart, sleep/wake and exclusive fullscreen remain manual verification tasks even though relevant handlers are implemented. Automatic matching of custom Pomotroid themes is still future work. Docking and appearance await user confirmation; no push was performed.

## Phase 3 settings foundation checkpoint

Settings model/storage code and 25 storage checks now exist, but the app does not load or apply these settings yet. AppSettings.cs describes validated preferences; SettingsStore.cs translates them to/from JSON (serialisation) and saves a complete replacement file only after validation. SettingsChecks.cs tests these behaviours in ignored artifacts. No user settings, Windows startup entries, or display settings were changed. Settings UI, tray controls, Pomotroid-following and multi-monitor selection remain unfinished; see [PHASE_3_HANDOFF.md](PHASE_3_HANDOFF.md).

## Phase 3 interface — settings and tray host

The settings window, tray host, Pomotroid process-following and selected-display docking are implemented. See [PHASE_3_GUIDE.md](PHASE_3_GUIDE.md) for current commands, controls, file explanations and verification. Follow mode leaves a small tray host running when bars disappear; fully exiting that host stops launch detection. Startup remains off by default. The earlier storage-only checkpoint notes above are historical. User verification is still pending.
