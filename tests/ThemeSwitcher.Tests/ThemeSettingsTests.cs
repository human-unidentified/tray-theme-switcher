namespace ThemeSwitcher.Tests;

public class ThemeSettingsTests
{
    [Theory]
    [InlineData(false, false, 1)]
    [InlineData(true, true, 2)]
    [InlineData(false, true, 3)]
    [InlineData(true, false, 0)]
    public void FromFlags_maps_registry_flags(bool systemLight, bool appsLight, int expectedMode)
    {
        var actual = ThemeSettings.FromFlags(systemLight, appsLight);
        if (expectedMode == 0)
        {
            Assert.Null(actual);
        }
        else
        {
            Assert.Equal((ThemeMode)expectedMode, actual);
        }
    }
}
