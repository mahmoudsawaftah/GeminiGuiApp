using System.Diagnostics;
using System.Text;
using Serilog;

namespace GeminiGuiApp.Services;

/// <summary>
/// Low-level wrapper around <see cref="System.Diagnostics.Process"/> that any
/// CLI-based engine service can use to start a process and stream its output
/// asynchronously. Kept separate from <see cref="GeminiCliService"/> so the
/// process-handling plumbing is reusable by future engines (Codex, Aider, ...).
/// </summary>
public interface IProcessService
{
    /// <summary>
    /// Runs an executable with the given arguments, streaming stdout/stderr
    /// line-by-line as they arrive, honoring cancellation and an optional timeout.
    /// </summary>
    Task<Models.CliExecutionResult> RunAsync(
        string executablePath,
        string arguments,
        string? workingDirectory,
        Action<string> onStdOut,
        Action<string> onStdErr,
        CancellationToken cancellationToken,
        TimeSpan? timeout = null);
}

/// <summary>
/// Default <see cref="IProcessService"/> implementation. Never blocks the
/// calling (UI) thread: process I/O is fully async via
/// <see cref="Process.OutputDataReceived"/>/<see cref="Process.ErrorDataReceived"/>
/// and <see cref="Process.WaitForExitAsync(CancellationToken)"/>.
/// </summary>
public sealed class ProcessService : IProcessService
{
    public async Task<Models.CliExecutionResult> RunAsync(
        string executablePath,
        string arguments,
        string? workingDirectory,
        Action<string> onStdOut,
        Action<string> onStdErr,
        CancellationToken cancellationToken,
        TimeSpan? timeout = null)
    {
        var stopwatch = Stopwatch.StartNew();
        var stdOutBuilder = new StringBuilder();
        var stdErrBuilder = new StringBuilder();

        var startInfo = new ProcessStartInfo
        {
            FileName = executablePath,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };

        if (!string.IsNullOrWhiteSpace(workingDirectory))
        {
            startInfo.WorkingDirectory = workingDirectory;
        }

        using var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };

        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data is null)
            {
                return;
            }

            stdOutBuilder.AppendLine(e.Data);
            onStdOut(e.Data);
        };

        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is null)
            {
                return;
            }

            stdErrBuilder.AppendLine(e.Data);
            onStdErr(e.Data);
        };

        try
        {
            if (!process.Start())
            {
                throw new InvalidOperationException($"تعذر بدء العملية '{executablePath}'.");
            }
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            // Typically: executable not found / not accessible (e.g. "gemini" not on PATH).
            stopwatch.Stop();
            Log.Error(ex, "Failed to start process {Executable}.", executablePath);

            return new Models.CliExecutionResult
            {
                Success = false,
                ExitCode = -1,
                StandardOutput = stdOutBuilder.ToString(),
                StandardError = $"تعذر تشغيل '{executablePath}'. تأكد من مسار Gemini CLI بالإعدادات.\n{ex.Message}",
                Duration = stopwatch.Elapsed,
            };
        }

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        using var timeoutCts = timeout.HasValue ? new CancellationTokenSource(timeout.Value) : null;
        using var linkedCts = timeoutCts is null
            ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
            : CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

        await using var registration = linkedCts.Token.Register(() => KillSafely(process));

        try
        {
            await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false);
        }
        finally
        {
            stopwatch.Stop();
        }

        bool wasCancelled = cancellationToken.IsCancellationRequested;
        bool timedOut = !wasCancelled && (timeoutCts?.IsCancellationRequested ?? false);

        if (wasCancelled)
        {
            Log.Information("Process {Executable} was cancelled by caller.", executablePath);
        }
        else if (timedOut)
        {
            Log.Warning("Process {Executable} timed out after {Timeout}.", executablePath, timeout);
        }

        return new Models.CliExecutionResult
        {
            Success = process.ExitCode == 0 && !wasCancelled && !timedOut,
            ExitCode = process.ExitCode,
            StandardOutput = stdOutBuilder.ToString(),
            StandardError = stdErrBuilder.ToString(),
            Duration = stopwatch.Elapsed,
            WasCancelled = wasCancelled,
            TimedOut = timedOut,
        };
    }

    /// <summary>Best-effort process (and child tree) kill; never throws.</summary>
    private static void KillSafely(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to kill process {Id} after cancellation/timeout.", SafeProcessId(process));
        }
    }

    private static int SafeProcessId(Process process)
    {
        try
        {
            return process.Id;
        }
        catch
        {
            return -1;
        }
    }
}
