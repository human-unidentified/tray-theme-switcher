namespace ThemeSwitcher.Tests;

public class TrayIconPainterTests
{
    [Theory]
    [InlineData(1, 0.25f, 0.5f, true)]
    [InlineData(1, 0.5f, 0.5f, false)]
    [InlineData(1, 0.8f, 0.8f, false)]
    [InlineData(2, 0.5f, 0.5f, true)]
    [InlineData(2, 0.05f, 0.05f, false)]
    [InlineData(3, 0.3f, 0.5f, true)]
    [InlineData(3, 0.7f, 0.5f, false)]
    [InlineData(3, 0.5f, 0.09f, true)]
    [InlineData(0, 0.3f, 0.5f, false)]
    [InlineData(0, 0.7f, 0.5f, true)]
    public void IsInside_matches_icon_shapes(int modeCode, float u, float v, bool expected)
    {
        Assert.Equal(expected, TrayIconPainter.IsInside(ToMode(modeCode), u, v));
    }

    [Fact]
    public void Coverage_is_zero_in_corner_and_one_at_sun_center()
    {
        Assert.Equal(0f, TrayIconPainter.Coverage(ThemeMode.Light, 0, 0, 16));
        Assert.Equal(1f, TrayIconPainter.Coverage(ThemeMode.Light, 8, 8, 16));
    }

    [Fact]
    public void Coverage_stays_normalized()
    {
        int[] modes = [1, 2, 3, 0];
        foreach (var modeCode in modes)
        {
            var mode = ToMode(modeCode);
            for (var y = 0; y < 8; y++)
            {
                for (var x = 0; x < 8; x++)
                {
                    var coverage = TrayIconPainter.Coverage(mode, x, y, 8);
                    Assert.InRange(coverage, 0f, 1f);
                }
            }
        }
    }

    [Fact]
    public void Coverage_is_mirrored_for_custom_mode()
    {
        const int size = 8;
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                Assert.Equal(
                    TrayIconPainter.Coverage(ThemeMode.Mixed, x, y, size),
                    TrayIconPainter.Coverage(null, size - 1 - x, y, size));
            }
        }
    }

    private static ThemeMode? ToMode(int code) => code == 0 ? null : (ThemeMode)code;
}
