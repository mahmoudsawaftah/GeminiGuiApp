namespace GeminiGuiApp.UI;

public partial class MainForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer? components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    // Toolbar
    private ToolStrip _toolStrip = null!;
    private ToolStripButton _btnNewSession = null!;
    private ToolStripButton _btnOpenProject = null!;
    private ToolStripButton _btnSettings = null!;

    // Status bar
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _lblEngineStatus = null!;

    // Layout: outer split = (top: explorer|chat)  /  (bottom: terminal)
    private SplitContainer _mainSplitContainer = null!;
    private SplitContainer _topSplitContainer = null!;

    // Feature panels (each is a real UserControl already defined in its own file)
    private ProjectExplorer _projectExplorer = null!;
    private ChatPanel _chatPanel = null!;
    private TerminalPanel _terminalPanel = null!;

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this._toolStrip = new ToolStrip();
        this._btnNewSession = new ToolStripButton();
        this._btnOpenProject = new ToolStripButton();
        this._btnSettings = new ToolStripButton();

        this._statusStrip = new StatusStrip();
        this._lblEngineStatus = new ToolStripStatusLabel();

        this._mainSplitContainer = new SplitContainer();
        this._topSplitContainer = new SplitContainer();

        this._projectExplorer = new ProjectExplorer();
        this._chatPanel = new ChatPanel();
        this._terminalPanel = new TerminalPanel();

        ((System.ComponentModel.ISupportInitialize)this._mainSplitContainer).BeginInit();
        this._mainSplitContainer.Panel1.SuspendLayout();
        this._mainSplitContainer.Panel2.SuspendLayout();
        this._mainSplitContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this._topSplitContainer).BeginInit();
        this._topSplitContainer.Panel1.SuspendLayout();
        this._topSplitContainer.Panel2.SuspendLayout();
        this._topSplitContainer.SuspendLayout();
        this.SuspendLayout();

        //
        // _toolStrip
        //
        this._btnNewSession.Text = "محادثة جديدة";
        this._btnNewSession.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this._btnOpenProject.Text = "فتح مشروع";
        this._btnOpenProject.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this._btnSettings.Text = "الإعدادات";
        this._btnSettings.DisplayStyle = ToolStripItemDisplayStyle.Text;
        this._btnSettings.Alignment = ToolStripItemAlignment.Right;

        this._toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        this._toolStrip.RenderMode = ToolStripRenderMode.Professional;
        this._toolStrip.Dock = DockStyle.Top;
        this._toolStrip.ImageScalingSize = new Size(20, 20);
        this._toolStrip.Items.AddRange(new ToolStripItem[]
        {
            this._btnNewSession,
            this._btnOpenProject,
            this._btnSettings
        });
        this._toolStrip.Name = "_toolStrip";
        this._toolStrip.Padding = new Padding(6, 4, 6, 4);

        //
        // _statusStrip
        //
        this._lblEngineStatus.Text = "Gemini CLI: غير متصل بعد (Phase 3)";
        this._lblEngineStatus.Spring = true;
        this._lblEngineStatus.TextAlign = ContentAlignment.MiddleLeft;
        this._statusStrip.Items.AddRange(new ToolStripItem[] { this._lblEngineStatus });
        this._statusStrip.Dock = DockStyle.Bottom;
        this._statusStrip.Name = "_statusStrip";
        this._statusStrip.SizingGrip = false;

        //
        // _topSplitContainer  (Project Explorer | Chat)
        //
        this._topSplitContainer.Dock = DockStyle.Fill;
        this._topSplitContainer.Orientation = Orientation.Vertical;
        this._topSplitContainer.FixedPanel = FixedPanel.Panel1;
        this._topSplitContainer.Panel1MinSize = 180;
        this._topSplitContainer.Panel2MinSize = 320;
        this._topSplitContainer.SplitterWidth = 4;
        this._topSplitContainer.Panel1.Controls.Add(this._projectExplorer);
        this._topSplitContainer.Panel2.Controls.Add(this._chatPanel);
        this._topSplitContainer.Name = "_topSplitContainer";

        //
        // _mainSplitContainer  (top row | terminal)
        //
        this._mainSplitContainer.Dock = DockStyle.Fill;
        this._mainSplitContainer.Orientation = Orientation.Horizontal;
        this._mainSplitContainer.FixedPanel = FixedPanel.Panel2;
        this._mainSplitContainer.Panel1MinSize = 300;
        this._mainSplitContainer.Panel2MinSize = 120;
        this._mainSplitContainer.SplitterWidth = 4;
        this._mainSplitContainer.Panel1.Controls.Add(this._topSplitContainer);
        this._mainSplitContainer.Panel2.Controls.Add(this._terminalPanel);
        this._mainSplitContainer.Name = "_mainSplitContainer";

        //
        // MainForm
        //
        this.ClientSize = new Size(1280, 800);
        this.MinimumSize = new Size(960, 600);
        this.Name = "MainForm";
        this.Text = "Gemini GUI Desktop";
        this.StartPosition = FormStartPosition.CenterScreen;

        this.Controls.Add(this._mainSplitContainer);
        this.Controls.Add(this._statusStrip);
        this.Controls.Add(this._toolStrip);

        this._mainSplitContainer.Panel1.ResumeLayout(false);
        this._mainSplitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)this._mainSplitContainer).EndInit();
        this._mainSplitContainer.ResumeLayout(false);
        this._topSplitContainer.Panel1.ResumeLayout(false);
        this._topSplitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)this._topSplitContainer).EndInit();
        this._topSplitContainer.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();

        // Sensible default split positions (applied after layout so
        // Width/Height are already resolved). Wrapped defensively since
        // SplitterDistance throws if it falls outside Min/MaxSize at
        // unusual DPI settings.
        try
        {
            this._topSplitContainer.SplitterDistance = 260;
            this._mainSplitContainer.SplitterDistance = Math.Max(
                this._mainSplitContainer.Panel1MinSize,
                this._mainSplitContainer.Height - 200);
        }
        catch (InvalidOperationException)
        {
            // Fall back to WinForms' own default split position.
        }
    }

    #endregion
}
