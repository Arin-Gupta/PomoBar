# Session handoff

## Resume point

Console v0.1 is complete and user-confirmed; implementation baseline: `06f654d`. It includes the expanded timer display and reusable connection client. See [README](README.md#how-the-files-work) for file responsibilities and usage, and [AGENTS.md](AGENTS.md) for working instructions.

## Decisions to preserve

Keep communication separate from presentation so WPF can reuse it. Keep Pomotroid authoritative rather than inventing timer state. The endpoint and count-label decisions are explained in the [connection contract](README.md#connection-contract-and-checks) and [counter notes](README.md#round-and-pomodoro-counts); consult those before changing either.

## Validation and outstanding issues

For the original console v0.1, the prior build and 14 local-server checks passed and the user subsequently confirmed live functionality. For the current reliability changes, the .NET build passed with zero warnings/errors, but Windows Application Control blocked execution of the new simulated-server harness before any checks ran. The user confirmed live recovery works after switching Smart App Control off. Detailed evidence and manual steps are in README.md.

No known application bugs have been reported. Individual manual scenarios were not separately confirmed. The temporary checks live under ignored `obj/SmokeChecks` and will not exist in a fresh clone; a persistent regression suite remains future work. Reconnection has now been implemented in the working tree and is user-confirmed. Windows GUI behavior remains unimplemented.

## Exact next task

Follow DEVELOPMENT_GUIDE.md milestone 4: verify the reliability changes using README.md's checklist. The guide supersedes the previous WPF-first order. Do not mark this stage complete until the user confirms. No commit, push, or publication is authorised. After confirmation, proceed to guide milestone 5 in small WPF steps.

Relevant files: `PomoBar.Console/PomotroidMonitor.cs` now owns recovery and polling; `PomotroidClient.cs` handles one connection; `TimerState.cs` holds readings; `Program.cs` prints callback updates. DEVELOPMENT_GUIDE.md preserves the supplied prompts with current stage and scope corrections. A temporary harness under ignored `PomoBar.Console/obj/ReliabilityChecks/` is not part of the tracked app or a permanent test suite.
