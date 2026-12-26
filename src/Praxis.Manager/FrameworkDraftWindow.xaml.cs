using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Praxis.Engine;

namespace Praxis.Desktop;

// Coordinates assignments and version review so only the current draft can be saved.
public partial class FrameworkDraftWindow : Window
{
    // Reports module changes to the draft editor so stale approvals can be invalidated.
    private sealed class Assignment(DraftSkill skill,string[] modules,Action<string,string> onEdit)
    {
        private string module = skill.Module;
        public string Name => skill.Name;
        public string[] Modules => modules;
        public string Module
        {
            get => module;
            set
            {
                if (value == null || value == module) return;
                onEdit(Name,value);
                module = value;
            }
        }
    }

    private readonly FrameworkDraft draft;
    private bool busy;
    internal FrameworkDraft.FrameworkDraftReview? Reviewed { get; private set; }

    internal FrameworkDraftWindow(FrameworkDraft draft)
    {
        this.draft = draft;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        Heading.Text = $"Draft from framework {draft.BaseVersion}";
        Folder.Text = draft.Folder;
        var previous = Version.Parse(draft.BaseVersion.Split('-')[0]);
        if (previous.Build < int.MaxValue) VersionInput.Text = $"{previous.Major}.{previous.Minor}.{previous.Build + 1}";
        Loaded += async (_,_) => await ReadAsync();
        Closing += WhileWorking;
    }

    private void WhileWorking(object? sender,CancelEventArgs e) => e.Cancel = busy;

    private async Task RunAsync(string message,Func<Task> work)
    {
        if (busy) return;
        InvalidateReview();
        busy = true;
        Surface.IsEnabled = false;
        Status.Text = message;
        try { await work(); }
        catch (Exception error) { Status.Text = error.Message; }
        finally { busy = false; Surface.IsEnabled = true; }
    }

    internal Task ReadAsync() => RunAsync("Reading draft files…",async () =>
    {
        ShowSkills(await Task.Run(draft.ReadSkills));
        Status.Text = "Review the version when your draft is ready.";
    });

    internal Task ReviewAsync() => RunAsync("Validating draft…",async () =>
    {
        var version = VersionInput.Text.Trim();
        Reviewed = await Task.Run(() => draft.Review(version));
        ShowSkills(Reviewed.Skills);
        Changes.ItemsSource = Reviewed.Changes.Select(change => $"{change.Kind}   {change.Path}").ToArray();
        Status.Text = Reviewed.Changes.Length == 0 ? "The skill and guidance files match the source release." :
            $"{Reviewed.Changes.Length} file changes · {Reviewed.Version}";
        Save.IsEnabled = true;
    });

    private void ShowSkills(IEnumerable<DraftSkill> skills)
    {
        var modules = draft.Modules;
        Skills.ItemsSource = skills.Select(skill => new Assignment(skill,modules,SaveModuleChoice)).ToArray();
    }

    private void SaveModuleChoice(string name,string module)
    {
        InvalidateReview();
        try { draft.SetSkillModule(name,module); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Status.Text = error.Message;
            throw;
        }
    }

    private void InvalidateReview()
    {
        if (Reviewed != null) Status.Text = "Review the updated choices before saving.";
        Reviewed = null;
        if (Changes != null) Changes.ItemsSource = null;
        if (Save != null) Save.IsEnabled = false;
    }

    private void VersionChanged(object sender,TextChangedEventArgs e) => InvalidateReview();
    private async void ReloadClick(object sender,RoutedEventArgs e) => await ReadAsync();
    private async void ReviewClick(object sender,RoutedEventArgs e) => await ReviewAsync();
    private void SaveClick(object sender,RoutedEventArgs e)
    {
        if (Reviewed != null) DialogResult = true;
    }

    private void OpenFolderClick(object sender,RoutedEventArgs e)
    {
        try
        {
            var checkedDraft = FrameworkDraft.Open(draft.Folder);
            using var explorer = Process.Start(new ProcessStartInfo(checkedDraft.Folder) { UseShellExecute = true });
        }
        catch (Exception error) when (error is IOException or InvalidDataException or Win32Exception or UnauthorizedAccessException)
        {
            Status.Text = error.Message;
        }
    }
}
