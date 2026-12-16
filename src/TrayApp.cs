using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ThemeSwitcher;

internal static unsafe class TrayApp
{
    private const string WindowClass = "ThemeSwitcherWindow";
    private const uint TrayCallbackMessage = Native.WM_APP + 1;
    private const uint TrayIconId = 1;
    private const nint ShowMenuTimerId = 1;
    private const nint AddIconTimerId = 2;
    private const int AutostartCommand = 10;
    private const int ToggleDarkMixedCommand = 11;
    private const int ExitCommand = 99;
    private const uint IconAddRetryIntervalMs = 2000;
    private const int MaxIconAddAttempts = 5;

    private static nint _window;
    private static nint _icon;
    private static uint _taskbarCreatedMessage;
    private static bool _ignoreNextLeftButtonUp;
    private static int _iconAddAttempts;

    public static void Run()
    {
        var instance = Native.GetModuleHandle(null);
        _taskbarCreatedMessage = Native.RegisterWindowMessage("TaskbarCreated");

        fixed (char* className = WindowClass)
        {
            var windowClass = new Native.WNDCLASSEXW
            {
                cbSize = (uint)sizeof(Native.WNDCLASSEXW),
                lpfnWndProc = (nint)(delegate* unmanaged<nint, uint, nint, nint, nint>)&WindowProc,
                hInstance = instance,
                lpszClassName = (nint)className,
            };
            if (Native.RegisterClassEx(in windowClass) == 0)
            {
                throw new Win32Exception();
            }
        }

        // A hidden top-level window, not a message-only one: only top-level windows
        // get the TaskbarCreated and WM_SETTINGCHANGE broadcasts.
        _window = Native.CreateWindowEx(0, WindowClass, "Theme Switcher", 0, 0, 0, 0, 0, 0, 0, instance, 0);
        if (_window == 0)
        {
            throw new Win32Exception();
        }

        MenuTheme.Update(ThemeSettings.AppsUseLightTheme);
        UpdateTrayIcon(Native.NIM_ADD);

        while (Native.GetMessage(out var message, 0, 0, 0) > 0)
        {
            Native.TranslateMessage(in message);
            Native.DispatchMessage(in message);
        }
    }

    [UnmanagedCallersOnly]
    private static nint WindowProc(nint window, uint message, nint wParam, nint lParam)
    {
        switch (message)
        {
            case TrayCallbackMessage:
                OnTrayMouse((uint)lParam);
                return 0;
            case Native.WM_TIMER when wParam == ShowMenuTimerId:
                Native.KillTimer(_window, ShowMenuTimerId);
                ShowMenu();
                return 0;
            case Native.WM_TIMER when wParam == AddIconTimerId:
                UpdateTrayIcon(Native.NIM_ADD);
                return 0;
            case Native.WM_COMMAND:
                Execute((int)(wParam & 0xFFFF));
                return 0;
            case Native.WM_SETTINGCHANGE when ThemeSettings.IsColorSetChange(lParam):
                MenuTheme.Update(ThemeSettings.AppsUseLightTheme);
                UpdateTrayIcon(Native.NIM_MODIFY);
                return 0;
            case Native.WM_DESTROY:
                var data = new Native.NOTIFYICONDATAW { cbSize = (uint)sizeof(Native.NOTIFYICONDATAW), hWnd = _window, uID = TrayIconId };
                Native.Shell_NotifyIcon(Native.NIM_DELETE, in data);
                Native.PostQuitMessage(0);
                return 0;
        }

        if (message == _taskbarCreatedMessage)
        {
            UpdateTrayIcon(Native.NIM_ADD);
            return 0;
        }

        return Native.DefWindowProc(window, message, wParam, lParam);
    }

    // A double click sends LBUTTONUP, LBUTTONDBLCLK, LBUTTONUP. So the menu waits for
    // the double-click time: a menu opened at the first LBUTTONUP would eat the second click.
    private static void OnTrayMouse(uint mouseMessage)
    {
        switch (mouseMessage)
        {
            case Native.WM_LBUTTONUP when _ignoreNextLeftButtonUp:
                _ignoreNextLeftButtonUp = false;
                break;
            case Native.WM_LBUTTONUP:
                Native.SetTimer(_window, ShowMenuTimerId, Native.GetDoubleClickTime(), 0);
                break;
            case Native.WM_LBUTTONDBLCLK:
                Native.KillTimer(_window, ShowMenuTimerId);
                _ignoreNextLeftButtonUp = true;
                Execute(ToggleDarkMixedCommand);
                break;
            case Native.WM_RBUTTONUP:
                ShowMenu();
                break;
        }
    }

