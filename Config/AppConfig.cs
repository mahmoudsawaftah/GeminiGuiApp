namespace GeminiGuiApp.Config;

/// <summary>
/// Application settings persisted to disk as JSON (see Phase 10 - Settings).
/// Bound to the Settings form and read at startup by the DI composition root.
/// </summary>
public sealed class AppConfig
{
    public string GeminiExecutablePath { get; set; } = "gemini";
    public string? DefaultWorkingDirectory { get; set; }
    public string DefaultModel { get; set; } = "gemini-2.5-pro";
    public double Temperature { get; set; } = 0.7;
    public int MaxOutputTokens { get; set; } = 8192;
    public bool AutoSaveSessions { get; set; } = true;
    public string Theme { get; set; } = "Dark";
    public string FontFamily { get; set; } = "Cascadia Code";
    public float FontSize { get; set; } = 10f;
}
