# PomoBar v1.0.0

First release of an independent Windows desktop progress bar for Pomotroid.

## Included

- A thin strip with live remaining time, work/break colours and paused/offline feedback.
- Windows AppBar reservations for normal maximized windows, with top/bottom docking.
- Primary, selected secondary or both displays using one timer connection.
- Saved appearance/connection preferences and a tray menu for settings, show/hide,
  reconnect and exit.
- Optional Windows sign-in startup and Pomotroid-process following.
- Automatic reconnect with bounded messages, operation timeouts and clean shutdown.
- A per-user Windows x64 installer with Start menu shortcut and uninstall support,
  plus a self-contained portable ZIP, MIT licence and bundled notices.

## Install

Download `PomoBar-1.0.0-win-x64-setup.exe` from this release's assets, run it, then
launch PomoBar from the Start menu. No administrator privileges or separate .NET
installation are needed. Alternatively, extract the portable ZIP and open
`PomoBar.Wpf.exe`. Exit PomoBar before installing/upgrading. Preferences survive uninstall.
Download Pomotroid separately from its [official releases](https://github.com/Splode/pomotroid/releases),
then enable Settings > Advanced > WebSocket Server, port 1314. The validated
integration target is Pomotroid 1.7.1. The default follow mode shows bars while its
process is running; find PomoBar's icon in the tray overflow if nothing is visible.

## Limitations

Windows 11 x64 is the locally tested target. Use a visible bottom Windows taskbar;
auto-hide/other taskbar edges are unsupported. Automatic custom-theme tracking is
not included. The application is unsigned and may be blocked by Windows policy.
Fullscreen, sign-in and physical monitor changes need hardware-specific checking.
See README.md and TESTING.md for details.

The build was prepared with 203 passing automated checks, including real local
desktop reservations on two displays. That does not establish compatibility with
all Windows installations. Refer to RELEASE_VALIDATION.md for the packaged-build
acceptance state before publishing these notes.

PomoBar is unofficial, independent, and does not modify or bundle Pomotroid.
