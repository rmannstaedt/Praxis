using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Desktop;

// Presents one project's evidence and decisions before returning to the final file preview.
public partial class AdoptionReviewWindow : Window
{
    private readonly Manager manager;
    private readonly AssessmentStore? store;
    private Preview preview;
    private AdoptionEvidence evidence;
    private AssessmentSession? session;
    private string? evidenceProblem;
    private Task? automaticPreparation;
    private bool busy, assessed, preparationAttempted;
    internal Preview? Reviewed { get; private set; }

    internal AdoptionReviewWindow(Manager manager,AssessmentStore? store,Preview preview,AdoptionEvidence evidence,
        AssessmentSession? session,string? evidenceProblem = null)
    {
        this.manager = manager;
        this.store = store;
        this.preview = preview;
        this.evidence = evidence;
        this.session = session;
        this.evidenceProblem = evidenceProblem;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Height = Math.Min(Height,SystemParameters.WorkArea.Height - 24);
        Closing += (_,e) => e.Cancel = busy;
        ProjectTitle.Text = $"{preview.Project}    ·    {preview.Installed ?? "Not installed"} → {preview.Target ?? "Pre-adoption state"}";
        var clients = preview.TargetTools.Count > 0 ? preview.TargetTools : preview.SourceTools;
        Clients.ItemsSource = clients.Select(id => new KeyValuePair<string,string>(id,ProjectRow.Client(id)));
        Clients.DisplayMemberPath = "Value";
        Clients.SelectedValuePath = "Key";
        Clients.SelectedIndex = 0;
        UpdateLocalChoices();
        ShowEvidence();
        ShowSession();
        if (session is { } active)
        {
            Clients.SelectedValue = active.Client;
            AssistantText.Text = store!.Prompt(active);
        }
        Notice.Text = evidenceProblem == null
            ? preview.Issue ?? "Review the proposed file changes here. Manager will ask for final confirmation separately."
            : $"Assessment inputs are unavailable. Cancel the prepared assessment to continue. {evidenceProblem}";
    }

    private void ShowEvidence()
    {
        var actions = preview.Changes.ToDictionary(change => change.Path,change => change.Kind,StringComparer.OrdinalIgnoreCase);
        Documents.ItemsSource = evidence.Documents.OrderBy(document => document.Path != "AGENTS.md")
            .ThenBy(document => actions.GetValueOrDefault(document.Path,Change.Preserve) is Change.Preserve or Change.Unchanged)
            .Select(document => new KeyValuePair<string,AdoptionDocument>(
                $"{actions.GetValueOrDefault(document.Path,Change.Preserve)} · {document.Path}",document)).ToArray();
        Documents.DisplayMemberPath = "Key";
        Documents.SelectedIndex = 0;
    }

