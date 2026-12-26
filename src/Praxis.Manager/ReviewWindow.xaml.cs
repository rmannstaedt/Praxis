using Praxis.Engine;
using System.Windows;
using System.Windows.Controls;

namespace Praxis.Desktop;

// Presents a proposed file effect with the context needed to review it.
internal record FileRow(FileChange Change)
{
    public string Name => Change.Path;
    public string Label => Change.Kind.ToString();
    public bool IsConflict => Change.Kind == Engine.Change.Conflict && CanResolve;
    public bool CanResolve { get; init; }
    public string Colour => Change.Kind is Engine.Change.Conflict or Engine.Change.Retire or Engine.Change.Archive ? "#A14624" : "#076D65";
    public string Fingerprints => $"Before   {Change.Before ?? "Absent"}\nAfter      {Change.After ?? "Absent"}";
}

// Shows the held and current selections next to each other in the project review.
internal sealed record PendingProjectChoices(string Saved,string Current);

// Keeps a project preview or refusal with its explanation for batch review.
internal record ReviewItem(string Name, string Folder, Preview? Preview, string Detail)
{
    public PendingProjectChoices? Pending { get; init; }
    public bool HasPendingChoices => Pending != null;
    public bool NeedsChoice => HasPendingChoices && !Ready;
    public bool HoldsSkills { get; init; }
    public bool HoldsTools { get; init; }
    public bool Ready => Preview?.CanApply == true;
    public string State => NeedsChoice ? "On hold" : Ready ? Preview!.Operation.ToString() : "Skipped";
    public string Colour => Ready ? "#076D65" : "#92500C";
    public FileRow[] Files => Preview?.Changes.Where(c => c.Kind != Change.Unchanged)
        .Select(c => new FileRow(c) { CanResolve = Preview.Operation != Operation.Recover }).ToArray() ?? [];
    public bool HasFiles => Files.Length > 0;
    public bool Expanded => Preview?.Blocked == true;
    public string Header => $"Inspect {Files.Length} file decisions";

    internal static ReviewItem[] PrepareSelection(Manager manager,IEnumerable<ProjectRow> rows,Operation operation) =>
        ForBatch(rows.Select(row => Prepare(manager,row,operation)).ToArray());

    internal static ReviewItem[] ForBatch(ReviewItem[] reviews)
    {
        if (reviews.Count(item => item.Ready) <= 1) return reviews;
        return reviews.Select(item => item.Ready && item.Preview!.RequiresIndividualReview
            ? item with { Preview = null, HoldsSkills = false, HoldsTools = false,
                Detail = "Review this project individually. Close this review and uncheck the other projects before trying again." }
            : item).ToArray();
    }

