using Microsoft.Win32;
using Praxis.Engine;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;

namespace Praxis.Desktop;

// Coordinates project discovery and review so changes are visible before application.
public partial class MainWindow : Window
{
    private readonly WorkspaceStore? store;
    private readonly Func<string[]> detectTools;
    private readonly Func<Bundle> readIncluded;
    private readonly Func<Bundle,bool>? confirmIncluded;
    private WorkspaceSettings settings = WorkspaceSettings.Empty;
    internal FrameworkWorkspace FrameworkLibrary { get; }
    private Manager manager = new(Bundle.BuiltIn);
    private ProjectRow[] projects = [];
    private bool busy;
    private bool stale = true;
    private bool includedUnavailable;
    private string? savedFrameworkIssue;
    private string[] scanNotes = [];
    private string? ScanDetails => scanNotes.Length == 0 ? null : string.Join("\n",scanNotes);
    private Dictionary<string,string> lastSeen = new(StringComparer.OrdinalIgnoreCase);
    // Never use an unavailable row for an operation. Retain its unconfirmed choices
    // only until a fresh scan can compare checkout, pin and project declaration.
    private Dictionary<string,ProjectRow> deferred = new(StringComparer.OrdinalIgnoreCase);
    // When the checkout, pin or profile changes, keep the draft as text only.
    // It may be consulted during this session but can never become an action.
    private readonly HashSet<string> detachedEdits = new(StringComparer.Ordinal);
    private CancellationTokenSource? scanCancellation;

    public MainWindow() : this(Environment.GetCommandLineArgs().Contains("--temporary-session")
        ? null : WorkspaceStore.ForUser()) { }

    internal MainWindow(WorkspaceStore? preferences,Func<string[]>? detectTools = null,
        Func<Bundle>? readIncluded = null,Func<Bundle,bool>? confirmIncluded = null,ManagerUpdateCheck? updateCheck = null)
    {
        store = preferences;
        this.detectTools = detectTools ?? CodingToolDetection.Inspect;
        this.readIncluded = readIncluded ?? IncludedFramework.Open;
        this.confirmIncluded = confirmIncluded;
        FrameworkLibrary = new(store,() => settings,next => settings = next,
            () => PreferenceWarning.Visibility == Visibility.Visible,error => PreferenceIssue(error,false));
        InitializeComponent();
        ConfigureUpdateChecks(updateCheck ?? ManagerUpdateCheck.Public);
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        Edition.Text = $"v. {typeof(MainWindow).Assembly.GetName().Version!.ToString(3)}" +
            (store == null ? "   ·   Temporary session" : "");
        const string tagline = "AI ENGINEERING FOR SOFTWARE TEAMS";
        // WPF has no letter-spacing property. Keep the unspaced name for assistive technology.
        Tagline.Text = string.Join("\u200A",tagline.AsEnumerable());
        AutomationProperties.SetName(Tagline,tagline);
        Loaded += async (_,_) => await StartAsync();
    }

    private void FitTagline(object sender,SizeChangedEventArgs e)
    {
        // Hidden retains its measured width so resizing and framework aliases can bring it back.
        // The two star columns share spare width in a 1:2 ratio, including after alias changes.
        const double minimumLeftGap = 22;
        Tagline.Visibility = Tagline.ActualWidth + 3 * minimumLeftGap <= TaglineSpace.ActualWidth
            ? Visibility.Visible : Visibility.Hidden;
    }

    private void SettingsClick(object sender,RoutedEventArgs e)
    {
        SettingsButton.ContextMenu.PlacementTarget = SettingsButton;
        SettingsButton.ContextMenu.IsOpen = true;
    }

