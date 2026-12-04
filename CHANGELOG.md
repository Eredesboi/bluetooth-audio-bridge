# Changelog

All notable changes to this project are documented here.
Format based on [Keep a Changelog](https://keepachangelog.com/), versions follow [Semantic Versioning](https://semver.org/).

## [1.0.5] - 2026-12-04

### Fixed
- No sound after the phone was paused for a while (still shown as connected): "Reconnect" now disconnects for 5 seconds before reconnecting, which is what Windows needs to drop the stale stream, and the app does it automatically after 3 minutes of silence.

## [1.0.4] - 2026-12-04

### Fixed
- Remaining slow handle leak in the audio level meter (the audio session list is now refreshed once a minute instead of every 3 seconds).

### Added
- "Reconnect" entry in the tray menu: drops and re-creates the phone connection if the sound stops while the app still says connected.

## [1.0.3] - 2026-12-04

### Fixed
- Clicking the app in the taskbar or Start menu while it is hidden in the tray now shows its window (a second launch used to exit silently).

## [1.0.2] - 2026-12-04

### Fixed
- Memory and handle leak: the audio level meter leaked about 90 system handles per second, which could end with the phone still connected but no sound. The meter now releases everything and runs off the UI thread.
- Blank, frozen window when started by Windows at login: with "Start with Windows" the window is no longer created visible, only the tray icon appears.
- Removed the "Still running" notification when the window is closed.

### Added
- App logo (executable, window and tray icon).

## [1.0.1] - 2026-11-23

### Changed
- Moved from .NET 6 (out of support) to .NET 8.
- README: screenshots, accurate description (the app cannot redirect the sound to another output).

## [1.0.0] - 2026-11-23

First public release.

### Added
- Bluetooth A2DP sink using the Windows `AudioPlaybackConnection` API: any paired phone plays its audio on the PC.
- Automatic reconnection, and automatic connection to the last phone at startup.
- Notification-area icon; closing the window keeps the app running.
- Optional "Start with Windows" (starts hidden).
- Live audio level bar.
- Windows 11 look, light and dark themes, follows the Windows accent color.
- Single-instance protection.
