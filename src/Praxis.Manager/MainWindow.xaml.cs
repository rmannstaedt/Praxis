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
    private WorkspaceSettings settings = WorkspaceSettings.Empty;
    private Manager manager = new(Bundle.BuiltIn);
    private ProjectRow[] projects = [];
    private bool busy;
    private bool stale;
    private string[] skipped = [];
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

    internal MainWindow(WorkspaceStore? preferences,Func<string[]>? detectTools = null)
    {
        store = preferences;
        this.detectTools = detectTools ?? CodingToolDetection.Inspect;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        Edition.Text = $"v{typeof(MainWindow).Assembly.GetName().Version!.ToString(3)}" +
            (store == null ? "   ·   Temporary session" : "");
        Loaded += async (_,_) => await StartAsync();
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
            MessageBox.Show(this,"The PDF is missing. Run Praxis Manager setup again to restore it.",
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
        var active = ActiveManager();
        await LoadAsync(active,active == manager,active == manager);
    });

    private Manager ActiveManager() => manager.Kit.Source == null ||
        settings.Kits.Any(k => k.Digest == manager.Kit.Id && k.Manifest == manager.Kit.Source)
            ? manager : new Manager(Bundle.BuiltIn);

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

    internal Task SaveChoicesAsync(WorkspaceSettings next, bool reset = false, KitRegistration? select = null) =>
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
            var selected = select == null ? null : new Manager(await Task.Run(select.Open));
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
            var active = selected ?? ActiveManager();
            await LoadAsync(active,!reset && active == manager,active == manager);
            if (backup != null) Notice.Text = $"Preferences reset. Previous file saved at {backup}";
        });

    private bool HasChoices => deferred.Count != 0 || projects.Any(r => r.Checked || r.HasEdits);

    private bool ConfirmSwitch() => !HasChoices || MessageBox.Show(this,
        "Changing releases clears project selections and unconfirmed tool or module edits, including choices on hold. Continue?",
        "Change release",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No) == MessageBoxResult.Yes;

    private async void RetryClick(object sender,RoutedEventArgs e)
    {
        if (HasChoices &&
            MessageBox.Show(this,"Reload saved folders and releases? Choices are kept for unchanged projects. Changing or removing a project clears its choices. If the active release is forgotten, Manager returns to the included release and clears all pending choices.",
                "Reload workspace list",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No) != MessageBoxResult.Yes) return;
        await StartAsync();
    }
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
        finally { busy = false; Surface.IsEnabled = true; }
    }

    internal bool ConfirmClose(Func<bool> confirm) =>
        !projects.Concat(deferred.Values).Any(p => p.HasEdits) || confirm();

    private void ClosingWindow(object? sender, CancelEventArgs e)
    {
        if (!busy)
        {
            e.Cancel = !ConfirmClose(() => MessageBox.Show(this,
                "Closing Manager will clear your pending coding tool or module choices for this session. Close anyway?",
                "Discard pending choices?",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No) == MessageBoxResult.Yes);
            return;
        }
        e.Cancel = true;
        if (scanCancellation != null) CancelClick(sender!,new RoutedEventArgs());
        else Notice.Text = "Please wait for the current operation to finish.";
    }

    internal Task ScanAsync(bool rediscover = false) => RunAsync("Reading projects…",() => LoadAsync(manager,rediscover:rediscover));

    private void MarkProjectListStale()
    {
        stale = true;
        UpdateCount();
        MoveIntegration.IsEnabled = Recover.IsEnabled = Downgrade.IsEnabled = Uninstall.IsEnabled = false;
    }

    internal Task RefreshAfterApplyAsync(IEnumerable<Outcome>? results = null)
    {
        MarkProjectListStale();
        // Only confirmed, successful targets consumed or explicitly discarded their edits.
        foreach (var result in results ?? [])
        {
            if (!result.Succeeded) continue;
            var prior = projects.FirstOrDefault(p => p.Root.Equals(result.Project,StringComparison.OrdinalIgnoreCase));
            prior?.ResetChoices();
        }
        return LoadAsync(manager,cancellable:false);
    }
    internal void CancelScan() => scanCancellation?.Cancel();

    private async Task LoadAsync(Manager next,bool preserve = true,bool cancellable = true,bool rediscover = false)
    {
        using var source = new CancellationTokenSource();
        scanCancellation = cancellable ? source : null;
        ScanOverlay.Visibility = cancellable ? Visibility.Visible : Visibility.Collapsed;
        try { await ReadProjectsAsync(next,preserve,rediscover,source.Token); }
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
                if (preserve && row.Selectable && old.TryGetValue(root,out var prior) &&
                    prior.Info.CheckoutToken != null && prior.Info.CheckoutToken == row.Info.CheckoutToken &&
                    prior.Info.LockHash == row.Info.LockHash && prior.Info.ProfileHash == row.Info.ProfileHash)
                {
                    row.Checked = prior.Checked;
                    if (prior.HasModuleEdits) row.SetOptions(prior.Options);
                    if (prior.HasToolEdits)
                    {
                        if (row.CanChooseTools && prior.Tools.All(tool =>
                            row.ToolChoices.Contains(tool) || row.Info.InstalledTools.Contains(tool)))
                            row.SetTools(prior.Tools);
                    }
                    if (prior.Checked && !prior.Tools.SequenceEqual(row.Tools))
                    {
                        row.Checked = false;
                        errors.Add($"{root} — Available coding tools or preferences changed. Review the current selection before checking the project again.");
                    }
                }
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
            var ready = rows.Where(r => r.Selectable).Select(r => r.Root)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var prior in old.Values)
            {
                if (prior.Info.CheckoutToken == null || !observed.ContainsKey(prior.Root) || ready.Contains(prior.Root) ||
                    (!prior.Checked && !prior.HasEdits)) continue;
                held.Add(prior.Root,prior);
                errors.Add($"{prior.Root} — Selections and edits are on hold until a rescan confirms the same checkout and settings.");
            }
        }
        return new(rows,errors,observed,held);

        static bool Under(string path,string parent) => path.Equals(parent,StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith(parent + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
    }

    private async Task ReadProjectsAsync(Manager next,bool preserve,bool rediscover,CancellationToken token)
    {
        string? active = (Rows.SelectedItem as ProjectRow)?.Root;
        var old = projects.ToDictionary(p => p.Root,StringComparer.OrdinalIgnoreCase);
        foreach (var pair in deferred) old[pair.Key] = pair.Value;
        bool includeRemoved = rediscover && settings.Excluded.Length > 0 && PreferenceWarning.Visibility != Visibility.Visible;
        var scope = includeRemoved ? settings with { Excluded = [] } : settings;
        var scan = await Task.Run(() => ScanProjects(next,scope,preserve,detectTools(),old,lastSeen,token),token);
        token.ThrowIfCancellationRequested();
        if (includeRemoved && !RestoreRediscoveredRows(scan.Rows)) return;
        stale = false;
        Recover.IsEnabled = Downgrade.IsEnabled = Uninstall.IsEnabled = true;
        if (preserve) RecordDetachedEdits(scan,old.Values);
        else detachedEdits.Clear();
        scan.Errors.AddRange(detachedEdits);
        deferred = scan.Held;
        lastSeen = scan.Observed;
        skipped = scan.Errors.ToArray();
        ErrorsButton.Visibility = skipped.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        ErrorsButton.Content = $"Skipped ({skipped.Length})…";
        manager = next;
        projects = scan.Rows.ToArray();
        Release.Text = manager.Kit.Version;
        Release.Tag = $"{manager.Kit.Source ?? "Included with Manager"}\n{manager.Kit.Id}";
        ReleaseSource.Text = manager.Kit.Source == null ? "Included release" : "Local release";
        var roots = settings.Folders.Concat(settings.Projects).ToArray();
        string folderLabel = settings.Folders.Length == 1 ? "scan folder" : "scan folders";
        string manualLabel = settings.Projects.Length == 1 ? "manual entry" : "manual entries";
        Folders.Text = roots.Length == 0 ? "Choose where to look for projects." :
            $"{settings.Folders.Length} {folderLabel}   ·   {settings.Projects.Length} {manualLabel}   ·   Last scan {DateTime.Now:t}";
        Folders.ToolTip = roots.Length == 0 ? Folders.Text : string.Join("\n",roots);
        Locations.IsEnabled = roots.Length + settings.Excluded.Length > 0;
        Filter(active);
        Notice.Text = detachedEdits.Count > 0 ? "Open Skipped for reference notes about earlier choices." :
            skipped.Length > 0 ? "Scan incomplete. Open Skipped to review unavailable or excluded locations." :
            roots.Length == 0 ? "Scanning is read-only. You can review each project before making changes." :
            "Check projects to include them. Select a row to inspect the detected guidance and installed version.";
        Notice.ToolTip = skipped.Length == 0 ? null : string.Join("\n",skipped);
    }

    private void RecordDetachedEdits(ProjectScan scan,IEnumerable<ProjectRow> previous)
    {
        var current = scan.Rows.ToDictionary(row => row.Root,StringComparer.OrdinalIgnoreCase);
        foreach (var prior in previous)
        {
            if (!prior.HasEdits || scan.Held.ContainsKey(prior.Root)) continue;
            current.TryGetValue(prior.Root,out var row);
            var choices = new List<string>();
            if (prior.HasModuleEdits && (row?.HasModuleEdits != true || !prior.Options.SequenceEqual(row.Options)))
            {
                string requested = prior.Options.Length == 0 ? "Core only" : string.Join(", ",prior.Options);
                choices.Add($"module choices ({requested})");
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

    private void Filter(string? active = null)
    {
        if (Rows == null) return;
        Hint.Visibility = Search.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        var visible = projects.Where(p => p.Root.Contains(Search.Text.Trim(),StringComparison.OrdinalIgnoreCase)).ToArray();
        Rows.ItemsSource = visible;
        Rows.SelectedItem = visible.FirstOrDefault(p => p.Root == active) ?? visible.FirstOrDefault();
        ListLabel.Text = $"PROJECT   ({visible.Length})";
        Empty.Text = settings.Folders.Length + settings.Projects.Length == 0 ? "Add a scan folder or an individual project to begin." :
            projects.Length == 0 ? "No projects found. Add a folder containing a Git repository, solution or project file."
            : "No matching projects.";
        Empty.Visibility = visible.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        GettingStarted.Visibility = visible.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        UpdateDetails();
        UpdateCount();
    }

    private void UpdateCount()
    {
        var selected = projects.Where(p => p.Checked).ToArray();
        var hidden = selected.Count(p => !Rows.Items.Contains(p));
        Selection.Text = $"{selected.Length} of {projects.Length} selected" + (hidden > 0 ? $"   ·   {hidden} outside filter" : "");
        if (deferred.Count > 0) Selection.Text += $"   ·   {deferred.Count} on hold";
        Review.IsEnabled = !stale && selected.Any(p => p.Tools.Length > 0);
        Undo.IsEnabled = !stale && selected.Any(p => p.Info.UndoVersion != null);
        SelectUpdates.IsEnabled = Rows.Items.Cast<ProjectRow>().Any(p => p.IsUpdate);
        RemoveProjects.IsEnabled = RemovalTargets().Length > 0;
    }

    private void UpdateDetails()
    {
        ModuleList.Children.Clear();
        var row = Rows.SelectedItem as ProjectRow;
        Details.Visibility = row == null ? Visibility.Collapsed : Visibility.Visible;
        if (row == null) return;
        ProjectTitle.Text = row.Name;
        ProjectTitle.ToolTip = row.Root;
        DetailsText.Text = row.Message;
        Managed.Text = row.Managed;
        Evidence.Text = row.Root + "\n" + row.EvidenceText;
        if (settings.Kits.Length > 0) Evidence.Text += "\nSaved releases (verified when selected)  —  " +
            string.Join(", ",settings.Kits.Select(k => k.Version));
        Previous.Text = row.Info.UndoIssue ?? row.Info.UndoVersion switch
        {
            null => "No matching local rollback point.",
            "Not installed" => "Roll back to remove the last installation.",
            _ when row.Info.UndoTools.Length > 0 && !row.Info.UndoTools.SequenceEqual(row.Info.InstalledTools) =>
                $"Roll back to {ProjectRow.ToolNames(row.Info.UndoTools)} with framework {row.Info.UndoVersion}.",
            var version when version == row.Info.Version => "Rollback restores the previous modules.",
            var version => $"Roll back to {version}."
        };
        bool needsArchive = row.Info.Version != null && !row.Info.CanUninstall && !row.Info.Recovery;
        if (needsArchive)
            Previous.Text += " Full uninstall needs the original adoption archive for this checkout.";
        Locate.Visibility = needsArchive
            ? Visibility.Visible : Visibility.Collapsed;
        Downgrade.Visibility = row.Info.Selection == ReleaseSelection.Newer && row.Info.Conflict == null
            ? Visibility.Visible : Visibility.Collapsed;
        MoveIntegration.Visibility = (row.HasToolEdits || row.Info.Integration != null &&
            row.ToolChoices.Contains(row.Destination)) && row.Info.CanUninstall
            ? Visibility.Visible : Visibility.Collapsed;
        MoveIntegration.Content = row.HasToolEdits ? "Review coding tool changes…" : $"Move to {ProjectRow.Client(row.Destination)}…";
        MoveHint.Text = row.Info.Selection != ReleaseSelection.Same ? $"To move, choose the installed {row.Info.Version} bundle." :
            row.Info.Conflict != null ? "Resolve the conflict before moving." :
            row.HasPendingModuleChange ? "Apply or revert module changes before moving." : "";
        MoveIntegration.IsEnabled = !stale && MoveHint.Text.Length == 0;
        MoveHint.Visibility = MoveIntegration.Visibility == Visibility.Visible && MoveHint.Text.Length > 0
            ? Visibility.Visible : Visibility.Collapsed;
        Uninstall.Visibility = row.Info.CanUninstall ? Visibility.Visible : Visibility.Collapsed;
        Recover.Visibility = row.Info.Recovery ? Visibility.Visible : Visibility.Collapsed;
        ShowModules(row);
    }

    private void ShowModules(ProjectRow row)
    {
        ModuleHint.Text = row.Info.Configured ? "Guidance selected in this project's framework.json." :
            row.Suggestions.Length > 0 ? "Suggested from project files. Open Project and tool evidence for the reasons, then adjust as needed." :
            "Choose engineering guidance for this project. Required modules are included automatically.";
        var active = row.ActiveModules;
        foreach (var name in new[] {"core"}.Concat(manager.Kit.Options))
        {
            var implied = name == "core" || (active.Contains(name) && !row.Options.Contains(name));
            var (title,description) = DescribeModule(name);
            var dependencies = manager.Kit.ResolveModules([name]).Where(id => id != name && id != "core")
                .Select(id => DescribeModule(id).Title).ToArray();
            if (dependencies.Length > 0) description += $" Automatically includes {string.Join(" and ",dependencies)}.";
            var box = new CheckBox
            {
                Content = implied ? title + "   ·   required" : title, IsChecked = implied || row.Options.Contains(name),
                IsEnabled = row.CanEdit && !implied, Margin = new Thickness(0,3,0,3), MinHeight = 19,
                Tag = name, ToolTip = new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap, MaxWidth = 320 }
            };
            ToolTipService.SetShowOnDisabled(box,true);
            AutomationProperties.SetHelpText(box,description);
            box.Click += (_,_) =>
            {
                row.SetOptions((box.IsChecked == true ? row.Options.Append(name) : row.Options.Where(o => o != name)).ToArray());
                row.Checked = true;
                UpdateDetails();
                UpdateCount();
            };
            ModuleList.Children.Add(box);
        }
    }

    private static (string Title,string Description) DescribeModule(string name) => name switch
    {
        "core" => ("Core workflows","Always included. Covers domain analysis, planning, architecture and code review, refactoring, documentation and handovers."),
        "database" => ("Database","Choose for projects that use a database. Covers queries, schemas and migrations, transactions, concurrency and recovery."),
        "dotnet" => (".NET","Choose for .NET projects. Covers SDK and package choices, async code, resource lifetimes, build and test checks."),
        "durable-files" => ("Durable files","Choose when the project saves files that must survive interruptions, such as settings, job records or exports. Covers safe writes, backups and recovery."),
        "services" => ("Services","Choose for APIs, hosted services or background jobs. Covers job ownership, timeouts, retries, cancellation and recovery after interruption."),
        "sqlite" => ("SQLite","Choose for SQLite. Covers foreign keys, journal settings, write contention and consistent backups."),
        "sqlserver" => ("SQL Server","Choose for SQL Server. Covers generated SQL, collation, permissions, concurrent updates, migrations and restore."),
        "ui" => ("UI review","Choose for any user interface. Covers usability, accessibility, keyboard navigation, validation and feedback across UI frameworks."),
        "wpf" => ("WPF","Choose for Windows Presentation Foundation projects. Covers XAML, data binding, MVVM, the UI thread and WPF automation."),
        _ => (name,"Engineering guidance supplied by the selected framework.")
    };

    private void BundleClick(object sender,RoutedEventArgs e)
    {
        var menu = new ContextMenu { PlacementTarget = (Button)sender, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
        void Action(string title,Func<Task> run,string? hint = null)
        {
            var item = new MenuItem { Header = title,ToolTip = hint };
            item.Click += async (_,_) => await run();
            menu.Items.Add(item);
        }

        Action($"Included release   {Bundle.BuiltIn.Version}",() => SelectKitAsync(null));
        foreach (var known in settings.Kits)
            Action($"Local release   {known.Version}    ·    {known.Digest[..12]}…",
                () => SelectKitAsync(known),$"{known.Manifest}\nSHA-256  {known.Digest}");
        menu.Items.Add(new Separator());
        Action("Import local release…",ImportKitAsync);
        Action($"Create draft from {manager.Kit.Version}…",CreateDraftClickAsync,
            "Copy the selected release into an editable framework draft.");
        Action("Open framework draft…",OpenDraftClickAsync,"Continue editing a draft from its folder.");
        foreach (var draft in settings.FrameworkDrafts)
            Action($"Resume {Path.GetFileName(draft)}…",() => ResumeDraftAsync(draft),draft);
        if (settings.Kits.Length != 0)
        {
            menu.Items.Add(new Separator());
            foreach (var known in settings.Kits)
                Action($"Forget local release   {known.Version}…",() => ForgetKitAsync(known),known.Manifest);
        }
        menu.IsOpen = true;
    }

    internal Task SelectKitAsync(KitRegistration? known)
    {
        if (!ConfirmSwitch()) return Task.CompletedTask;
        return RunAsync("Checking release files…",async () =>
        {
            var kit = await Task.Run(() => known?.Open() ?? Bundle.BuiltIn);
            await LoadAsync(new Manager(kit),false);
        });
    }

    private Task ForgetKitAsync(KitRegistration known)
    {
        if (MessageBox.Show(this,$"Forget {known.Version}? Its files and installed copies stay in place.",
            "Forget local release",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No) != MessageBoxResult.Yes)
            return Task.CompletedTask;
        if (known.Digest == manager.Kit.Id && !ConfirmSwitch()) return Task.CompletedTask;
        return SaveChoicesAsync(settings with { Kits = settings.Kits.Except([known]).ToArray() });
    }

    private async Task ImportKitAsync()
    {
        var dialog = new OpenFileDialog { Filter = "Praxis release manifest|manifest.json", Title = "Import a trusted local Praxis release" };
        if (dialog.ShowDialog(this) != true) return;
        var digest = new TextBox { Padding = new Thickness(8), MaxLength = 100 };
        AutomationProperties.SetName(digest,"Expected manifest SHA-256");
        var confirm = new Button { Content = "Verify and remember", IsDefault = true, IsEnabled = false,
            ToolTip = "Check the manifest checksum and remember the verified release location.",
            HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,14,0,0) };
        digest.TextChanged += (_,_) => confirm.IsEnabled = digest.Text.Trim().Length == 64 && digest.Text.Trim().All(char.IsAsciiHexDigit);
        var panel = new StackPanel { Margin = new Thickness(22) };
        panel.Children.Add(new TextBlock { Text = "Paste the SHA-256 of manifest.json from a source you trust independently of these files.",
            TextWrapping = TextWrapping.Wrap,FontSize = 16 });
        panel.Children.Add(new TextBlock { Text = dialog.FileName,TextWrapping = TextWrapping.Wrap,Margin = new Thickness(0,10,0,10) });
        panel.Children.Add(digest);
        panel.Children.Add(confirm);
        var prompt = new Window { Owner = this, Title = "Verify local release", Width = 620, SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Content = panel };
        confirm.Click += (_,_) => prompt.DialogResult = true;
        prompt.Loaded += (_,_) => digest.Focus();
        if (prompt.ShowDialog() != true || !ConfirmSwitch()) return;
        await ImportAsync(dialog.FileName,digest.Text);
    }

    internal async Task ImportAsync(string path,string expected)
    {
        KitRegistration? registration = null;
        await RunAsync("Verifying local release…",async () =>
        {
            if (path.StartsWith(@"\\",StringComparison.Ordinal)) throw new InvalidDataException("Choose a local manifest.");
            var kit = await Task.Run(() => Bundle.Open(path));
            if (kit.Version == Bundle.BuiltIn.Version) throw new InvalidDataException("This version is already included.");
            if (settings.Kits.Any(k => k.Version == kit.Version && k.Digest != kit.Id))
                throw new InvalidDataException("A different release already uses this version. Reconcile its origin before import.");
            registration = KitRegistration.Verify(kit,expected);
        });
        if (registration == null) return;
        var updated = settings with { Kits = [.. settings.Kits.Where(k => k.Version != registration.Version), registration] };
        await SaveChoicesAsync(updated,select:registration);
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
            ? "\n\nUnapplied module edits or coding tool choices will be set aside in Skipped for this session. Cancel to keep them active."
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
        if (rows.Any(row => row.HasEdits))
            warning.Add("Pending tool or module choices will be cleared. Skipped keeps a reference note for this session.");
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

    private void ReportClick(object sender,RoutedEventArgs e) => ShowReport("Project scan notes",skipped);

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
    private void SearchChanged(object sender,TextChangedEventArgs e) => Filter();
    private void RowChanged(object sender,SelectionChangedEventArgs e)
    {
        UpdateDetails();
        RemoveProjects.IsEnabled = RemovalTargets().Length > 0;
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
    private async void LocateClick(object sender,RoutedEventArgs e)
    {
        if (Rows.SelectedItem is not ProjectRow row) return;
        var dialog = new OpenFolderDialog { Title = "Choose the backup folder containing previous.json" };
        if (dialog.ShowDialog(this) != true) return;
        await RunAsync("Verifying backup without changing the project…",async () =>
        {
            var destination = await Task.Run(() => manager.VerifyBackup(row.Root,dialog.FolderName));
            Notice.Text = "Backup matches this checkout. No files have been restored.";
            MessageBox.Show(this,$"The history matches the installed pin and this working copy. Verify the backup source before restoring it. Keep any existing history separately. Restore the complete verified history folder to the following location and rescan.\n\n{destination}",
                "Backup verified",MessageBoxButton.OK,MessageBoxImage.Information);
        });
    }

    private async void MoveClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Move);
    private async void DowngradeClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Downgrade);
    private async void UninstallClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Uninstall);
    private async void RecoveryClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Recover);

    private Task PreviewAsync(Operation operation) => RunAsync("Preparing a read-only preview…", async () =>
    {
        if (stale) throw new InvalidOperationException("Rescan before making changes.");
        ProjectRow[] chosen = operation is Operation.Move or Operation.Recover or Operation.Downgrade or Operation.Uninstall ? [(ProjectRow)Rows.SelectedItem] :
            projects.Where(p => p.Checked).ToArray();
        var reviews = await Task.Run(() => ReviewItem.PrepareSelection(manager,chosen,operation));
        var eligible = reviews.Where(r => r.Ready).Select(r => r.Preview!).ToArray();
        var window = new ReviewWindow(reviews,operation,manager.Kit.Id) { Owner = this };
        if (window.ShowDialog() != true || eligible.Length == 0)
        {
            Notice.Text = "Preview closed. No files changed.";
            return;
        }
        Notice.Text = "Applying reviewed changes…";
        var results = await Task.Run(() => manager.ApplyBatch(eligible));
        await PresentApplyResultsAsync(results,reviews,ShowReport);
    });

    internal async Task PresentApplyResultsAsync(Outcome[] results,ReviewItem[] reviews,Action<string,IEnumerable<string>> showReport)
    {
        string? refreshError = null;
        try { await RefreshAfterApplyAsync(results); }
        catch (Exception error)
        {
            MarkProjectListStale();
            refreshError = error.Message;
        }
        var summary = $"{results.Count(r => r.Succeeded)} completed   ·   {results.Count(r => !r.Succeeded)} failed   ·   {reviews.Count(r => !r.Ready)} skipped";
        Notice.Text = detachedEdits.Count == 0 ? summary : summary + " · Open Skipped for earlier module choices.";
        var report = results.Select(r => $"{r.Project}\n{r.Detail}")
            .Concat(reviews.Where(r => !r.Ready).Select(r => $"{r.Folder}\nSkipped · {r.Detail}"));
        if (refreshError != null)
        {
            Notice.Text += " · Refresh failed. Rescan to enable changes.";
            Notice.ToolTip = refreshError;
            report = report.Append($"The project list could not be refreshed. Rescan to enable changes.\n{refreshError}");
        }
        showReport(summary,report);
    }
}
