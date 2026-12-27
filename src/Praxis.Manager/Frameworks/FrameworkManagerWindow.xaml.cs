using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using Praxis.Engine;

namespace Praxis.Desktop;

// Keeps the release and its saved display name together while a cell is edited.
internal sealed class FrameworkListEntry(string version,KitRegistration? registration,string? alias) : INotifyPropertyChanged
{
    public string Version { get; } = version;
    public string? Alias { get; private set; } = alias;
    internal KitRegistration? Registration { get; private set; } = registration;
    public event PropertyChangedEventHandler? PropertyChanged;

    internal string Folder => Registration is { } local ? Path.GetDirectoryName(local.Manifest)! : IncludedFramework.Folder;

    internal void UpdateAlias(string? value)
    {
        if (Alias == value) return;
        Alias = value;
        if (Registration is { } local) Registration = local with { Alias = value };
        PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Alias)));
    }
}

// Lets the framework dialog open verified releases with its own prompts and tell the shell what to display.
internal sealed record FrameworkWindowActions(Func<Manager> Current,Func<bool> CanSelectIncluded,
    Func<KitRegistration?,Window,Task<Bundle>> Open,Func<FrameworkChange,Task> Publish,Action AliasChanged);

// Hosts framework selection, local registration, and the draft workflows in one place.
public partial class FrameworkManagerWindow : Window
{
    private readonly FrameworkWorkspace library;
    private readonly FrameworkWindowActions actions;
    private bool working;

    internal FrameworkManagerWindow(FrameworkWorkspace library,FrameworkWindowActions actions)
    {
        this.library = library;
        this.actions = actions;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        RefreshFrameworks();
        if (library.HasConflictingFramework)
            Status.Text = $"A saved framework also uses version {Bundle.BuiltIn.Version}. Manager uses the included release for this version.";
        Loaded += (_,_) => Frameworks.Focus();
        Closing += (_,e) => e.Cancel = working ||
            (Frameworks.IsKeyboardFocusWithin && Keyboard.FocusedElement is TextBox editor && !CommitAlias(editor));
    }

    private Task<Bundle> OpenAsync(KitRegistration? known) => actions.Open(known,this);

    private async Task SelectAsync(KitRegistration? known) => await actions.Publish(await library.SelectAsync(known,OpenAsync));

    private FrameworkListEntry? Selected => Frameworks.SelectedItem as FrameworkListEntry;

    private void RefreshFrameworks(string? selectedVersion = null)
    {
        var currentVersion = actions.Current().Kit.Version;
        FrameworkListEntry[] rows =
        [
            new(Bundle.BuiltIn.Version,null,library.GetFrameworkAlias(Bundle.BuiltIn.Version)),
            ..library.LocalFrameworks.Select(kit => new FrameworkListEntry(kit.Version,kit,kit.Alias))
        ];
        var current = rows.Single(row => row.Version == currentVersion);
        DisplayCurrent(current);
        Frameworks.ItemsSource = rows;
        Frameworks.SelectedItem = rows.SingleOrDefault(row => row.Version == selectedVersion) ?? current;
        UpdateActions();
    }

    private void DisplayCurrent(FrameworkListEntry current)
    {
        Current.Text = string.IsNullOrWhiteSpace(current.Alias) ? $"Current bundle {current.Version}" :
            $"Current bundle {current.Version} · {current.Alias}";
    }

    private void AliasGotFocus(object sender,KeyboardFocusChangedEventArgs e)
    {
        if (sender is TextBox { DataContext: FrameworkListEntry row }) Frameworks.SelectedItem = row;
    }

    private void AliasLostFocus(object sender,KeyboardFocusChangedEventArgs e) => CommitAlias((TextBox)sender);

    private void AliasKeyDown(object sender,KeyEventArgs e)
    {
        if (sender is not TextBox { DataContext: FrameworkListEntry row } editor) return;
        if (e.Key == Key.Enter)
        {
            CommitAlias(editor);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && editor.Text != (row.Alias ?? ""))
        {
            editor.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
            e.Handled = true;
        }
    }

    private bool CommitAlias(TextBox editor)
    {
        if (editor.DataContext is not FrameworkListEntry row || editor.Text == (row.Alias ?? "")) return true;
        try
        {
            var alias = library.SetFrameworkAlias(row.Version,editor.Text);
            row.UpdateAlias(alias);
            actions.AliasChanged();
            editor.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
            if (row.Version == actions.Current().Kit.Version) DisplayCurrent(row);
            Status.Text = alias == null ? "Alias cleared." : "Alias saved.";
            return true;
        }
        catch (Exception error) when (error is IOException or InvalidDataException)
        {
            Status.Text = error.Message;
            return false;
        }
    }

