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

        Native.SetProcessDpiAwarenessContext(Native.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
        TrayApp.Run();
    }
}
