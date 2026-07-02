namespace GeminiGuiApp.UI;

public partial class ChatPanel
{
    private System.ComponentModel.IContainer? components = null;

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
    /// Placeholder init. Full chat UI (message list, input box, toolbar)
    /// is built in Phase 4.
    /// </summary>
    private void InitializeComponent()
    {
        this.SuspendLayout();
        //
        // ChatPanel
        //
        this.Dock = DockStyle.Fill;
        this.Name = "ChatPanel";
        this.Size = new Size(600, 400);
        this.ResumeLayout(false);
    }

    #endregion
}
