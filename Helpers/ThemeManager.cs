namespace GeminiGuiApp.Helpers;

/// <summary>
/// Centralized dark-theme palette and application logic. Having one place that
/// owns the colors means Phase 10 (Settings → Theme) can swap palettes later
/// without touching every form.
/// </summary>
public static class ThemeManager
{
    public static class Dark
    {
        public static readonly Color Background = Color.FromArgb(24, 24, 27);
        public static readonly Color Surface = Color.FromArgb(32, 32, 36);
        public static readonly Color SurfaceAlt = Color.FromArgb(40, 40, 45);
        public static readonly Color Border = Color.FromArgb(55, 55, 60);
        public static readonly Color TextPrimary = Color.FromArgb(230, 230, 235);
        public static readonly Color TextSecondary = Color.FromArgb(150, 150, 158);
        public static readonly Color Accent = Color.FromArgb(90, 130, 240);
        public static readonly Color AccentHover = Color.FromArgb(110, 150, 255);
    }

    /// <summary>
    /// Recursively applies the dark palette to a control and all its children.
    /// Safe to call once from each top-level Form's constructor after
    /// InitializeComponent().
    /// </summary>
    public static void ApplyDark(Control root)
    {
        root.BackColor = Dark.Background;
        root.ForeColor = Dark.TextPrimary;

        ApplyRecursive(root);
    }

    private static void ApplyRecursive(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            switch (child)
            {
                case ToolStrip toolStrip:
                    toolStrip.Renderer = new DarkToolStripRenderer();
                    toolStrip.BackColor = Dark.Surface;
                    toolStrip.ForeColor = Dark.TextPrimary;
                    break;

                case SplitContainer splitContainer:
                    splitContainer.BackColor = Dark.Border;
                    splitContainer.Panel1.BackColor = Dark.Background;
                    splitContainer.Panel2.BackColor = Dark.Background;
                    break;

                case Button button:
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = Dark.Border;
                    button.BackColor = Dark.SurfaceAlt;
                    button.ForeColor = Dark.TextPrimary;
                    break;

                case TextBoxBase textBox:
                    textBox.BackColor = Dark.SurfaceAlt;
                    textBox.ForeColor = Dark.TextPrimary;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;

                case ListBox or TreeView or ListView:
                    child.BackColor = Dark.Surface;
                    child.ForeColor = Dark.TextPrimary;
                    break;

                default:
                    child.BackColor = Dark.Background;
                    child.ForeColor = Dark.TextPrimary;
                    break;
            }

            if (child.HasChildren)
            {
                ApplyRecursive(child);
            }
        }
    }
}

/// <summary>Minimal flat dark renderer so ToolStrip/MenuStrip match the palette.</summary>
public sealed class DarkToolStripRenderer : ToolStripProfessionalRenderer
{
    public DarkToolStripRenderer() : base(new DarkColorTable()) { }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        // Skip the default border for a flatter look.
    }
}

internal sealed class DarkColorTable : ProfessionalColorTable
{
    public override Color ToolStripGradientBegin => ThemeManager.Dark.Surface;
    public override Color ToolStripGradientMiddle => ThemeManager.Dark.Surface;
    public override Color ToolStripGradientEnd => ThemeManager.Dark.Surface;
    public override Color MenuItemSelected => ThemeManager.Dark.SurfaceAlt;
    public override Color MenuItemSelectedGradientBegin => ThemeManager.Dark.SurfaceAlt;
    public override Color MenuItemSelectedGradientEnd => ThemeManager.Dark.SurfaceAlt;
    public override Color MenuItemPressedGradientBegin => ThemeManager.Dark.Accent;
    public override Color MenuItemPressedGradientEnd => ThemeManager.Dark.Accent;
    public override Color ButtonSelectedHighlight => ThemeManager.Dark.SurfaceAlt;
    public override Color ButtonSelectedBorder => ThemeManager.Dark.Accent;
    public override Color SeparatorDark => ThemeManager.Dark.Border;
    public override Color SeparatorLight => ThemeManager.Dark.Border;
}