    private void UpdateActions()
    {
        var row = Selected;
        UseCurrent.IsEnabled = row != null && (row.Registration != null || actions.CanSelectIncluded());
        CreateDraft.IsEnabled = row != null;
        RemoveFramework.IsEnabled = row?.Registration != null;
        ShowFolder.IsEnabled = row != null;
        ShowFolder.ToolTip = row?.Folder ?? "Open the selected framework folder in File Explorer.";
        RemoveFramework.ToolTip = row is { Registration: null } ? "The release included with Manager is always available." :
            "Remove the selected local version from the list and keep its files.";
    }

    private void SelectionChanged(object sender,SelectionChangedEventArgs e)
    {
        if (RemoveFramework != null) UpdateActions();
    }

    private async Task RunAsync(string message,Func<Task> action)
    {
        if (working) return;
        working = true;
        Surface.IsEnabled = false;
        Status.Text = message;
        try { await action(); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            RefreshFrameworks(Selected?.Version);
            Status.Text = error.Message;
        }
        finally
        {
            working = false;
            Surface.IsEnabled = true;
            Frameworks.Focus();
        }
    }

    internal async Task<bool> UseAsync(FrameworkListEntry row,Func<FrameworkDraft.ReleaseEdits,bool>? confirmEdits = null,
        Func<FrameworkDraftWindow,bool>? presentReview = null)
    {
        bool handled = false;
        await RunAsync("Checking framework files…",async () =>
        {
            try { await SelectAsync(row.Registration); }
            catch (InvalidDataException) when (row.Registration != null && confirmEdits != null)
            {
                var edits = await Task.Run(row.Registration.InspectEdits);
                if (edits == null) throw;
                await ReviewEditedFrameworkAsync(edits,confirmEdits,presentReview ?? ShowEditedReview);
                handled = true;
                return;
            }
            RefreshFrameworks(row.Version);
            Status.Text = $"Framework {row.Version} is current.";
            handled = true;
        });
        return handled;
    }

    internal Task RemoveAsync(KitRegistration registration) => RunAsync("Removing framework from the list…",async () =>
    {
        await actions.Publish(await library.RemoveAsync(actions.Current(),registration,OpenAsync));
        RefreshFrameworks(registration.Version);
        Status.Text = $"Framework {registration.Version} removed from the list.";
    });

    private async void UseCurrentClick(object sender,RoutedEventArgs e)
    {
        if (working || Selected is not { } row) return;
        if (await UseAsync(row,ConfirmEditedFrameworkReview) || row.Registration is not { } local) return;
        var message = $"{Status.Text}\n\nOpen the saved framework folder to inspect the files?";
        if (MessageBox.Show(this,message,"Framework unavailable",MessageBoxButton.YesNo,MessageBoxImage.Question,
            MessageBoxResult.No) == MessageBoxResult.Yes)
            OpenFolder(Path.GetDirectoryName(local.Manifest)!);
    }

    private bool ConfirmEditedFrameworkReview(FrameworkDraft.ReleaseEdits edits)
    {
        var list = string.Join("\n",edits.Changes.Take(8));
        int more = edits.Changes.Length - 8;
        if (more > 0) list += $"\n… and {more} more in the review.";
        var excluded = edits.Unlisted.Length == 0 ? "" : $"\n\nThe draft will omit {edits.Unlisted.Length} unlisted files.";
        return MessageBox.Show(this,$"Framework {edits.Version} has changed.\n\n{list}{excluded}\n\nReview these edits as a new framework version?",
            "Framework files changed",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No) == MessageBoxResult.Yes;
    }

    private async Task ReviewEditedFrameworkAsync(FrameworkDraft.ReleaseEdits edits,Func<FrameworkDraft.ReleaseEdits,bool> confirm,
        Func<FrameworkDraftWindow,bool> present)
    {
        if (!confirm(edits))
        {
            Status.Text = "Review cancelled.";
            return;
        }
        Status.Text = "Preparing the framework review…";
        var parent = library.EditedFrameworkLibrary(edits);
        if (parent == null)
        {
            var location = new OpenFolderDialog { Title = "Choose a library for the framework draft" };
            if (location.ShowDialog(this) != true)
            {
                Status.Text = "Review cancelled.";
                return;
            }
            parent = location.FolderName;
        }
        var draft = await library.CreateEditedFrameworkDraftAsync(edits,parent);
        var window = new FrameworkDraftWindow(draft,SaveAndUseEditedFrameworkAsync,edits);
        if (!present(window))
            Status.Text = $"Draft from {draft.BaseVersion} is available.";
    }

