# PomoBar roadmap

Work through one milestone at a time: explain the new concepts, make the smallest useful change, check it, and review the diff. Save a Git commit only after the user has tested and approved the current step. A console prototype now comes before the WPF milestones below.

This roadmap focuses on delivering Objective 1: the independent Windows progress bar for Pomotroid. See [VISION.md](VISION.md) for the full objective and subsequent objectives; those future objectives do not expand the current milestone.

## Session closeout and next task

Console v0.1 is complete and user-confirmed at implementation commit `06f654d`. See [HANDOFF.md](HANDOFF.md) for the concise resume point, validation limits, and outstanding issues; the README retains detailed technical decisions and run instructions.

The supplied [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md) now sets the delivery order. Its milestones 1–4 are user-confirmed; milestone 5 is user-confirmed; current work is guide milestone 6, native AppBar docking. This supersedes the previous next task of opening a plain WPF window. The original numbered tasks below remain smaller implementation checkpoints, not the guide's milestone numbers.

The user authorised prompts 5A and 5B and a commit between them after verification. Prompt 5A is implemented and verified with a local simulated server. Live Pomotroid was unreachable in assistant smoke checks, including outside the sandbox. The user has confirmed the graphical milestone works.

## Completed: initial console timer reader

- [x] Identify the installed Pomotroid version (1.7.1) and inspect that version's WebSocket implementation.
- [x] Create a .NET 10 console reader using built-in WebSocket and JSON support.
- [x] Document the `/ws` endpoint, second-based fields, polling, and how to run it.
- [ ] User: enable the WebSocket server and compare start, pause, resume, reset, and break readings with Pomotroid.
- [ ] User: check connection loss by closing Pomotroid, then rerun the reader after reopening it.
- [x] User confirmed the console reader works and authorized committing and pushing this stage.

The user confirmed the prototype overall; individual manual scenarios above remain unchecked unless specifically reported.

No GUI or AppBar behavior in this step. The later milestones remain plans.

## Completed: console v0.1 details and reusable connection

- [x] Separate WebSocket communication from console formatting, preserving timeouts, cancellation, and error handling.
- [x] Display connection, work/short-break/long-break session, remaining time, status, and current work round/total.
- [x] Read the session work counter and explain that completed and skipped rounds cannot be distinguished by this API.
- [x] Add persistent beginner learning instructions in AGENTS.md.
- [ ] User: compare the expanded output with Pomotroid, including work/break transitions, round count, pause/resume, reset, and Ctrl+C.
- [x] User confirmed the expanded console works and authorized committing and pushing this stage.

The initial documentation and console reader were saved in two separate commits as requested. The user has now confirmed this expanded console milestone is complete. Individual manual scenarios remain unchecked unless specifically reported. No WPF interface or Pomotroid modifications belong to this step.

## 0. Prepare the workspace

- [x] Check .NET 10 SDK, Windows Desktop runtime, reference pack, and WPF template package presence.
- [x] Check Git availability and existing author configuration.
- [x] Write the project overview, ignore rules, and roadmap.
- [x] Confirm the local repository is initialised on `main`.
- [x] Review these documents and save the first local commit.
- [x] Connect a private GitHub repository and push the project plan as an online backup.

Learn: SDK versus runtime; files versus folders; Git versus GitHub; snapshots and branches.

Done when: `git status` works, the plan is understood, and the first commit is saved. The console build has since passed; WPF build and launch verification still belongs to milestone 1.

## 1. Open the first WPF window

- [x] Confirm the PowerShell build/run workflow; an editor is optional for running. VS Code designer/debugger setup is not verified.
- [x] Create a separate `PomoBar.Wpf` application targeting `net10.0-windows`, preserving the working console project.
- [x] Explain every source and project file (see WPF_GUIDE.md).
- [x] Build and open/close a real WPF window in automated checks; the user has confirmed the graphical milestone works.

Learn: C#, XAML, a project file, compilation, and running an application.

Done when: the build succeeds and you can open and close the window yourself. Do not add AppBar behavior yet.

## 2. Draw a static progress display

- [ ] Add a time label and horizontal progress bar using sample values.
- [ ] Define progress as time remaining, so the bar shrinks toward zero.
- [ ] Check full, half-full, and empty states.

Learn: controls, layout, properties, and basic time formatting.

Done when: the sample states display clearly in a normal window.

## 3. Separate state from appearance

- [ ] Introduce a timer-state model and a small view model.
- [ ] Bind the label and bar to the view model.
- [ ] Simulate running, paused, break, finished, and disconnected states locally.
- [ ] Check zero duration and prevent negative remaining time or invalid progress.