    // Keep blocked projects in the review with their reason so a batch cannot silently drop them.
    public static ReviewItem Prepare(Manager manager,ProjectRow row,Operation operation)
    {
        if (row.ChoicesOnHold && operation is Operation.Update or Operation.Move or Operation.Downgrade)
            return new(row.Name,row.Root,null,"Choose Apply framework to review the pending choices for this project.");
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
            bool holdsSkills = row.HasSkillEdits &&
                plan.Operation is Operation.Rollback or Operation.Uninstall or Operation.Move or Operation.Downgrade;
            bool holdsTools = row.HasToolEdits &&
                plan.Operation is Operation.Rollback or Operation.Uninstall or Operation.Downgrade;
            if (plan.CanApply)
            {
                if (holdsSkills)
                    detail = $"Pending skill choices will be available for review after this operation ({string.Join(", ",row.Skills.Select(ProjectRow.SkillTitle))}).\n" + detail;
                if (holdsTools)
                    detail = $"Pending coding tool choices will be available for review after this operation ({row.ToolSelection}).\n" + detail;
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
                HoldsSkills = plan.CanApply && holdsSkills,
                HoldsTools = plan.CanApply && holdsTools
            };
        }
        catch (Exception e) { return new(row.Name,row.Root,null,e.Message); }
    }

    internal static (string Versions,string Detail) DescribeOperation(Preview plan,Operation operation)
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
    private readonly Operation operation;
    private readonly string kitId;
    private readonly Bundle? bundle;
    private readonly Action<FrameworkDraft>? rememberDraft;
    private readonly Func<ReviewItem,bool,Task<ReviewItem?>>? choosePending;
    private readonly List<ReviewItem> entries;
    private bool choosing;
    internal ReviewItem[] Reviews { get; private set; } = [];

    private static string MoveLabel(Preview preview) => preview.TargetTools.Count == 1
        ? $"Move to {ProjectRow.Client(preview.TargetTools[0])}"
        : $"Use {ProjectRow.ToolNames(preview.TargetTools)}";

    internal ReviewWindow(ReviewItem[] items, Operation operation, string kitId,
        Bundle? bundle = null,Action<FrameworkDraft>? rememberDraft = null,
        Func<ReviewItem,bool,Task<ReviewItem?>>? choosePending = null)
    {
        entries = [..items];
        this.operation = operation;
        this.kitId = kitId;
        this.bundle = bundle;
        this.rememberDraft = rememberDraft;
        this.choosePending = choosePending;
        InitializeComponent();
        Closing += (_,e) => e.Cancel = choosing;
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Heading.Text = operation switch
        {
            Operation.Move => "Review integration move",
            Operation.Uninstall => "Review full Praxis uninstall",
            Operation.Downgrade => "Review downgrade",
            Operation.Rollback => "Review rollback",
            Operation.Recover => "Review recovery",
            _ => "Review changes"
        };
        RefreshReview();
    }

    private void RefreshReview()
    {
        var items = Reviews = ReviewItem.ForBatch([..entries]);
        Items.ItemsSource = null;
        Items.ItemsSource = items;
        int n = items.Count(r => r.Ready);
        var projects = n == 1 ? "1 project" : $"{n} projects";
        var held = items.Count(item => item.NeedsChoice);
        Summary.Text = $"{n} ready   ·   {items.Length - n - held} skipped   ·   {items.Where(i => i.Ready).Sum(i => i.Files.Length)} file changes";
        if (held > 0) Summary.Text += $"   ·   {held} on hold";
        if (operation is Operation.Update or Operation.Downgrade or Operation.Move) Summary.Text += $"   ·   Manifest {kitId[..12]}…";
        if (items.Any(i => i.HoldsSkills || i.HoldsTools))
            Summary.Text += "\nPending choices will be available for review after the operation.";
        Summary.ToolTip = operation is Operation.Update or Operation.Downgrade or Operation.Move ? kitId : null;
        Footer.Text = n == 0 && held > 0 ? "Choose how to handle a project’s pending choices to continue." :
            n == 0 ? "No changes can be applied. Close this preview to return to the project list." :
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
        Dismiss.Content = items.Length == 0 ? "Close" : "Cancel";
    }

    private async void PendingChoiceClick(object sender,RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ReviewItem item } button)
            await ChoosePendingAsync(item,button.Tag is "Restore");
    }

    internal async Task ChoosePendingAsync(ReviewItem item,bool restore)
    {
        if (choosing || choosePending == null || !item.HasPendingChoices) return;
        var index = entries.FindIndex(review => review.Folder.Equals(item.Folder,StringComparison.OrdinalIgnoreCase));
        if (index < 0) return;
        choosing = true;
        Items.IsEnabled = Dismiss.IsEnabled = Confirm.IsEnabled = false;
        try
        {
            var decision = await choosePending(item,restore);
            if (decision == null) entries.RemoveAt(index);
            else entries[index] = decision;
        }
        catch (Exception error)
        {
            entries[index] = item with { Detail = error.Message };
        }
        finally
        {
            choosing = false;
            Items.IsEnabled = Dismiss.IsEnabled = true;
            RefreshReview();
        }
    }

    private void ResolveConflictClick(object sender,RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: ReviewItem item, DataContext: FileRow file } ||
            item.Preview is not { } preview) return;
        var dialog = new FileConflictWindow(preview,file.Name,bundle,rememberDraft) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Resolved is not { } resolved) return;
        var (versions,detail) = ReviewItem.DescribeOperation(resolved,operation);
        entries[entries.IndexOf(item)] = item with
        {
            Preview = resolved,
            Detail = $"{versions}\n{detail}\nLocal copies have been saved for approved replacements."
        };
        RefreshReview();
    }

    private void ConfirmClick(object sender,RoutedEventArgs e) => DialogResult = true;
}
