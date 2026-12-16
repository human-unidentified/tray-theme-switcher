using Microsoft.Win32;

namespace ThemeSwitcher;

internal static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "ThemeSwitcher";

    private static string Command => $"\"{Environment.ProcessPath}\"";

    // A value with another path (the exe moved) counts as off. Turning it on again fixes the path.
    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) as string == Command;
        }
    }

    public static void Toggle()
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (IsEnabled)
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
        else
        {
            key.SetValue(ValueName, Command, RegistryValueKind.String);
        }
    }
}
