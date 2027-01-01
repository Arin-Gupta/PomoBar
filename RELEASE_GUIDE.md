# Preparing and publishing a PomoBar release

Nothing in this guide runs automatically. Creating local files, a Git tag,
pushing commits, changing repository visibility and publishing a release are
different steps. The user has now authorised polishing and publishing v1.0.0.
Repository visibility is handled separately because existing history includes
author email and historical machine paths.

## Build the installer

First build the portable package below. Install or extract the official
[Inno Setup 6 compiler](https://jrsoftware.org/inno-setup/downloads) (this release
uses 6.7.4), then run:

```powershell
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Build-Installer.ps1 -PackageDir "<portable package folder>" -Compiler "<path to ISCC.exe>"
```

`installer/PomoBar.iss` defines the per-user destination, optional desktop shortcut,
Start menu entry and uninstall behaviour. `scripts/Build-Installer.ps1` verifies
the application version/checksum, compiles setup and adds its SHA-256 to the
external manifest. These are build-time tools; users only download the setup EXE.
No extra runtime dependency was added to PomoBar.

Setup installs to `%LOCALAPPDATA%\Programs\PomoBar`, requires no administrator
rights, and does not enable startup. Uninstall preserves preferences and removes
the startup value only if it exactly targets this installed executable. Close
PomoBar before installation, upgrades or removal. Both installer and app are unsigned.
Publish the setup EXE, portable ZIP and external SHA256SUMS.txt from the same build.
The EXE/ZIP manifests identify application bytes; the external manifest also
identifies the installer itself.

## Build the portable package

Use a Windows x64 development machine with the .NET 10 SDK. From the repository root:

```powershell
powershell -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\Package.ps1
```

The script runs builds and automated checks, then uses
`PomoBar.Wpf/Properties/PublishProfiles/WindowsX64.pubxml` to publish a Release
executable. To also run real desktop checks, exit PomoBar first and add
`-IncludeDesktop`. `RemoteSigned` affects only this PowerShell process, not saved
machine policy. NuGet access is needed for the first runtime-pack restore.

Output is printed and placed in a new directory for every build:

```text
artifacts/releases/PomoBar-1.0.0-win-x64-<build timestamp>/
  PomoBar-1.0.0-win-x64.zip
  SHA256SUMS.txt
  PomoBar-1.0.0-win-x64/
    PomoBar.Wpf.exe
    README.md
    RELEASE_NOTES.md
    LICENSE
    THIRD_PARTY_NOTICES.md
    BUILD_INFO.json
    SHA256SUMS.txt
    Assets/Fonts/OFL.txt
    Notices/<runtime pack>/<version>/<licence and notices>
```

The executable contains managed code, runtime components and application resources.
Native runtime files extract to the user's temporary .NET cache on first launch.
The untrimmed build preserves WPF resources and reflection. The distribution has
no PDB debug files, loose application DLLs, source code or real user preferences.
The script rejects these unexpected files and checks the executable version.

Debug builds help a developer inspect running code. Release builds compile for
normal distribution. Self-contained builds are larger because .NET travels with
the app; framework-dependent builds require users to install the compatible
Windows Desktop runtime. A self-contained release must be rebuilt to ship later
runtime fixes. [Microsoft single-file deployment](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview)

## Files introduced for release preparation

- `WindowsX64.pubxml`: repeatable publish settings; keeps packaging choices separate
  from ordinary development builds.
- `scripts/Package.ps1`: build/check/publish, copy licences, inspect contents, make
  the ZIP and calculate SHA-256 checksums. It never tags, uploads or pushes.
- `LICENSE`: the MIT terms selected by the user for PomoBar's code.
- `CONSOLE_GUIDE.md`: the previous README, retained as historical learning notes;
  the main README now serves users downloading the app.
- `RELEASE_NOTES.md`: the text to review and later paste into GitHub Releases.
- `RELEASE_GUIDE.md`: this build/publication guide.
- `RELEASE_VALIDATION.md`: actual test results, file sizes, checksums and remaining
  acceptance work. It deliberately separates passed checks from untested cases.
- Generated `BUILD_INFO.json` records version, SDK and runtime-pack versions without
  machine paths. Generated `SHA256SUMS.txt` files identify exact executable/ZIP bytes.
  These and the binaries are ignored local artifacts, not committed source.

MIT permits use, modification and redistribution with the notice preserved.
Apache 2.0 adds explicit patent terms; GPLv3 requires distributed derivatives to
remain under its copyleft terms. The author selected MIT before it was added.
Bundled components keep their own terms. [Licence comparison](https://choosealicense.com/licenses/)

## Final local readiness checklist

This is a reusable checklist for future releases. Actual v1.0.0 completion and
published asset verification are recorded in RELEASE_VALIDATION.md.

- [ ] Inspect `git status --short` and review the intended source snapshot.
- [ ] Run the package script successfully; review all warnings/failures.
- [ ] Verify version 1.0.0 in project metadata, executable, archive and release notes.
- [ ] Inspect the ZIP contents; keep all font/.NET licences and notices.
- [ ] Extract the ZIP and complete the manual checklist in TESTING.md, including a
  separate machine without .NET if available. Record remaining limitations honestly.
- [ ] Add actual screenshots in README.md; remove its pre-publication banner only
  when a release is really available.
- [ ] Review current files AND Git history before changing visibility. Old commits
  can contain personal paths or author email even if current files are clean.
- [ ] Verify that no secrets, user settings, temporary logs or private images will
  be uploaded. Include only the ZIP and external checksum file as release assets.
- [ ] Recalculate checksums after any rebuild, signing or other executable change.
- [ ] Obtain the user's explicit authorisation for tagging, pushing, publication
  and any repository-visibility change. These are not granted by this checklist.

SHA-256 is a file fingerprint: changed bytes produce a different value. It checks
integrity, not who signed or published the file. To check an extracted executable:

```powershell
Get-FileHash .\PomoBar.Wpf.exe -Algorithm SHA256
```

Compare the full value with the packaged and release-page `SHA256SUMS.txt`.

## Tag and publish only after approval

Version `1.0.0` means first stable major release. Later fixes can be `1.0.1`,
backward-compatible features `1.1.0`, and breaking changes `2.0.0`. A Git tag is a
named pointer to the reviewed source commit; a GitHub Release adds notes/downloads.

For future releases, the equivalent commands are below. The v1.0.0 tag, source
push and release upload have now been performed under the user's authorisation:

```powershell
git status --short
git tag -a v1.0.0 -m "PomoBar v1.0.0"
git push origin main
git push origin v1.0.0
```

Review that `main` is the intended branch and that the working tree is clean before
tagging. On GitHub open the repository's Releases page, choose Draft a new release,
select `v1.0.0`, paste the reviewed release notes, and attach the **ZIP and external
SHA256SUMS.txt** from the same build folder. Save a draft, inspect its downloads,
then publish only after explicit approval. GitHub's source archives are generated
from the tag and are separate from the executable ZIP you attach.
[GitHub release instructions](https://docs.github.com/en/repositories/releasing-projects-on-github/managing-releases-in-a-repository)

The existing remote is `Arin-Gupta/PomoBar`. If it remains private, downloads remain
restricted to people with access. When explicitly ready to make it public, review
history/author details and any prior workflow logs, then use repository Settings >
General > Danger Zone > Change repository visibility. Follow GitHub's confirmation
steps when appropriate. For v1.0.0, the user explicitly approved public visibility
including existing history, and that change has now been performed and verified.
[GitHub visibility documentation](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/setting-repository-visibility)
