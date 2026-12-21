namespace ThemeSwitcher.Tests;

public class AutostartTests
{
    [Fact]
    public void FormatCommand_returns_null_for_missing_path()
    {
        Assert.Null(Autostart.FormatCommand(null));
        Assert.Null(Autostart.FormatCommand(""));
    }

    [Fact]
    public void FormatCommand_quotes_path_with_spaces()
    {
        Assert.Equal(
            "\"C:\\Program Files\\ThemeSwitcher\\ThemeSwitcher.exe\"",
            Autostart.FormatCommand(@"C:\Program Files\ThemeSwitcher\ThemeSwitcher.exe"));
    }
}
