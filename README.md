# tray-theme-switcher

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6.svg)](#)
[![.NET](https://img.shields.io/badge/.NET%2010-Native%20AOT-512BD4.svg)](#building-from-source)
[![Release](https://img.shields.io/github/v/release/human-unidentified/tray-theme-switcher)](https://github.com/human-unidentified/tray-theme-switcher/releases/latest)

Tiny native Windows system tray utility to switch between **Dark**, **Light**, and **Mixed** themes. Built with pure Win32 API and compiled as a standalone Native AOT executable — zero WPF/WinForms overhead, instant startup, and minimal memory footprint.

![Tray icons for Dark, Light, Mixed and Custom modes on dark and light taskbars](docs/images/icons.png)

## Features

- **Three Theme Modes:**
  - **Dark** — dark Windows shell & dark apps.
  - **Light** — light Windows shell & light apps.
  - **Mixed** — dark Windows shell (taskbar, Start menu) with light apps.
- **Instant Double-Click Toggle:** Double-clicking the tray icon quickly toggles between **Dark** and **Mixed** modes without opening any windows.
- **Procedural DPI-Aware Icons:** Renders crisp, anti-aliased icons (moon, sun, or half-disk) directly in memory at runtime to match your current theme, DPI scaling, and taskbar color.
- **Custom Combination Support:** The "light Windows shell, dark apps" combination has no menu item: no mode is checked, the tooltip shows **Custom**, and the icon is a mirrored half-disk.
- **Native Themed Context Menu:** Uses `uxtheme.dll` APIs so the popup menu automatically matches your active app theme.
- **Smart Autostart:** Built-in *"Start with Windows"* toggle via `HKCU\...\Run`. Automatically detects if the `.exe` was moved to another folder.
- **Rock-Solid Tray Integration:** Single-instance enforcement and automatic icon restoration if `explorer.exe` restarts.

## Usage

| Action | Behavior |
| :--- | :--- |
| **Double-click** tray icon | Toggle between **Dark** and **Mixed** modes |
| **Single-click** or **Right-click** tray icon | Open menu to pick **Dark**, **Light**, **Mixed**, toggle **Start with Windows**, or **Exit** |
| **Keyboard** on tray icon | Open menu with **Enter**/**Space**, or with **Shift+F10** / the **Menu** key |

| Light menu | Dark menu |
| :--- | :--- |
| ![Light popup menu](docs/images/menu-light.png) | ![Dark popup menu](docs/images/menu-dark.png) |

## Installation

1. Download the latest `ThemeSwitcher.exe` from the [Releases](../../releases) page.
2. Place it anywhere on your drive and run it (no installation required).
3. *(Optional)* Right-click the tray icon and enable **Start with Windows**.

Requires Windows 10 or 11. The themed popup menu uses `uxtheme.dll` APIs available since **Windows 10 1903 (build 18362)**; on older builds the menu keeps its default appearance, while theme switching still works.

## FAQ

**Windows SmartScreen warns me about `ThemeSwitcher.exe`.**
The executable is not code-signed, so Windows may show a SmartScreen warning. If you trust the build, click **More info → Run anyway**, or build it yourself from source.

**I moved `ThemeSwitcher.exe` and "Start with Windows" turned off.**
The autostart entry points to the old path, so the app treats it as disabled. Enable **Start with Windows** again from the new location to rewrite the path.

**Why is the menu light in Mixed mode?**
The popup menu follows the **apps** theme, while the tray icon matches the taskbar (Windows shell) theme. Mixed mode means a dark shell with light apps, so the menu is light.

## Building from Source

The project compiles into a self-contained **Native AOT** binary with zero external runtime dependencies.

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio Build Tools (with the **Desktop development with C++** workload)

### Build
Run the included `build.cmd` or publish manually via CLI:

```bat
dotnet publish src/ThemeSwitcher.csproj -c Release -r win-x64 -o publish
```
