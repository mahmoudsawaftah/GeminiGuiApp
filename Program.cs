using GeminiGuiApp.Config;
using GeminiGuiApp.Helpers;
using GeminiGuiApp.Services;
using GeminiGuiApp.UI;
using Serilog;

namespace GeminiGuiApp;

/// <summary>
/// Application entry point. Responsible only for bootstrapping
/// (logging, WinForms init, manual dependency wiring) and handing off
/// to <see cref="MainForm"/>. No business logic should live here.
/// </summary>
internal static class Program
{
    [STAThread]
    private static async Task Main()
    {
        LoggerSetup.Initialize();

        try
        {
            Log.Information("Application starting up.");

            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) =>
                Log.Error(e.Exception, "Unhandled UI thread exception.");

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                Log.Fatal(e.ExceptionObject as Exception, "Unhandled domain exception.");

            // --- Composition root: wire concrete services behind their interfaces. ---
            // No DI container is used (WinForms + this app's size doesn't need one);
            // this is the single place that knows about concrete implementations.
            IConfigService configService = new ConfigService();
            await configService.LoadAsync();

            IProcessService processService = new ProcessService();
            IAIEngine engine = new GeminiCliService(processService, configService);

            Application.Run(new MainForm(engine));
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly.");
        }
        finally
        {
            Log.Information("Application shutting down.");
            Log.CloseAndFlush();
        }
    }
}
