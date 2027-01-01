# Phase 3 implementation — user-confirmed

Historical handoff: use ROADMAP.md and RELEASE_VALIDATION.md for the current
release state. Later user instructions authorise installer/release publication;
older permission and next-step notes below describe the Phase 3 checkpoint only.

Prompts 8/9 and the explicitly authorised following/multi-display extensions are implemented and now user-confirmed. The user has authorised Phase 4 and verified local commits. No push is authorised. Read PHASE_3_GUIDE.md for commands, file explanations and the manual checklist; use ROADMAP.md for current work.

## Behaviour to preserve

Default look is the same slim 18-DIP Pomotroid-style strip. App creates one DesktopHost: one WebSocket monitor and shared TimerViewModel, a tray icon, settings form, and one AppBar per selected display. Follow mode defaults on and samples Pomotroid in this user's Windows session every two seconds. Bars close when the engine process exits; the small tray host remains to detect future launches. Fully exiting PomoBar stops following. Pomotroid minimize-to-tray is not process exit. No Pomotroid timer-control commands, files or database writes were introduced.

Settings Save validates, applies and persists; Cancel/Restore Defaults only affect the draft until Save. Failed settings saves/layout changes restore the prior live configuration. The port changes through cancellation/await/disposal of the old reader before replacement. Hide/show removes/restores reservations. Startup remains off by default and registry writes occur only when that checkbox is explicitly changed. Tests never enabled startup or wrote real user settings.

Display selection uses primary/selected-secondary/both and saved Windows device names, with primary fallback when secondary is absent. Native bounds support negative coordinates and per-window DPI. Both bars share the same model; do not add a separate polling loop per screen.

## Verified evidence

- WPF/checks and console builds: zero warnings/errors.
- 25 settings storage checks passed.
- 29 new phase-3 checks passed: visibility rules, selection/fallback, live formatting, settings form Save/Cancel/Restore Defaults, host persistence/reconnect and disposal.
- 40 original real-desktop docking checks passed.
- 31 new real-desktop phase-3 docking checks passed on TWO actual displays, DPI 120 (125%) and 96 (100%), with secondary origin y=-181. Checked bottom 18 DIPs, top 32 DIPs, bottom 5 DIPs, shared model and restoration of both work areas. Actual host show/hide and engine-following were tested with a supplied simulated process-status callback; Pomotroid itself was not stopped or restarted.
- Final original WPF regression result is recorded in PHASE_3_GUIDE.md after execution.

A real cross-DPI issue was found and fixed: WPF moved the secondary toolbar into the reduced work area, above its reserved rectangle. AppBarService now constrains WM_WINDOWPOSCHANGING to the shell-approved rectangle, queues DPI updates during placement, restores the position after startup layout, and reports only approved moves to the shell. Both displays passed all height/edge cases after the fix. AppBarNative.WindowPosition mirrors Windows' native WINDOWPOS layout.

The old rendering test raced its real port-refusal callback against sample data. It now uses a controlled shared view model. Connection cancellation/recovery remain covered independently; the revised test no longer claims a pending connection for its purely visual window.

## Still manual, not claimed passed

Actual tray icon gestures; real Pomotroid exit/relaunch; unplug/replug; Windows sign-in/startup registration; Explorer restart and real fullscreen apps. These are user verification tasks, not missing implementations. Auto-hidden/non-bottom Windows taskbars remain explicitly unsupported. No startup entries were enabled, display settings changed, or engine process controlled during testing.

## Next session

Proceed through Phase 4 in the development guide, beginning with code review and tests. Do not enable startup automatically or imply the fully exited host can observe another application's launch.

Final result: all 46 original WPF checks passed. All five suites total 171 passing checks. The user has now confirmed the milestone overall; individual unreported manual scenarios remain unconfirmed.
