using Serilog;
using Serilog.Events;

namespace GeminiGuiApp.Helpers;

/// <summary>
/// Configures the global Serilog logger used across the application.
/// Kept separate from <see cref="Program"/> so logging concerns can evolve
/// independently (e.g. adding sinks) without touching bootstrap code.
/// </summary>
public static class LoggerSetup
{
    private const string LogDirectory = "logs";
    private const string LogFileTemplate = "geminigui-.log";

    /// <summary>
    /// Initializes <see cref="Log.Logger"/> with console + rolling file sinks.
    /// Safe to call once at application startup.
    /// </summary>
    public static void Initialize()
    {
        Directory.CreateDirectory(LogDirectory);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console(restrictedToMinimumLevel: LogEventLevel.Information)
            .WriteTo.File(
                path: Path.Combine(LogDirectory, LogFileTemplate),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                restrictedToMinimumLevel: LogEventLevel.Debug)
            .Enrich.FromLogContext()
            .CreateLogger();
    }
}
