using GeminiGuiApp.Models;

namespace GeminiGuiApp.Services;

/// <summary>
/// Abstraction over any CLI-based AI coding engine (Gemini CLI, Codex CLI,
/// Claude Code, Aider, ...). The UI and all higher-level services depend only
/// on this interface, never on a concrete engine, so a new engine can be
/// added by implementing this contract without touching the UI layer.
/// </summary>
public interface IAIEngine
{
    /// <summary>Human-readable engine name (e.g. "Gemini CLI").</summary>
    string EngineName { get; }

    /// <summary>
    /// Sends a prompt to the engine and streams the response back as it
    /// arrives on stdout.
    /// </summary>
    /// <param name="prompt">The user prompt / message.</param>
    /// <param name="onOutputReceived">Invoked for each chunk of streamed output.</param>
    /// <param name="cancellationToken">Allows the caller to cancel generation.</param>
    /// <returns>The final execution result (exit code, full output, timing).</returns>
    Task<CliExecutionResult> SendPromptAsync(
        string prompt,
        Action<string> onOutputReceived,
        CancellationToken cancellationToken);

    /// <summary>Checks whether the underlying CLI executable is installed and reachable.</summary>
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken);
}
