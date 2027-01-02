using System.IO;
using System.Text;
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
        routing = preview.ProjectRouting;
        var image = preview.GuidanceImage;
        if (image == null && routing == null)
            throw new InvalidDataException("This preview has no AGENTS.md to show.");

        // Use the images from the operation being confirmed. Only the unchanged
        // routing case has no write image and uses its captured document directly.
        var before = image == null ? routing!.Document : image.Before;
        var after = image == null ? routing!.Document : image.After;
        bool changes = (before == null) != (after == null) || !before.AsSpan().SequenceEqual(after);
        Current.Text = DisplayFile(before);
        Proposed.Text = DisplayFile(after);
        ProposedPanel.Visibility = changes ? Visibility.Visible : Visibility.Collapsed;
        Section.Visibility = routing == null ? Visibility.Collapsed : Visibility.Visible;

        DescribeFileChange(preview,changes);
        NextStep.Text = ready
            ? "Close this comparison to return to the preview. If you edit AGENTS.md, open a fresh preview before applying."
            : "Close this comparison and check the project’s status in the preview.";
        if (ready && routing != null && preview.Operation is Operation.Install or Operation.Update)
            NextStep.Text = "Close this viewer and choose Accept and apply in the preview when you’re ready. If you edit the file, open a fresh preview first.";
    }

    private static string DisplayFile(byte[]? document)
    {
        if (document == null) return "AGENTS.md does not exist.";
        try { return Utf8.GetString(document); }
        catch (DecoderFallbackException)
        {
            return "This version of AGENTS.md uses an encoding that Manager cannot display as UTF-8.";
        }
    }

    private void DescribeFileChange(Preview preview,bool changes)
    {
        if (!changes)
        {
            Summary.Text = "Applying the update leaves AGENTS.md as it is.";
            Explanation.Text = "The file already tells your coding assistant where to find the Praxis skills.";
        }
        else if (preview.ReplacesGuidance)
        {
            Summary.Text = "Applying replaces the current AGENTS.md.";
            Explanation.Text = $"Manager saves the current file as {preview.BackupPath}. Your assistant will use the file shown on the right.";
        }
        else if (routing != null)
        {
            Summary.Text = "Applying the update changes only the Praxis section in AGENTS.md.";
            Explanation.Text = $"The updated section points to the Praxis skills for {ProjectRow.ToolNames(preview.TargetTools)}. Your other instructions stay as they are.";
        }
        else Summary.Text = "Review the proposed change to AGENTS.md.";
    }

    internal ProjectRoutingWindow(string folder,string projectName,string filename,string active,string backup) : this(folder,projectName)
    {
        Title = "Compare project instructions";
        Summary.Text = "The original installation record is unavailable.";
        Explanation.Text = "Compare the backup you chose with AGENTS.md. Use your editor to merge the instructions you want to keep.";
        NextStep.Text = "If AGENTS.md is absent, its pane is empty.";
        Current.Text = active;
        Proposed.Text = backup;
        CurrentLabel.Content = "Current _AGENTS.md";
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
