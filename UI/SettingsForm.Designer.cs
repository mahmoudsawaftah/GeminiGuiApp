namespace GeminiGuiApp.UI;

public partial class SettingsForm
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
    /// Placeholder init. Full settings form built in Phase 10.
    /// </summary>
    private void InitializeComponent()
    {
        this.SuspendLayout();
        //
        // SettingsForm
        //
        this.ClientSize = new Size(500, 400);
        this.Name = "SettingsForm";
        this.Text = "Settings";
        this.StartPosition = FormStartPosition.CenterParent;
        this.ResumeLayout(false);
    }

    #endregion
}