Learn: classes, properties, data binding, and MVVM through a small example.

Done when: sample state changes update the display without mixing connection code into the view. Add focused tests for time/progress calculations once those calculations exist.

## 4. Confirm Pomotroid integration feasibility

- [x] Identify the installed Pomotroid version and compare its documentation with the version's source.
- [x] Confirm that version offers the optional local WebSocket server.
- [ ] Enable the supported setting and inspect actual state responses without modifying Pomotroid.
- [ ] Check message structure, update frequency, time units, and start/pause/reset/round-transition behavior.
- [x] Record the connection contract and use one-second state polling in the console prototype (see README).

Learn: a local API, WebSockets, JSON messages, and checking assumptions against real behavior.

Done when: there is a confirmed way to read accurate live timer state. If this interface is unavailable, stop this milestone and investigate compatible releases before promising integration.

## 5. Connect the display to Pomotroid

- [ ] Use built-in .NET WebSocket and JSON APIs to read verified state messages.
- [ ] Update WPF safely on its UI thread.
- [ ] Keep Pomotroid authoritative; resynchronise any locally smoothed countdown.
- [ ] Handle unavailable server, malformed messages, disconnects, reconnection, and shutdown.

Learn: asynchronous code, errors, cancellation, and UI thread updates.

Done when: work/break changes, pause, resume, and reset match Pomotroid, and closing Pomotroid visibly marks the connection unavailable.

## 6. Reserve desktop space with AppBar

- [ ] Introduce a small Windows API wrapper and explain every native declaration.
- [ ] Register the window and negotiate a thin bottom-edge rectangle above the taskbar.
- [ ] Respond to position notifications and release the reservation when closing.
- [ ] Keep a clear way to exit during development.

Learn: native APIs, window handles, coordinate systems, and resource cleanup.

Done when: a maximized normal window leaves space for PomoBar on one monitor with a bottom taskbar, and closing PomoBar returns that space.

## 7. Check real Windows behavior

- [ ] Test display scaling, resolution changes, taskbar auto-hide, and Explorer restart.
- [ ] Test sleep/wake, fullscreen applications, and repeated launch/exit.
- [ ] Decide and document secondary-monitor and non-bottom-taskbar support.
- [ ] Check text readability, keyboard access, and progress meaning without relying on color alone.

Learn: manual test cases, reproducing bugs, and documenting limitations.

Done when: supported configurations are explicit and tested, and unsupported cases have a clear fallback.

## 8. Prepare a local release

- [ ] Document how to build, run, configure, and exit PomoBar.
- [ ] Produce and test a local release build; explain runtime requirements.
- [ ] Review dependencies, licensing, error handling, and remaining limitations.
- [ ] Consider settings and automatic startup only after the core behavior is reliable.

Learn: debug versus release builds, distribution choices, and release notes.

Done when: you can use a local build and explain how its main parts work. The source repository is already backed up privately on GitHub; distributing application releases is a separate future decision.

## Guide milestone 4: connection reliability — user-confirmed

Implemented: a reusable monitor that replaces failed connections, retries after three seconds, reports unavailable time, and respects cancellation during polling and retry delays. Existing work/break labels, reset handling, required-field validation, timeout, message size limit, and clamped remaining time are preserved; unsupported round types are now rejected.

- [ ] User: start PomoBar before Pomotroid, then open Pomotroid and confirm recovery.
- [ ] User: close/reopen Pomotroid repeatedly without restarting PomoBar.
- [ ] User: verify pause/resume/restart, work/break changes, cycle counts, and full reset.
- [ ] User: verify Ctrl+C while connected, connecting, and waiting to retry.
- [x] User confirms this stage is complete. No commit or push is authorised by this checklist.

Use the reliability checklist in README.md. Build and simulated-server results are recorded there after execution; they do not replace testing with the installed Pomotroid. Theme matching and launching alongside Pomotroid remain planned Objective 1 checkpoints in the guide before calling the objective complete.

## Guide milestone 5: graphical app

Prompt 5A implemented: live WPF window reusing the connection files; 27 calculation/binding/layout/shutdown and simulated-server integration checks passed. The user has confirmed the graphical milestone works. Prompt 5A is saved at dc1cde6. Prompt 5B now adds short, state-aware transitions without creating a local countdown. The user has confirmed the graphical milestone works. Docking and settings remain future milestones.

