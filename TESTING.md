# Testing PomoBar

Run from the repository root on Windows with the .NET 10 SDK installed:

```powershell
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Test.ps1
```

This builds the console, graphical app and checks in Release mode, treats build
warnings as failures, and runs settings, host/form, WPF rendering/animation and
WebSocket protocol suites. A failure stops the script with an error. Test settings
and preview images are isolated under ignored `artifacts/`; startup is never enabled.
No test changes Pomotroid. The test project uses the SDK's ASP.NET Core framework
only for its local fake server; the shipped application does not depend on it.

For native desktop reservation checks, exit PomoBar through its tray first, then:

```powershell
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Test.ps1 -IncludeDesktop
```

Expect temporary windows and strips. Native checks need an interactive Windows
desktop and shell access; an agent sandbox or headless CI environment can reject
the taskbar query. That is not evidence that a user's taskbar is configured wrongly.
Native tests compare work areas before/during/after and clean up in `finally` blocks.
Results cover the displays actually present, not every possible monitor arrangement.

`-ExecutionPolicy RemoteSigned` applies only to that PowerShell process and permits
locally written scripts on machines whose default blocks scripts. It does not change
the saved Windows policy or override an organisation's enforced policy.

To run just the protocol suite after a build:

```powershell
dotnet run -c Release --no-build --project .\PomoBar.Wpf.Checks -- --protocol
```

Other suite flags: `--settings`, `--phase3`, `--docking`, `--phase3-docking`.
No flag runs the original WPF calculations/rendering/fake-server integration suite.
These are console-based checks; use these commands rather than `dotnet test`.

## Manual release checklist

Use the **extracted release ZIP**, not just `dotnet run`. Record Windows version,
Pomotroid version, monitor scaling and results. Prior user confirmation of Phase 3
does not automatically confirm this newly packaged executable.

- [ ] Extract to a permanent folder. Start `PomoBar.Wpf.exe` by double-clicking,
  without a terminal. Find its tray icon, including the hidden-icon overflow.
- [ ] Enable Pomotroid's WebSocket server; verify work, short/long break, pause,
  resume, restart and round changes. Compare time within approximately one poll.
- [ ] Close/reopen Pomotroid's actual process. Follow mode should remove/recreate
  bars within about two seconds while the PomoBar tray host remains running.
- [ ] Disable only Pomotroid's server, then re-enable it. Verify offline feedback,
  hide-while-disconnected, automatic recovery and the Reconnect menu item.
- [ ] Change height, colours, time visibility, progress direction and edge. Save,
  restart PomoBar and verify persistence. Cancel edits; try invalid values.
- [ ] Choose primary, secondary and both displays. Maximize Chrome/VS Code on
  each display. Verify reservations, Show/hide and full restoration after Exit.
- [ ] With three displays if available, unplug the saved secondary while leaving
  another attached: expect primary fallback, then restoration after reattachment.
- [ ] Change scaling/resolution and restore it. Check negative-coordinate and
  mixed-DPI arrangements; unplug/replug the secondary display.
- [ ] Try sleep/wake, Explorer restart and fullscreen apps. Record any behaviour
  that must be documented as a limitation. Never claim simulated notifications
  prove these real transitions.
- [ ] Launch a second copy: no additional strip or tray host should remain.
- [ ] If desired, enable startup from the permanent folder, sign out/in, then
  disable it and check removal. Tests do not perform this optional system change.
- [ ] On a separate Windows x64 machine without .NET installed, run the extracted
  package. This is the strongest check of the self-contained distribution claim.
- [ ] Check fonts, settings keyboard navigation and readability at your bar height.
  At five DIPs, hide time if it is too small to read.

If Windows blocks this unsigned build, retain the message and report the policy
or signing limitation. Do not turn off protection as a release-verification step.

## What the checks do not prove

For the installer, exit PomoBar first. Run setup, launch PomoBar from the Start
menu, check Settings and timer display, then exit and uninstall through Windows
Installed apps. Verify shortcuts and program files are removed, while saved
preferences remain. Reinstall for continued use. Startup must remain opt-in;
disable/re-enable it from the installed copy if an old portable path was registered.

Passing automated checks is evidence for the exercised cases, not a promise of
perfection. Real sign-in, hardware changes, exclusive fullscreen, security policy,
and clean-machine packaging remain distinct manual acceptance tasks. Keep unchecked
items visible in RELEASE_VALIDATION.md until they are actually verified.
