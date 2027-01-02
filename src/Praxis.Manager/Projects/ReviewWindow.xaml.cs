using Praxis.Engine;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Praxis.Desktop;

// Presents a proposed file effect with the context needed to review it.
internal record FileRow(FileChange Change)
{
    public string Name => Change.Path;
    public string Label => Change.Kind.ToString();
    public string LocalEffect => Change.After == null ? "Remove" : Change.Before == null ? "Recreate" : "Replace";
    public bool IsConflict => Change.Kind == Engine.Change.Conflict && CanResolve;
    public bool CanResolve { get; init; }
    public bool NeedsAttention => Change.Kind is Engine.Change.Conflict or Engine.Change.Retire or Engine.Change.Archive;
    public string Fingerprints => $"Before   {Change.Before ?? "Absent"}\nAfter      {Change.After ?? "Absent"}";
}

// Shows the held and current selections next to each other in the project review.
internal sealed record PendingProjectChoices(string Saved,string Current);

// Connects a conflict picker entry to the exact project preview and file it will open.
internal sealed record ConflictReview(ReviewItem Item,FileRow File)
{
    public string Label => $"{Item.Name} · {File.Name}";
}

// Keeps a project preview or refusal with its explanation for batch review.
internal record ReviewItem(string Name, string Folder, Preview? Preview, string Detail)
{
    public PendingProjectChoices? Pending { get; init; }
    public bool HasPendingChoices => Pending != null;
    public bool BackUpLocalEdits { get; set; } = true;
    public bool HasLocalEdits => Preview is { LocalEdits.IsEmpty: false };
    public bool CanBackUp => HasLocalEdits && Preview!.LocalEdits.Any(change => change.Before != null);
    public FileRow[] EditedFiles => Preview?.LocalEdits.Select(c => new FileRow(c)).ToArray() ?? [];
    public bool NeedsChoice => HasPendingChoices && !Ready;
    public bool HoldsSkills { get; init; }
    public bool HoldsTools { get; init; }
    internal ProjectRow? InstallSource { get; init; }
    internal bool HasOriginalGuidance { get; init; }
    private bool RequestedGuidanceReplacement { get; init; }
    public bool CanChooseGuidance => HasOriginalGuidance && !HasPreparedAssessment;
    public bool ReplaceGuidance => Preview?.ReplacesGuidance ?? RequestedGuidanceReplacement;
    public bool OffersAssessment => Preview?.SupportsAssessment == true && PreparedAssessment?.Merge == null;
    internal AssessmentSession? PreparedAssessment { get; init; }
    public bool HasPreparedAssessment => PreparedAssessment != null;
    internal bool AssessmentAllowsRecovery { get; init; }
    public bool HasWorkflowActions => OffersAssessment || HasPreparedAssessment || CanCompareGuidance || CanChooseGuidance;
    public bool AffectsLocalWorkflows => Preview is { ReplacesLocalWorkflows: true };
    public bool CanCompareGuidance => Preview is { GuidanceImage: not null } or { ProjectRouting: not null };
    public bool CanDeferWorkflowChange => AffectsLocalWorkflows || Preview?.ProjectRouting != null || CanChooseGuidance;
    public bool Ready => Preview?.CanApply == true && (!HasPreparedAssessment || AssessmentAllowsRecovery);
    public string State => Ready ? Preview!.Operation.ToString() : HasPreparedAssessment ? "Assessment prepared" :
        NeedsChoice ? "On hold" : "Skipped";
    public bool NeedsAttention => !Ready;
    public FileRow[] Files => Preview?.Changes.Where(c => c.Kind != Change.Unchanged)
        .Select(c => new FileRow(c) { CanResolve = Preview.Operation != Operation.Recover }).ToArray() ?? [];
    public bool HasFiles => Files.Length > 0;
    public bool Expanded => Preview?.Blocked == true || AffectsLocalWorkflows;
    public string Header => $"Inspect {Files.Length} file decisions";

