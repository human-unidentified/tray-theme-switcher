using ThemeSwitcher.Logging;

namespace ThemeSwitcher;

internal static class Program
{
    private const string SingleInstanceMutexName = @"Local\ThemeSwitcher-5f1c2b7e";

    private static void Main()
    {
        using var singleInstance = new Mutex(initiallyOwned: true, SingleInstanceMutexName, out var isFirstInstance);
        if (!isFirstInstance)
        {
            return;
        }

        try
        {
            Native.SetProcessDpiAwarenessContext(Native.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
            TrayApp.Run();
        }
        catch (Exception exception)
        {
            // A tray app has no console: without this an exception would kill it silently.
            ErrorLog.Write(exception);
            Native.MessageBox(0,
                $"Theme Switcher has stopped because of an error.\n\n{exception.Message}\n\nDetails: {ErrorLog.FilePath}",
                "Theme Switcher", Native.MB_ICONERROR);
        }
    }
}
