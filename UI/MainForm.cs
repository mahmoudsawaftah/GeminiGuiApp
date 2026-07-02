using GeminiGuiApp.Helpers;
using GeminiGuiApp.Services;

namespace GeminiGuiApp.UI;

/// <summary>
/// The application's main window. Hosts the toolbar, project explorer,
/// chat panel, and terminal viewer inside resizable split panels.
/// </summary>
public partial class MainForm : Form
{
    private static readonly TimeSpan AvailabilityCheckTimeout = TimeSpan.FromSeconds(8);

    private readonly IAIEngine _engine;

    public MainForm(IAIEngine engine)
    {
        _engine = engine;

        InitializeComponent();
        ThemeManager.ApplyDark(this);
        WireToolbarActions();

        this.Load += async (_, _) => await RefreshEngineStatusAsync();
    }

    /// <summary>
    /// Hooks toolbar buttons to their handlers. Kept separate from
    /// InitializeComponent (designer-owned) so it survives designer regeneration.
    /// Most actions are still placeholders here; real behavior lands in the
    /// phase that owns that feature (noted per handler).
    /// </summary>
    private void WireToolbarActions()
    {
        _btnSettings.Click += (_, _) =>
        {
            using var settingsForm = new SettingsForm();
            settingsForm.ShowDialog(this);
        };

        // TODO Phase 5: wire to ProjectExplorer.OpenFolder via a folder picker.
        _btnOpenProject.Click += (_, _) =>
            MessageBox.Show(this, "هيتفعل بـ Phase 5 - Project Explorer.", "قريباً",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        // TODO Phase 4/9: wire to ChatPanel.StartNewConversation + SessionService.
        _btnNewSession.Click += (_, _) =>
            MessageBox.Show(this, "هيتفعل بـ Phase 4 - Chat.", "قريباً",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Pings the configured Gemini CLI executable (via <see cref="IAIEngine.IsAvailableAsync"/>)
    /// and reflects the result in the status bar. Fully async - never blocks the UI thread,
    /// and any failure is caught and shown as a status message rather than crashing the app.
    /// </summary>
    private async Task RefreshEngineStatusAsync()
    {
        _lblEngineStatus.Text = $"{_engine.EngineName}: جارِ التحقق من الاتصال...";

        try
        {
            using var cts = new CancellationTokenSource(AvailabilityCheckTimeout);
            bool isAvailable = await _engine.IsAvailableAsync(cts.Token);

            _lblEngineStatus.Text = isAvailable
                ? $"{_engine.EngineName}: متصل ✓"
                : $"{_engine.EngineName}: غير موجود - تحقق من مسار الـ CLI بالإعدادات";
        }
        catch (OperationCanceledException)
        {
            _lblEngineStatus.Text = $"{_engine.EngineName}: انتهت مهلة التحقق من الاتصال";
        }
        catch (Exception ex)
        {
            _lblEngineStatus.Text = $"{_engine.EngineName}: تعذر التحقق ({ex.Message})";
        }
    }
}
