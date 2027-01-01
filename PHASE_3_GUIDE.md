# Phase 3 — settings, tray and display usage

## Run and exit

```powershell
cd "C:\Users\aring\OneDrive\Documents\Coding Projects\PomoBar"
dotnet run --project .\PomoBar.Wpf\PomoBar.Wpf.csproj
```

PomoBar now lives in the Windows notification area (system tray), including its hidden-icons overflow. Its information icon opens a menu: Show/hide PomoBar, connection status, Settings, Reconnect, Exit. Double-click also opens Settings. Right-click a visible strip for Settings or Exit. Bars no longer add taskbar buttons. Exit from a strip or the tray exits the whole host and releases all reservations.

## Follow Pomotroid

Follow Pomotroid is enabled by default. Every two seconds, the tray host checks for a Pomotroid process in the same Windows session. Bars appear when it runs and disappear, releasing space, when it exits. Closing a Pomotroid window that merely minimizes it to its tray does not count as exiting the process. A WebSocket failure does not count as process exit either; it shows offline or hides the bar according to your separate preference.

The small PomoBar tray host stays running while the bars are closed. This is necessary to notice another Pomotroid launch. If you choose Exit PomoBar, start PomoBar again yourself, or opt into Windows startup. This app never replaces Pomotroid's shortcuts, starts/stops Pomotroid, or writes its files/database. It continues to use one WebSocket monitor for all displayed strips. Disable Follow to use the previous independent-bar behaviour.

## Settings

Open Settings through the tray or a strip's right-click menu. Edit height (5–50 scaled units), work/short-break/long-break/background colours (#RRGGBB), time visibility, shrink/fill direction, top/bottom edge, WebSocket port, hide-when-disconnected, display selection, following and optional startup. Save validates and applies the edits; Cancel leaves existing preferences alone. Restore defaults changes the form only until Save.

Preferences are saved in `%LOCALAPPDATA%\PomoBar\settings.json`, outside the source project. JSON serialisation means converting the settings object to readable named text fields, then reading them on the next launch. Corrupt/unsupported files load defaults with a warning and remain untouched until an explicit Save. A failed settings transaction restores the previous live configuration. A changed port cancels and awaits the previous connection before starting its replacement.

Appearance applies at Save, without restarting the host. Geometry edits release old reservations and negotiate new ones. An empty/offline bar remains empty in fill mode. Text switches between light and dark for the selected label background. At very small bar heights, hide time for a clean thin strip.

## Displays

Primary means Windows' primary display. Secondary means the other display chosen by its Windows device name; Both means primary plus that selected secondary. The list reflects currently attached displays. If the requested secondary is missing, PomoBar falls back to primary and checks again every two seconds. If more than two displays exist, select the desired secondary explicitly. Monitor device names are saved, rather than array positions; Windows can change names after driver/hardware changes.

Each visible display gets its own AppBar reservation, but all share a single timer view model and connection. Native bounds retain negative desktop coordinates. The 18-unit default scales with each window's DPI; display/DPI notifications trigger fresh placement. Physically verify mixed-scaling, unplug/replug and both-screen behaviour on your hardware. Auto-hidden or non-bottom Windows taskbars remain unsupported; bar docking itself can now be top or bottom.

## Windows startup (off by default)

Enable Launch PomoBar at Windows sign-in only if wanted. Saving that checkbox adds/removes only the PomoBar value in `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run`. No administrator privileges are required. The executable path is quoted. Startup uses the built executable at its current location: moving/deleting a development build breaks the entry. Turn startup off before moving the app, then enable it again from the new location. It is never enabled by tests or merely launching PomoBar. Windows may separately disable startup entries in Task Manager; the saved preference does not override that Windows decision.

