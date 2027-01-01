using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Desktop;

// Shows the exact documents captured by the project preview without granting approval or writing files.
public partial class ProjectRoutingWindow : Window
{
    private readonly string folder;
    private readonly ProjectRoutingChange? routing;

    private ProjectRoutingWindow(string folder,string projectName)
    {
        this.folder = folder;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        ProjectTitle.Text = projectName;
        ProjectTitle.ToolTip = projectName;
        FilePath.Text = Path.Combine(folder,LegacySkills.GuidancePath);
    }

    internal ProjectRoutingWindow(string projectName,Preview preview,bool ready) : this(preview.Project,projectName)
    {
        routing = preview.ProjectRouting ?? throw new InvalidDataException("This preview has no Praxis section to show.");
        // An unchanged paragraph has no file write in the preview. Its proposed document is also the original.
        var original = preview.Images.SingleOrDefault(image => image.Path == LegacySkills.GuidancePath)?.Before ?? routing.Document;
        var changes = !original.AsSpan().SequenceEqual(routing.Document);
        Summary.Text = changes ? "Applying the update changes only the Praxis section in AGENTS.md." :
            "Applying the update leaves AGENTS.md as it is.";
        Explanation.Text = changes
            ? $"The updated section points to the Praxis skills for {ProjectRow.ToolNames(preview.TargetTools)}. Your other instructions stay as they are."
            : "The file already tells your coding assistant where to find the Praxis skills.";
        NextStep.Text = ready
            ? "Close this viewer and choose Accept and apply in the preview when you’re ready. If you edit the file, open a fresh preview first."
            : "Close this viewer and check the project’s status in the preview.";
        Current.Text = Utf8.GetString(original);
        ProposedPanel.Visibility = changes ? Visibility.Visible : Visibility.Collapsed;
        if (changes) Proposed.Text = Utf8.GetString(routing.Document);
    }

    internal ProjectRoutingWindow(string folder,string projectName,string filename,string active,string backup) : this(folder,projectName)
    {
        Title = "Compare project instructions";
        Summary.Text = "The original installation record is unavailable.";
        Explanation.Text = "Compare the backup you chose with AGENTS.md. Use your editor to merge the instructions you want to keep.";
        NextStep.Text = "If AGENTS.md is absent, its pane is empty.";
        Current.Text = active;
        Proposed.Text = backup;
        ProposedLabel.Content = filename;
        AutomationProperties.SetName(Proposed,"Selected AGENTS.md backup");
        Section.Visibility = Visibility.Collapsed;
    }

    private void OpenFolderClick(object sender,RoutedEventArgs e) => Notice.Text = ExplorerFolder.Open(folder);

    private void GoToSectionClick(object sender,RoutedEventArgs e) => GoToSection();

    internal void GoToSection()
    {
        if (routing == null) return;
        ScrollToSection(Current,routing.Before);
        if (ProposedPanel.Visibility == Visibility.Visible) ScrollToSection(Proposed,routing.After);
        Current.Focus();
    }

    private static void ScrollToSection(TextBox document,string section)
    {
        var start = document.Text.IndexOf(section,StringComparison.Ordinal);
        if (start < 0) return;
        document.Select(start,0);
        int line = document.GetLineIndexFromCharacterIndex(start);
        if (line >= 0) document.ScrollToLine(line);
    }
}
