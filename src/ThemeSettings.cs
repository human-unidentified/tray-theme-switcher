using Microsoft.Win32;

namespace ThemeSwitcher;

internal static class ThemeSettings
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string SystemValue = "SystemUsesLightTheme";
    private const string AppsValue = "AppsUseLightTheme";

    public static bool SystemUsesLightTheme => ReadFlag(SystemValue);
    public static bool AppsUseLightTheme => ReadFlag(AppsValue);

    /// <summary>Returns null for the combination "light Windows, dark apps", which has no menu item.</summary>
    public static ThemeMode? Current => FromFlags(ReadFlag(SystemValue), ReadFlag(AppsValue));

    internal static ThemeMode? FromFlags(bool systemUsesLightTheme, bool appsUseLightTheme) =>
        (systemUsesLightTheme, appsUseLightTheme) switch
        {
            (false, false) => ThemeMode.Dark,
            (true, true) => ThemeMode.Light,
            (false, true) => ThemeMode.Mixed,
            _ => null,
        };

    public static void Apply(ThemeMode mode)
    {
        var (systemLight, appsLight) = mode switch
        {
            ThemeMode.Dark => (false, false),
            ThemeMode.Light => (true, true),
            ThemeMode.Mixed => (false, true),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
        };

        using (var key = Registry.CurrentUser.CreateSubKey(PersonalizeKey))
        {
            key.SetValue(SystemValue, systemLight ? 1 : 0, RegistryValueKind.DWord);
            key.SetValue(AppsValue, appsLight ? 1 : 0, RegistryValueKind.DWord);
        }

        // A broadcast waits for every top-level window, so it must not block the menu thread.
        _ = Task.Run(BroadcastColorSetChange);
    }

    public static bool IsColorSetChange(nint settingName) =>
        settingName != 0 && System.Runtime.InteropServices.Marshal.PtrToStringUni(settingName) == "ImmersiveColorSet";

    private static void BroadcastColorSetChange() =>
        Native.SendMessageTimeout(
            Native.HWND_BROADCAST, Native.WM_SETTINGCHANGE, 0, "ImmersiveColorSet",
            Native.SMTO_ABORTIFHUNG, timeout: 500, out _);

    private static bool ReadFlag(string name)
    {
        using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
        return key?.GetValue(name) as int? is not 0;
    }
}
