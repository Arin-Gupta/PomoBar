# Desktop docking: prompts 6A and 6B

## 6A: research and implementation plan (written before implementation)

An AppBar is a window registered with the Windows desktop shell. Unlike an overlay, it negotiates a rectangle that Windows removes from the usable desktop work area. Normal maximized applications then leave room for it. A window handle is Windows' identifier for a window. C# uses P/Invoke (platform invocation) to call the native functions in shell32.dll and user32.dll.

Plan: use ABM_NEW to register, ABM_QUERYPOS to negotiate, restore our desired strip height, ABM_SETPOS to reserve, and place the window in the returned rectangle. On close, send ABM_REMOVE before destroying the window. Use AppBar position/state notifications and display/DPI messages to recalculate. A named per-session mutex (a Windows single-owner lock) prevents duplicate application instances.

Scope: primary monitor, visible bottom taskbar, 18 device-independent pixels (DIPs). DIPs are scaled UI units: at 150% scaling, 18 DIPs need approximately 27 physical pixels. Native rectangles use physical pixels, so the window declares per-monitor DPI awareness and converts the height using its current DPI. Native positioning avoids mixing scaled WPF coordinates with screen pixels. If the primary monitor changes, a subsequent DPI notification corrects the scale at its new location.

Avoid resizing notification loops by coalescing queued updates, ignoring reentrant position changes, and skipping unchanged reservations. React to taskbar recreation by registering again. Yield the window's stacking position to fullscreen apps. Do not modify global work-area settings, registry, taskbar settings, or Pomotroid.

Unsupported non-bottom or auto-hidden taskbars fail clearly and release any reservation; secondary-monitor strips are outside this milestone. Other AppBars can affect the available rectangle. Exclusive fullscreen, sleep/wake, Explorer restart, real DPI/resolution changes and other monitor arrangements still need explicit manual testing even when notification handlers exist.

Safety: unregister on initial registration/placement failure, later layout failure, normal close, and window destruction. Provide right-click Exit and Alt+F4. Native tests compare the primary monitor's usable area before/during/after docking, verify actual window bounds, maximize a test window, repeat launch/exit, and verify duplicate prevention. Keep the existing timer and graphical checks. Proceed to prompt 7 only after docking checks pass.

Sources: [AppBar lifecycle and positioning](https://learn.microsoft.com/en-us/windows/win32/shell/application-desktop-toolbars), [SHAppBarMessage reference](https://learn.microsoft.com/en-us/windows/win32/api/shellapi/nf-shellapi-shappbarmessage), [APPBARDATA native layout](https://learn.microsoft.com/en-us/windows/win32/api/shellapi/ns-shellapi-appbardata).

## 6B implementation and verification

New files:

- AppBarNative.cs: Windows function declarations and native data layouts. SHAppBarMessage manages shell registration and negotiation; RegisterWindowMessage allocates notification IDs; MonitorFromPoint/GetMonitorInfo locate the primary display and its work area; GetDpiForWindow provides scaling; SetWindowPos places/yields the strip; GetWindowRect verifies its rectangle; ShowWindow handles shell window-arrangement notifications. Pointer-sized values use nint/nuint, and StructLayout preserves Windows' field ordering.
- AppBarService.cs: owns registration, positioning, notifications, fullscreen yielding, Explorer re-registration, and idempotent cleanup (safe to call repeatedly).
- SingleInstance.cs: keeps a per-session mutex until exit to prevent duplicate strips.
- app.manifest: declares per-monitor DPI awareness and ordinary, non-administrator execution.
- AssemblyInfo.cs: lets the checks project inspect internal docking code without making it public.
- PomoBar.Wpf.Checks/DockingChecks.cs: real-shell geometry, maximization, duplicate-lock, and repeated-cleanup checks. It restores the desktop in a finally block even if an assertion fails.
- DOCKING_GUIDE.md: this research plan, file map, evidence, limitations and recovery instructions.

The existing MainWindow is now borderless and 18 DIPs tall, with right-aligned time and a right-click Exit PomoBar menu. It retains a taskbar entry during development so it can be focused and closed easily; tray-based operation and removing that entry belong to guide milestone 9. Closing releases the reserved strip before waiting for network cleanup. Pomotroid remains untouched and supplies all timer readings.

Executed: all 31 native docking checks passed outside the sandbox, including actual usable-area reduction, native window bounds, a real maximized test window, repeated positioning without drift, and restoration after all three exit cycles. On this machine: monitor 1920×1200, baseline usable bottom 1140, docked bottom 1117, DPI 120 (125%); strip 23 physical pixels. The sandbox's shell query failed, so native checks require real desktop access. All 42 timer/animation/GUI integration checks also passed after docking integration. The application was inspected visually on the real desktop and received a live 25:00 Pomotroid reading.

Run checks:

```powershell
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj
# Close any running PomoBar first; the next command temporarily reserves desktop space.
dotnet run --project .\PomoBar.Wpf.Checks\PomoBar.Wpf.Checks.csproj -- --docking
```

Run the app with the same WPF command in README.md/WPF_GUIDE.md. Right-click the strip and choose Exit PomoBar, or focus its taskbar entry and press Alt+F4. It should return the reserved space immediately. If a test build stops responding, use Task Manager to end only PomoBar.Wpf; never end Pomotroid to recover the strip. If Windows retains an unexpected gap after an abnormal exit, save work and restart Windows Explorer through Task Manager, or sign out/in. These are recovery suggestions, not actions performed by this task. No registry or permanent work-area changes are made.

Manual verification still required:

1. Maximize Chrome and VS Code: their visible bottom edges should stop at the strip's top, leaving the Windows taskbar below it. Ordinary manually dragged windows can still overlap an AppBar region; the reservation primarily governs maximized/snapped layouts.
2. Minimize/restore apps and switch between them. Confirm the strip does not steal keyboard focus on timer updates.
3. Pause/resume/restart Pomotroid and change sessions. Confirm the existing timer behaviour while docked.
4. Right-click Exit; verify space returns. Reopen and repeat. Try launching a second copy: it should exit without reserving another strip.
5. Change display resolution and scaling using your normal Windows settings, then restore your preferred settings. Confirm position, height and text remain correct. Mathematical conversion tests do not prove real DPI-change behaviour.
6. Check fullscreen, sleep/wake, Explorer restart, and additional monitors separately. Fullscreen yielding and re-registration handlers exist but these scenarios are not claimed tested. Auto-hide and non-bottom taskbars are explicitly unsupported; changing to one releases the reservation and ends docking with an explanation.

Additional live checks: the actual strip's right-click Exit menu was opened and used. A second executable launch exited with code 0 while the first copy was running, confirming process-level duplicate prevention.
