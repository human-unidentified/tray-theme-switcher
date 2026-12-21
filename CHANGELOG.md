# Changelog

## [Unreleased]

## [0.2.0] - 2026-12-21

### Added
- Unit test project for theme flag mapping, tray icon geometry, and autostart command formatting.
- Explicit application manifest with `asInvoker` execution level and Windows 10/11 compatibility.
- Recommended .NET analyzers enabled at build time.

### Changed
- Release builds take the version from the git tag, stamp it into the executable, and reject version downgrades.
- GitHub Actions are pinned to commit SHAs, the release is created once after both architecture builds finish, and the temporary signing certificate is always removed.

### Fixed
- Exceptions in the window procedure are caught and reported instead of crashing the process.
- Invalid size or GDI handles in tray icon drawing are validated; the tray icon is destroyed on exit and popup menu creation failures are handled.
- `TaskbarCreated` registration failures and autostart path comparisons are handled correctly.
- Windows system DLLs are loaded only from `System32`.
- `error.log` is capped at 1 MiB.

## [0.1.0] - 2026-12-16

### Added
- Fatal errors are shown in a message box and logged to `%LOCALAPPDATA%\ThemeSwitcher\error.log`.
- The tray menu opens from the keyboard: Enter/Space, Shift+F10, or the Menu key.
- A distinct mirrored icon for the "light Windows, dark apps" combination (tooltip "Custom").
- Screenshots, FAQ, and platform notes in the README.
- CI build on pushes and pull requests to main.

### Changed
- Project sources moved to `src/`.
- Release assets are versioned per RID (`win-x64`, `win-arm64`) and come with SHA-256 checksums.
- Release notes are taken from this changelog instead of the auto-generated text.

### Fixed
- The tray icon is re-added with retries when Explorer is not ready; a failed icon modify falls back to add.

## [0.0.1] - 2026-12-16

Initial release: Dark, Light and Mixed theme switching from the tray, double-click Dark/Mixed toggle, Start with Windows, runtime-drawn DPI-aware icons, and a popup menu that follows the apps theme.
