# Phase 4 code review

Scope: all application C#, XAML, native declarations, project files and existing
checks were reviewed before changing application code. Findings below distinguish
reproducible defects from configurations that still need manual verification.

## Findings and actions

| Severity | Finding | Evidence and action |
| --- | --- | --- |
| Medium, confirmed | A missing saved secondary display selected an unrelated secondary instead of the documented primary fallback. | The fallback in `DisplayCatalog.Select` applied even with an explicit device name. Fixed; regression checks cover a different secondary being present, Both mode, and the saved device returning. |
| Low, confirmed | Save could write a settings file larger than Load's 64 KB limit. | An unusually long device string reproduces this through `SettingsStore.Save`. Save now rejects oversized serialized output before replacing the old file; tests check preservation and temporary-file cleanup. |
| Test coverage gap | Protocol error and recovery tests existed mainly as temporary historical harnesses. | Added a permanent `--protocol` suite to the existing checks project. It uses a loopback fake server for fragmented/repeated replies, unrelated broadcasts, invalid/missing fields, message limits, binary messages, timeout, cancellation and recovery after bad data. |
| Manual verification risk | Real display hot-plug, Explorer restart, sign-in and exclusive fullscreen depend on Windows/hardware behaviour. | Native tests verify actual reservation/restoration and simulated notifications, not all physical transitions. Keep these on the release checklist; do not describe them as proven. |
| Operational limitation | A running build locks its executable; unsigned apps can be blocked by Windows policy. | Use a separate Release output, exit the app before overwriting it, and test the extracted distribution. Do not disable Windows security to make a release pass. |

No critical or high-severity defect was confirmed in this review. That is a review
result, not a guarantee that the software is free of bugs.

## Reliability and resource review

Remaining time clamps before unsigned subtraction, and zero total time produces
zero progress. A running round is the sole source of time: no independent countdown
can drift. Pause, restart and disconnect cancel smoothing immediately.

Each host has one WebSocket monitor shared by all bars. Failed sockets are disposed
and replaced, operations time out after five seconds, polling waits one second,
and retries wait three seconds. These waits yield rather than occupy a CPU thread.
Messages are limited to 64 KB and must contain required typed fields. Only
`getState` is sent. The protocol suite verifies these boundaries through real sockets.

WPF updates are routed through its UI dispatcher. Port changes wait for cancellation
and disposal before creating a replacement reader. A semaphore prevents overlapping
settings/reconnect changes. A semaphore is a gate that lets only one operation
enter at a time. No networking or settings dependency was added to the application.

AppBar disposal is repeatable and releases reservations before awaiting network
cleanup. Native layout updates are coalesced and skip unchanged reservations.
The dispatcher timer stops and the tray/menu/socket are disposed on normal exit.
No permanent rendering loop, per-monitor socket, or unbounded message queue was found.
The reference cycle between the host and its model is not itself a leak: .NET can
collect cycles once they are no longer rooted by a running timer or application.

The code already limits animations to 200 ms at 30 requested frames per second.
No speculative rewrite, timer-rate increase, trimming, or dependency was needed.
Performance measurements, where available, belong in RELEASE_VALIDATION.md and
must not be interpreted as a benchmark across all computers.

## New files for milestone 10

- `PomoBar.Wpf.Checks/ProtocolChecks.cs`: a repeatable simulated-server test suite;
  test traffic stays on this computer and never controls Pomotroid.
- `scripts/Test.ps1`: builds and runs the checks, stopping on the first failure;
  native desktop tests require `-IncludeDesktop` and real shell access.
- `CODE_REVIEW.md`: this review, priorities, and resource-handling explanation.

Run `powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Test.ps1` from the project root.
Use `-IncludeDesktop` only when ready for temporary test windows and reserved strips.
These are executable checks, so `dotnet test` is not the test runner for this project.
Keeping the existing runner avoids introducing a test-package dependency merely to
change how the same checks are launched.

After these changes, manually save/restart preferences and disconnect/reconnect a
chosen secondary display. Check that a missing saved device falls back to primary,
not another attached secondary. See TESTING.md for the full release checklist.