    private static void ShowMenu()
    {
        var menu = Native.CreatePopupMenu();
        Native.AppendMenu(menu, Native.MF_STRING, (int)ThemeMode.Dark, "Dark mode");
        Native.AppendMenu(menu, Native.MF_STRING, (int)ThemeMode.Light, "Light mode");
        Native.AppendMenu(menu, Native.MF_STRING, (int)ThemeMode.Mixed, "Mixed mode");
        Native.AppendMenu(menu, Native.MF_SEPARATOR, 0, null);
        Native.AppendMenu(menu, Native.MF_STRING | (Autostart.IsEnabled ? Native.MF_CHECKED : 0), AutostartCommand, "Start with Windows");
        Native.AppendMenu(menu, Native.MF_SEPARATOR, 0, null);
        Native.AppendMenu(menu, Native.MF_STRING, ExitCommand, "Exit");

        if (ThemeSettings.Current is { } current)
        {
            Native.CheckMenuRadioItem(menu, (uint)ThemeMode.Dark, (uint)ThemeMode.Mixed, (uint)current, Native.MF_BYCOMMAND);
        }

        // Without SetForegroundWindow the menu does not close on a click outside it.
        // The WM_NULL post is the documented fix for the next menu that closes at once.
        Native.GetCursorPos(out var cursor);
        Native.SetForegroundWindow(_window);
        var command = Native.TrackPopupMenuEx(menu, Native.TPM_RETURNCMD | Native.TPM_RIGHTBUTTON, cursor.X, cursor.Y, _window, 0);
        Native.PostMessage(_window, Native.WM_NULL, 0, 0);
        Native.DestroyMenu(menu);

        Execute(command);
    }

    private static void Execute(int command)
    {
        switch (command)
        {
            case >= (int)ThemeMode.Dark and <= (int)ThemeMode.Mixed:
                ThemeSettings.Apply((ThemeMode)command);
                MenuTheme.Update(ThemeSettings.AppsUseLightTheme);
                UpdateTrayIcon(Native.NIM_MODIFY);
                break;
            case ToggleDarkMixedCommand:
                Execute(ThemeSettings.Current == ThemeMode.Dark ? (int)ThemeMode.Mixed : (int)ThemeMode.Dark);
                break;
            case AutostartCommand:
                Autostart.Toggle();
                break;
            case ExitCommand:
                Native.DestroyWindow(_window);
                break;
        }
    }

    private static void UpdateTrayIcon(uint action)
    {
        var mode = ThemeSettings.Current;
        var size = Native.GetSystemMetricsForDpi(Native.SM_CXSMICON, Native.GetDpiForSystem());
        var oldIcon = _icon;
        _icon = TrayIconPainter.Create(mode, ThemeSettings.SystemUsesLightTheme, size);

        var data = new Native.NOTIFYICONDATAW
        {
            cbSize = (uint)sizeof(Native.NOTIFYICONDATAW),
            hWnd = _window,
            uID = TrayIconId,
            uFlags = Native.NIF_MESSAGE | Native.NIF_ICON | Native.NIF_TIP,
            uCallbackMessage = TrayCallbackMessage,
            hIcon = _icon,
        };
        var tip = $"Theme Switcher: {mode switch { ThemeMode.Dark => "Dark", ThemeMode.Light => "Light", ThemeMode.Mixed => "Mixed", _ => "Custom" }} mode";
        tip.AsSpan().CopyTo(new Span<char>(data.szTip, 127));

        // NIM_ADD fails while Explorer starts, so retry a few times on a timer.
        // TaskbarCreated is another chance and goes through the same path.
        var succeeded = Native.Shell_NotifyIcon(action, in data);
        if (!succeeded && action == Native.NIM_MODIFY)
        {
            // The icon is not in the tray anymore, a plain modify cannot bring it back.
            succeeded = Native.Shell_NotifyIcon(Native.NIM_ADD, in data);
        }

        if (succeeded)
        {
            _iconAddAttempts = 0;
            Native.KillTimer(_window, AddIconTimerId);
        }
        else if (++_iconAddAttempts < MaxIconAddAttempts)
        {
            Native.SetTimer(_window, AddIconTimerId, IconAddRetryIntervalMs, 0);
        }
        else
        {
            // Give up for now. A later TaskbarCreated or theme change starts a fresh batch.
            _iconAddAttempts = 0;
            Native.KillTimer(_window, AddIconTimerId);
        }

        if (oldIcon != 0)
        {
            Native.DestroyIcon(oldIcon);
        }
    }
}
