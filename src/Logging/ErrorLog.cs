namespace ThemeSwitcher.Logging;

/// <summary>
/// Appends fatal errors to a log file in %LOCALAPPDATA%.
/// Logging must never throw and hide the original error.
/// </summary>
internal static class ErrorLog
{
    private const long MaxLogBytes = 1024 * 1024;

    public static string FilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ThemeSwitcher", "error.log");

    public static void Write(Exception exception)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            if (File.Exists(FilePath) && new FileInfo(FilePath).Length >= MaxLogBytes)
            {
                File.Delete(FilePath);
            }
            File.AppendAllText(FilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\n{exception}\n\n");
        }
        catch
        {
            // A full disk or a denied path is no reason to crash twice.
        }
    }
}
