# tray-theme-switcher

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6.svg)](#)
[![.NET](https://img.shields.io/badge/.NET%2010-Native%20AOT-512BD4.svg)](#building-from-source)

Tiny native Windows system tray utility to switch between **Dark**, **Light**, and **Mixed** themes. Built with pure Win32 API and compiled as a standalone Native AOT executable — zero WPF/WinForms overhead, instant startup, and minimal memory footprint.

## Features

- **Three Theme Modes:**
  - **Dark** — dark Windows shell & dark apps.
  - **Light** — light Windows shell & light apps.
  - **Mixed** — dark Windows shell (taskbar, Start menu) with light apps.
- **Instant Double-Click Toggle:** Double-clicking the tray icon quickly toggles between **Dark** and **Mixed** modes without opening any windows.
- **Procedural DPI-Aware Icons:** Renders crisp, anti-aliased icons (moon, sun, or half-disk) directly in memory at runtime to match your current theme, DPI scaling, and taskbar color.
- **Native Themed Context Menu:** Uses `uxtheme.dll` APIs so the popup menu automatically matches your active app theme.
- **Smart Autostart:** Built-in *"Start with Windows"* toggle via `HKCU\...\Run`. Automatically detects if the `.exe` was moved to another folder.
- **Rock-Solid Tray Integration:** Single-instance enforcement and automatic icon restoration if `explorer.exe` restarts.

## Usage

| Action | Behavior |
| :--- | :--- |
| **Double-click** tray icon | Toggle between **Dark** and **Mixed** modes |
| **Single-click** or **Right-click** tray icon | Open menu to pick **Dark**, **Light**, **Mixed**, toggle **Start with Windows**, or **Exit** |

## Installation

1. Download the latest `ThemeSwitcher.exe` from the [Releases](../../releases) page.
2. Place it anywhere on your drive and run it (no installation required).
3. *(Optional)* Right-click the tray icon and enable **Start with Windows**.

## Building from Source

The project compiles into a self-contained **Native AOT** binary with zero external runtime dependencies.

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio Build Tools (with the **Desktop development with C++** workload)

### Build
Run the included `build.cmd` or publish manually via CLI:

```bat
dotnet publish src/ThemeSwitcher/ThemeSwitcher.csproj -c Release -r win-x64 -o publish
```
