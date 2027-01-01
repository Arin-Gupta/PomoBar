# Phase 3 continuation — unfinished user request

## Authorisation and priorities

The user confirmed docking and appearance work and authorised committing appropriately, completing DEVELOPMENT_GUIDE.md prompts 8 and 9, and adding two explicit extensions: follow Pomotroid opening/closing, and show the bar on the first display, second display, or both. Preserve the simple 18-DIP default appearance. Pomotroid remains the sole timer engine. Do not modify Pomotroid. No push is authorised. The user explicitly requested a committed checkpoint and exact handoff if a session/usage limit interrupts completion.

## Saved checkpoint — what actually exists

Milestones 6/7 are now user-confirmed overall; individual unreported manual scenarios remain unconfirmed. Existing docking/appearance code is unchanged by this checkpoint.

Prompt 8 is STARTED, not complete:

- PomoBar.Wpf/AppSettings.cs defines validated settings: version, height 5–50, four #RRGGBB colours, show time, shrink/fill, top/bottom edge, port, hide when disconnected. Defaults retain the existing appearance.
- PomoBar.Wpf/SettingsStore.cs reads/writes JSON at LocalApplicationData/PomoBar/settings.json. Missing files return defaults without writing. Invalid/unreadable/oversized files return defaults and a warning without overwriting the original. Save validates first, writes/flushed a unique temporary file, then replaces the destination.
- PomoBar.Wpf.Checks/SettingsChecks.cs tests storage and validation in ignored artifacts/settings-checks. Program.cs adds --settings to run them. No real user settings were written by tests.
- These classes are NOT wired to App/MainWindow. There is no Settings menu/window yet. Do not tell the user that editable preferences, tray, startup, following, or multiple displays are implemented.

Executed: all 25 settings checks passed. Initial checks caught missing InvalidDataException recovery; that was fixed and the suite rerun successfully. Record the final GUI regression result before closing the session. No native placement code changed, so native docking tests need rerunning when live settings/monitor changes are introduced.

## Exact next implementation sequence

1. Finish prompt 8's settings window. Read DEVELOPMENT_GUIDE.md prompts 8/9 and current MainWindow/AppBarService/TimerViewModel first. Use the AppSettings/SettingsStore records; surface load warnings and save failures. Apply only validated settings. Provide Restore Defaults and Cancel without saving. Explain every new file. Keep interface small and consistent with Appearance.xaml.
2. Wire appearance and progress options into TimerViewModel and MainWindow. Keep the last verified snapshot to reformat after a colour/direction edit. Empty/disconnected progress must stay empty even in fill direction. A changed port must cancel and await the old monitor before starting exactly one replacement. Height/top-bottom edits must renegotiate reservations, and rollback visibly if placement fails.
3. Finish prompt 9 in a separate tested checkpoint. Use an explicit application lifetime (not OnLastWindowClose) and a system tray icon/menu: Show/Hide, connection status, Settings, Reconnect, Exit. Hide/disconnect-hide must release reservations; show must re-register. Exit must cancel monitors, close settings/windows, release all AppBars, dispose icon and mutex. Remove taskbar clutter once tray access is verified.
4. Optional Windows startup must default off and must not be enabled during testing. Use a reversible per-user registration, validate its command/path, surface errors and document removal. Rebuilding/moving a development executable can invalidate a startup path; document this limitation. Never silently enable startup to satisfy following.
5. Implement the explicitly requested Pomotroid lifecycle behaviour. Opening arbitrary Pomotroid shortcuts cannot start a fully terminated PomoBar by itself. Investigate and explain a small resident tray host (bars appear/disappear with the real Pomotroid process while host remains), versus a clearly labelled combined launcher or user-enabled startup. Do not equate WebSocket unavailability with process exit: the server can be disabled or restarting. Scope detection to this user's session and debounce restarts. Do not start/close/control Pomotroid without separate user instruction. Explain any resident process accurately rather than claiming PomoBar fully exits then magically relaunches.
6. Add first-display / second-display / both selection. Enumerate monitors with stable device IDs and primary labels; avoid assuming monitor array order or positive coordinates. Refactor AppBarService to accept a monitor rectangle and selected edge/height. Maintain one strip/reservation per selected display and one shared timer connection/state. Do not duplicate polling per monitor. Handle disconnect/reconnect of displays with a documented primary fallback. Remove the current hardcoded primary/bottom validation only with equivalent supported-layout safeguards; auto-hide remains a separate unsupported case unless deliberately tested.
7. Verify monitor geometry, negative coordinates, mixed DPI, per-display work-area reservation/restoration, selection changes, unplug/replug, top/bottom, hide/show, port changes, settings corruption, startup-off behaviour, tray cleanup, duplicate instance prevention, following start/stop. Run existing 46 WPF and 40 native docking checks plus new meaningful cases; use real desktop access for native shell tests. Do not change user's display/taskbar/startup settings for tests automatically.
8. Commit verified prompt checkpoints separately. Update README/ROADMAP/HANDOFF and give runnable PowerShell instructions and manual checklist. Do not mark phase 3 complete until all requested work is implemented and verified; distinguish actual multi-monitor checks from mathematical/simulated ones.

## Commands

```powershell
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --settings
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj
# Close PomoBar before native reservation tests; real desktop access is needed.
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --docking
```

## Research already done

Windows negotiates an AppBar's proposed edge/rectangle; use the shell's returned rectangle for each selected monitor. See [ABM_QUERYPOS](https://learn.microsoft.com/windows/win32/shell/abm-querypos) and [ABM_SETPOS](https://learn.microsoft.com/en-us/windows/desktop/shell/abm-setpos). [Win32_ProcessStartTrace](https://learn.microsoft.com/previous-versions/windows/desktop/krnlprov/win32-processstarttrace) provides process-start events, but no WMI dependency or watcher has been added. Evaluate built-in .NET process polling vs native events before choosing complexity. A watcher must already be running to observe a future launch.

Final checkpoint verification: all 25 settings checks and all 46 existing WPF checks passed. WPF/checks build succeeded with zero warnings/errors. Native docking checks were not rerun because docking code was not changed. No real user settings were written; only ignored test artifacts were created.

## User verification and pause

The user ran --settings in their own PowerShell terminal from the project root and supplied the complete result: ALL 25 SETTINGS CHECKS PASSED. The initial path error was resolved by changing to the project folder; it was not an application failure. Code checkpoint: 2ed61a6. Existing GUI regression evidence is 46 passing checks and a zero-warning/error build, recorded above. User requested committing all work and pausing for approximately two hours. Resume with steps 1–2 above (complete prompt 8), then prompt 9 and the authorised lifecycle/multi-monitor extensions. No automatic development or Windows setting changes are scheduled. Phase 3 remains unfinished.
