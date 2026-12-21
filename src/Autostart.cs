using Microsoft.Win32;

namespace ThemeSwitcher;

internal static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "ThemeSwitcher";

    private static string? Command => FormatCommand(Environment.ProcessPath);

    internal static string? FormatCommand(string? path) =>
        string.IsNullOrEmpty(path) ? null : $"\"{path}\"";

    // A value with another path (the exe moved) counts as off. Turning it on again fixes the path.
    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return Command is { } command
                && string.Equals(key?.GetValue(ValueName) as string, command, StringComparison.OrdinalIgnoreCase);
        }
    }

    public static void Toggle()
    {
        if (Command is not { } command)
        {
            return;
        }

        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (IsEnabled)
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
        else
        {
            key.SetValue(ValueName, command, RegistryValueKind.String);
        }
    }
}
