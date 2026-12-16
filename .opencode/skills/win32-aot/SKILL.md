---
name: Win32 AOT
description: Rules for adding or changing Win32 P/Invoke code in this Native AOT tray app
---

# Win32 + Native AOT rules

- All interop lives in `src/Native.cs`. Use `[LibraryImport]` (source-generated), not `[DllImport]`, and keep `AllowUnsafeBlocks` enabled in the csproj.
- Mark functions with `SetLastError = true` when the caller throws `Win32Exception` or reads the last error; otherwise leave it off.
- Undocumented exports are resolved by ordinal: `[LibraryImport("uxtheme.dll", EntryPoint = "#135")]`. Such calls must tolerate `EntryPointNotFoundException` and degrade gracefully (see `MenuTheme`).
- Strings use `StringMarshalling.Utf16` with the `W` entry point (`CreateWindowExW`, `AppendMenuW`, ...).
- Structs are blittable and laid out explicitly (`StructLayout`, `fixed` buffers). Match the Win32 layout exactly, including `cbSize` initialization at the call site.
- No WPF, WinForms, or any UI framework; the app must keep building as a size-optimized Native AOT binary. New dependencies need a strong reason and the user's approval.
- Verify interop changes with `dotnet build src/ThemeSwitcher.csproj -c Release --nologo`. Do not exercise them through live UI on the user's desktop without asking (see `AGENTS.md`).
