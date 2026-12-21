using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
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
    private static Exception? _fatalException;

    public static void Run()
    {
        var instance = Native.GetModuleHandle(null);
        _taskbarCreatedMessage = Native.RegisterWindowMessage("TaskbarCreated");

        fixed (char* className = WindowClass)
        {
            var windowClass = new Native.WNDCLASSEXW
            {
                cbSize = (uint)sizeof(Native.WNDCLASSEXW),
                lpfnWndProc = (nint)(delegate* unmanaged[Stdcall]<nint, uint, nint, nint, nint>)&WindowProc,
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

        if (_fatalException is { } fatalException)
        {
            ExceptionDispatchInfo.Capture(fatalException).Throw();
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static nint WindowProc(nint window, uint message, nint wParam, nint lParam)
    {
        // An exception must not escape an UnmanagedCallersOnly method: it would
        // FailFast the process and bypass Program.Main's logging and message box.
        if (_fatalException is not null)
        {
            return 0;
        }

        try
        {
            return HandleMessage(window, message, wParam, lParam);
        }
        catch (Exception exception)
        {
            _fatalException = exception;
            Native.PostQuitMessage(1);
            return 0;
        }
    }

    private static nint HandleMessage(nint window, uint message, nint wParam, nint lParam)
    {
        switch (message)
        {
            case TrayCallbackMessage:
                // Version 4: the event is in the low word of lParam, the icon's anchor point in wParam.
                OnTrayMouse((uint)lParam & 0xFFFF, wParam);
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
                if (_icon != 0)
                {
                    Native.DestroyIcon(_icon);
                    _icon = 0;
                }
                Native.PostQuitMessage(0);
                return 0;
        }

        if (_taskbarCreatedMessage != 0 && message == _taskbarCreatedMessage)
        {
            UpdateTrayIcon(Native.NIM_ADD);
            return 0;
        }

        return Native.DefWindowProc(window, message, wParam, lParam);
    }

    // A click arrives as LBUTTONUP followed by NIN_SELECT, so only NIN_SELECT is handled.
    // A double click is that pair, then LBUTTONDBLCLK and the pair again. The menu waits for
    // the double-click time: a menu opened at the first NIN_SELECT would eat the second click,
    // and the NIN_SELECT that trails a double click must not reopen it.
    private static void OnTrayMouse(uint notification, nint anchor)
    {
        switch (notification)
        {
            case Native.NIN_SELECT when _ignoreNextLeftButtonUp:
                _ignoreNextLeftButtonUp = false;
                break;
            case Native.NIN_SELECT:
                Native.SetTimer(_window, ShowMenuTimerId, Native.GetDoubleClickTime(), 0);
                break;
            case Native.WM_LBUTTONDBLCLK:
                Native.KillTimer(_window, ShowMenuTimerId);
                _ignoreNextLeftButtonUp = true;
                Execute(ToggleDarkMixedCommand);
                break;
            case Native.NIN_KEYSELECT:
            case Native.WM_CONTEXTMENU:
                Native.KillTimer(_window, ShowMenuTimerId);
                // The anchor is the icon's corner, also for keyboard events (Shift+F10, Menu key).
                ShowMenuAt((int)(short)(anchor & 0xFFFF), (int)(short)((anchor >> 16) & 0xFFFF));
                break;
        }
    }

    private static void ShowMenu()
    {
        Native.GetCursorPos(out var cursor);
        ShowMenuAt(cursor.X, cursor.Y);
    }

    private static void ShowMenuAt(int x, int y)
    {
        var menu = Native.CreatePopupMenu();
        if (menu == 0)
        {
            return;
        }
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
        Native.SetForegroundWindow(_window);
        var command = Native.TrackPopupMenuEx(menu, Native.TPM_RETURNCMD | Native.TPM_RIGHTBUTTON, x, y, _window, 0);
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
        // The size follows the system DPI; on mixed-DPI multi-monitor setups it may not fit every taskbar.
        var size = Native.GetSystemMetricsForDpi(Native.SM_CXSMICON, Native.GetDpiForSystem());
        var oldIcon = _icon;
        _icon = TrayIconPainter.Create(mode, ThemeSettings.SystemUsesLightTheme, size);

        var data = new Native.NOTIFYICONDATAW
        {
            cbSize = (uint)sizeof(Native.NOTIFYICONDATAW),
            hWnd = _window,
            uID = TrayIconId,
            uFlags = Native.NIF_MESSAGE | Native.NIF_ICON | Native.NIF_TIP | Native.NIF_SHOWTIP,
            uCallbackMessage = TrayCallbackMessage,
            hIcon = _icon,
        };
        var tip = $"Theme Switcher: {mode switch { ThemeMode.Dark => "Dark", ThemeMode.Light => "Light", ThemeMode.Mixed => "Mixed", _ => "Custom" }} mode";
        tip.AsSpan().CopyTo(new Span<char>(data.szTip, 127));

        // NIM_ADD fails while Explorer starts, so retry a few times on a timer.
        // TaskbarCreated is another chance and goes through the same path.
        var succeeded = Native.Shell_NotifyIcon(action, in data);
        var iconAdded = succeeded && action == Native.NIM_ADD;
        if (!succeeded && action == Native.NIM_MODIFY)
        {
            // The icon is not in the tray anymore, a plain modify cannot bring it back.
            succeeded = Native.Shell_NotifyIcon(Native.NIM_ADD, in data);
            iconAdded = succeeded;
        }

        if (succeeded)
        {
            _iconAddAttempts = 0;
            Native.KillTimer(_window, AddIconTimerId);

            if (iconAdded)
            {
                // NIM_SETVERSION is required after every NIM_ADD. Version 4 brings the keyboard
                // events; NIF_SHOWTIP above keeps the standard tooltip working in that mode.
                data.uVersion = Native.NOTIFYICON_VERSION_4;
                Native.Shell_NotifyIcon(Native.NIM_SETVERSION, in data);
            }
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
