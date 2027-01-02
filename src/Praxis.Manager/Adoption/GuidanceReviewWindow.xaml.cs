using System.Windows;
using Praxis.Engine;

namespace Praxis.Desktop;

// Compares both files without changing project instructions. Editing stays with the developer.
public partial class GuidanceReviewWindow : Window
{
    private readonly Manager manager;
    private readonly AssessmentStore store;
    private GuidanceDocuments pair;
    private AssessmentSession? session;
    private bool busy;

    internal GuidanceReviewWindow(Manager manager,AssessmentStore store,GuidanceDocuments pair,AssessmentSession? prepared)
    {
        this.manager = manager;
        this.store = store;
        this.pair = pair;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Closing += (_,e) => e.Cancel = busy;
        ProjectTitle.Text = pair.Project.Root;
        ProjectTitle.ToolTip = pair.Project.Root;
        OriginalLabel.Text = "Inactive backup · " + pair.Review.Backup;
        Clients.ItemsSource = pair.Project.InstalledTools.ToDictionary(client => client,ProjectRow.Client);
        Clients.SelectedIndex = 0;
        Display(prepared);
    }

    private void Display(AssessmentSession? prepared)
    {
        Original.Text = pair.Original;
        Active.Text = pair.Active;
        session = prepared?.Merge == pair.Review ? prepared : null;
        Clients.IsEnabled = session == null;
        Remove.Visibility = Prompt.Visibility = session == null ? Visibility.Collapsed : Visibility.Visible;
        Prompt.Text = "";
        Notice.Text = "Copy merge prompt adds a temporary Framework Adoption skill to this project. You decide which edits to accept.";
        if (session == null) return;
        Clients.SelectedValue = session.Client;
        Prompt.Text = store.Prompt(session);
        Notice.Text = $"Temporary skill at {session.SkillDirectory}/SKILL.md. Remove it before applying other Praxis changes.";
    }

    private async void CopyClick(object sender,RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (Clients.SelectedValue is not string client) return;
        var prepared = await Task.Run(() => store.PrepareMerge(manager,pair,client));
        Display(prepared);
        Clipboard.SetText(Prompt.Text);
        Notice.Text = "Prompt copied. Run it in this project in " + ProjectRow.Client(client) + ". " + Notice.Text;
    });

    private async void RefreshClick(object sender,RoutedEventArgs e) => await RunAsync(async () =>
    {
        pair = await Task.Run(() => GuidanceDocuments.Open(manager,pair.Project));
        Display(await Task.Run(() => store.Resume(pair.Project.Root)));
    });

    private async void RemoveClick(object sender,RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (session is not { } current) return;
        var message = await Task.Run(() => store.Cancel(current));
        Display(null);
        Notice.Text = message;
    });

    private async void ReviewedClick(object sender,RoutedEventArgs e) => await RunAsync(async () =>
    {
        var result = await Task.Run(() => store.MarkReviewed(manager,pair));
        if (result.Length > 0 && result != "Temporary skill removed.")
            MessageBox.Show(this,result,"Review complete",MessageBoxButton.OK,MessageBoxImage.Information);
        busy = false;
        DialogResult = true;
    });

    private async Task RunAsync(Func<Task> action)
    {
        if (busy) return;
        busy = true;
        Surface.IsEnabled = false;
        try { await action(); }
        catch (Exception error) { Notice.Text = error.Message; }
        finally { busy = false; Surface.IsEnabled = true; }
    }
}
