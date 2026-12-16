# Project instructions

## Build and verify

- Compile check after any code change: `dotnet build src/ThemeSwitcher.csproj -c Release --nologo` (must stay warning-free, `TreatWarningsAsErrors` is on).
- Full Native AOT build: run `build.cmd` from the repo root, output goes to `publish/ThemeSwitcher.exe`.
- There is no test project yet.

## Do not disturb the user's desktop

- Never run the tray app or other UI experiments on the interactive desktop without asking first: popup menus steal focus, and the user is working on this machine.
- Never change the user's Windows theme or the `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` values without asking, even temporarily. Read-only registry queries are fine.
- Releases, version bumps, and tags are created by the user only, following `docs/release.md`. Do not tag or publish on your own.

## Layout

- `src/` — all C# sources and `ThemeSwitcher.csproj`.
- `src/Logging/` — error logging; other grouped helpers may move into folders like this over time.
- `docs/` — images for the README and `release.md` (release process).
- `.github/workflows/` — `ci.yml` (build on push/PR), `release.yml` (build and release on `v*` tags).
- `CHANGELOG.md` — top section becomes the release notes.

## Code conventions

- File-scoped namespaces, `internal static` classes, 4-space indent (2 for csproj/YAML).
- Pure Win32 only: no WPF, WinForms, or other UI frameworks. Native AOT with size optimization.
- `Native.cs` holds all P/Invoke declarations: `LibraryImport`, `SetLastError = true` where the caller reads the Win32 error, ordinal-only exports by `EntryPoint = "#NNN"`.
- Comments explain Win32 quirks (message ordering, undocumented APIs, Explorer restarts), not the obvious.