    private void UpdateLocalChoices()
    {
        var archived = preview.Images.Where(image => preview.LegacyPaths?.Contains(image.Path,StringComparer.Ordinal) == true);
        string[] local = preview.ReplacesLocalWorkflows ? archived.Where(image => image.Before != null)
            .Select(image => LegacySkills.Name(image.Before!)).OfType<string>().Distinct().Order().ToArray() : [];
        Keep.ItemsSource = local;
        Keep.Visibility = KeepLabel.Visibility = local.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ShowSession()
    {
        if (session is { } active)
            PreparedPath.Text = Path.Combine(active.Project,active.SkillDirectory.Replace('/',Path.DirectorySeparatorChar));
        else PreparedPath.Text = "";
        var ready = session != null && !busy && evidenceProblem == null;
        Copy.IsEnabled = ShowSkill.IsEnabled = Import.IsEnabled = ready;
        CancelAssessment.IsEnabled = !busy && session != null;
        RetryAssessment.Visibility = preparationAttempted && !busy && !assessed && CanPrepare
            ? Visibility.Visible : Visibility.Collapsed;
        Clients.IsEnabled = !busy && session == null;
        Accept.IsEnabled = !busy && evidenceProblem == null && (!preview.Blocked || Keep.SelectedItems.Count > 0);
        Accept.Content = assessed ? "_Use reviewed choices" : "_Review manually";
    }

    private void DocumentSelected(object sender,SelectionChangedEventArgs e)
    {
        if (Documents.SelectedItem is not KeyValuePair<string,AdoptionDocument> option) return;
        Before.Text = option.Value.Before is { } before ? Utf8.GetString(before) : "Absent";
        After.Text = option.Value.After is { } after ? Utf8.GetString(after) : "Absent";
        FileIssue.Text = option.Value.Issue ?? "";
    }

    private void KeepChanged(object sender,SelectionChangedEventArgs e)
    {
        if (IsLoaded && !busy) ShowSession();
    }

    private bool CanPrepare => session == null && store != null && !preview.Blocked && Clients.SelectedValue is string;

    private async void ReviewTabChanged(object sender,SelectionChangedEventArgs e)
    {
        if (ReferenceEquals(e.Source,ReviewTabs) && ReviewTabs.SelectedItem == AssistantTab)
            await EnsureAssessmentAsync();
    }

    private async void ClientChanged(object sender,SelectionChangedEventArgs e)
    {
        if (ReviewTabs?.SelectedItem == AssistantTab && IsLoaded && !assessed) await PrepareAssessmentAsync();
    }

    private async void RetryAssessmentClick(object sender,RoutedEventArgs e) => await PrepareAssessmentAsync();

    internal Task EnsureAssessmentAsync() => automaticPreparation ??= PrepareAssessmentAsync();

    private Task PrepareAssessmentAsync()
    {
        if (busy || !CanPrepare || assessed || Clients.SelectedValue is not string client) return Task.CompletedTask;
        preparationAttempted = true;
        AssistantText.Text = "Preparing your prompt…";
        return Run(async () =>
        {
            session = await Task.Run(() => store!.Prepare(manager.Refresh(preview),evidence,client));
            assessed = false;
            AssistantText.Text = store!.Prompt(session);
            Notice.Text = "The prompt is ready. Open this project in your coding assistant and confirm it shows the skill at the path above.";
        },() => AssistantText.Clear());
    }

    private async void CopyClick(object sender,RoutedEventArgs e)
    {
        if (session is not { } active) return;
        await Run(async () =>
        {
            await Task.Run(() => AssessmentStore.ReadPreparedSkill(active));
            Clipboard.SetText(store!.Prompt(active));
            Notice.Text = "Prompt copied.";
        });
    }

    private async void ShowSkillClick(object sender,RoutedEventArgs e)
    {
        if (session is { } active)
            await Run(async () => AssistantText.Text = await Task.Run(() => AssessmentStore.ReadPreparedSkill(active)));
    }

    private async void ImportClick(object sender,RoutedEventArgs e)
    {
        if (session is not { } active) return;
        var select = new OpenFileDialog
        {
            Title = "Import Framework Adoption report",
            Filter = "JSON report (*.json)|*.json",
            InitialDirectory = store!.OutputDirectory(active),
            FileName = Path.GetFileName(store.ReportPath(active))
        };
        if (select.ShowDialog(this) != true) return;
        await Run(() => ImportReport(active,select.FileName));
    }

    internal async Task ImportReport(AssessmentSession active,string reportPath)
    {
        var stored = await Task.Run(() => store!.ReadEvidence(active));
        var report = await Task.Run(() => AssessmentReport.Open(reportPath,active.Id,stored));
        await CloseSession();
        await RefreshEvidence(stored);
        assessed = true;
        AssistantText.Text = FormatReport(report);
        Notice.Text += " Review the recommendations and confirm your project choices.";
        ShowSession();
    }

    private async void CancelAssessmentClick(object sender,RoutedEventArgs e) => await Run(async () =>
    {
        await CloseSession();
        await RefreshEvidence();
        UpdateLocalChoices();
        AssistantText.Clear();
        assessed = false;
    });

    private async void AcceptClick(object sender,RoutedEventArgs e)
    {
        await Run(ReviewChoices);
        if (Reviewed != null) DialogResult = true;
    }

    internal async Task ReviewChoices()
    {
        var approved = evidence;
        var kept = Keep.SelectedItems.Cast<string>().ToArray();
        bool wasPrepared = session != null;
        if (wasPrepared)
        {
            approved = await Task.Run(() => store!.ReadEvidence(session!));
            await CloseSession();
        }
        await RefreshEvidence(approved);
        var next = preview;
        if (kept.Length > 0)
        {
            next = await Task.Run(() => manager.PlanSkills(preview.Project,preview.TargetSkills.Except(kept,StringComparer.Ordinal),
                preview.TargetTools,preview.ReplacesGuidance));
            if (next.SupportsAssessment)
            {
                preview = next;
                evidence = await Task.Run(() => AdoptionEvidence.Capture(next));
                InvalidateRecommendations();
                UpdateLocalChoices();
                ShowEvidence();
                Notice.Text = "The proposal now keeps the selected local workflows. Review the revised proposal.";
                return;
            }
        }
        Reviewed = next.SupportsAssessment ? next.WithAssessment(approved) : next;
    }

    private async Task RefreshEvidence(AdoptionEvidence? approved = null)
    {
        preview = await Task.Run(() => manager.Refresh(preview));
        if (!preview.SupportsAssessment)
        {
            InvalidateRecommendations();
            throw new InvalidDataException("This proposal changed. Close this review and open a fresh framework preview.");
        }
        evidence = await Task.Run(() => AdoptionEvidence.Capture(preview));
        ShowEvidence();
        if (approved == null) return;
        try { approved.Verify(preview); }
        catch (InvalidDataException)
        {
            InvalidateRecommendations();
            UpdateLocalChoices();
            throw;
        }
    }

    private void InvalidateRecommendations()
    {
        assessed = false;
        AssistantText.Text = "The proposal changed. Review the current guidance manually or prepare a fresh assessment.";
        ShowSession();
    }

    private async Task CloseSession()
    {
        if (session is not { } active) return;
        Notice.Text = await Task.Run(() => store!.Cancel(active));
        session = null;
        evidenceProblem = null;
    }

    private async Task Run(Func<Task> action,Action? onFailure = null)
    {
        if (busy) return;
        busy = true;
        ShowSession();
        try { await action(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or
            System.Text.Json.JsonException or ArgumentException or System.Runtime.InteropServices.ExternalException)
        {
            Notice.Text = error.Message;
            onFailure?.Invoke();
        }
        finally { busy = false; ShowSession(); }
    }

    private static string FormatReport(AssessmentReport report)
    {
        var text = new StringBuilder(report.Coverage);
        foreach (var finding in report.Findings)
        {
            text.AppendLine().AppendLine().AppendLine($"{finding.Status.ToUpperInvariant()} · {finding.Requirement}")
                .AppendLine(finding.Effect).AppendLine(finding.Recommendation);
            foreach (var source in finding.Sources)
                text.AppendLine($"{source.Path} ({source.Side}) · {source.Evidence}");
        }
        return text.ToString();
    }
}
