namespace GeminiGuiApp.Models;

/// <summary>
/// Represents the outcome of running a CLI command to completion (or cancellation).
/// </summary>
public sealed class CliExecutionResult
{
    public required bool Success { get; init; }
    public required int ExitCode { get; init; }
    public required string StandardOutput { get; init; }
    public required string StandardError { get; init; }
    public required TimeSpan Duration { get; init; }
    public bool WasCancelled { get; init; }
    public bool TimedOut { get; init; }
}
