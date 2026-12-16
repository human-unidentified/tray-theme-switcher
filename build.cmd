@echo off
rem Builds a Native AOT ThemeSwitcher.exe into the publish folder.
rem Needs the .NET 10 SDK and Visual Studio Build Tools with the C++ workload.
setlocal
cd /d "%~dp0"

rem A running copy locks the exe, so the publish cannot replace it.
taskkill /im ThemeSwitcher.exe >nul 2>&1

rem vcvarsall.bat of Build Tools 2026 calls vswhere.exe from PATH. Its error text
rem then breaks the linker path that the Native AOT targets read.
set "PATH=%PATH%;%ProgramFiles(x86)%\Microsoft Visual Studio\Installer"

dotnet publish src\ThemeSwitcher\ThemeSwitcher.csproj -c Release -r win-x64 -o publish
if errorlevel 1 (
    echo.
    echo BUILD FAILED
    pause
    exit /b 1
)

echo.
echo Done: %~dp0publish\ThemeSwitcher.exe
pause