    private bool ShowEditedReview(FrameworkDraftWindow window)
    {
        window.Owner = this;
        return window.ShowDialog() == true;
    }

    internal async Task SaveAndUseEditedFrameworkAsync(FrameworkDraft.FrameworkDraftReview review,string? alias)
    {
        await library.SaveFrameworkVersionAsync(review,alias);
        RefreshFrameworks(review.Version);
        var registration = library.LocalFrameworks.Single(kit => kit.Version == review.Version);
        try { await SelectAsync(registration); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            throw new IOException($"Framework {review.Version} was added to the list. Selecting it failed. {error.Message}",error);
        }
        RefreshFrameworks(review.Version);
        Status.Text = $"Framework {review.Version} is current.";
    }

    private void ShowFolderClick(object sender,RoutedEventArgs e)
    {
        if (Selected is { } row) OpenFolder(row.Folder);
    }

    private void OpenFolder(string folder)
    {
        var issue = ExplorerFolder.Open(folder);
        Status.Text = issue.Length == 0 ? $"Opened {folder}." : issue;
    }

    private async void RemoveClick(object sender,RoutedEventArgs e)
    {
        if (Selected?.Registration is not { } registration) return;
        var fallback = registration.Version == actions.Current().Kit.Version
            ? $" Manager will use the included framework {Bundle.BuiltIn.Version}." : "";
        var confirm = MessageBox.Show(this,$"Remove framework {registration.Version} from the list? Its files and installed copies stay in place.{fallback}",
            "Remove framework from list",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No);
        if (confirm == MessageBoxResult.Yes) await RemoveAsync(registration);
    }

    private async void AddReleaseClick(object sender,RoutedEventArgs e)
    {
        var file = new OpenFileDialog
        {
            Title = "Choose an existing framework release manifest",
            Filter = "Praxis framework manifest (manifest.json)|manifest.json",
            FileName = "manifest.json"
        };
        if (file.ShowDialog(this) != true) return;
        await RunAsync("Checking framework files…",async () =>
        {
            var version = await Task.Run(() => Bundle.ReadLocalVersion(file.FileName));
            var alias = new FrameworkAliasWindow(version) { Owner = this };
            if (alias.ShowDialog() != true)
            {
                Status.Text = "";
                return;
            }
            await AddReleaseAsync(file.FileName,version,alias.AliasInput.Text);
        });
    }

    internal async Task AddReleaseAsync(string manifest,string version,string? alias)
    {
        var current = await library.AddReleaseAsync(manifest,version,alias);
        ShowAdded(current.Version);
    }

    private async void CreateDraftClick(object sender,RoutedEventArgs e)
    {
        if (Selected is not { } row) return;
        await RunAsync("Preparing a framework draft…",async () =>
        {
            var source = await OpenAsync(row.Registration);
            var parent = row.Registration == null ? null : FrameworkDraft.SiblingParent(source);
            if (parent == null)
            {
                var location = new OpenFolderDialog { Title = "Choose a writable folder for the framework draft" };
                if (location.ShowDialog(this) != true)
                {
                    Status.Text = "";
                    return;
                }
                parent = location.FolderName;
            }
            EditDraft(await library.CreateFrameworkDraftAsync(source,parent));
        });
    }

    private async void OpenDraftClick(object sender,RoutedEventArgs e)
    {
        var picker = new FrameworkDraftPicker(() => library.DraftFolders,library.ForgetDraft);
        picker.Owner = this;
        if (picker.ShowDialog() == true && picker.SelectedPath is { } folder)
            await RunAsync("Opening framework draft…",async () => EditDraft(await library.OpenFrameworkDraftAsync(folder)));
    }

    private void EditDraft(FrameworkDraft draft)
    {
        var window = new FrameworkDraftWindow(draft,library.SaveFrameworkVersionAsync) { Owner = this };
        if (window.ShowDialog() == true && window.Reviewed is { } added)
            ShowAdded(added.Version);
        else
            Status.Text = $"Draft from {draft.BaseVersion} is available.";
    }

    private void ShowAdded(string version)
    {
        RefreshFrameworks(version);
        Status.Text = $"Framework {version} added to the list.";
    }
}
