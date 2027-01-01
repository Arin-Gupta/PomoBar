# PomoBar 1.0.0 — release validation

## Final installer release

The user authorised publication after the original local-only preparation below.
Latest artifacts are in `artifacts/releases/PomoBar-1.0.0-win-x64-20270101-180351/`.

| Asset | Bytes | SHA-256 |
| --- | ---: | --- |
| Installer | 51,742,006 | `a86d1cab434beb583dc0643d0f2e597a377284ccde3ecd2e0aa165e17f2cff5d` |
| Portable ZIP | 69,226,956 | `bf7c4d021102bc291742dda53ed0d96dbfa15105dc1d7398acf260c07e5c18c4` |
| Application EXE | 172,894,199 | `b687eb611a8269945b11058da9fd65e17505f2e23f8fe97846b195f57cd5fcf5` |

Final packaging reran all 132 non-desktop checks successfully, with zero build
warnings/errors. Application code did not change from the 203-check regression.
Inno Setup 6.7.4 compiled the per-user installer successfully. An isolated actual
install/uninstall verified the installed EXE hash, Start menu shortcut, uninstall
registration, removal of application/shortcut/registration, preservation of user
preferences and no change to the pre-existing startup value. No startup entry was
enabled during testing. Both packages are unsigned. A separate machine without
.NET and hardware-specific checks remain unverified.

README now includes a labelled sample-data render of the actual WPF control, an
installer/portable choice, uninstall instructions, and the Pomotroid tray-exit
explanation. The image contains no desktop or user information.

Published release: [PomoBar v1.0.0](https://github.com/Arin-Gupta/PomoBar/releases/tag/v1.0.0),
2027-01-01. Source commit/tag: `475377aa6dae381f2a8ce3bdc181baf669e9c84f` / `v1.0.0`.
GitHub reported all three assets uploaded, with sizes and SHA-256 digests matching
the local installer, ZIP and external checksum manifest. The release is published
(not a draft). The user explicitly approved exposing existing history; repository visibility is now public.

The following original
local-only record is retained as historical evidence; its older ZIP checksum and
authorisation status do not describe the final installer release.

## Original local-only review (historical)

Status: **built locally; packaged smoke check confirmed by the user; not published**.
No tag, push, release upload or repository-visibility change was performed.

## Build and automated evidence

- .NET SDK 10.0.405; bundled NETCore/WindowsDesktop runtime packs 10.0.16.
- Graphical product/informational version 1.0.0; assembly/file/manifest 1.0.0.0.
  The console remains the historical v0.1 prototype, not a second released product.
- Console and WPF/checks Release builds succeeded with zero warnings/errors.
- All **203** checks passed after the stability fixes: 27 settings, 32 host/form,
  46 original WPF/animation/integration, 27 protocol, 40 original native docking,
  31 dual-display/lifecycle. Native tests used two attached displays at 125%/100%
  scaling and restored each baseline work area.
- After adding release metadata, the package script reran all 132 non-desktop
  checks successfully and published with warnings treated as errors. Native code
  did not change after its successful full regression run.
- Runtime packs were restored from NuGet with network access. The sandbox alone
  could not resolve NuGet or query the taskbar; the required operations succeeded
  with real network/desktop access. No Windows security settings were changed.

## Exact local artifacts

Build folder (relative to the repository):

```text
artifacts/releases/PomoBar-1.0.0-win-x64-20270101-174356/
```

| File | Bytes | Size |
| --- | ---: | ---: |
| `PomoBar-1.0.0-win-x64/PomoBar.Wpf.exe` | 172,894,199 | 164.9 MiB |
| `PomoBar-1.0.0-win-x64.zip` | 69,225,349 | 66.0 MiB |

SHA-256, executable:

```text
b687eb611a8269945b11058da9fd65e17505f2e23f8fe97846b195f57cd5fcf5
```

SHA-256, ZIP:

```text
24d6214f0b85ce6dcc729b0dea667ffb86e6ef8337f6d1dbbbc74e3bcb1a8047
```

The extracted executable's checksum matched the package manifest. ZIP contents
were inspected: one application executable, README/release notes, MIT licence,
font OFL, .NET licences/notices, BUILD_INFO.json and checksums. No PDBs, loose
application DLLs, application source, user preferences or machine-specific build
paths were included. The copied README points omitted developer guides at GitHub.
Generated files remain ignored local artifacts, outside source commits.

## Packaged runtime and user evidence

The executable extracted from the final ZIP started and remained running. A second
copy exited successfully in approximately 0.53 seconds, leaving one host process.
The user then explicitly confirmed **bar, tray, Settings and Exit work**, including
the requested check that reserved space returns. This is acceptance of the
packaged smoke scenarios, not a claim that every hardware scenario was exercised.
The desktop inspection tool did not expose this thin utility window as a target;
visual verification came from the user, not an assistant screenshot.

A short 15.01-second running-app sample recorded 640.62 ms of CPU time (4.26% of
one core), 234.14 MiB working set and 158.33 MiB private memory. This was not a
controlled idle benchmark; the user could interact with the app during the sample.
It does not establish typical memory/CPU on other machines or prove absence of
leaks. The review found bounded polling/animations and shared connections; no
unmeasured performance rewrite was introduced.

Existing user settings already enabled startup before this session. Tests and
packaging did not enable it or rewrite its registration. For permanent use, follow
README's disable/move/re-enable instructions so startup targets the chosen release
folder rather than an old development build.

## Source and publication review

- Targeted checks found no current machine-specific user paths or obvious private
  key/GitHub-token/AWS-key patterns in application code, scripts or Markdown.
- The same targeted secret patterns returned zero matches across 18 then-existing
  Git commits. This is a limited pattern scan, not a comprehensive secrets audit.
- No real settings, environment files, executable/DLL/ZIP or PDB files were tracked.
- **Existing Git history contains a non-noreply author email and historical local
  paths.** The current guides' paths were replaced with repository-root instructions.
  History was not rewritten. Review these details before making the repository public.
- README states that downloads are pending publication, names Pomotroid 1.7.1 as
  the checked integration, and does not claim automatic theme matching or universal
  Windows/fullscreen support. Screenshot placeholders remain clearly labelled.
- MIT was selected explicitly by the user; runtime/font terms remain bundled.
- Final checks verified 33 local Markdown links, a clean whitespace diff, the ZIP
  checksum, and that generated release files remain ignored by Git.

## Still separate from completed local preparation

- [ ] Capture actual README screenshots before public presentation.
- [ ] Run on a separate Windows x64 machine without .NET installed, if available.
- [ ] Physically check three-display missing-secondary fallback, hot-plug,
  resolution/scaling changes, Explorer restart, sleep/wake, real fullscreen and
  sign-in. Earlier milestone confirmation does not prove every individual case.
- [ ] Review historical author email/paths and decide what may become public.
- [ ] Obtain explicit approval for tag/push/publication and any visibility change.

Known limitations stay in README.md and TESTING.md. Local v1.0.0 preparation is
complete; the next milestone is approved publication after these release decisions.
Use RELEASE_GUIDE.md for exact steps. Rebuilding or signing changes artifacts:
recalculate sizes/checksums and repeat relevant acceptance checks afterward.
