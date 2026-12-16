# tray-theme-switcher

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6.svg)](#)
[![.NET](https://img.shields.io/badge/.NET%2010-Native%20AOT-512BD4.svg)](#building-from-source)
[![Release](https://img.shields.io/github/v/release/human-unidentified/tray-theme-switcher)](https://github.com/human-unidentified/tray-theme-switcher/releases/latest)

Windows tray app that switches between **Dark**, **Light**, and **Mixed** themes. Pure Win32, no WPF/WinForms, compiled with Native AOT into a single ~1 MB `ThemeSwitcher.exe`.

## Modes

- **Dark** — dark Windows shell and dark apps.
- **Light** — light Windows shell and light apps.
- **Mixed** — dark shell (taskbar, Start menu) with light apps.

The popup menu follows the **apps** theme, the tray icon follows the **taskbar** theme. The fourth combination, "light shell with dark apps", has no menu item: no mode is checked, the tooltip shows **Custom**, and the icon is a mirrored half-disk.

## Usage

| Action | Behavior |
| :--- | :--- |
| Double-click tray icon | Toggle between **Dark** and **Mixed** |
| Single-click or right-click tray icon | Menu: **Dark**, **Light**, **Mixed**, **Start with Windows**, **Exit** |
| Keyboard on tray icon | Open menu with **Enter**/**Space**, **Shift+F10**, or the **Menu** key |

**Start with Windows** writes the current exe path to `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. If you move the exe, the entry counts as disabled; enable it again from the new location.

## Installation

Download the latest `ThemeSwitcher.exe` from [Releases](../../releases) and run it. No installer, no runtime dependencies.

- Windows 10 or 11. The themed popup menu needs **Windows 10 1903 (build 18362)** or later; on older builds the menu keeps its default appearance, theme switching still works.
- The exe is **not code-signed**, so SmartScreen may warn: **More info → Run anyway**, or build it yourself.

## Building from source

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download) and Visual Studio Build Tools with the **Desktop development with C++** workload.

Run `build.cmd`, or publish manually:

```bat
dotnet publish src/ThemeSwitcher.csproj -c Release -r win-x64 -o publish
```

## Implementation notes

- A hidden top-level Win32 window with a message loop; no UI frameworks. `src/TrayApp.cs` owns the window, menu, and icon lifecycle.
- Themes are read and written in `HKCU\...\Themes\Personalize` (`SystemUsesLightTheme`, `AppsUseLightTheme`); changes are applied by broadcasting `WM_SETTINGCHANGE` with `ImmersiveColorSet` on a background thread.
- The menu is themed through the undocumented `uxtheme.dll` ordinals 135 (`SetPreferredAppMode`) and 136 (`FlushMenuThemes`), tolerated if missing.
- Icons are drawn at runtime with 4x4 supersampling (moon, sun, half-disk) and rebuilt on theme changes; size follows the system DPI.
- `Shell_NotifyIcon` runs with `NOTIFYICON_VERSION_4` for keyboard events, `NIM_ADD` retries with a timer while Explorer is starting, and re-adds on `TaskbarCreated`.
- A second instance exits immediately (named mutex). Fatal errors show a message box and are logged to `%LOCALAPPDATA%\ThemeSwitcher\error.log`.

## Repository layout and releases

- `src/` — sources and `ThemeSwitcher.csproj` (the release version comes from the git tag).
- `docs/release.md` — release process: bump version, update `CHANGELOG.md`, push a `vX.Y.Z` tag by hand.
- `.github/workflows/` — `ci.yml` builds on push/PR, `release.yml` builds `win-x64` and `win-arm64` on tags and attaches versioned exes with SHA-256 checksums; release notes come from the top `CHANGELOG.md` section.

## License

MIT, see [LICENSE](LICENSE).
