# PomoBar

PomoBar is a planned Windows desktop application: a thin horizontal progress bar above the Windows taskbar showing the remaining Pomodoro session time from Pomotroid.

This is a beginner learning project using **C#, .NET 10, and WPF**. It is currently in the planning stage. There is no application to build or run yet.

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

`dotnet --info` encountered a service-manager access restriction in the assistant's sandbox. `dotnet new list wpf` encountered a user-profile write restriction there. SDK/runtime listing and direct inspection confirmed the components above, but a build has not been tested because no application has been created. These restrictions do not by themselves show a broken installation. No dependencies were installed.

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

The current [Pomotroid README](https://github.com/Splode/pomotroid#websocket-api) documents an optional WebSocket server, disabled by default, enabled under Settings > Advanced > WebSocket Server. It describes `getState`, state/round-change messages, and a default address of `ws://127.0.0.1:1314`. This is promising, but support must be checked against the user's installed Pomotroid version. Update frequency and pause/reset behavior must be verified before deciding how to request or interpolate state. Do not assume round-change events provide a continuous countdown. If the installed release lacks this interface, pause integration and investigate compatible releases rather than modify Pomotroid.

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
- `ROADMAP.md`: small milestones, learning goals, and completion checks.
- `.gitignore`: tells Git to leave generated build output, editor caches, and local settings out of future commits. It does not delete files or protect files already tracked by Git.
- `.git/`: Git's internal history and configuration directory, generated by `git init`. Let Git manage its contents.

See [ROADMAP.md](ROADMAP.md) for the next steps. No Pomotroid source has been copied or modified.

## References

- [Pomotroid repository](https://github.com/Splode/pomotroid)
- [Microsoft WPF overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/)
- [Windows AppBar guide](https://learn.microsoft.com/en-us/windows/win32/shell/application-desktop-toolbars)
