using System.Globalization;
using GeminiGuiApp.Config;
using GeminiGuiApp.Models;
using Serilog;

namespace GeminiGuiApp.Services;

/// <summary>
/// Executes Gemini CLI as an external process and adapts it to <see cref="IAIEngine"/>.
/// This is the ONLY class allowed to know about Gemini CLI's process/argument details;
/// the rest of the app only ever sees <see cref="IAIEngine"/>.
/// </summary>
public sealed class GeminiCliService : IAIEngine
{
    /// <summary>How long a single prompt is allowed to run before being killed.</summary>
    private static readonly TimeSpan PromptTimeout = TimeSpan.FromMinutes(5);

    /// <summary>How long the availability check (`--version`) is allowed to run.</summary>
    private static readonly TimeSpan AvailabilityCheckTimeout = TimeSpan.FromSeconds(10);

    public string EngineName => "Gemini CLI";

    private readonly IProcessService _processService;
    private readonly IConfigService _configService;

    public GeminiCliService(IProcessService processService, IConfigService configService)
    {
        _processService = processService;
        _configService = configService;
    }

    public async Task<CliExecutionResult> SendPromptAsync(
        string prompt,
        Action<string> onOutputReceived,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            throw new ArgumentException("Prompt cannot be empty.", nameof(prompt));
        }

        var config = _configService.Current;
        string arguments = BuildPromptArguments(config, prompt);

        Log.Debug("Invoking Gemini CLI with model {Model}.", config.DefaultModel);

        return await _processService.RunAsync(
            executablePath: config.GeminiExecutablePath,
            arguments: arguments,
            workingDirectory: config.DefaultWorkingDirectory,
            onStdOut: onOutputReceived,
            onStdErr: line => Log.Warning("[gemini stderr] {Line}", line),
            cancellationToken: cancellationToken,
            timeout: PromptTimeout).ConfigureAwait(false);
    }

    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken)
    {
        var config = _configService.Current;

        try
        {
            var result = await _processService.RunAsync(
                executablePath: config.GeminiExecutablePath,
                arguments: "--version",
                workingDirectory: null,
                onStdOut: _ => { },
                onStdErr: _ => { },
                cancellationToken: cancellationToken,
                timeout: AvailabilityCheckTimeout).ConfigureAwait(false);

            return result.Success;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Gemini CLI availability check failed.");
            return false;
        }
    }

    /// <summary>
    /// Builds the CLI argument string for a single non-interactive prompt.
    /// NOTE: flag names (--model/--temperature/-p) follow Gemini CLI's
    /// documented single-shot mode; adjust here if a newer CLI version
    /// renames them - this is the only method in the app that needs to change.
    /// </summary>
    private static string BuildPromptArguments(AppConfig config, string prompt)
    {
        string escapedPrompt = prompt.Replace("\"", "\\\"");
        string temperature = config.Temperature.ToString(CultureInfo.InvariantCulture);

        return $"--model \"{config.DefaultModel}\" " +
               $"--temperature {temperature} " +
               $"-p \"{escapedPrompt}\"";
    }
}
