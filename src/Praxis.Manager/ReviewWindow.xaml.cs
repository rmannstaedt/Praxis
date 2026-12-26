using Praxis.Engine;
using System.Windows;

namespace Praxis.Desktop;

// Presents a proposed file effect with the context needed to review it.
internal record FileRow(FileChange Change)
{
    public string Name => Change.Path;
    public string Label => Change.Kind.ToString();
    public string Colour => Change.Kind is Engine.Change.Conflict or Engine.Change.Retire or Engine.Change.Archive ? "#A14624" : "#076D65";
    public string Fingerprints => $"Before   {Change.Before ?? "Absent"}\nAfter      {Change.After ?? "Absent"}";
}

// Keeps a project preview or refusal with its explanation for batch review.
internal record ReviewItem(string Name, string Folder, Preview? Preview, string Detail)
{
    public bool DiscardsSkills { get; init; }
    public bool DiscardsTools { get; init; }
    public bool Ready => Preview?.CanApply == true;
    public string State => Ready ? Preview!.Operation.ToString() : "Skipped";
    public string Colour => Ready ? "#076D65" : "#92500C";
    public FileRow[] Files => Preview?.Changes.Where(c => c.Kind != Change.Unchanged).Select(c => new FileRow(c)).ToArray() ?? [];
    public bool HasFiles => Files.Length > 0;
    public bool Expanded => Preview?.Blocked == true;
    public string Header => $"Inspect {Files.Length} file decisions";

    internal static ReviewItem[] PrepareSelection(Manager manager,IEnumerable<ProjectRow> rows,Operation operation)
    {
        var reviews = rows.Select(row => Prepare(manager,row,operation)).ToArray();
        if (reviews.Count(item => item.Ready) <= 1) return reviews;
        return reviews.Select(item => item.Ready && item.Preview!.RequiresIndividualReview
            ? new ReviewItem(item.Name,item.Folder,null,
                "Review this project individually. Your choices are still available in the project row.")
            : item).ToArray();
    }

    // Keep blocked projects in the review with their reason so a batch cannot silently drop them.
    public static ReviewItem Prepare(Manager manager,ProjectRow row,Operation operation)
    {
        if (operation == Operation.Update && row.Tools.Length == 0)
            return new(row.Name,row.Root,null,"Enable a coding tool in Settings to prepare a Praxis installation for this project.");
        if (operation == Operation.Update && row.HasToolEdits && row.HasPendingSkillChange)
            return new(row.Name,row.Root,null,
                "For an installed project, apply skill and coding tool changes separately. Restore the installed tool selection, apply the skills, then choose the new tools.");
        try
        {
            var plan = operation switch
            {
                Operation.Rollback or Operation.Recover => manager.Undo(row.Root,operation == Operation.Recover),
                Operation.Move => manager.ChangeTools(row.Root,row.HasToolEdits ? row.Tools : [row.Destination]),
                Operation.Downgrade => manager.DowngradeSkills(row.Root),
                Operation.Uninstall => manager.Uninstall(row.Root),
                _ => manager.PlanSkills(row.Root,row.Skills,row.Tools)
            };
            if (plan.CheckoutToken != row.Info.CheckoutToken || plan.InstalledHash != row.Info.LockHash ||
                (operation != Operation.Recover && plan.ProfileHash != row.Info.ProfileHash))
                return new(row.Name,row.Root,null,"Project or verification settings changed. Refresh and review the selection again.");
            var (versions,detail) = DescribeOperation(plan,operation);
            bool discardsSkills = row.HasSkillEdits &&
                plan.Operation is Operation.Rollback or Operation.Uninstall or Operation.Move or Operation.Downgrade;
            bool discardsTools = row.HasToolEdits &&
                plan.Operation is Operation.Rollback or Operation.Uninstall or Operation.Downgrade;
            var discards = plan.CanApply && (discardsSkills || discardsTools);
            if (plan.CanApply)
            {
                if (discards)
                {
                    var choices = row.Skills.Length == 0 ? "No Praxis skills" : string.Join(", ",row.Skills.Select(ProjectRow.SkillTitle));
                    if (discardsSkills)
                        detail = $"Confirming discards unapplied skill edits for this project ({choices}). Cancel to keep them.\n" + detail;
                    if (discardsTools)
                        detail = $"Confirming discards unapplied coding tool choices ({row.ToolSelection}). Cancel to keep them.\n" + detail;
                }
                if (plan.Target != null)
                {
                    var skills = plan.TargetSkills.Count == 0 ? "None" : string.Join(", ",plan.TargetSkills.Select(ProjectRow.SkillTitle));
                    detail += $"\nPraxis skills   {skills}";
                }
                detail += $"\n{ProjectRow.ToolNames(plan.TargetTools.Count > 0 ? plan.TargetTools : plan.SourceTools)} · {(plan.Configured ? "Project declaration present" : "No project declaration")}";
                detail += $"\nLocal history  {plan.HistoryLocation}";
            }
            return new(row.Name,row.Root,plan,$"{versions}\n{detail}")
            {
                DiscardsSkills = plan.CanApply && discardsSkills,
                DiscardsTools = plan.CanApply && discardsTools
            };
        }
        catch (Exception e) { return new(row.Name,row.Root,null,e.Message); }
    }

