# WPF development notes: prompts 5A and 5B

> The user has confirmed milestone 5. The current app is the docked strip from milestones 6/7; see [DOCKING_GUIDE.md](DOCKING_GUIDE.md). Normal-window instructions below are retained as learning history.

## Run the graphical app

Open PowerShell (VS Code is optional), then run:

```powershell
cd "C:\Users\aring\OneDrive\Documents\Coding Projects\PomoBar"
dotnet run --project .\PomoBar.Wpf\PomoBar.Wpf.csproj
```

Open Pomotroid and enable Settings > Advanced > WebSocket Server, port 1314. You may start either app first. For a custom port, append `-- 1414` to the command. Close PomoBar with its title-bar X or Alt+F4; it cancels monitoring and cleans up its connection. Pomotroid keeps running.

The original console command still works. Neither app sends timer-control commands to Pomotroid. This is a normal resizable window; desktop docking belongs to the next milestone.

## What 5A builds

A live horizontal bar, remaining-time label, session label, running/paused/stopped text, and connection status. Work is #FF5C5C, short break #4ADE80, long break #60A5FA, and the window background #202020. Unavailable time becomes --:-- and the bar becomes empty and grey; the app automatically retries. Detection can take the next poll plus the existing five-second operation timeout.

## Every new file

| File | Purpose |
| --- | --- |
| PomoBar.Wpf/PomoBar.Wpf.csproj | Build recipe for a .NET 10 Windows GUI. Its Compile links reuse the three existing connection/state files directly; no duplicated implementation or external packages. |
| PomoBar.Wpf/App.xaml | WPF application definition and shutdown policy. |
| PomoBar.Wpf/App.xaml.cs | Starts one window and validates the optional port argument. |
| PomoBar.Wpf/MainWindow.xaml | Declares the window layout, text bindings, colours, and progress-bar template. |
| PomoBar.Wpf/MainWindow.xaml.cs | Connects the window to the existing monitor and cancels/awaits cleanup on close. |
| PomoBar.Wpf/TimerViewModel.cs | Converts a timer reading into display properties, colour, and remaining fraction. |
| PomoBar.Wpf.Checks/PomoBar.Wpf.Checks.csproj | A small executable for Windows-specific checks, referencing the WPF app with no test packages. |
| PomoBar.Wpf.Checks/Program.cs | Checks calculations, labels, bindings, actual rendered fill widths, and window shutdown. Opens a short-lived real test window. |
| WPF_GUIDE.md | This beginner guide, file map, verification steps, and research notes. |

Generated bin/obj folders and artifacts/wpf-preview.png are ignored build/test output. Do not edit them. Compile links mean the GUI compiles the existing source files without referencing the console executable. We can extract a shared library later if the project needs one.

## Concepts in plain language

- **WPF** is the Windows interface toolkit supplied with .NET.
- **XAML** is the markup that describes controls (text labels, bars) and their layout. C# supplies their behaviour.
- A **view model** prepares information for the screen. Here it calculates text and progress without opening a connection itself.
- **Data binding** connects a control to a property. PropertyChanged announces that properties changed, so the screen refreshes automatically.
- The **UI thread** is the thread responsible for controls. The **Dispatcher** routes updates to it. Network waits use async/await, so the window can still move, resize, and close while awaiting a reply.
- A **cancellation token** is a stop signal. Closing the window sends it through polling, connection waits, and retry delays. The window then awaits socket cleanup before exiting.
- A **commit** is a local saved checkpoint. A **push** uploads commits. Commits in this task do not imply a push.

## Progress mathematics

Remaining seconds = total seconds minus elapsed seconds, clamped at zero.
Remaining fraction = remaining seconds / total seconds, with zero for a zero-duration session.
The division uses a double (a number with a fractional part), so half becomes 0.5 rather than being rounded to zero. The bar's range is 0 to 1: 1 is full, 0.5 is exactly half, and 0 is empty. For a 25-minute session (1500 seconds), 750 seconds remaining gives 750 / 1500 = 0.5 = 50%.

Pomotroid supplies every reading. PomoBar does not run a second countdown.

## Verify 5A yourself

1. Run the graphical command above. Expect a normal window. Move and resize it while readings arrive.
2. Start, pause, resume, and restart Pomotroid. Compare time within approximately one second; check the status text too.
3. Change to a short break and long break; check labels and the green/blue colours.
4. Close Pomotroid. Expect unavailable, --:--, and an empty bar once the disconnect is detected. Reopen it and check automatic recovery.
5. Close PomoBar while connected, then while waiting for Pomotroid. It should exit normally without stopping Pomotroid.
6. Run the console command from README.md to confirm the original interface still works.