    internal static ReviewItem[] PrepareSelection(Manager manager,IEnumerable<ProjectRow> rows,Operation operation) =>
        ForBatch(rows.Select(row => Prepare(manager,row,operation)).ToArray());

    internal static ReviewItem[] ForBatch(ReviewItem[] reviews)
    {
        var multiplePlanned = reviews.Count(item => item.Preview?.CanApply == true) > 1;
        if (!multiplePlanned) return reviews;
        return reviews.Select(item => item.Preview is { CanApply: true, RequiresIndividualReview: true }
            ? item with { Preview = null, HoldsSkills = false, HoldsTools = false,
                Detail = "Review this project individually. Close this review and uncheck the other projects before trying again." }
            : item).ToArray();
    }

    private static (ProjectRow? Source,bool HasGuidance) CaptureInstallSource(ProjectRow row,Operation operation)
    {
        if (operation != Operation.Update || row.Info.Version != null || row.Info.Recovery) return (null,false);
        return (row.CopyForReview(),File.Exists(Path.Combine(row.Root,LegacySkills.GuidancePath)));
    }

    // Keep blocked projects in the review with their reason so a batch cannot silently drop them.
    public static ReviewItem Prepare(Manager manager,ProjectRow row,Operation operation,bool? replaceGuidance = null,InstallationIdentity? proposal = null)
    {
        if (row.ChoicesOnHold && operation is Operation.Update or Operation.Move or Operation.Downgrade)
            return new(row.Name,row.Root,null,"Choose Apply framework to review the pending choices for this project.");
        if (operation == Operation.Update && row.Tools.Length == 0)
            return new(row.Name,row.Root,null,"Enable a coding tool in Settings to prepare a Praxis installation for this project.");
        if (operation == Operation.Update && row.HasToolEdits && row.HasPendingSkillChange)
            return new(row.Name,row.Root,null,
                "For an installed project, apply skill and coding tool changes separately. Restore the installed tool selection, apply the skills, then choose the new tools.");
        var (source,hasGuidance) = CaptureInstallSource(row,operation);
        bool replacement = replaceGuidance ?? hasGuidance;
        try
        {
            var plan = (operation switch
            {
                Operation.Rollback => manager.PreviewRollback(row.Root),
                Operation.Recover => manager.Undo(row.Root,recover:true),
                Operation.Move => manager.ChangeTools(row.Root,row.HasToolEdits ? row.Tools : [row.Destination]),
                Operation.Downgrade => manager.DowngradeSkills(row.Root),
                Operation.Uninstall => manager.Uninstall(row.Root),
                _ => manager.PlanSkills(row.Root,row.Skills,row.Tools,replacement,proposal)
            }).ReviewLocalEdits();
            if (plan.CheckoutToken != row.Info.CheckoutToken || plan.InstalledHash != row.Info.LockHash ||
                (operation != Operation.Recover && plan.ProfileHash != row.Info.ProfileHash))
                return new(row.Name,row.Root,null,"Project or verification settings changed. Refresh and review the selection again.");
            var (versions,detail) = DescribeOperation(plan,operation == Operation.Rollback ? plan.Operation : operation);
            if (operation == Operation.Rollback && plan.Operation != Operation.Rollback)
                detail = "The previous installation record is unavailable. " + detail +
                    (plan.Operation == Operation.Uninstall ? " To install an older framework instead, select it under Manage frameworks and reopen Roll back." : "");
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
                detail += DescribeHistory(plan);
            }
            return new(row.Name,row.Root,plan,$"{versions}\n{detail}")
            {
                InstallSource = source, HasOriginalGuidance = hasGuidance, RequestedGuidanceReplacement = replacement,
                HoldsSkills = plan.CanApply && holdsSkills,
                HoldsTools = plan.CanApply && holdsTools
            };
        }
        catch (Exception e)
        {
            return new(row.Name,row.Root,null,e.Message)
            {
                InstallSource = source, HasOriginalGuidance = hasGuidance, RequestedGuidanceReplacement = replacement
            };
        }
    }

    private static string DescribeHistory(Preview plan)
    {
        if (plan.HistoryLocation != plan.Checkout.Destination) return $"\nLocal history  {plan.HistoryLocation}";
        var move = plan.Checkout.Legacy is { } legacy
            ? $"\nPraxis will try to verify and move this checkout’s history from {legacy} to your Windows profile. " +
              "If it cannot safely complete the copy, the operation can use history in its current location." : "";
        return $"{move}\nLocal history  {HistoryLocation.Display(plan.Checkout)}";
    }

    internal ReviewItem WithPreparedAssessment(Manager? manager,AssessmentStore? assessments,Operation operation)
    {
        if (assessments == null) return this;
        try
        {
            var session = Preview is { } plan ? assessments.Resume(plan) : assessments.Resume(Folder);
            if (session != null && Preview is { Operation: Operation.Recover } recovery)
            {
                var issue = AssessmentHold.RecoveryIssue(recovery,session.SkillDirectory,session.StageDirectory);
                return this with { PreparedAssessment = session, AssessmentAllowsRecovery = issue == null,
                    Detail = $"{Detail}\n{issue ?? "Recovery leaves the prepared assessment available for review."}" };
            }
            var item = this;
            if (session?.ProposedInstall is { } saved && InstallSource != null && manager != null)
            {
                // Only the generated IDs and explicit backup choice survive a reopened preview.
                // After cleanup, the assessment still verifies the newly observed files and choices.
                item = Prepare(manager,InstallSource,operation,session.ReplaceGuidance,saved) with { Pending = Pending };
            }
            if (session?.Merge != null)
                return item with { PreparedAssessment = session,
                    Detail = "A temporary merge skill is active. Review saved instructions in Project details, or cancel the temporary skill here." };
            return item with { PreparedAssessment = session, AssessmentAllowsRecovery = false };
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
        {
            return this with { Preview = null, PreparedAssessment = null, AssessmentAllowsRecovery = false, Detail = error.Message };
        }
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
            detail = plan.RestoresOriginalInstallation
                ? $"Remove the active {ProjectRow.ToolNames(plan.SourceTools)} installation and restore the pre-adoption files in one operation."
                : "Remove files listed in the Praxis receipt and any recognized Praxis section in AGENTS.md. The original installation history is missing. Any existing project backups are kept.";
        if (plan is { CanApply: true, ProjectRouting: not null })
            detail += (plan.Changes.Any(change => change.Path == LegacySkills.GuidancePath)
                ? "\nApplying updates where the Praxis section points your coding assistant. The rest of AGENTS.md stays as it is."
                : "\nAGENTS.md already points to the right Praxis skills. Applying leaves this file as it is.") +
                " Restoring the original files during uninstall requires the installation history.";
        if (plan.SwitchesIntegration)
        {
            var source = ProjectRow.ToolNames(plan.SourceTools);
            var target = ProjectRow.ToolNames(plan.TargetTools);
            var framework = plan.Installed == plan.Target ? plan.Target : $"{plan.Installed} → {plan.Target}";
            versions = operation == Operation.Recover ? $"Interrupted switch · restore {target} {plan.Target}" :
                $"{source}   →   {target}   ·   Praxis {framework}";
            if (plan.CanApply)
            {
                var additions = plan.TargetTools.Except(plan.SourceTools).ToArray();
                var removals = plan.SourceTools.Except(plan.TargetTools).ToArray();
                var routes = additions.Select(id => $"Use {(id == CodingTools.Codex ? ".agents/skills/" : ".claude/skills/")} for {ProjectRow.Client(id)}.")
                    .Concat(removals.Select(id => $"Retire the {ProjectRow.Client(id)} entry points."));
                detail = string.Join(" ",routes) +
                    (plan.Installed != plan.Target && operation != Operation.Recover ? "\nReview the framework changes in the file list." : "") +
                    "\nKeep local companions, verification controls and project instructions outside the Praxis section. Start a fresh client session afterwards.";
            }
        }
        if (plan.CanApply && operation is (Operation.Update or Operation.Downgrade) && !plan.Configured)
            detail += "\nPraxis has no project verification guide configured.";
        detail += DescribeGuidance(plan,operation);
        if (plan.Operation == Operation.Rollback) detail += DescribeRestoredEdits(plan);
        if (plan.HistoryWarning is { } historyWarning)
            detail += $"\n{historyWarning} Review the available changes before deciding whether to continue.";
        // All review rebuilds, including after assessment or conflict resolution,
        // use this description so a current advisory never disappears silently.
        if (plan.RouteWarnings.Count != 0) detail += "\n" + string.Join("\n",plan.RouteWarnings);
        return (versions,detail);
    }

    private static string DescribeRestoredEdits(Preview plan)
    {
        var restored = plan.Images.Where(image => image.LocalAfter &&
            plan.Changes.Any(change => change.Path == image.Path && change.Before != change.After))
            .Select(image => image.Path).ToArray();
        return restored.Length == 0 ? "" : "\nRollback restores the recorded local state for\n" +
            string.Join("\n",restored);
    }

    private static string DescribeGuidance(Preview plan,Operation operation)
    {
        var detail = "";
        if (plan.LegacyFileCount > 0 && plan.CanApply && operation != Operation.Recover)
            detail += operation == Operation.Update
                ? $"\nArchive {plan.LegacyFileCount} legacy engineering {(plan.LegacyFileCount == 1 ? "file" : "files")}" +
                    (plan.ReplacesGuidance ? "." : " and add Praxis routing to AGENTS.md.")
                : $"\nRestore {plan.LegacyFileCount} legacy engineering files" +
                    (plan.PreservesGuidance ? "." : " and the original project routing.");
        if (plan.ReplacesGuidance)
            detail += $"\nSave the original as {plan.BackupPath} in this project. Only Praxis instructions will be active in AGENTS.md until you merge the project rules. Review them later in Project details.";
        else if (plan.PreservesGuidance)
            detail += "\nThe active instructions or saved copy differ from the installation record. Praxis will keep your current AGENTS.md and any saved copies. Check its Praxis links after applying.";
        else if (plan.CanApply && operation is (Operation.Rollback or Operation.Uninstall) && plan.Images.Any(i => GuidanceBackup.IsBackup(i.Path)))
            detail += (plan.BackupPath == null ? "" : $"\nSave the edited AGENTS.md as {plan.BackupPath}.") +
                "\nRestore the original AGENTS.md and remove the unchanged installation backup.";
        return detail;
    }

    private static string RecoveryDetail(Preview plan)
    {
        if (plan.Target != null)
            return plan.LegacyFileCount > 0 && !plan.PreservesGuidance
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
    private readonly Manager? assessmentManager;
    private readonly AssessmentStore? assessments;
    private bool choosing;
    internal ReviewItem[] Reviews { get; private set; } = [];

    private static string MoveLabel(Preview preview) => preview.TargetTools.Count == 1
        ? $"Move to {ProjectRow.Client(preview.TargetTools[0])}"
        : $"Use {ProjectRow.ToolNames(preview.TargetTools)}";

    internal ReviewWindow(ReviewItem[] items, Operation operation, string kitId,
        Bundle? bundle = null,Action<FrameworkDraft>? rememberDraft = null,
        Func<ReviewItem,bool,Task<ReviewItem?>>? choosePending = null,
        Manager? assessmentManager = null,AssessmentStore? assessments = null)
    {
        this.operation = operation;
        this.kitId = kitId;
        this.bundle = bundle;
        this.rememberDraft = rememberDraft;
        this.choosePending = choosePending;
        this.assessmentManager = assessmentManager;
        this.assessments = assessments;
        entries = [..items];
        InitializeComponent();
        Closing += (_,e) => e.Cancel = choosing;
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        RefreshReview();
    }

    private void RefreshReview()
    {
        var items = Reviews = ReviewItem.ForBatch([..entries]);
        Items.ItemsSource = null;
        Items.ItemsSource = items;
        int n = items.Count(r => r.Ready);
        var action = operation == Operation.Rollback && n == 1 ? items.Single(i => i.Ready).Preview!.Operation : operation;
        Heading.Text = action switch
        {
            Operation.Move => "Review integration move",
            Operation.Uninstall => "Review Praxis uninstall",
            Operation.Downgrade => "Review downgrade",
            Operation.Rollback => "Review rollback",
            Operation.Recover => "Review recovery",
            _ => "Review changes"
        };
        var projects = n == 1 ? "1 project" : $"{n} projects";
        var held = items.Count(item => item.NeedsChoice);
        var confirmsWorkflowChanges = items.Any(item => item.Ready && item.CanDeferWorkflowChange);
        Summary.Text = $"{n} ready   ·   {items.Length - n - held} skipped   ·   {items.Where(i => i.Ready).Sum(i => i.Files.Length)} file changes";
        if (held > 0) Summary.Text += $"   ·   {held} on hold";
        if (action is Operation.Update or Operation.Downgrade or Operation.Move) Summary.Text += $"   ·   Manifest {kitId[..12]}…";
        if (items.Any(i => i.HoldsSkills || i.HoldsTools))
            Summary.Text += "\nPending choices will be available for review after the operation.";
        Summary.ToolTip = action is Operation.Update or Operation.Downgrade or Operation.Move ? kitId : null;
        Footer.Text = n == 0 && held > 0 ? "Choose how to handle a project’s pending choices to continue." :
            confirmsWorkflowChanges ? "Accept and apply confirms the changes shown for every ready project. You can inspect details or defer a project before applying." :
            items.Any(item => item.HasPreparedAssessment && !item.AssessmentAllowsRecovery) ?
                "Complete or cancel a prepared assessment before applying to that project." :
            n == 0 ? "No changes can be applied. Close this preview to return to the project list." :
            action == Operation.Move ? "Only this project will move. Credentials, conversations and subscriptions stay with their respective clients." :
            action == Operation.Uninstall ? "This ends the adoption for the project shown above. Manager and your other projects stay in place." :
            action == Operation.Downgrade ? "Only this project will change. Roll back to return to its current version." :
            "Only the ready projects will change. Each is checked and applied separately. Local rollback history stays outside the worktree.";
        RefreshConflictActions(items,n != 0);
        if (items.Any(item => item.Ready && item.HasLocalEdits))
            Footer.Text += " Applying will change the listed local edits.";
        if (items.Any(item => item.Ready && item.Preview?.PreservesGuidance == true))
            Footer.Text += " Praxis will keep the current instructions for projects marked to keep AGENTS.md.";
        if (items.Any(item => item.Ready && item.Preview?.HistoryWarning != null))
            Footer.Text += " Continue with the verified changes shown?";
        Confirm.Content = action switch
        {
            Operation.Rollback => $"Roll back {projects}",
            Operation.Move => n == 1 ? MoveLabel(items.Single(i => i.Ready).Preview!) : "Change coding tools",
            Operation.Uninstall => "Uninstall Praxis",
            Operation.Downgrade => "Install older release",
            Operation.Recover => "Restore previous state",
            _ when confirmsWorkflowChanges => $"Accept and apply to {projects}",
            _ => $"Apply to {projects}"
        };
        Confirm.IsEnabled = n > 0;
        Dismiss.Content = items.Length == 0 ? "Close" : "Cancel";
    }

    private void ReviewProjectRoutingClick(object sender,RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: ReviewItem { Preview: { } preview, CanCompareGuidance: true } item }) return;
        new ProjectRoutingWindow(item.Name,preview,item.Ready) { Owner = this }.ShowDialog();
    }

    private void DeferWorkflowChangeClick(object sender,RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: ReviewItem item }) DeferWorkflowChange(item);
    }

    internal void DeferWorkflowChange(ReviewItem item)
    {
        var index = EntryIndex(item);
        if (index < 0 || !entries[index].CanDeferWorkflowChange) return;
        entries[index] = item with { Preview = null, InstallSource = null, HasOriginalGuidance = false,
            Detail = "Deferred. This project will stay as it is." };
        RefreshReview();
    }

    private int EntryIndex(ReviewItem item) => entries.FindIndex(review =>
        review.Folder.Equals(item.Folder,StringComparison.OrdinalIgnoreCase));

    private async void PendingChoiceClick(object sender,RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ReviewItem item } button)
            await ChoosePendingAsync(item,button.Tag is "Restore");
    }

    private async void GuidanceChoiceClick(object sender,RoutedEventArgs e)
    {
        if (sender is CheckBox { DataContext: ReviewItem item } box)
            await ChooseGuidanceAsync(item,box.IsChecked == true);
    }

    internal async Task ChooseGuidanceAsync(ReviewItem item,bool replace)
    {
        if (choosing || assessmentManager == null || !item.CanChooseGuidance || item.InstallSource == null) return;
        var index = EntryIndex(item);
        if (index < 0) return;
        choosing = true;
        ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = Confirm.IsEnabled = false;
        try
        {
            var row = item.InstallSource.CopyForReview();
            if (item.Preview is { } plan) row.SetSkills(plan.TargetSkills);
            entries[index] = await AssessmentPreparation.RunAsync(() => ReviewItem.Prepare(assessmentManager,row,operation,replace)
                .WithPreparedAssessment(assessmentManager,assessments,operation),Footer);
        }
        catch (Exception error) { entries[index] = item with { Preview = null, Detail = error.Message }; }
        finally
        {
            choosing = false;
            ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = true;
            RefreshReview();
        }
    }

    internal async Task ChoosePendingAsync(ReviewItem item,bool restore)
    {
        if (choosing || choosePending == null || !item.HasPendingChoices) return;
        var index = entries.FindIndex(review => review.Folder.Equals(item.Folder,StringComparison.OrdinalIgnoreCase));
        if (index < 0) return;
        choosing = true;
        ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = Confirm.IsEnabled = false;
        try
        {
            var decision = await choosePending(item,restore);
            if (decision == null) entries.RemoveAt(index);
            else entries[index] = await ReadPreparedAssessmentAsync(decision);
        }
        catch (Exception error)
        {
            entries[index] = item with { Detail = error.Message };
        }
        finally
        {
            choosing = false;
            ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = true;
            RefreshReview();
        }
    }

    private void RefreshConflictActions(ReviewItem[] items,bool anyReady)
    {
        var conflicts = items.SelectMany(item => item.Files.Where(file => file.IsConflict)
            .Select(file => new ConflictReview(item,file))).ToArray();
        ConflictPanel.Visibility = conflicts.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        ConflictFiles.ItemsSource = conflicts;
        ConflictFiles.SelectedIndex = conflicts.Length == 0 ? -1 : 0;
        if (conflicts.Length != 0 && !anyReady)
            Footer.Text = "Review the file conflict above to see what’s needed before continuing.";
    }

    private void ResolveRequiredConflictClick(object sender,RoutedEventArgs e)
    {
        if (ConflictFiles.SelectedItem is ConflictReview conflict)
            OpenFileComparison(conflict.Item,conflict.File);
    }

    private void ResolveConflictClick(object sender,RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: ReviewItem item, DataContext: FileRow file })
            OpenFileComparison(item,file);
    }

    private void OpenFileComparison(ReviewItem item,FileRow file)
    {
        if (choosing || item.Preview is not { } preview || EntryIndex(item) < 0) return;
        var dialog = new FileConflictWindow(preview,file.Name,bundle,rememberDraft) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.Resolved is not { } resolved) return;
        var (versions,detail) = ReviewItem.DescribeOperation(resolved,operation);
        entries[EntryIndex(item)] = item with
        {
            Preview = resolved,
            Detail = $"{versions}\n{detail}\nLocal copies have been saved for approved replacements."
        };
        RefreshReview();
    }

    private async void AssessClick(object sender,RoutedEventArgs e)
    {
        if (choosing || assessmentManager == null ||
            sender is not FrameworkElement { DataContext: ReviewItem item } || item.Preview is not { } preview) return;
        var index = EntryIndex(item);
        if (index < 0) return;
        choosing = true;
        ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = Confirm.IsEnabled = false;
        try
        {
            var (session,evidence,problem) = await AssessmentPreparation.RunAsync(() => assessments == null
                ? (null,AdoptionEvidence.Capture(preview),null) : assessments.OpenForReview(preview),Footer);
            var dialog = new AdoptionReviewWindow(assessmentManager,assessments,preview,evidence,session,problem) { Owner = this };
            if (dialog.ShowDialog() != true || dialog.Reviewed is not { } reviewed)
            {
                var inspected = await ReadPreparedAssessmentAsync(item);
                entries[index] = item.HasPreparedAssessment && !inspected.HasPreparedAssessment
                    ? await RefreshAfterAssessmentAsync(inspected) : inspected;
                return;
            }
            var (versions,detail) = ReviewItem.DescribeOperation(reviewed,operation);
            entries[index] = item with
            {
                Preview = reviewed, PreparedAssessment = null,
                Detail = $"{versions}\n{detail}\nProject workflow review completed."
            };
        }
        catch (Exception error)
        {
            // Keep the preview and make a failed or inaccessible review visible.
            entries[index] = item with { Detail = error.Message };
        }
        finally
        {
            choosing = false;
            ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = true;
            RefreshReview();
        }
    }

    private Task<ReviewItem> ReadPreparedAssessmentAsync(ReviewItem item) =>
        AssessmentPreparation.RunAsync(() => item.WithPreparedAssessment(assessmentManager,assessments,operation),Footer);

    private async void CancelPreparedClick(object sender,RoutedEventArgs e)
    {
        if (choosing || assessments == null ||
            sender is not FrameworkElement { DataContext: ReviewItem item } || item.PreparedAssessment is not { } active) return;
        var index = EntryIndex(item);
        if (index < 0) return;
        choosing = true;
        ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = Confirm.IsEnabled = false;
        try
        {
            var cleanup = await Task.Run(() => assessments.Cancel(active));
            var refreshed = await RefreshAfterAssessmentAsync(item with { PreparedAssessment = null });
            entries[index] = refreshed with { Detail = $"{refreshed.Detail}\n{cleanup}" };
        }
        catch (Exception error) { entries[index] = await ReadPreparedAssessmentAsync(item with { Detail = error.Message }); }
        finally
        {
            choosing = false;
            ConflictPanel.IsEnabled = Items.IsEnabled = Dismiss.IsEnabled = true;
            RefreshReview();
        }
    }

    private async Task<ReviewItem> RefreshAfterAssessmentAsync(ReviewItem item)
    {
        if (assessmentManager == null || item.Preview is not { } original) return item;
        try
        {
            var preview = await Task.Run(() => assessmentManager.Refresh(original));
            var (versions,detail) = ReviewItem.DescribeOperation(preview,operation);
            return item with { Preview = preview, Detail = $"{versions}\n{detail}" };
        }
        catch (Exception error) { return item with { Preview = null, Detail = error.Message }; }
    }

    private void ConfirmClick(object sender,RoutedEventArgs e) => DialogResult = true;
}
