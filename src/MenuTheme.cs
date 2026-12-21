namespace ThemeSwitcher;

/// <summary>
/// Makes popup menus follow the apps theme, so the menu is light in Mixed mode too.
/// Uses the undocumented uxtheme ordinals 135 and 136 (Windows 10 1903 and later).
/// If a future Windows removes them, the menu stays light.
/// </summary>
internal static class MenuTheme
{
    private const int ForceDark = 2;
    private const int ForceLight = 3;

    public static void Update(bool appsUseLightTheme)
    {
        try
        {
            _ = Native.SetPreferredAppMode(appsUseLightTheme ? ForceLight : ForceDark);
            Native.FlushMenuThemes();
        }
        catch (EntryPointNotFoundException)
        {
        }
    }
}
