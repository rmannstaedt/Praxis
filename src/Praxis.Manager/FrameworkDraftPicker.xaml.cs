using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Praxis.Engine;

namespace Praxis.Desktop;

// Identifies a saved draft by its full path and keeps unavailable entries removable.
internal sealed record SavedDraft(string Path,FrameworkDraft? Draft,string Heading,string? Issue = null)
{
    public string AccessibleName => $"{Heading}. {Path}";

    internal static SavedDraft Inspect(string path)
    {
        try
        {
            _ = File.GetAttributes(path);
            var draft = FrameworkDraft.Open(path);
            return new(path,draft,$"Draft from {draft.BaseVersion}");
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return new(path,null,"Folder missing","The draft folder is missing. Remove its saved entry from the list.");
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            return new(path,null,"Draft unavailable",error.Message);
        }
    }
}

// Lists draft locations and keeps forgetting a preference separate from deleting files.
public partial class FrameworkDraftPicker : Window
{
    private readonly Func<string[]> paths;
    private readonly Func<string,bool> forget;
    private bool working;
    internal string? SelectedPath { get; private set; }

    internal FrameworkDraftPicker(Func<string[]> paths,Func<string,bool> forget)
    {
        this.paths = paths;
        this.forget = forget;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        UpdateSelection();
        Loaded += async (_,_) => await RunAsync(() => LoadAsync());
        Closing += (_,e) => e.Cancel = working;
    }

    private SavedDraft? Selection => Drafts.SelectedItem as SavedDraft;

    internal async Task LoadAsync(string? message = null)
    {
        var registered = paths();
        var rows = await Task.Run(() => registered.Order(StringComparer.OrdinalIgnoreCase).Select(SavedDraft.Inspect).ToArray());
        Drafts.ItemsSource = rows;
        UpdateSelection();
        if (message != null) Status.Text = message;
    }

    private void UpdateSelection()
    {
        var selected = Selection;
        Forget.IsEnabled = selected != null;
        ShowFolder.IsEnabled = selected != null && Directory.Exists(selected.Path);
        DeleteDraft.IsEnabled = InstallDraft.IsEnabled = selected?.Draft != null;
        Status.Text = selected?.Issue ?? (Drafts.Items.Count == 0 ? "No saved drafts. Browse to an existing draft folder." :
            "Remove from list forgets the saved location. Delete draft removes the folder and its files.");
    }

    private async Task RunAsync(Func<Task> action)
    {
        if (working) return;
        working = true;
        Surface.IsEnabled = false;
        try { await action(); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            await LoadAsync(error.Message);
        }
        finally
        {
            working = false;
            Surface.IsEnabled = true;
            Drafts.Focus();
        }
    }

    internal Task ForgetAsync(SavedDraft row) => RunAsync(async () =>
    {
        var saved = forget(row.Path);
        await LoadAsync(saved ? "Saved draft entry removed." : "Could not save the list. Reload workspace choices and try again.");
    });

    internal Task DeleteAsync(SavedDraft row,Func<string,bool> confirm) => RunAsync(async () =>
    {
        if (row.Draft is not { } draft) return;
        var deletion = await Task.Run(draft.PrepareDeletion);
        if (!confirm(draft.Folder)) return;
        await Task.Run(deletion.Delete);
        var saved = forget(row.Path);
        await LoadAsync(saved ? "Draft deleted." : "Draft deleted. Reload workspace choices before removing its saved entry.");
    });

    private void InstallClick(object sender,RoutedEventArgs e)
    {
        if (Selection is { Draft: not null } row) Open(row.Path);
    }

    private void BrowseClick(object sender,RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Choose a Praxis framework draft folder" };
        if (dialog.ShowDialog(this) == true) Open(dialog.FolderName);
    }

    private void ShowFolderClick(object sender,RoutedEventArgs e)
    {
        if (Selection is { } row) Status.Text = ExplorerFolder.Open(row.Path);
    }

    private void Open(string path)
    {
        SelectedPath = path;
        DialogResult = true;
    }

    private void SelectionChanged(object sender,SelectionChangedEventArgs e)
    {
        if (InstallDraft != null) UpdateSelection();
    }

    private async void ForgetClick(object sender,RoutedEventArgs e)
    {
        if (Selection is { } row) await ForgetAsync(row);
    }

    private async void DeleteClick(object sender,RoutedEventArgs e)
    {
        if (Selection is { } row) await DeleteAsync(row,path => MessageBox.Show(this,
            $"Permanently delete this draft folder and its files?\n\n{path}",
            "Delete framework draft",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No) == MessageBoxResult.Yes);
    }
}
