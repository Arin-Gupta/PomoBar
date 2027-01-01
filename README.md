# PomoBar

A slim Windows progress bar that keeps your Pomotroid session visible while you work.

PomoBar reserves a strip of desktop space through the Windows AppBar API, so normal maximized windows leave room for it. The bar follows Pomotroid's time, changes colour for work and breaks, and stays out of your taskbar.

[Download for Windows x64](https://github.com/Arin-Gupta/PomoBar/releases/latest) · [Setup guide](#install) · [Release notes](RELEASE_NOTES.md)

PomoBar is an **independent, unofficial companion** to [Pomotroid](https://github.com/Splode/pomotroid). Pomotroid supplies the timer; PomoBar does not include a separate timer engine.

## Features

- Live remaining time and shrinking or filling session progress.
- Work, short-break and long-break colours, with explicit paused/offline feedback.
- Top or bottom docking with real desktop-space reservation.
- Primary, selected secondary, or both displays, sharing one timer connection.
- Adjustable height, colours, time visibility and disconnection behaviour.
- System-tray controls: Show/hide, Settings, Reconnect and Exit.
- Follow mode: bars appear/disappear with the Pomotroid process while PomoBar's tray host remains running.
- Optional launch at Windows sign-in, disabled by default.
- Local JSON preferences, automatic connection recovery and duplicate-instance prevention.

## Screenshots

![PomoBar showing a half-full work session with 12:30 remaining](docs/images/progress-preview.png)

Rendered application preview with sample timer data. On your desktop the strip spans the selected display; this preview does not show Windows docking.

## Install

### 1. Download and set up Pomotroid

1. Open the official [Pomotroid releases](https://github.com/Splode/pomotroid/releases). PomoBar was developed and manually checked with **Pomotroid 1.7.1**; other versions are not yet verified.
2. For that version on Windows x64, download `Pomotroid_1.7.1_x64-setup.exe` from the [v1.7.1 release](https://github.com/Splode/pomotroid/releases/tag/v1.7.1), then follow its installer. Pomotroid also provides a portable `pomotroid.exe` there.
3. Open Pomotroid, then **Settings > Advanced > WebSocket Server**. Enable the server and leave the port at **1314**, or enter your chosen port in both apps.

PomoBar connects only to `ws://127.0.0.1:1314/ws` (this computer). It requests `getState` about once per second; it never starts, pauses, resets or writes Pomotroid's timer, files or database.

### 2. Download and run PomoBar

Requirements: **Windows 11 x64**, a visible bottom Windows taskbar, and Pomotroid's enabled local WebSocket server. Other Windows versions and ARM64 are not validated.

1. Open [PomoBar releases](https://github.com/Arin-Gupta/PomoBar/releases/latest) and download **`PomoBar-1.0.0-win-x64-setup.exe`**. Run the installer, then launch **PomoBar** from the Start menu. Installation is for your Windows account and does not require administrator privileges.
2. Prefer a portable copy? Download **`PomoBar-1.0.0-win-x64.zip`**, extract the entire ZIP to a permanent folder you own, and double-click **`PomoBar.Wpf.exe`**. Keep its licence and notice files. GitHub's automatic “Source code” ZIP is for developers, not the runnable application.
3. Both packages include .NET; users do not need the .NET SDK or a separate runtime installation. Exit an existing PomoBar before installing or upgrading.
4. Look for PomoBar's information icon in the Windows notification area, including its hidden-icons overflow. Open Pomotroid: the strip appears by default when that process is running.

The installer adds a Start menu shortcut and a Windows Installed apps entry; a desktop shortcut is optional. It does not enable sign-in startup or install Pomotroid. Both builds are unsigned, so Windows security policy may warn or block them. Do not disable Windows protection to run them; retain the message if reporting a problem. Clean-machine verification remains on the [manual checklist](TESTING.md).

Optional integrity check after extraction:

```powershell
Get-FileHash .\PomoBar.Wpf.exe -Algorithm SHA256
```

Compare with `SHA256SUMS.txt` and the checksum published with the release. A checksum detects changed bytes; it does not establish the publisher's identity or replace code signing.

## Use PomoBar

Start both apps in either order. PomoBar shows the most recent Pomotroid reading, usually within one poll. A five-second operation timeout and three-second retry delay handle unavailable connections. A grey empty strip with `Offline --:--` is not a live timer.

Right-click a strip for **Settings** or **Exit PomoBar**. The tray menu also provides **Show / hide**, connection status, **Reconnect**, and **Exit**. Double-click the tray icon to open Settings. Hiding a strip returns its reserved space; showing it reserves space again.

Follow mode checks for Pomotroid approximately every two seconds. Closing Pomotroid to its tray does not exit its process. The small PomoBar host remains in the tray after Pomotroid exits so it can notice another launch. After choosing **Exit PomoBar**, you must launch PomoBar again yourself, or use optional Windows startup.

## Configuration

Open Settings, edit values, then choose **Save**. **Cancel** discards the draft. **Restore defaults** fills the form; changes apply only after Save.

| Option | Default / range |
| --- | --- |
| Height | 18 device-independent pixels; 5–50, scaled per display |
| Work / short break / long break | `#FF4E4D` / `#05EC8C` / `#0BBDDB` |
| Background | `#2F384B`; colours accept `#RRGGBB` |
| Remaining time | Shown; can be hidden for a very thin bar |
| Progress | Shrinks toward empty; optionally fills |
| Docking | Bottom; optionally top |
| Displays | Primary; selected secondary or both available |
| WebSocket port | 1314; valid ports 1–65535 |
| Hide while disconnected | Off |
| Follow Pomotroid | On |
| Launch at Windows sign-in | Off; explicit opt-in |

Preferences live in `%LOCALAPPDATA%\PomoBar\settings.json`. Corrupt or unsupported settings load safe defaults with a warning and remain untouched until you save. Settings are local; PomoBar does not add an account, analytics or a cloud service.

Startup adds only PomoBar's value to the current user's Windows Run key. Before moving/upgrading the executable, disable startup, exit PomoBar, move/extract the new version, then enable startup from the new location if desired. Startup launches PomoBar at sign-in, not Pomotroid.

To uninstall an installed copy: exit from the tray, then use **Windows Settings > Apps > Installed apps > PomoBar > Uninstall**. Its matching startup entry is removed and preferences are preserved. For a portable copy, disable startup if enabled, exit, then delete the extracted folder. Delete `%LOCALAPPDATA%\PomoBar` only if you also want to remove preferences. Pomotroid is managed separately.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Nothing visible | Look in the tray overflow. Open Pomotroid, use Show/hide, or disable Follow in Settings. Check display selection and hide-while-disconnected. |
| Offline / no time | Enable Pomotroid's WebSocket server, match ports, then wait for a retry or choose Reconnect. Older Pomotroid versions may lack the API. |
| No extra bar after another launch | One instance per Windows session is intentional. Use the existing tray icon. |
| Docking warning | Use a visible bottom Windows taskbar. Auto-hide and other taskbar edges are unsupported even when PomoBar itself docks at the top. |
| Missing selected monitor | PomoBar falls back to primary until the saved device returns. Windows may rename devices after driver changes. |
| Bar remains after closing Pomotroid's window | Pomotroid can keep running in its tray. Choose Quit/Exit from Pomotroid's tray menu; bars should disappear within about two seconds. |
| Build says executable is in use | Exit that build through the tray before rebuilding it; Debug and Release use separate folders. |
| Windows blocks the executable | The build is unsigned. Record the policy message; do not change security settings as a workaround. |
| Unexpected gap after an abnormal exit | Normal Exit releases reservations. If Explorer retains a gap, save work before manually restarting Explorer or signing out. |

## Known limitations

- Tested locally with Pomotroid 1.7.1 and Windows 11 x64. Broad version/hardware compatibility is not established.
- Auto-hidden or non-bottom Windows taskbars are unsupported. Other desktop AppBars can affect strip placement.
- Physical hot-plug, real scaling changes, sign-in, Explorer restart, sleep/wake and exclusive fullscreen require the separate manual checks. Simulated notification tests do not prove all of these scenarios.
- Follow mode needs the PomoBar tray host running; it does not install a service or modify Pomotroid's shortcuts.
- Default colours/fonts match Pomotroid's dark appearance. Automatic tracking of custom themes is not implemented; choose colours manually.
- The timer API cannot distinguish completed work rounds from skipped rounds. The console prototype labels this explicitly.
- Native runtime files are extracted to the user's temporary .NET cache on first launch of the single-file executable. See [Microsoft's single-file documentation](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview).

## Development

The stack is **C#, .NET 10, WPF/XAML, built-in WebSockets/JSON and the Windows AppBar API**. Windows Forms supplies tray/display APIs within the Windows Desktop framework. No external NuGet application packages are required.

Install the [.NET 10 SDK for Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows) and Git, clone the repository when you have access, then run these commands from its root:

```powershell
dotnet run --project .\PomoBar.Wpf\PomoBar.Wpf.csproj
# Original console prototype:
dotnet run --project .\PomoBar.Console\PomoBar.Console.csproj
# Automated builds and checks:
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Test.ps1
# Add native desktop checks after exiting PomoBar:
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Test.ps1 -IncludeDesktop
# Build/test/package a standalone release ZIP locally:
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Package.ps1
# Installer (requires the Inno Setup 6 compiler; use the folder printed above):
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Build-Installer.ps1 -PackageDir "<portable folder>" -Compiler "<path to ISCC.exe>"
```

The script policy option applies only to that PowerShell process. It does not change the saved system policy. The first package build downloads official .NET runtime packs from NuGet. Generated binaries, test settings and ZIPs stay under ignored `bin/`, `obj/` and `artifacts/` folders.

Release mode builds for normal use; Debug keeps information useful while stepping through code. Self-contained deployment includes .NET and is larger; framework-dependent deployment is smaller but requires a compatible installed Windows Desktop runtime. The release uses an untrimmed, self-contained Windows x64 single-file build, plus documentation/licences. [Microsoft deployment reference](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview)

| Project / document | Purpose |
| --- | --- |
| `PomoBar.Wpf/` | Graphical app, settings, tray host, native docking |
| `PomoBar.Console/` | Original reader; its connection/state source files are reused by WPF |
| `PomoBar.Wpf.Checks/` | Automated executable checks with a local fake WebSocket server |
| [TESTING.md](TESTING.md) / [CODE_REVIEW.md](CODE_REVIEW.md) | Repeatable tests, manual checklist and review findings |
| [RELEASE_GUIDE.md](RELEASE_GUIDE.md) / [RELEASE_VALIDATION.md](RELEASE_VALIDATION.md) | Packaging, publication steps and actual verification results |
| [ROADMAP.md](ROADMAP.md) / [VISION.md](VISION.md) | Current milestones and longer-term ideas |
| [PHASE_3_GUIDE.md](PHASE_3_GUIDE.md) | Detailed settings/tray/display explanations |
| [CONSOLE_GUIDE.md](CONSOLE_GUIDE.md), [WPF_GUIDE.md](WPF_GUIDE.md), [DOCKING_GUIDE.md](DOCKING_GUIDE.md) | Historical learning and implementation notes |

## Future direction

Finish packaged-build acceptance and publish v1.0.0 first. Possible later work includes custom-theme tracking, wider taskbar/hardware support and keyboard shortcuts. Study-task records and optional Anki integration remain separate future objectives, not features of this release.

## Licence and acknowledgements

PomoBar is licensed under the [MIT licence](LICENSE), selected by its author. Bundled fonts and runtime components retain their own notices; see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

Thanks to [Splode and the Pomotroid contributors](https://github.com/Splode/pomotroid) for Pomotroid, and GitHub for Mona Sans. PomoBar is not affiliated with or endorsed by those projects. Pomotroid is downloaded separately and is never modified by PomoBar.