    private void AboutClick(object sender,RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();

    private async void CodingToolsSettingsClick(object sender,RoutedEventArgs e)
    {
        var editor = new CodingSettingsWindow(settings,detectTools()) { Owner = this };
        if (editor.ShowDialog() == true) await SaveChoicesAsync(editor.Settings);
    }

    private void UserManualClick(object sender,RoutedEventArgs e) =>
        OpenGuide("User manual",ManagerDocuments.UserManual);

    private void AdministratorsGuideClick(object sender,RoutedEventArgs e) =>
        OpenGuide("Administrator's guide",ManagerDocuments.AdministratorsGuide);

    private void OpenGuide(string title,string filename)
    {
        try { ManagerDocuments.OpenGuide(filename); }
        catch (FileNotFoundException)
        {
            MessageBox.Show(this,"The PDF is missing. Run setup for Praxis by Mannstaedt again to restore it.",
                title,MessageBoxButton.OK,MessageBoxImage.Warning);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or Win32Exception or InvalidOperationException)
        {
            MessageBox.Show(this,"Windows could not open the PDF. Check that you have a default PDF viewer and access to the installation folder.",
                title,MessageBoxButton.OK,MessageBoxImage.Warning);
        }
    }

    internal Task StartAsync() => RunAsync("Reading workspace choices…",async () =>
    {
        try
        {
            var saved = store?.Load() ?? WorkspaceSettings.Empty;
            settings = saved;
            PreferenceWarning.Visibility = Visibility.Collapsed;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidDataException or ArgumentException or NotSupportedException)
        {
            PreferenceIssue(e);
            if (projects.Length != 0)
            {
                Notice.Text = "The last project list is still displayed. Reload to refresh it.";
                return;
            }
        }
        var active = await ActiveManagerAsync();
        await LoadAsync(active,cancellable:active == manager);
    });

    private async Task<Manager> ActiveManagerAsync(CancellationToken cancel = default)
    {
        savedFrameworkIssue = null;
        var restored = await FrameworkLibrary.RestoreAsync(manager,registered => OpenFrameworkAsync(registered,cancel:cancel),cancel);
        savedFrameworkIssue = restored.Issue;
        return restored.Manager;
    }

    internal bool UsingIncludedFramework => manager.Kit.Installed;
    internal bool CanSelectIncluded => !UsingIncludedFramework || stale || FrameworkLibrary.HasSavedSelection;

    private void PreferenceIssue(Exception error,bool loading = true)
    {
        PreferenceWarning.Visibility = Visibility.Visible;
        bool reset = loading && store?.CanReset == true;
        ResetPreferences.Visibility = reset ? Visibility.Visible : Visibility.Collapsed;
        PreferenceError.Text = reset
            ? "Manager couldn’t read the saved folders. Reload after correcting the file, or back it up and start with an empty list."
            : "Manager couldn’t access the workspace list. Check the file and reload. " + error.Message;
        PreferenceError.ToolTip = $"{store?.Location}\n{error.Message}";
    }

    internal Task SaveChoicesAsync(WorkspaceSettings next, bool reset = false) =>
        RunAsync("Saving workspace choices…",async () =>
        {
            try { next.Validate(); }
            catch (Exception e) when (e is InvalidDataException or IOException or ArgumentException or NotSupportedException)
            {
                Notice.Text = "Choose a local folder below the drive root. Your saved workspace list is unchanged.";
                return;
            }
            if (!reset && PreferenceWarning.Visibility == Visibility.Visible)
            {
                Notice.Text = "Reload the saved workspace list before changing it.";
                return;
            }
            var added = next.Projects.Except(settings.Projects,StringComparer.OrdinalIgnoreCase).ToArray();
            if (added.Length > 0)
            {
                var validation = await Task.Run(() => Projects.Discover([],added));
                if (validation.Skipped.Length != 0)
                {
                    Notice.Text = "No projects added. " + validation.Skipped[0];
                    Notice.ToolTip = string.Join("\n",validation.Skipped);
                    return;
                }
            }
            string? backup;
            try { backup = store?.Save(next,archive:reset); }
            catch (Exception e)
            {
                PreferenceIssue(e,false);
                Notice.Text = "Workspace changes were not applied. Reload before trying again.";
                return;
            }
            PreferenceWarning.Visibility = Visibility.Collapsed;
            settings = next;
            var active = await ActiveManagerAsync();
            await LoadAsync(active,!reset,active == manager);
            if (backup != null) Notice.Text = $"Preferences reset. Previous file saved at {backup}";
        });

    private async void RetryClick(object sender,RoutedEventArgs e) => await StartAsync();
    private async void ResetClick(object sender,RoutedEventArgs e)
    {
        if (MessageBox.Show(this,"Save a backup of the current preferences and clear the workspace list and pending selections and edits? Your project files will stay in place.",
            "Reset workspace choices",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No) == MessageBoxResult.Yes)
            await SaveChoicesAsync(WorkspaceSettings.Empty,true);
    }

    private async Task RunAsync(string status, Func<Task> work)
    {
        if (busy) return;
        busy = true;
        Surface.IsEnabled = false;
        Notice.ToolTip = null;
        Notice.Text = status;
        try { await work(); }
        catch (OperationCanceledException)
        {
            MarkProjectListStale();
            Notice.Text = "Scan cancelled. The previous list may be out of date. Rescan to enable changes.";
        }
        catch (Exception e) { Notice.Text = e.Message; }
        finally
        {
            Notice.ToolTip ??= ScanDetails;
            busy = false;
            Surface.IsEnabled = true;
        }
    }

    internal bool ConfirmClose(Func<bool> confirm) =>
        !projects.Concat(deferred.Values).Any(p => p.HasEdits) || confirm();

    private void ClosingWindow(object? sender, CancelEventArgs e)
    {
        if (!IsVisible) return;
        if (!busy)
        {
            e.Cancel = !ConfirmClose(() => MessageBox.Show(this,
                "Closing Manager will clear your pending coding tool or skill choices for this session. Close anyway?",
                "Discard pending choices?",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No) == MessageBoxResult.Yes);
            return;
        }
        e.Cancel = true;
        if (scanCancellation != null) CancelClick(sender!,new RoutedEventArgs());
        else Notice.Text = "Please wait for the current operation to finish.";
    }

    internal Task ScanAsync(bool rediscover = false) => RunAsync("Reading projects…",() => LoadAsync(null,rediscover:rediscover));

    private void MarkProjectListStale()
    {
        stale = true;
        UpdateCount();
        MoveIntegration.IsEnabled = Recover.IsEnabled = Downgrade.IsEnabled = Uninstall.IsEnabled = false;
    }

    internal Task RefreshAfterApplyAsync(IEnumerable<Outcome>? results = null,IEnumerable<ReviewItem>? reviews = null)
    {
        MarkProjectListStale();
        // A completed action consumes the batch checkmark when no pending edits remain.
        foreach (var result in results ?? [])
        {
            if (!result.Succeeded) continue;
            var applied = reviews?.FirstOrDefault(review => review.Folder.Equals(result.Project,StringComparison.OrdinalIgnoreCase));
            if (applied?.Preview is not { } preview) continue;
            var prior = projects.FirstOrDefault(p => p.Root.Equals(result.Project,StringComparison.OrdinalIgnoreCase));
            if (prior == null) continue;
            if (applied.HasPendingChoices && !applied.HoldsSkills && !applied.HoldsTools) ReleaseHeldChoices(prior);
            if (preview.Operation is Operation.Install or Operation.Update ||
                preview.Operation == Operation.Move && !applied.HoldsSkills)
                prior.ResetChoices();
            if (!prior.HasEdits) prior.Checked = false;
        }
        return LoadAsync(null,cancellable:false);
    }
    internal void CancelScan() => scanCancellation?.Cancel();

    private async Task LoadAsync(Manager? next,bool preserve = true,bool cancellable = true,bool rediscover = false,Action? beforePublish = null)
    {
        using var source = new CancellationTokenSource();
        scanCancellation = cancellable ? source : null;
        ScanOverlay.Visibility = cancellable ? Visibility.Visible : Visibility.Collapsed;
        try
        {
            next ??= await ActiveManagerAsync(source.Token);
            source.Token.ThrowIfCancellationRequested();
            await ReadProjectsAsync(next,preserve,rediscover,source.Token,beforePublish);
        }
        finally
        {
            scanCancellation = null;
            ScanOverlay.Visibility = Visibility.Collapsed;
        }
    }

    // Groups rows and diagnostics to publish a consistent scan result in the window.
    private sealed record ProjectScan(List<ProjectRow> Rows,List<string> Errors,
        Dictionary<string,string> Observed,Dictionary<string,ProjectRow> Held);

    private static ProjectScan ScanProjects(Manager next,WorkspaceSettings settings,bool preserve,string[] detectedTools,
        Dictionary<string,ProjectRow> old,Dictionary<string,string> lastSeen,CancellationToken token)
    {
        var results = Projects.Discover(settings.Folders,settings.Projects,settings.Excluded,token);
        List<ProjectRow> rows = [];
        List<string> errors = [.. results.Skipped];
        foreach (var root in results.Projects)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                var row = new ProjectRow(next,root,settings.CodingTools,token,detectedTools);
                errors.AddRange(row.Evidence.Warnings.Select(warning => $"{root} — {warning}"));
                rows.Add(row);
            }
            catch (Exception e) when (e is not OperationCanceledException) { errors.Add($"{root} — {e.Message}"); }
        }
        return ReconcileMissing(settings,preserve,old,lastSeen,results,rows,errors);
    }

    private static ProjectScan ReconcileMissing(WorkspaceSettings settings,bool preserve,
        Dictionary<string,ProjectRow> old,Dictionary<string,string> lastSeen,ScanResult results,
        List<ProjectRow> rows,List<string> errors)
    {
        var observed = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows) observed[row.Root] = $"{DateTime.Now:g} · {row.Installed} · {row.Detected}";
        var unavailable = results.Unavailable.Concat(results.Projects.Where(p => !observed.ContainsKey(p))).ToArray();
        foreach (var path in settings.Projects.Concat(lastSeen.Keys).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (observed.ContainsKey(path) || settings.Excluded.Contains(path,StringComparer.OrdinalIgnoreCase)) continue;
            bool manual = settings.Projects.Contains(path,StringComparer.OrdinalIgnoreCase);
            bool edited = preserve && old.TryGetValue(path,out var saved) &&
                (saved.Checked || saved.HasEdits);
            if (!manual && !(settings.Folders.Any(p => Under(path,p)) &&
                (edited || unavailable.Any(p => Under(path,p))))) continue;
            if (lastSeen.TryGetValue(path,out var observation))
            {
                errors.Add($"{path} — Stale. Last seen {observation}. Rescan before making changes.");
                observed[path] = observation;
            }
            else if (manual) errors.Add($"{path} — Saved project unavailable. No current observation.");
        }
        var held = new Dictionary<string,ProjectRow>(StringComparer.OrdinalIgnoreCase);
        if (preserve)
        {
            var ready = rows.ToDictionary(r => r.Root,StringComparer.OrdinalIgnoreCase);
            foreach (var prior in old.Values)
            {
                if (prior.Info.CheckoutToken == null || settings.Excluded.Contains(prior.Root,StringComparer.OrdinalIgnoreCase) ||
                    (!prior.Checked && !prior.HasEdits)) continue;
                ready.TryGetValue(prior.Root,out var row);
                if (row != null && prior.Info.CheckoutToken == row.Info.CheckoutToken &&
                    prior.Info.LockHash == row.Info.LockHash && prior.Info.ProfileHash == row.Info.ProfileHash &&
                    row.RestoreChoices(prior)) continue;
                held.Add(prior.Root,prior);
                if (row != null)
                {
                    row.Checked = false;
                    row.ChoicesOnHold = true;
                }
                errors.Add(HeldChoicesMessage(prior));
            }
        }
        return new(rows,errors,observed,held);

        static bool Under(string path,string parent) => path.Equals(parent,StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith(parent + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
    }

    private async Task ReadProjectsAsync(Manager next,bool preserve,bool rediscover,CancellationToken token,Action? beforePublish)
    {
        var active = Rows.SelectedItem as ProjectRow;
        var old = projects.ToDictionary(p => p.Root,StringComparer.OrdinalIgnoreCase);
        foreach (var pair in deferred) old[pair.Key] = pair.Value;
        bool includeRemoved = rediscover && settings.Excluded.Length > 0 && PreferenceWarning.Visibility != Visibility.Visible;
        var scope = includeRemoved ? settings with { Excluded = [] } : settings;
        var scan = await Task.Run(() => ScanProjects(next,scope,preserve,detectTools(),old,lastSeen,token),token);
        token.ThrowIfCancellationRequested();
        if (includeRemoved && !RestoreRediscoveredRows(scan.Rows)) return;
        // A failed preference save must leave the current release and pending project choices intact.
        beforePublish?.Invoke();
        stale = false;
        Recover.IsEnabled = Downgrade.IsEnabled = Uninstall.IsEnabled = true;
        if (preserve) RecordDetachedEdits(scan,old.Values);
        else detachedEdits.Clear();
        scan.Errors.AddRange(detachedEdits);
        if (savedFrameworkIssue != null) scan.Errors.Insert(0,savedFrameworkIssue);
        deferred = scan.Held;
        lastSeen = scan.Observed;
        scanNotes = scan.Errors.ToArray();
        manager = next;
        includedUnavailable = false;
        projects = scan.Rows.ToArray();
        Release.Text = manager.Kit.Version;
        var source = UsingIncludedFramework
            ? manager.Kit.IncludedBase == null ? "Included framework" : "Included framework · edited"
            : "Local framework";
        Release.Tag = $"{source}\n{manager.Kit.Source}\n{manager.Kit.Id}";
        UpdateFrameworkLabel();
        var roots = settings.Folders.Concat(settings.Projects).ToArray();
        string folderLabel = settings.Folders.Length == 1 ? "scan folder" : "scan folders";
        string manualLabel = settings.Projects.Length == 1 ? "manual entry" : "manual entries";
        Folders.Text = roots.Length == 0 ? "Choose where to look for projects." :
            $"{settings.Folders.Length} {folderLabel}   ·   {settings.Projects.Length} {manualLabel}   ·   Last scan {DateTime.Now:t}";
        Folders.ToolTip = roots.Length == 0 ? Folders.Text : string.Join("\n",roots);
        Locations.IsEnabled = roots.Length + settings.Excluded.Length > 0;
        Filter(active);
        Notice.Text = savedFrameworkIssue != null ? "Saved framework unavailable. Using the included release." :
            ReviewableHolds.Any() ? "Choose Apply framework to review projects on hold." :
            detachedEdits.Count > 0 ? "The scan notice has reference notes about earlier choices." :
            scanNotes.Length > 0 ? "Scan incomplete. Hover here for details about unavailable or excluded locations." :
            roots.Length == 0 ? "Scanning is read-only. You can review each project before making changes." :
            "Select a row, then choose Apply framework. Check boxes to review a batch.";
        Notice.ToolTip = ScanDetails;
    }

    private static string PreviousChoiceDetail(ProjectRow row)
    {
        var choices = new List<string>();
        if (row.HasSkillEdits)
            choices.Add($"skill choices ({(row.Skills.Length == 0 ? "No Praxis skills" : string.Join(", ",row.Skills.Select(ProjectRow.SkillTitle)))})");
        if (row.HasToolEdits) choices.Add($"coding tool choices ({row.ToolSelection})");
        return choices.Count == 0 ? "" : "Previous " + string.Join(" and ",choices);
    }

    private static string HeldChoicesMessage(ProjectRow row)
    {
        var choices = PreviousChoiceDetail(row);
        return $"{row.Root} — {(choices.Length == 0 ? "Project selection" : choices)} on hold. When the project is available, choose Apply framework to review it.";
    }

    private void RecordDetachedEdits(ProjectScan scan,IEnumerable<ProjectRow> previous)
    {
        var current = scan.Rows.ToDictionary(row => row.Root,StringComparer.OrdinalIgnoreCase);
        foreach (var prior in previous)
        {
            if (!prior.HasEdits || scan.Held.ContainsKey(prior.Root)) continue;
            current.TryGetValue(prior.Root,out var row);
            var choices = new List<string>();
            if (prior.HasSkillEdits && (row?.HasSkillEdits != true || !prior.Skills.SequenceEqual(row.Skills)))
            {
                string requested = prior.Skills.Length == 0 ? "No Praxis skills" : string.Join(", ",prior.Skills.Select(ProjectRow.SkillTitle));
                choices.Add($"skill choices ({requested})");
            }
            if (prior.HasToolEdits && (row?.HasToolEdits != true || !prior.Tools.SequenceEqual(row.Tools)))
                choices.Add($"coding tool choices ({prior.ToolSelection})");
            if (choices.Count == 0) continue;
            detachedEdits.Add($"{prior.Root} — Previous {string.Join(" and ",choices)} are for reference only.");
        }
    }

    private bool RestoreRediscoveredRows(IEnumerable<ProjectRow> rows)
    {
        var remaining = settings.Excluded.Except(rows.Select(r => r.Root),StringComparer.OrdinalIgnoreCase).ToArray();
        if (remaining.Length == settings.Excluded.Length) return true;
        var saved = settings with { Excluded = remaining };
        try { store?.Save(saved); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            PreferenceIssue(error,false);
            Notice.Text = "Removed projects could not be restored. Reload workspace choices and try again.";
            return false;
        }
        settings = saved;
        return true;
    }

    private void UpdateFrameworkLabel()
    {
        if (includedUnavailable)
        {
            ReleaseSource.Text = "Included framework unavailable";
            return;
        }
        var alias = GetFrameworkAlias(CurrentFrameworkVersion);
        ReleaseSource.Text = string.IsNullOrWhiteSpace(alias) ? "Framework release" : $"Framework release: {alias}";
    }

    private void Filter(ProjectRow? active = null)
    {
        if (Rows == null) return;
        active ??= Rows.SelectedItem as ProjectRow;
        Hint.Visibility = Search.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        var visible = projects.Where(p => p.Root.Contains(Search.Text.Trim(),StringComparison.OrdinalIgnoreCase)).ToArray();
        Rows.ItemsSource = visible;
        // A replacement checkout at the same path needs its own selection.
        Rows.SelectedItem = visible.FirstOrDefault(p => p == active ||
            active is { Info.CheckoutToken: { } token } && p.Info.CheckoutToken == token &&
            p.Root.Equals(active.Root,StringComparison.OrdinalIgnoreCase));
        ListLabel.Text = $"PROJECT   ({visible.Length})";
        Empty.Text = settings.Folders.Length + settings.Projects.Length == 0 ? "Add a scan folder or an individual project to begin." :
            projects.Length == 0 ? "No projects found. Use Add folder to find candidates, or Add project to select an individual folder."
            : "No matching projects.";
        Empty.Visibility = visible.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        GettingStarted.Visibility = visible.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        UpdateDetails();
        UpdateCount();
    }

    private void UpdateCount()
    {
        var selected = projects.Where(p => p.Checked).ToArray();
        var targets = ApplyTargets(selected);
        var hidden = selected.Count(p => !Rows.Items.Contains(p));
        Selection.Text = !stale && selected.Length == 0 && targets.Length > 0 ? $"Preview for {targets[0].Name}" :
            $"{selected.Length} of {projects.Length} selected" + (hidden > 0 ? $"   ·   {hidden} outside filter" : "");
        if (deferred.Count > 0) Selection.Text += $"   ·   {deferred.Count} on hold";
        Review.IsEnabled = !stale && (targets.Any(p => !p.ChoicesOnHold && p.Tools.Length > 0) || ReviewableHolds.Any());
        Undo.IsEnabled = !stale && RollbackTargets(selected).Any(p => p.Info.CanUninstall);
        SelectUpdates.IsEnabled = Rows.Items.Cast<ProjectRow>().Any(p => p.IsUpdate);
        RemoveProjects.IsEnabled = RemovalTargets().Length > 0;
    }

    private void UpdateDetails()
    {
        SkillList.Children.Clear();
        var row = Rows.SelectedItem as ProjectRow;
        Details.Visibility = row == null ? Visibility.Collapsed : Visibility.Visible;
        if (row == null) return;
        ProjectTitle.Text = row.Name;
        ProjectTitle.ToolTip = row.Root;
        DetailsText.Text = row.Message;
        Managed.Text = row.Managed;
        Evidence.Text = row.Root + "\n" + row.EvidenceText;
        var localFrameworks = FrameworkLibrary.LocalFrameworks;
        if (localFrameworks.Length > 0) Evidence.Text += "\nSaved releases (verified when selected)  —  " +
            string.Join(", ",localFrameworks.Select(k => k.Version));
        Previous.Text = DescribeProjectHistory(row.Info);
        OpenBackups.Visibility = row.Info.BackupFolder == null ? Visibility.Collapsed : Visibility.Visible;
        OpenBackups.ToolTip = row.Info.BackupFolder;
        Downgrade.Visibility = row.Info.Selection == ReleaseSelection.Newer && row.Info.Conflict == null
            ? Visibility.Visible : Visibility.Collapsed;
        MoveIntegration.Visibility = row.Info.Version != null && (row.HasToolEdits || row.Info.Integration != null &&
            row.ToolChoices.Contains(row.Destination))
            ? Visibility.Visible : Visibility.Collapsed;
        MoveIntegration.Content = row.HasToolEdits ? "Review coding tool changes…" : $"Move to {ProjectRow.Client(row.Destination)}…";
        MoveHint.Text = row.ChoicesOnHold ? "Choose Apply framework to review the pending choices before moving." :
            row.Info.Selection == ReleaseSelection.Newer ? "Choose the installed release or a newer release before changing coding tools." :
            row.Info.Conflict != null ? "Resolve the conflict before changing coding tools." :
            row.HasPendingSkillChange ? "Apply or revert skill changes before changing coding tools." : "";
        MoveIntegration.IsEnabled = !stale && row.CanChooseTools && MoveHint.Text.Length == 0;
        MoveHint.Visibility = MoveIntegration.Visibility == Visibility.Visible && MoveHint.Text.Length > 0
            ? Visibility.Visible : Visibility.Collapsed;
        Uninstall.Visibility = row.Info.CanUninstall ? Visibility.Visible : Visibility.Collapsed;
        Recover.Visibility = row.Info.Recovery ? Visibility.Visible : Visibility.Collapsed;
        ShowSkills(row);
    }

    private static string DescribeProjectHistory(ProjectInfo info)
    {
        var description = info.UndoIssue ?? info.UndoVersion switch
        {
            null when info.CanUninstall => "No earlier installation record is available. Roll back can review an older selected release or removal of the current release.",
            null => "No matching local rollback point.",
            "Not installed" => "Roll back to remove the last installation.",
            _ when info.UndoTools.Length > 0 && !info.UndoTools.SequenceEqual(info.InstalledTools) =>
                $"Roll back to {ProjectRow.ToolNames(info.UndoTools)} with framework {info.UndoVersion}.",
            var version when version == info.Version => "Rollback restores the previous skills and standards.",
            var version => $"Roll back to {version}."
        };
        if (info.HistoryWarning is { } warning) description += " " + warning;
        if (info.CanUninstall && !info.HasOriginalInstallationHistory)
            description += " Uninstall can remove Praxis. Restoring the original files requires the installation history.";
        return description;
    }

    private void ReleaseHeldChoices(ProjectRow row)
    {
        if (!deferred.Remove(row.Root,out var prior)) return;
        row.ChoicesOnHold = false;
        scanNotes = scanNotes.Except([HeldChoicesMessage(prior)]).ToArray();
        Notice.ToolTip = ScanDetails;
    }

    private void ShowSkills(ProjectRow row)
    {
        SkillHint.Text = "All framework standards are included. Choose which Praxis skills to install.";
        var selected = row.Skills.ToHashSet(StringComparer.Ordinal);
        foreach (var name in manager.Kit.Skills)
        {
            var title = ProjectRow.SkillTitle(name);
            var description = $"Include {title} for {row.Name} when you review and apply changes.";
            var box = new CheckBox
            {
                Content = new TextBlock { Text = title,TextWrapping = TextWrapping.Wrap },
                IsChecked = selected.Contains(name), IsEnabled = row.CanEdit && !stale,
                Margin = new Thickness(0,3,0,3), MinHeight = 19, Tag = name, ToolTip = description
            };
            ToolTipService.SetShowOnDisabled(box,true);
            AutomationProperties.SetName(box,title);
            AutomationProperties.SetHelpText(box,description);
            box.Click += (_,_) =>
            {
                row.SetSkills(box.IsChecked == true ? row.Skills.Append(name) : row.Skills.Where(skill => skill != name));
                row.Checked = true;
                UpdateDetails();
                SkillList.Children.OfType<CheckBox>().FirstOrDefault(item => Equals(item.Tag,name))?.Focus();
                UpdateCount();
            };
            SkillList.Children.Add(box);
        }
    }

    private async void AddClick(object sender,RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Add folders to scan", Multiselect = true };
        if (dialog.ShowDialog(this) != true) return;
        var folders = settings.Folders.Union(dialog.FolderNames.Select(Path.TrimEndingDirectorySeparator),
            StringComparer.OrdinalIgnoreCase).ToArray();
        await SaveChoicesAsync(settings with { Folders = folders });
    }

    private async void AddProjectClick(object sender,RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Choose individual project roots", Multiselect = true };
        if (dialog.ShowDialog(this) == true) await AddProjectsAsync(dialog.FolderNames);
    }

    internal Task AddProjectsAsync(IEnumerable<string> roots)
    {
        var paths = roots.Select(Path.TrimEndingDirectorySeparator).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        try { (WorkspaceSettings.Empty with { Projects = paths }).Validate(); }
        catch (Exception e) when (e is IOException or ArgumentException or InvalidDataException or NotSupportedException)
        {
            Notice.Text = "Choose a local project folder below a drive root.";
            return Task.CompletedTask;
        }
        return SaveChoicesAsync(settings with
        {
            Projects = settings.Projects.Union(paths,StringComparer.OrdinalIgnoreCase).ToArray(),
            Excluded = settings.Excluded.Except(paths,StringComparer.OrdinalIgnoreCase).ToArray()
        });
    }

    internal Task RemoveProjectAsync(string path) => RemoveProjectsAsync([path]);

    internal Task RemoveProjectsAsync(string[] paths) => SaveChoicesAsync(settings with
    {
        Projects = settings.Projects.Except(paths,StringComparer.OrdinalIgnoreCase).ToArray(),
        Excluded = settings.Excluded.Union(paths,StringComparer.OrdinalIgnoreCase).ToArray()
    });

    internal string RemovalNotice(string path)
    {
        var prefix = Path.TrimEndingDirectorySeparator(path) + Path.DirectorySeparatorChar;
        return projects.Concat(deferred.Values).Any(r => r.HasEdits &&
            (r.Root.Equals(path,StringComparison.OrdinalIgnoreCase) || r.Root.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)))
            ? "\n\nUnapplied skill edits or coding tool choices will appear in the scan notes for this session. Cancel to keep them active."
            : "";
    }

    private ProjectRow[] RemovalTargets()
    {
        var checkedRows = Rows.Items.Cast<ProjectRow>().Where(row => row.Checked).ToArray();
        return checkedRows.Length > 0 ? checkedRows : Rows.SelectedItem is ProjectRow row ? [row] : [];
    }

    internal string DescribeRemoval(IReadOnlyCollection<ProjectRow> rows)
    {
        var paths = string.Join("\n",rows.Take(6).Select(row => row.Root));
        if (rows.Count > 6) paths += $"\n… and {rows.Count-6} more.";
        int manual = rows.Count(row => settings.Projects.Contains(row.Root,StringComparer.OrdinalIgnoreCase));
        int declarations = rows.Count(row => row.Info.Configured);
        int installed = rows.Count(row => row.Info.Version != null);
        var warning = new List<string>();
        if (manual != 0) warning.Add($"This removes {manual} manually added project {(manual == 1 ? "entry" : "entries")} from the saved list.");
        if (declarations != 0) warning.Add($"{declarations} {(declarations == 1 ? "project has its own Praxis declaration" : "projects have their own Praxis declarations")}.");
        if (installed != 0) warning.Add($"{installed} {(installed == 1 ? "project has an installed Praxis configuration" : "projects have installed Praxis configurations")}.");
        if (rows.Any(row => row.HasEdits || deferred.GetValueOrDefault(row.Root)?.HasEdits == true))
            warning.Add("Pending tool or skill choices will be cleared. The scan notes keep a reference for this session.");
        return $"Remove these projects from the view?\n\n{paths}\n\n" +
            (warning.Count == 0 ? "" : string.Join("\n",warning) + "\n\n") +
            "Project files, saved project configuration and history stay in place. Add a project again manually or use Rescan to rediscover it.";
    }

    private async void RemoveClick(object sender,RoutedEventArgs e)
    {
        var rows = RemovalTargets();
        if (rows.Length == 0) return;
        if (MessageBox.Show(this,DescribeRemoval(rows),"Remove projects",MessageBoxButton.YesNo,
            MessageBoxImage.Question,MessageBoxResult.No) == MessageBoxResult.Yes)
            await RemoveProjectsAsync(rows.Select(row => row.Root).ToArray());
    }

    private void CodingToolChoiceClick(object sender,RoutedEventArgs e)
    {
        var button = (Button)sender;
        if (button.DataContext is not ProjectRow row || !row.CanChooseTools) return;
        Rows.SelectedItem = row;
        var menu = new ContextMenu { PlacementTarget = button, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        foreach (var tool in row.ToolChoices)
        {
            var item = new MenuItem
            {
                Header = CodingTools.Name(tool) + (row.UndetectedToolChoices.Contains(tool) ? " (not detected)" : ""),
                IsCheckable = true, StaysOpenOnClick = true, IsChecked = row.Tools.Contains(tool),
                ToolTip = "Choose whether Praxis should install guidance for this coding tool."
            };
            item.Click += (_,_) =>
            {
                var choices = item.IsChecked ? row.Tools.Append(tool).Distinct().ToArray() : row.Tools.Where(id => id != tool).ToArray();
                if (choices.Length == 0)
                {
                    item.IsChecked = true;
                    Notice.Text = "Choose at least one coding tool.";
                    return;
                }
                row.SetTools(choices);
                row.Checked = true;
                UpdateDetails();
                UpdateCount();
                Notice.Text = "Coding tool selection updated for this project.";
            };
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }

    private void LocationsClick(object sender,RoutedEventArgs e)
    {
        var menu = new ContextMenu { PlacementTarget = (Button)sender, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        void Group(string title, string[] paths,Func<string,WorkspaceSettings> change)
        {
            if (paths.Length == 0) return;
            menu.Items.Add(new MenuItem { Header = title, IsEnabled = false });
            foreach (var path in paths)
            {
                var item = new MenuItem { Header = new TextBlock { Text = path, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 600 }, ToolTip = path };
                AutomationProperties.SetName(item,title + " " + path);
                item.Click += async (_,_) =>
                {
                    if (MessageBox.Show(this,$"{title} — {path}? Project files and history stay in place." +
                        (title == "Include in scans again" ? "" : RemovalNotice(path)),
                        "Update project list",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No) == MessageBoxResult.Yes)
                        await SaveChoicesAsync(change(path));
                };
                menu.Items.Add(item);
            }
        }
        Group("Forget scan folder",settings.Folders,p => settings with { Folders = settings.Folders.Where(f => f != p).ToArray() });
        Group("Remove manual entry",settings.Projects,p => settings with { Projects = settings.Projects.Where(f => f != p).ToArray(),
            Excluded = [..settings.Excluded,p] });
        Group("Include in scans again",settings.Excluded,p => settings with { Excluded = settings.Excluded.Where(f => f != p).ToArray() });
        menu.IsOpen = true;
    }

    private void ShowReport(string title,IEnumerable<string> lines)
    {
        var report = new TextBox { Text = string.Join("\n\n",lines), IsReadOnly = true, Padding = new Thickness(15),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, TextWrapping = TextWrapping.Wrap };
        AutomationProperties.SetName(report,title);
        var panel = new DockPanel { Margin = new Thickness(16) };
        var close = new Button { Content = "Close", IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right,
            ToolTip = "Close this report and return to the project list.",
            Margin = new Thickness(0,12,0,0) };
        DockPanel.SetDock(close,Dock.Bottom);
        panel.Children.Add(close);
        panel.Children.Add(report);
        new Window { Owner = this, Title = title, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 720, Height = 470, Content = panel }.ShowDialog();
    }

    private void CancelClick(object sender,RoutedEventArgs e)
    {
        scanCancellation?.Cancel();
        Notice.Text = "Cancelling after the current read…";
    }

    private async void RefreshClick(object sender,RoutedEventArgs e) => await ScanAsync(rediscover:true);

    private async void ReviewGuidanceClick(object sender,RoutedEventArgs e)
    {
        if (Rows.SelectedItem is not ProjectRow { PendingGuidanceReview: true } row) return;
        await RunAsync("Reading project instructions…",async () =>
        {
            var assessments = AssessmentStore.For(store);
            var pair = await Task.Run(() => GuidanceDocuments.Open(manager,row.Info));
            var session = await Task.Run(() => assessments.Resume(row.Root));
            var dialog = new GuidanceReviewWindow(manager,assessments,pair,session) { Owner = this };
            dialog.ShowDialog();
            await LoadAsync(null);
        });
    }

    private async void CompareGuidanceBackupClick(object sender,RoutedEventArgs e)
    {
        if (Rows.SelectedItem is not ProjectRow { CanCompareGuidanceBackup: true } row) return;
        string filename = row.GuidanceBackups[0];
        if (row.GuidanceBackups.Length > 1)
        {
            var picker = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Choose an AGENTS.md backup", InitialDirectory = row.Root, FileName = filename,
                Filter = "AGENTS.md backups|AGENTS.bak;AGENTS.bak.*", RestoreDirectory = true
            };
            if (picker.ShowDialog(this) != true) return;
            if (!string.Equals(Path.GetDirectoryName(picker.FileName),row.Root,StringComparison.OrdinalIgnoreCase))
            {
                Notice.Text = "Choose a backup from the selected project folder.";
                return;
            }
            filename = Path.GetFileName(picker.FileName);
        }
        await RunAsync("Reading project instructions…",async () =>
        {
            var pair = await Task.Run(() => GuidanceDocuments.CompareBackup(manager,row.Info,filename));
            var viewer = new ProjectRoutingWindow(row.Root,row.Name,filename,pair.Active,pair.Backup) { Owner = this };
            viewer.ShowDialog();
        });
    }
    private void SearchChanged(object sender,TextChangedEventArgs e) => Filter();
    private void RowChanged(object sender,SelectionChangedEventArgs e)
    {
        UpdateDetails();
        UpdateCount();
    }
    private void SelectClick(object sender,RoutedEventArgs e)
    {
        foreach (ProjectRow row in Rows.Items) row.Checked = row.Selectable;
        UpdateCount();
    }
    private void UpdatesClick(object sender,RoutedEventArgs e)
    {
        foreach (var row in deferred.Values) row.Checked = false;
        foreach (var row in projects) row.Checked = row.IsUpdate && Rows.Items.Contains(row);
        UpdateCount();
    }
    private void ClearClick(object sender,RoutedEventArgs e)
    {
        foreach (var row in projects.Concat(deferred.Values)) row.Checked = false;
        UpdateCount();
    }
    private void ToggleRow(object sender,RoutedEventArgs e)
    {
        var box = (CheckBox)sender;
        var row = (ProjectRow)box.DataContext;
        row.Checked = box.IsChecked == true;
        Rows.SelectedItem = row;
        UpdateCount();
    }
    private async void ReviewClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Update);
    private async void RollbackClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Rollback);

    private void OpenBackupsClick(object sender,RoutedEventArgs e)
    {
        if (Rows.SelectedItem is ProjectRow { Info.BackupFolder: { } path })
            Notice.Text = ExplorerFolder.Open(path);
    }
    private async void MoveClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Move);
    private async void DowngradeClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Downgrade);
    private async void UninstallClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Uninstall);
    private async void RecoveryClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Recover);

    private IEnumerable<ProjectRow> ReviewableHolds => projects.Where(row => row.ChoicesOnHold && row.Selectable);

    // Keep an explicit batch intact, including checks outside the filter.
    private ProjectRow[] ApplyTargets(ProjectRow[] checkedRows) =>
        checkedRows.Length > 0 ? checkedRows :
        Rows.SelectedItem is ProjectRow { Selectable: true, ChoicesOnHold: false, Tools.Length: > 0 } row ? [row] : [];

    private ProjectRow[] RollbackTargets(ProjectRow[] checkedRows) => checkedRows.Length > 0 ? checkedRows :
        Rows.SelectedItem is ProjectRow { Info.CanUninstall: true } row ? [row] : [];

    internal async Task<ReviewWindow> CreateApplyReviewAsync()
    {
        var chosen = ApplyTargets(projects.Where(row => row.Checked).ToArray()).Where(row => !row.ChoicesOnHold).ToArray();
        var held = ReviewableHolds.Select(row =>
            new ReviewItem(row.Name,row.Root,null,"")
            {
                Pending = new(DescribeChoices(deferred[row.Root]),DescribeChoices(row))
            }).ToArray();
        var current = manager;
        var assessments = AssessmentStore.For(store);
        var reviews = await AssessmentPreparation.RunAsync(() => held
            .Concat(chosen.Select(row => ReviewItem.Prepare(current,row,Operation.Update)))
            .Select(item => item.WithPreparedAssessment(current,assessments,Operation.Update)).ToArray(),Notice);
        return new(reviews,Operation.Update,current.Kit.Id,current.Kit,FrameworkLibrary.RememberDraft,ChooseHeldReviewAsync,
            current,assessments);
    }

    private static string DescribeChoices(ProjectRow row) =>
        $"Skills · {(row.Skills.Length == 0 ? "None" : string.Join(", ",row.Skills.Select(ProjectRow.SkillTitle)))}\nCoding tools · {row.ToolSelection}";

    private async Task<ReviewItem?> ChooseHeldReviewAsync(ReviewItem review,bool restore)
    {
        var row = projects.SingleOrDefault(p => p.Root == review.Folder);
        if (row == null || !deferred.TryGetValue(row.Root,out var prior)) return null;
        if (!restore)
        {
            ReleaseHeldChoices(row);
            UpdateDetails();
            UpdateCount();
            return null;
        }
        var candidate = row.CopyForReview();
        if (!candidate.RestoreChoices(prior,requireAll:true))
            return review with { Preview = null, Detail = "The pending choices are unavailable for this project or framework. You can keep the current choices." };
        var prepared = await Task.Run(() => ReviewItem.Prepare(manager,candidate,Operation.Update));
        return prepared with { Pending = review.Pending };
    }

    private Task PreviewAsync(Operation operation) => RunAsync("Preparing a read-only preview…", async () =>
    {
        if (stale) throw new InvalidOperationException("Rescan before making changes.");
        var active = await ActiveManagerAsync();
        if (active != manager)
        {
            await LoadAsync(active,cancellable:false);
            Notice.Text = "The framework changed. Confirm the selected projects and open the review again.";
            return;
        }
        ReviewWindow window;
        if (operation == Operation.Update) window = await CreateApplyReviewAsync();
        else
        {
            ProjectRow[] chosen = operation == Operation.Rollback ? RollbackTargets(projects.Where(p => p.Checked).ToArray()) :
                [(ProjectRow)Rows.SelectedItem];
            var assessments = AssessmentStore.For(store);
            var preview = await AssessmentPreparation.RunAsync(() => ReviewItem.PrepareSelection(active,chosen,operation)
                .Select(item => item.WithPreparedAssessment(active,assessments,operation)).ToArray(),Notice);
            window = new ReviewWindow(preview,operation,active.Kit.Id,active.Kit,FrameworkLibrary.RememberDraft,
                assessmentManager:active,assessments:assessments);
        }
        window.Owner = this;
        if (window.ShowDialog() != true)
        {
            Notice.Text = "Framework preview closed. Reopen it to resume a prepared assessment.";
            return;
        }
        active = await ActiveManagerAsync();
        if (active != manager)
        {
            await LoadAsync(active,cancellable:false);
            Notice.Text = "The framework changed during review. Review the project changes again.";
            return;
        }
        var reviews = window.Reviews;
        Notice.Text = "Applying reviewed changes…";
        var results = await ApplyReviewedAsync(manager,reviews,failure =>
            MessageBox.Show(this,$"{failure.Project}\n\n{failure.Detail}\n\nContinue with the reviewed changes without a separate backup? " +
                "Local edits may be lost.", "Local backup failed",MessageBoxButton.YesNo,MessageBoxImage.Warning,
                MessageBoxResult.No) == MessageBoxResult.Yes);
        await PresentApplyResultsAsync(results,reviews,ShowReport);
    });

    internal static async Task<Outcome[]> ApplyReviewedAsync(Manager manager,ReviewItem[] reviews,Func<Outcome,bool> continueWithoutBackup)
    {
        var plans = reviews.Where(r => r.Ready).Select(r => r.Preview!.ReviewLocalEdits(r.BackUpLocalEdits)).ToArray();
        var results = await Task.Run(() => manager.ApplyBatch(plans));
        for (int i = 0; i < results.Length; ++i)
        {
            // Only a pre-publication copy failure permits another attempt. Revalidate
            // the same preview and never repeat successful projects in the batch.
            if (!results[i].OptionalBackupFailed || !continueWithoutBackup(results[i])) continue;
            var retry = plans[i].ReviewLocalEdits(false);
            results[i] = await Task.Run(() => manager.ApplyBatch([retry]).Single());
        }
        return results;
    }

    internal async Task PresentApplyResultsAsync(Outcome[] results,ReviewItem[] reviews,Action<string,IEnumerable<string>> showReport)
    {
        string? refreshError = null;
        try { await RefreshAfterApplyAsync(results,reviews); }
        catch (Exception error)
        {
            MarkProjectListStale();
            refreshError = error.Message;
        }
        var summary = $"{results.Count(r => r.Succeeded)} completed   ·   {results.Count(r => !r.Succeeded)} failed   ·   {reviews.Count(r => !r.Ready && !r.NeedsChoice)} skipped";
        Notice.Text = summary;
        if (refreshError == null)
        {
            if (ReviewableHolds.Any()) Notice.Text += " · Choose Apply framework to review projects on hold.";
            else if (detachedEdits.Count > 0) Notice.Text += " · The scan notice has earlier skill choices.";
        }
        var report = results.Select(r => $"{r.Project}\n{r.Detail}")
            .Concat(reviews.Where(r => !r.Ready && !r.NeedsChoice).Select(r => $"{r.Folder}\nSkipped · {r.Detail}"));
        if (refreshError != null)
        {
            Notice.Text += " · Refresh failed. Rescan to enable changes.";
            Notice.ToolTip = refreshError;
            report = report.Append($"The project list could not be refreshed. Rescan to enable changes.\n{refreshError}");
        }
        showReport(summary,report);
    }
}
