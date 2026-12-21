using Praxis.Engine;
using System.Windows;

namespace Praxis.Installer;

internal record FileRow(FileChange Change)
{
    public string Name => Change.Path;
    public string Label => Change.Kind.ToString();
    public string Colour => Change.Kind is Engine.Change.Conflict or Engine.Change.Retire or Engine.Change.Archive ? "#A14624" : "#076D65";
    public string Fingerprints => $"Before   {Change.Before ?? "Absent"}\nAfter      {Change.After ?? "Absent"}";
}

internal record ReviewItem(string Name, string Folder, Preview? Preview, string Detail)
{
    public bool Ready => Preview?.CanApply == true;
    public string State => Ready ? Preview!.Operation.ToString() : "Skipped";
    public string Colour => Ready ? "#076D65" : "#92500C";
    public FileRow[] Files => Preview?.Changes.Where(c => c.Kind != Change.Unchanged).Select(c => new FileRow(c)).ToArray() ?? [];
    public bool HasFiles => Files.Length > 0;
    public bool Expanded => Preview?.Blocked == true;
    public string Header => $"Inspect {Files.Length} file decisions";

    public static ReviewItem Prepare(Manager manager,ProjectRow row,Operation operation)
    {
        try
        {
            var plan = operation is Operation.Rollback or Operation.Recover
                ? manager.Undo(row.Root,operation == Operation.Recover) : manager.Plan(row.Root,row.Options);
            var versions = $"{plan.Installed ?? "Not installed"}   →   {plan.Target ?? "Not installed"}";
            string detail = plan.Issue ?? (plan.Blocked ? "Local changes or existing files need reconciliation. No changes will be applied to this project." :
                !plan.CanApply ? "Already current." :
                operation == Operation.Recover ? RecoveryDetail(plan) :
                plan.Target == null ? "Remove the managed installation and restore the previous files." :
                $"Modules   {string.Join(", ",plan.Modules)}");
            if (plan.CanApply && operation == Operation.Update && !row.Info.Configured)
                detail += "\nPraxis has no project verification adapter configured.";
            if (plan.LegacyFileCount > 0 && plan.CanApply && operation != Operation.Recover)
                detail += operation == Operation.Update
                    ? $"\nArchive {plan.LegacyFileCount} legacy engineering files and add Praxis routing to AGENTS.md."
                    : $"\nRestore {plan.LegacyFileCount} legacy engineering files and the original project routing.";
            return new(row.Name,row.Root,plan,$"{versions}\n{detail}");
        }
        catch (Exception e) { return new(row.Name,row.Root,null,e.Message); }
    }

    private static string RecoveryDetail(Preview plan)
    {
        if (plan.Target != null)
            return plan.LegacyFileCount > 0
                ? $"Restore the installed Praxis {plan.Target} skills and their AGENTS.md routing from before the interruption."
                : $"Restore Praxis {plan.Target} and its pinned files from before the interruption.";
        return plan.LegacyFileCount > 0
            ? "Restore the original engineering skills and project routing from before the interrupted adoption."
            : "Restore the files from before the interrupted first installation.";
    }
}

public partial class ReviewWindow : Window
{
    internal ReviewWindow(ReviewItem[] items, Operation operation, string kitId)
    {
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Items.ItemsSource = items;
        int n = items.Count(r => r.Ready);
        var projects = n == 1 ? "1 project" : $"{n} projects";
        Heading.Text = operation switch
        {
            Operation.Rollback => "Review rollback",
            Operation.Recover => "Review recovery",
            _ => "Review changes"
        };
        Summary.Text = $"{n} ready   ·   {items.Length - n} skipped   ·   {items.Where(i => i.Ready).Sum(i => i.Files.Length)} file changes";
        if (operation == Operation.Update) Summary.Text += $"   ·   Manifest {kitId[..12]}…";
        Summary.ToolTip = operation == Operation.Update ? kitId : null;
        Footer.Text = n == 0 ? "No changes can be applied. Close this preview to return to the project list." :
            "Only the ready projects will change. Each is checked again and applied separately. The latest rollback point is stored in .praxis-history beside the project.";
        Confirm.Content = operation switch
        {
            Operation.Rollback => $"Roll back {projects}",
            Operation.Recover => "Restore previous state",
            _ => $"Apply to {projects}"
        };
        Confirm.IsEnabled = n > 0;
    }

    private void ConfirmClick(object sender,RoutedEventArgs e) => DialogResult = true;
}
