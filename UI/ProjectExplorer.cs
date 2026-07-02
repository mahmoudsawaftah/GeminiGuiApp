namespace GeminiGuiApp.UI;

/// <summary>
/// Tree view of the current project's files and folders, with create/rename/
/// delete/search operations. Ignores .git, node_modules, bin, obj, and hidden
/// folders. Implemented fully in Phase 5.
/// </summary>
public partial class ProjectExplorer : UserControl
{
    public ProjectExplorer()
    {
        InitializeComponent();
    }
}