    private static (string Versions,string Detail) DescribeOperation(Preview plan,Operation operation)
    {
        var versions = $"{plan.Installed ?? "Not installed"}   →   {plan.Target ?? "Not installed"}";
        string detail = plan.Issue ?? (plan.Blocked ? "Local changes or existing files need reconciliation. No changes will be applied to this project." :
            !plan.CanApply ? "Already current." :
            operation == Operation.Recover ? RecoveryDetail(plan) :
            plan.Target == null ? "Remove the managed installation and restore the previous files." :
            operation == Operation.Rollback ? $"Restore the previous {ProjectRow.ToolNames(plan.TargetTools)} installation of Praxis {plan.Target} and its skills and standards from local history." :
            "Install the selected skills and framework standards.");
        if (plan.CanApply && operation == Operation.Uninstall)
            detail = $"Remove the active {ProjectRow.ToolNames(plan.SourceTools)} installation and restore the pre-adoption files in one operation.";
        if (plan.SwitchesIntegration)
        {
            var source = ProjectRow.ToolNames(plan.SourceTools);
            var target = ProjectRow.ToolNames(plan.TargetTools);
            versions = operation == Operation.Recover ? $"Interrupted switch · restore {target} {plan.Target}" :
                $"{source}   →   {target}   ·   Praxis {plan.Target}";
            if (plan.CanApply)
            {
                var additions = plan.TargetTools.Except(plan.SourceTools).ToArray();
                var removals = plan.SourceTools.Except(plan.TargetTools).ToArray();
                var routes = additions.Select(id => $"Use {(id == CodingTools.Codex ? ".agents/skills/" : ".claude/skills/")} for {ProjectRow.Client(id)}.")
                    .Concat(removals.Select(id => $"Retire the {ProjectRow.Client(id)} entry points."));
                detail = string.Join(" ",routes) +
                    "\nRetain .agents/framework/, local companions, verification controls and project instructions outside the Praxis section. Start a fresh client session afterwards.";
            }
        }
        if (plan.CanApply && operation is (Operation.Update or Operation.Downgrade) && !plan.Configured)
            detail += "\nPraxis has no project verification guide configured.";
        if (plan.LegacyFileCount > 0 && plan.CanApply && operation != Operation.Recover)
            detail += operation == Operation.Update
                ? $"\nArchive {plan.LegacyFileCount} legacy engineering {(plan.LegacyFileCount == 1 ? "file" : "files")} and add Praxis routing to AGENTS.md."
                : $"\nRestore {plan.LegacyFileCount} legacy engineering files and the original project routing.";
        return (versions,detail);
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

// Requests approval for the displayed project and file changes before returning control.
public partial class ReviewWindow : Window
{
    private static string MoveLabel(Preview preview) => preview.TargetTools.Count == 1
        ? $"Move to {ProjectRow.Client(preview.TargetTools[0])}"
        : $"Use {ProjectRow.ToolNames(preview.TargetTools)}";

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
            Operation.Move => "Review integration move",
            Operation.Uninstall => "Review full Praxis uninstall",
            Operation.Downgrade => "Review downgrade",
            Operation.Rollback => "Review rollback",
            Operation.Recover => "Review recovery",
            _ => "Review changes"
        };
        Summary.Text = $"{n} ready   ·   {items.Length - n} skipped   ·   {items.Where(i => i.Ready).Sum(i => i.Files.Length)} file changes";
        if (operation is Operation.Update or Operation.Downgrade or Operation.Move) Summary.Text += $"   ·   Manifest {kitId[..12]}…";
        int discards = items.Count(i => i.DiscardsSkills || i.DiscardsTools);
        if (discards > 0)
        {
            string choices = items.Any(i => i.DiscardsSkills) ?
                items.Any(i => i.DiscardsTools) ? "skill edits and coding tool choices" : "skill edits" :
                "coding tool choices";
            Summary.Text += $"\nUnapplied {choices} will be discarded in {discards} {(discards == 1 ? "project" : "projects")}. Cancel to keep them.";
        }
        Summary.ToolTip = operation is Operation.Update or Operation.Downgrade or Operation.Move ? kitId : null;
        Footer.Text = n == 0 ? "No changes can be applied. Close this preview to return to the project list." :
            operation == Operation.Move ? "Only this project will move. Credentials, conversations and subscriptions stay with their respective clients." :
            operation == Operation.Uninstall ? "This ends the adoption for the project shown above. Manager and your other projects stay in place." :
            operation == Operation.Downgrade ? "Only this project will change. Roll back to return to its current version." :
            "Only the ready projects will change. Each is checked and applied separately. Local rollback history stays outside the worktree.";
        Confirm.Content = operation switch
        {
            Operation.Rollback => $"Roll back {projects}",
            Operation.Move => n == 1 ? MoveLabel(items.Single(i => i.Ready).Preview!) : "Change coding tools",
            Operation.Uninstall => "Uninstall Praxis",
            Operation.Downgrade => "Install older release",
            Operation.Recover => "Restore previous state",
            _ => $"Apply to {projects}"
        };
        Confirm.IsEnabled = n > 0;
    }

    private void ConfirmClick(object sender,RoutedEventArgs e) => DialogResult = true;
}
