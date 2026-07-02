namespace GeminiGuiApp.UI;

public partial class TerminalPanel
{
    private System.ComponentModel.IContainer? components = null;
    private RichTextBox _output = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    /// Placeholder init: a read-only, monospace output box docked to fill.
    /// ANSI color parsing, copy/clear/save-log toolbar, and auto-scroll
    /// wiring are added in Phase 7.
    /// </summary>
    private void InitializeComponent()
    {
        this._output = new RichTextBox();
        this.SuspendLayout();
        //
        // _output
        //
        this._output.Dock = DockStyle.Fill;
        this._output.ReadOnly = true;
        this._output.BorderStyle = BorderStyle.None;
        this._output.Font = new Font("Cascadia Mono", 9.5f);
        this._output.Text = "Terminal ready. Gemini CLI output will appear here.";
        this.Controls.Add(this._output);
        //
        // TerminalPanel
        //
        this.Dock = DockStyle.Fill;
        this.Name = "TerminalPanel";
        this.Size = new Size(900, 180);
        this.ResumeLayout(false);
    }

    #endregion
}
