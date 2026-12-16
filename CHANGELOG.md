# Changelog

## [Unreleased]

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