Prompt 5B implementation: 200 ms bounded smoothing; pause/reset/session/disconnect changes cancel smoothing and apply fresh state; full/half/empty boundaries snap exactly. See WPF_GUIDE.md for manual checks. Next after user confirmation: guide prompt 6A research and planning, before any AppBar implementation.

Validation for 5B: both builds passed with zero warnings/errors; 42 WPF checks passed. The GUI milestone is implemented and committed under the user's explicit authorisation, and is now user-confirmed.

The user confirmed the graphical milestone works and authorised prompts 6A/6B, followed by prompt 7 only if docking succeeds. Individual unreported scenarios remain unconfirmed. No push is authorised.

## Guide milestone 6: user-confirmed

Prompt 6A research/plan is in DOCKING_GUIDE.md. Prompt 6B implements real Windows AppBar reservation, 18-DIP borderless primary-monitor strip, native notifications, cleanup and single-instance prevention. All 31 real-desktop docking checks and 42 existing WPF checks passed. The real strip displayed a live Pomotroid reading; the right-click menu and duplicate process were checked. Actual DPI/resolution changes, fullscreen and Explorer restart remain manual checks. Prompt 7 is authorised conditionally and will proceed after this verified docking checkpoint.

## Guide milestone 7: user-confirmed

After native docking passed, the strip was refined with Pomotroid's verified default dark palette and embedded Mona Sans fonts, a contrasting time label, explicit paused/offline states, and matching menu/tooltip styling. No custom-theme auto-matching or settings are included. DOCKING_GUIDE.md explains the new files and tests. User verification of milestones 6/7 is the next task; do not advance to settings yet.

Final implemented-stage checks: 40 native docking checks and 46 WPF checks passed; both application builds have zero warnings/errors. User confirmation of docking and appearance remains pending.

## Previous phase 3 foundation checkpoint (superseded)

The user confirmed milestones 6/7 and authorised prompts 8/9 plus Pomotroid opening/closing synchronisation and first/second/both-display selection. Prompt 8 has a validated settings model and JSON store with 25 passing checks, but no settings UI or live application wiring yet. Prompt 9 and both extensions are unimplemented. See PHASE_3_HANDOFF.md for the exact authorised remaining work. Preserve the current working bar. No push is authorised.

The user independently ran and confirmed all 25 settings-storage checks passed. Settings foundation is verified; prompt 8 UI and application wiring remain next. Work is paused at the user's request with the full continuation in PHASE_3_HANDOFF.md.

## Phase 3 resumed implementation

Prompts 8/9 and the explicit lifecycle/display extensions are now implemented and under final verification. Settings apply at Save, the tray controls the shared connection and all bars, Follow mode tracks the Pomotroid process, and selected monitors receive independent reservations. Startup is opt-in and never enabled by tests. See PHASE_3_GUIDE.md for manual checks and current controls. No new future milestones are authorised and no push is authorised.

## Phase 3 accepted by the user

The user manually tested and confirmed Phase 3 works, and authorised Phase 4 (guide milestones 10–12), local commits after successful checks, and preparation of a first release. This confirms the milestone overall; it does not establish that every previously listed hardware/sign-in scenario was individually tested. Keep startup disabled unless the user chooses it. No push, tag, publication or repository-visibility change is authorised.

Next: review and automated regression coverage (milestone 10), then standalone Windows x64 packaging and documentation (11), then a local release-readiness review and publication instructions (12). Complete these in order. Future study/Anki features and automatic custom-theme matching remain outside this first release.

Acceptance recheck: console build passed with zero warnings/errors; all 171 existing checks passed (25 settings, 29 host/UI, 46 WPF/network, 40 docking, 31 dual-display lifecycle). Native suites needed real desktop access because the sandbox could not query the taskbar. Both selected displays' work areas returned to their baselines. No startup setting or Pomotroid state was changed.

## Phase 4 — milestone 10 implemented and automatically verified

- [x] Review all application code and document severity/evidence in CODE_REVIEW.md.
- [x] Correct missing-secondary selection and prevent unreadable oversized settings saves.
- [x] Extend the existing dependency-free checks project with permanent protocol tests.
- [x] Add scripts/Test.ps1 and TESTING.md for repeatable checks and manual acceptance.
- [x] Release builds: zero warnings/errors; all 203 checks passed (27 storage, 32 host/UI, 46 WPF/integration, 27 protocol, 40 native docking, 31 dual-display lifecycle).
- [ ] User: verify the new missing-secondary fallback on physical hardware.

No new manual acceptance is implied. The user authorised continuing through Phase 4;
next is milestone 11, local self-contained packaging and release documentation. MIT
was explicitly selected by the user. Publishing remains unauthorised.
