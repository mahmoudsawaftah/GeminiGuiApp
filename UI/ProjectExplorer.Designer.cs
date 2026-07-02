namespace GeminiGuiApp.UI;

public partial class ProjectExplorer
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
    /// Placeholder init. Full tree view + toolbar built in Phase 5.
    /// </summary>
    private void InitializeComponent()
    {
        this.SuspendLayout();
        //
        // ProjectExplorer
        //
        this.Dock = DockStyle.Fill;
        this.Name = "ProjectExplorer";
        this.Size = new Size(250, 400);
        this.ResumeLayout(false);
    }

    #endregion
}
