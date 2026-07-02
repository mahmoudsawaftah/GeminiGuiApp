namespace GeminiGuiApp.UI;

/// <summary>
/// Shows live Gemini CLI output with ANSI color support, copy/clear/save-log
/// actions, and auto-scroll. Implemented fully in Phase 7.
/// </summary>
public partial class TerminalPanel : UserControl
{
    public TerminalPanel()
    {
        InitializeComponent();
    }
}
