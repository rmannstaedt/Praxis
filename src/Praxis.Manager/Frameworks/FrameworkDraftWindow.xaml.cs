using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Praxis.Engine;

namespace Praxis.Desktop;

// Coordinates draft file reloads and version review so only the current draft can be saved.
public partial class FrameworkDraftWindow : Window
{
    private readonly FrameworkDraft draft;
    private readonly Func<FrameworkDraft.FrameworkDraftReview,string?,Task> save;
    private readonly FrameworkDraft.ReleaseEdits? sourceEdits;
    private bool started, closed, refreshing, previewRequested, reloadRequested, saving;
    private long revision;
    internal FrameworkDraft.FrameworkDraftReview? Reviewed { get; private set; }
    internal Task PreviewUpdate { get; private set; } = Task.CompletedTask;
    internal Task SaveUpdate { get; private set; } = Task.CompletedTask;

    internal FrameworkDraftWindow(FrameworkDraft draft,Func<FrameworkDraft.FrameworkDraftReview,string?,Task> save,
        FrameworkDraft.ReleaseEdits? sourceEdits = null)
    {
        this.draft = draft;
        this.save = save;
        this.sourceEdits = sourceEdits;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Width = Math.Min(Width,SystemParameters.WorkArea.Width - 24);
        Heading.Text = $"Draft from framework {draft.BaseVersion}";
        Folder.Text = draft.Folder;
        if (sourceEdits != null)
        {
            Heading.Text = $"Review edits to framework {draft.BaseVersion}";
            Save.Content = "_Add and use framework";
            Save.ToolTip = "Save a verified new release and select it as current.";
            ShowChanges([]);
        }
        var previous = Version.Parse(draft.BaseVersion.Split('-')[0]);
        if (previous.Build < int.MaxValue) VersionInput.Text = $"{previous.Major}.{previous.Minor}.{previous.Build + 1}";
        Loaded += async (_,_) => await ReloadDraftAsync();
        Closing += (_,e) => e.Cancel = saving;
        Closed += (_,_) => closed = true;
    }

    private Task ReloadDraftAsync()
    {
        started = true;
        return RequestPreview(reloadFiles:true);
    }

    private Task RequestPreview(bool reloadFiles = false)
    {
        InvalidatePreview(reloadFiles ? "Reading draft files…" : "Checking draft changes…");
        previewRequested = true;
        reloadRequested |= reloadFiles;
        if (!refreshing) PreviewUpdate = UpdatePreviewAsync();
        return PreviewUpdate;
    }

    // Keep at most one file read in flight. A newer edit supersedes its preview.
    private async Task UpdatePreviewAsync()
    {
        refreshing = true;
        try
        {
            while (previewRequested && !closed)
            {
                var request = revision;
                var version = VersionInput.Text.Trim();
                previewRequested = false;
                try
                {
                    if (reloadRequested)
                    {
                        reloadRequested = false;
                        await ReloadSkillsAsync();
                    }
                    if (request != revision || closed) continue;
                    var review = await Task.Run(() => draft.Review(version));
                    if (request == revision && !closed) DisplayPreview(review);
                }
                catch (Exception error)
                {
                    if (request == revision && !closed) Status.Text = error.Message;
                }
            }
        }
        finally { refreshing = false; }
    }

    private async Task ReloadSkillsAsync()
    {
        Skills.IsEnabled = false;
        try
        {
            var skills = await Task.Run(draft.ReadSkills);
            if (!closed && !reloadRequested) Skills.ItemsSource = skills;
        }
        catch
        {
            // A failed read cannot clear the need to recover the current skill rows.
            reloadRequested = true;
            throw;
        }
        finally { if (!closed) Skills.IsEnabled = true; }
    }

    private void DisplayPreview(FrameworkDraft.FrameworkDraftReview review)
    {
        Skills.ItemsSource = review.Skills;
        Reviewed = review;
        ShowChanges(review.Changes);
        Status.Text = review.Changes.Length == 0 ? "The skill and guidance files match the source release." :
            $"{review.Changes.Length} file changes · {review.Version}";
        Save.IsEnabled = true;
    }

    private void InvalidatePreview(string message)
    {
        revision++;
        Reviewed = null;
        ShowChanges([]);
        Save.IsEnabled = false;
        Status.Text = message;
    }

    private void ShowChanges(IEnumerable<DraftChange> changes)
    {
        var proposed = changes.ToArray();
        var proposedPaths = proposed.Select(change => change.Path).ToHashSet(StringComparer.Ordinal);
        var sourceOnly = sourceEdits?.Changes.Where(path => !proposedPaths.Contains(path)) ?? [];
        var excluded = sourceEdits?.Unlisted.Where(path => !proposedPaths.Contains(path)) ?? [];
        Changes.ItemsSource = proposed.Select(change => $"{change.Kind}   {change.Path}")
            .Concat(sourceOnly.Select(path => $"Edited source   {path}"))
            .Concat(excluded.Select(path => $"Excluded   {path}")).ToArray();
    }

    private void VersionChanged(object sender,TextChangedEventArgs e)
    {
        if (started && !closed) _ = RequestPreview();
    }

    private async void ReloadClick(object sender,RoutedEventArgs e) => await ReloadDraftAsync();
    private void SaveClick(object sender,RoutedEventArgs e)
    {
        if (Reviewed is { } review && !saving) SaveUpdate = SaveAsync(review);
    }

    private async Task SaveAsync(FrameworkDraft.FrameworkDraftReview review)
    {
        saving = true;
        Surface.IsEnabled = false;
        Status.Text = $"Adding framework {review.Version}…";
        try
        {
            await save(review,AliasInput.Text);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            Status.Text = error.Message;
            return;
        }
        finally
        {
            saving = false;
            Surface.IsEnabled = true;
        }
        DialogResult = true;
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