Source: [Microsoft Run registry keys](https://learn.microsoft.com/windows/win32/setupapi/run-and-runonce-registry-keys). Display discovery uses the built-in [Windows Forms Screen API](https://learn.microsoft.com/dotnet/api/System.Windows.Forms.Screen). Windows Forms is part of the installed Windows Desktop runtime here, not a new NuGet package.

## New files and responsibilities

- SettingsWindow.cs: compact editable WPF form; validates before submitting a Save and surfaces failures.
- DesktopHost.cs: tray icon, shared monitor/view model, show/hide, reconnect, settings transaction, process/display checks and cleanup. It owns the lifetime even with no bars visible.
- DisplayCatalog.cs: Windows display discovery, stable ordering, device selection and missing-screen fallback.
- StartupRegistration.cs: reversible per-user startup entry, changed only on explicit settings changes.
- Phase3Checks.cs: settings form/host/visibility/selection tests with isolated test settings and no startup writes.
- Phase3DockingChecks.cs: real display reservations for top/bottom edges and changed heights, with cleanup in finally blocks.
- PHASE_3_GUIDE.md: this usage guide and manual verification checklist.

Existing AppSettings/SettingsStore add lifecycle/display preferences. TimerViewModel applies live options; MainWindow accepts shared state for production while retaining its independent test mode; AppBarService accepts per-window settings and monitor bounds. App creates one host instead of one self-contained window.

## Manual verification

1. Open Pomotroid and PomoBar. Find the tray icon; check Settings opens through both tray and strip. Keep startup unchecked during initial tests.
2. Change a colour and height, Save, and confirm the sleek strip updates without changing Pomotroid. Cancel another edit and confirm it does not apply. Restore defaults then Save. Restart PomoBar and verify persistence.
3. Enter invalid height/colour/port: expect a visible explanation and unchanged live settings.
4. Switch top/bottom and primary/secondary/both. Maximize a window on each selected screen. Check space is reserved only there and released on every switch.
5. Use tray Show/hide. Verify reserved space returns while hidden and is restored on show. Disconnect Pomotroid's WebSocket server without exiting its process; compare hide-when-disconnected on/off. Reconnect through the menu.
6. Exit the Pomotroid process, then reopen it while the PomoBar tray host remains running. Expect bars to follow within about two seconds. Exit PomoBar itself: all bars and its tray icon should disappear and work areas return. No automatic reopening is promised after fully exiting the host.
7. Test secondary unplug/replug and mixed DPI. These cannot be proven on a single-display test machine.
8. Only if desired after the other checks, enable startup, inspect its Windows Startup entry, then disable it and confirm removal. Actual sign-in/startup behaviour is a separate manual check.

Repeatable checks:

```powershell
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --settings
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --phase3
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj
# Exit PomoBar before these native desktop reservation checks.
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --docking
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --phase3-docking
```

## Verification and fixes

The new native position guard constrains only PomoBar's registered windows to their approved AppBar rectangle. It prevents WPF's cross-DPI startup positioning from moving a secondary strip above its reserved space. See [Microsoft WM_WINDOWPOSCHANGING](https://learn.microsoft.com/windows/win32/winmsg/wm-windowposchanging) and [WINDOWPOS](https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-windowpos). Tests passed on two real displays at 125%/100% scaling, including a negative vertical coordinate, top/bottom placement, 5/18/32-DIP heights, and complete work-area restoration. Engine-following orchestration was tested with simulated process status without controlling your engine.

25 storage, 29 phase-3 logic/UI/host, 40 original docking, and 31 dual-display/host lifecycle checks passed. Startup was never enabled and actual sign-in remains untested. Real unplug/replug, Pomotroid exit/relaunch, Explorer restart and fullscreen require the manual checklist. WPF/checks and console builds passed with zero warnings/errors.

Final GUI regression: all 46 original WPF checks passed after the rendering fixture was isolated from network callbacks. Total across the five suites: 171 passing checks. The user has now manually tested and confirmed Phase 3 works. Individual unreported scenarios are not separately claimed passed.
