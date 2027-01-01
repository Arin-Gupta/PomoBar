# PomoBar roadmap

Deliver the independent Windows progress bar first. Work in the order in [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md); [VISION.md](VISION.md) records longer-term ideas. Historical learning checkpoints are preserved in Git and the console/WPF/docking guides.

## Current position

The user has manually tested and accepted Phase 3 and the packaged application,
and now explicitly authorises final documentation polish, an installable application,
and GitHub publication. MIT was explicitly selected. Repository visibility requires
a separate decision because old history includes author email/local paths.

## Completed and user-confirmed: Phases 1–3

- [x] Milestones 1–3: project/Git setup and a reusable, read-only Pomotroid 1.7.1 WebSocket reader.
- [x] Milestone 4: bounded reads, validation, cancellation and automatic recovery.
- [x] Milestone 5: live WPF progress/time display and brief state-aware smoothing.
- [x] Milestone 6: real Windows AppBar reservation and cleanup; duplicate prevention.
- [x] Milestone 7: minimal Pomotroid-style appearance, bundled fonts and paused/offline feedback.
- [x] Milestone 8: validated persistent settings and a settings window.
- [x] Milestone 9: tray controls, reversible optional startup, Pomotroid-process following and primary/selected-secondary/both-display support.

Phase 3 acceptance recheck passed all 171 then-existing checks and a zero-warning console build. Native checks used two real displays at 125%/100% scaling and restored both work areas. User confirmation applies to the milestone overall; individual unreported hardware/sign-in scenarios are not separately claimed passed. See [PHASE_3_GUIDE.md](PHASE_3_GUIDE.md).

## Phase 4 — milestone 10: review, tests and stability

- [x] Review the application and distinguish confirmed defects from manual risks in [CODE_REVIEW.md](CODE_REVIEW.md).
- [x] Fix selection of an unrelated secondary when a saved monitor is missing.
- [x] Reject oversized settings saves before replacing readable preferences.
- [x] Extend the existing checks project with permanent protocol/error/recovery tests.
- [x] Add `scripts/Test.ps1` and [TESTING.md](TESTING.md).
- [x] Release builds: zero warnings/errors; **203 passing checks** (27 storage, 32 host/UI, 46 WPF/integration, 27 protocol, 40 native docking, 31 dual-display lifecycle).
- [ ] User: physically verify the revised missing-secondary fallback, especially with three displays.

No user acceptance of these new changes is implied by the earlier Phase 3 confirmation.

## Milestone 11: standalone application and documentation

- [x] Set graphical application/product/file metadata to 1.0.0.
- [x] Add a self-contained, untrimmed Windows x64 single-file publish profile.
- [x] Add the user-selected MIT licence and distribution notice collection.
- [x] Rewrite README with Pomotroid and PomoBar downloads, setup, controls, configuration, troubleshooting and supported limits.
- [x] Preserve the previous README as CONSOLE_GUIDE.md for learning history.
- [x] Add a repeatable package script with content/version checks and SHA-256 checksums.
- [x] Inspect/extract the final ZIP, verify checksum/version/notices and launch its executable; see RELEASE_VALIDATION.md for exact artifacts.
- [x] User confirms the extracted build's bar, tray, Settings and Exit work, including desktop-space restoration.
- [x] Add and compile a per-user installer; verify installation, shortcuts, uninstall registration and cleanup without changing saved preferences/startup.
- [ ] User: capture screenshots and test on a machine without .NET where available.

## Milestone 12: local release readiness, then approved publication

- [x] Prepare release notes and [RELEASE_GUIDE.md](RELEASE_GUIDE.md), including tag, upload and visibility instructions.
- [x] Record source/package inspection, exact sizes/checksums and remaining checks in RELEASE_VALIDATION.md.
- [x] User accepts the packaged smoke scenarios; broader hardware/sign-in checks remain explicitly unconfirmed.
- [x] User explicitly authorises installer preparation and GitHub release publication.
- [x] Tag v1.0.0, push the reviewed source, attach installer/ZIP/checksums and publish the [release](https://github.com/Arin-Gupta/PomoBar/releases/tag/v1.0.0). Remote asset sizes/hashes match local files.
- [ ] Only if requested: make the repository public after reviewing its history and author details.

v1.0.0 is published in the currently private repository. The remaining release
decision is whether to make the repository/history public. The installer passed
isolated installation/removal checks; users can now test a normal installation,
launch from Start, and uninstall through Windows Settings. Hardware-specific and
clean-machine checks above remain unverified.

## After v1.0

Automatic custom-theme tracking and broader taskbar/hardware support are future candidates. Current manual colours and a resident Follow host provide the first-version scope. No automatic-theme integration, independent timer, study records, Anki integration, database access or analytics has been added. Long-term Objective 1 custom-theme matching therefore remains open even when this first version ships.
