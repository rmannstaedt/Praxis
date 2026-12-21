using Microsoft.Win32;
using Praxis.Engine;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Praxis.Installer;

public partial class MainWindow : Window
{
    private readonly HashSet<string> folders = new(StringComparer.OrdinalIgnoreCase);
    private Manager manager = new(Bundle.BuiltIn);
    private ProjectRow[] projects = [];
    private bool busy;

    public MainWindow()
    {
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir?.Parent != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName,"Praxis.slnx")))
            {
                folders.Add(dir.Parent.FullName);
                break;
            }
        Loaded += async (_,_) => await ScanAsync();
    }

    private async Task RunAsync(string status, Func<Task> work)
    {
        if (busy) return;
        busy = true;
        Surface.IsEnabled = false;
        Notice.Text = status;
        try { await work(); }
        catch (Exception e) { Notice.Text = e.Message; }
        finally { busy = false; Surface.IsEnabled = true; }
    }

    private void ClosingWindow(object? sender, CancelEventArgs e)
    {
        if (busy) { e.Cancel = true; Notice.Text = "Please wait for the current operation to finish."; }
    }

    internal void SetFolders(IEnumerable<string> roots)
    {
        folders.Clear();
        foreach (var root in roots) folders.Add(root);
    }

    internal Task ScanAsync() => RunAsync("Reading projects…",() => LoadAsync(manager));

    private async Task LoadAsync(Manager next, bool preserve = true)
    {
        string? active = (Rows.SelectedItem as ProjectRow)?.Root;
        var old = projects.ToDictionary(p => p.Root,StringComparer.OrdinalIgnoreCase);
        var scan = await Task.Run(() =>
        {
            var results = Projects.Discover(folders);
            List<ProjectRow> rows = [];
            List<string> errors = [.. results.Skipped];
            foreach (var root in results.Projects)
            {
                try
                {
                    var row = new ProjectRow(next,root);
                    if (preserve && old.TryGetValue(root,out var prior))
                    {
                        row.Checked = prior.Checked;
                        if (!prior.Options.SequenceEqual(prior.Info.Modules)) row.SetOptions(prior.Options);
                    }
                    rows.Add(row);
                }
                catch (Exception e) { errors.Add($"{root} — {e.Message}"); }
            }
            return (rows,errors);
        });
        manager = next;
        projects = scan.rows.ToArray();
        Release.Text = manager.Kit.Version;
        Release.Tag = $"{manager.Kit.Source ?? "Included with the installer"}\n{manager.Kit.Id}";
        ReleaseSource.Text = manager.Kit.Source == null ? "Included release" : "Local release";
        Folders.Text = folders.Count == 0 ? "Add a project or a folder of projects." : string.Join("   ·   ",folders);
        Folders.ToolTip = Folders.Text;
        Filter(active);
        Notice.Text = scan.errors.Count > 0 ? $"Skipped {scan.errors.Count} unreadable location(s). {scan.errors[0]}" :
            "Check projects to include them. Select a row to inspect its modules and previous installation.";
        Notice.ToolTip = scan.errors.Count == 0 ? null : string.Join("\n",scan.errors);
    }

    private void Filter(string? active = null)
    {
        if (Rows == null) return;
        Hint.Visibility = Search.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        var visible = projects.Where(p => p.Root.Contains(Search.Text.Trim(),StringComparison.OrdinalIgnoreCase)).ToArray();
        Rows.ItemsSource = visible;
        Rows.SelectedItem = visible.FirstOrDefault(p => p.Root == active) ?? visible.FirstOrDefault();
        ListLabel.Text = $"PROJECT   ({visible.Length})";
        Empty.Text = projects.Length == 0 ? "No projects found. Add a folder containing a Git repository, solution or project file."
            : "No matching projects.";
        Empty.Visibility = visible.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        UpdateDetails();
        UpdateCount();
    }

    private void UpdateCount()
    {
        var selected = projects.Where(p => p.Checked).ToArray();
        var hidden = selected.Count(p => !Rows.Items.Contains(p));
        Selection.Text = $"{selected.Length} of {projects.Length} selected" + (hidden > 0 ? $"   ·   {hidden} outside filter" : "");
        Review.IsEnabled = selected.Length > 0;
        Undo.IsEnabled = selected.Any(p => p.Info.UndoVersion != null);
        SelectUpdates.IsEnabled = Rows.Items.Cast<ProjectRow>().Any(p => p.IsUpdate);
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
        Previous.Text = row.Info.UndoVersion switch
        {
            null => "No matching local rollback point.",
            "Not installed" => "Roll back to remove the last installation.",
            var version when version == row.Info.Version => "Rollback restores the previous modules.",
            var version => $"Roll back to {version}."
        };
        Recover.Visibility = row.Info.Recovery ? Visibility.Visible : Visibility.Collapsed;
        ModuleHint.Text = row.Info.Configured ? "Managed by this project's framework.json." :
            "For this project only. Required modules are included automatically.";
        var active = row.Plan?.Modules ?? row.Options;
        foreach (var name in new[] {"core"}.Concat(manager.Kit.Options))
        {
            var implied = name == "core" || (active.Contains(name) && !row.Options.Contains(name));
            string title = name switch
            {
                "core" => "Core workflows", "ui" => "UI review", "dotnet" => ".NET", "wpf" => "WPF",
                "sqlserver" => "SQL Server", "sqlite" => "SQLite", "durable-files" => "Durable files",
                "services" => "Services", _ => "Database"
            };
            var box = new CheckBox
            {
                Content = implied ? title + "   ·   required" : title, IsChecked = implied || row.Options.Contains(name),
                IsEnabled = row.CanEdit && !implied, Margin = new Thickness(0,3,0,3), MinHeight = 19,
                Tag = name
            };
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

    private async void BundleClick(object sender,RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Praxis release manifest|manifest.json", Title = "Choose a trusted local Praxis release" };
        if (dialog.ShowDialog(this) == true)
            await RunAsync("Checking release files…",async () => await LoadAsync(await Task.Run(() => new Manager(Bundle.Open(dialog.FileName))),false));
    }

    private async void AddClick(object sender,RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Add projects or folders to scan", Multiselect = true };
        if (dialog.ShowDialog(this) != true) return;
        foreach (var path in dialog.FolderNames) folders.Add(path);
        await ScanAsync();
    }

    private async void RefreshClick(object sender,RoutedEventArgs e) => await ScanAsync();
    private void SearchChanged(object sender,TextChangedEventArgs e) => Filter();
    private void RowChanged(object sender,SelectionChangedEventArgs e) => UpdateDetails();
    private void SelectClick(object sender,RoutedEventArgs e)
    {
        foreach (ProjectRow row in Rows.Items) row.Checked = true;
        UpdateCount();
    }
    private void UpdatesClick(object sender,RoutedEventArgs e)
    {
        foreach (var row in projects) row.Checked = row.IsUpdate && Rows.Items.Contains(row);
        UpdateCount();
    }
    private void ClearClick(object sender,RoutedEventArgs e)
    {
        foreach (var row in projects) row.Checked = false;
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
    private async void RecoveryClick(object sender,RoutedEventArgs e) => await PreviewAsync(Operation.Recover);

    private Task PreviewAsync(Operation operation) => RunAsync("Preparing a read-only preview…", async () =>
    {
        ProjectRow[] chosen = operation == Operation.Recover ? [(ProjectRow)Rows.SelectedItem] :
            projects.Where(p => p.Checked).ToArray();
        var reviews = await Task.Run(() => chosen.Select(p => ReviewItem.Prepare(manager,p,operation)).ToArray());
        var eligible = reviews.Where(r => r.Ready).Select(r => r.Preview!).ToArray();
        var window = new ReviewWindow(reviews,operation,manager.Kit.Id) { Owner = this };
        if (window.ShowDialog() != true || eligible.Length == 0)
        {
            Notice.Text = "Preview closed. No files changed.";
            return;
        }
        Notice.Text = "Applying reviewed changes…";
        var results = await Task.Run(() => manager.ApplyBatch(eligible));
        await LoadAsync(manager,false);
        var summary = $"{results.Count(r => r.Succeeded)} completed   ·   {results.Count(r => !r.Succeeded)} failed   ·   {chosen.Length-eligible.Length} skipped";
        Notice.Text = summary;
        MessageBox.Show(this,string.Join("\n\n",results.Select(r => $"{r.Project}\n{r.Detail}")),summary,MessageBoxButton.OK,
            results.All(r => r.Succeeded) ? MessageBoxImage.Information : MessageBoxImage.Warning);
    });
}