Run repeatable checks from the root with:

```powershell
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj
```

An optional read-only live smoke check opens the GUI for a few seconds, reports the reading, and closes it:

```powershell
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --live
```

## Smart App Control research

Your screenshot reports Windows 11 Home 26H2, build 26300.10251, and shows the On option available while Off is selected. Microsoft's current FAQ says recent Windows updates permit re-enabling Smart App Control from Windows Security without a clean installation. This updates the older blanket advice that switching it off necessarily requires reinstalling Windows to turn it back on.

After testing, open Windows Security > App & browser control > Smart App Control settings and select On if available; accept any Windows confirmation. This task does not change that setting for you. Device configuration can still affect availability; if Windows refuses, retain the message rather than using registry workarounds. An actual re-enable has not been tested here.

PomoBar is still unsigned and can be blocked again when protection is enabled. Turning protection back on does not make this build trusted; there is no per-app allow exception. Trusted signing remains separate future work.

Source: [Microsoft Smart App Control FAQ](https://support.microsoft.com/en-gb/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions), particularly the manual enable, disable, and individual-app sections. Research performed during this development session. Microsoft's other overview pages still contain older restrictions, so use the live settings and current FAQ rather than assuming every device behaves identically.

5A verification: WPF build succeeded with zero warnings/errors. All 27 WPF checks passed, including simulated-server polling, pause, session/colour changes, disconnection, automatic reconnection, and connected-window shutdown. All 15 local reliability checks passed after correcting the temporary harness's cancellation stopwatch to exclude initial connection refusal. The live Pomotroid smoke check reported unavailable both inside and outside the sandbox; live GUI verification is therefore pending.

## Prompt 5B: smoothing without a second countdown

`PomoBar.Wpf/RemainingProgressBar.cs` is the one additional application file for 5B. It extends WPF's ProgressBar with a Reading property, which receives an immutable ProgressUpdate (a record containing the target fraction and whether to animate). A dependency property is WPF's kind of property that supports binding and animation. Keeping the target and decision together prevents updates from being applied in the wrong order.

Only small forward changes within the same running round are smoothed. The maximum transition is 200 milliseconds at a requested 30 animation frames per second. Each animation replaces the previous one and ends at the received value. It does not run ahead to predict future time. There is no extra polling loop or permanent rendering callback. Windows' client-area animation preference is respected.

New sessions, first readings, reconnects, round/type/duration changes, restarts, pause/resume, large jumps, and exact full/half/empty values snap directly to the target. A pause or disconnect removes an active animation immediately upon receipt of the new state. Remaining-time text always displays the latest received value. Session colour changes on that same update. Because data is requested once per second, a Pomotroid action can take approximately one poll to reach the window; disconnections may require the operation timeout. During a normal 200 ms transition, the drawn fill briefly lies between the two most recent received values; it settles exactly on the target, with no accumulated drift.

### Verify 5B yourself

1. Start a fresh session: the bar should be full. During a running session, look for small, brief fill transitions.
2. Pause: the time and bar should stop once the paused reading arrives. Resume and check that they follow Pomotroid again.
3. Restart the current session: expect a full bar on the next reading, without a slow sweep from the old position.
4. Change sessions: expect the correct colour immediately when the new session is displayed.
5. Close Pomotroid during a transition: after disconnection is detected, expect --:-- and an empty grey bar. No old animation should restore the fill. Reopen and check recovery.
6. For exact half, full, empty, zero-duration, and interrupted-animation checks, run the WPF checks command above. It supplies controlled sample states and verifies the actual control. You do not need to wait through half a real session to test the arithmetic.
7. Close with X or Alt+F4 while connected or unavailable; then rerun to confirm a clean restart.

Automated checks use the real WPF control and a local fake WebSocket server. They exercise deterministic cases without changing Pomotroid. They supplement your live verification, not replace it. The checks project references the installed ASP.NET Core shared framework solely to host that fake server; the application itself has no ASP.NET dependency or new NuGet packages. No performance benchmark or exhaustive Windows scaling/accessibility test has been performed in this milestone.

Final 5B verification: the WPF and original console builds both succeeded with zero warnings and zero errors. All 42 WPF checks passed, including animation settling, pause interruption, reset, exact boundaries, disconnect interruption, and the simulated-server integration/reconnection path. All 15 console reliability checks passed earlier in this session. Live Pomotroid GUI verification remains pending because the endpoint was unavailable during assistant smoke checks; no live pause/round/reset checks are claimed. CPU use was not benchmarked. The user should perform the manual checks before marking milestone 5 complete.
