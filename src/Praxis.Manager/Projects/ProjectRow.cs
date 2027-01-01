using System.ComponentModel;
using System.IO;
using Praxis.Engine;

namespace Praxis.Desktop;

// Keeps the badge's meaning independent of the status text and theme.
internal enum ProjectStatusKind { Attention, Unmanaged, Managed }

// Tracks per-project choices separately from observations to reconcile edits on refresh.
internal sealed class ProjectRow : INotifyPropertyChanged
{
    private readonly Manager manager;
    public ProjectInfo Info { get; }
    public bool PendingGuidanceReview => Info.PendingGuidance != null;
    internal string[] GuidanceBackups { get; }
    public bool CanCompareGuidanceBackup => GuidanceBackups.Length > 0;
    public ProjectEvidence Evidence { get; }
    public string Name => Path.GetFileName(Root);
    public string Root => Info.Root;
    public string Installed => Info.Version ?? (Info.Issue != null || Info.Recovery
        ? "Unknown" : "Not installed");
    public string Detected { get; }
    internal static string Client(string? id) => CodingTools.Name(id);
    internal static string SkillTitle(string name) => name == "ui-review" ? "UI Review" :
        System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.Replace('-', ' '));
    internal static string ToolNames(IEnumerable<string> tools) => string.Join(" + ",tools.Select(Client));
    public string Destination => Info.Integration == CodingTools.Codex ? CodingTools.ClaudeCode : CodingTools.Codex;
    public string Managed => Info.InstalledTools.Length > 0 ? ToolNames(Info.InstalledTools) :
        Info.Issue != null || Info.Recovery ? "Managed integration unknown" : "No active Praxis integration";
    public string EvidenceText { get; }
    public string ConfiguredModelText { get; }
    internal string[] ToolChoices { get; }
    internal string[] UndetectedToolChoices { get; }
    public string[] Tools { get; private set; }
    private readonly string[] initialTools;
    private readonly string[] initialSkills;
    public string ToolSelection => ToolNames(Tools);
    public string ToolPickerText
    {
        get
        {
            var visible = Tools.Intersect(ToolChoices).Select(Client).ToArray();
            return visible.Length > 0 ? string.Join("\n",visible) : ToolChoices.Length > 0 ? "Choose" : "—";
        }
    }
    public string ToolSelectionHint => ToolChoices.Length == 0 ? "Enable a coding tool in Settings." :
        !CanChooseTools ? "Review the project status before changing coding tools." :
        HasToolEdits ? $"Review coding tool changes for {Name}." : $"Choose coding tools for {Name}.";
    public string[] Skills { get; private set; }
    public string Status { get; private set; } = "";
    public string Message { get; private set; } = "";
    public ProjectStatusKind StatusKind { get; private set; }
    public bool IsUpdate { get; private set; }
    public bool HasSkillEdits => !Skills.SequenceEqual(initialSkills);
    public bool HasToolEdits => !Tools.SequenceEqual(initialTools);
    public bool HasEdits => HasSkillEdits || HasToolEdits;
    private bool choicesOnHold;
    public bool ChoicesOnHold
    {
        get => choicesOnHold;
        set
        {
            choicesOnHold = value;
            Refresh();
        }
    }
    public bool CanChooseTools => !ChoicesOnHold && ToolChoices.Length > 0 && Selectable && Info.Conflict == null;
    public bool CanEdit => !ChoicesOnHold && Selectable && Info.Conflict == null && Info.Selection != ReleaseSelection.Newer;
    public bool Selectable => !Info.Recovery && Info.Issue == null && Info.CheckoutToken != null;
    bool check;
    public bool Checked
    {
        get => check;
        set { check = value; PropertyChanged?.Invoke(this,new(nameof(Checked))); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ProjectRow(Manager manager,string folder,CodingToolPreferences? preferences = null,CancellationToken token = default,
        IReadOnlyCollection<string>? detectedTools = null)
    {
        this.manager = manager;
        detectedTools ??= CodingTools.Supported;
        Info = manager.InspectForScan(folder,token);
        GuidanceBackups = Info.CheckoutToken != null && !Info.HasOriginalInstallationHistory && !Info.Recovery
            ? GuidanceDocuments.AvailableBackups(Info.Root) : [];
        Evidence = EnvironmentDetection.Inspect(Info.Root,cancellation:token);
        var detected = Evidence.Environments.Select(m => m.Integration).ToList();
        foreach (var tool in Info.InstalledTools)
            if (!detected.Contains(Client(tool))) detected.Add(Client(tool));
        Detected = detected.Count > 0 ? string.Join(" + ",detected) :
            Evidence.SharedGuidance.Length > 0 ? "Shared only" : "Unknown";
        var lines = new List<string>
        {
            Evidence.ProjectFiles.Length > 0 ? string.Join(", ",Evidence.ProjectFiles) : "No recognised build or Git marker"
        };
        lines.AddRange(Evidence.Environments.Select(m =>
            $"{m.Integration} · {m.Provider}  —  {string.Join(", ",m.Evidence)}"));
        if (Evidence.SharedGuidance.Length > 0) lines.Add("Shared guidance  —  " + string.Join(", ",Evidence.SharedGuidance));
        lines.AddRange(Evidence.Warnings);
        lines.AddRange(Info.RouteWarnings);
        foreach (var model in Evidence.Models) lines.Add($"Configured model  —  {model.Name} · {model.Path}");
        lines.Add(Evidence.Models.Length == 0 ? "Model unknown. File markers cannot identify a live session." :
            "The live session’s model is unknown. Settings can be overridden.");
        var localModels = Evidence.Models.Select(model =>
            (Tool: model.Path.StartsWith(".codex/",StringComparison.Ordinal) ? CodingTools.Codex : CodingTools.ClaudeCode, model.Name));
        ConfiguredModelText = string.Join(" · ",localModels.Where(model => detectedTools.Contains(model.Tool))
            .Select(model => $"{Client(model.Tool)}: {model.Name}"));
        lines.Add($"Selected release  —  {manager.Kit.Version}");
        if (manager.Kit.Version != Bundle.BuiltIn.Version)
            lines.Add($"Included release  —  {Bundle.BuiltIn.Version}");
        EvidenceText = string.Join("\n",lines);
        initialSkills = Skills = Info.Version == null
            ? manager.Kit.Skills
            : Info.InstalledSkills.Intersect(manager.Kit.Skills,StringComparer.Ordinal).ToArray();
        preferences ??= CodingToolPreferences.Initial;
        UndetectedToolChoices = preferences.ManualTools.Except(detectedTools).ToArray();
        ToolChoices = CodingTools.Supported.Where(id => UndetectedToolChoices.Contains(id) ||
            (detectedTools.Contains(id) && (preferences.Enabled.Contains(id) || Info.InstalledTools.Contains(id)))).ToArray();
        var fallback = preferences.LocalDefault(ToolChoices);
        initialTools = Tools = Info.InstalledTools.Length > 0 ? Info.InstalledTools : fallback == null ? [] : [fallback];
        Refresh();
    }

    // Stage the selection for review only if this row still allows tool changes.
    public void SetTools(IEnumerable<string> tools)
    {
        if (!CanChooseTools) return;
        Tools = CodingTools.Normalize(tools);
        Refresh();
    }

    internal void ResetChoices()
    {
        Skills = initialSkills;
        Tools = initialTools;
        Refresh();
    }

    internal bool RestoreChoices(ProjectRow prior,bool requireAll = false)
    {
        if (!Selectable) return false;
        bool restoreSkills = prior.HasSkillEdits || requireAll && prior.Checked;
        bool restoreTools = prior.HasToolEdits || requireAll && prior.Checked;
        if (restoreSkills && !prior.Skills.All(manager.Kit.Skills.Contains)) return false;
        if (restoreTools && !prior.Tools.All(tool => ToolChoices.Contains(tool) || Info.InstalledTools.Contains(tool)))
            return false;
        var skills = restoreSkills ? prior.Skills : Skills;
        var tools = restoreTools ? prior.Tools : Tools;
        // A checked row approves the whole selection. Validate the candidate before
        // exposing any of it as the current choices on an unsuccessful restore.
        if (prior.Checked && (!prior.Tools.SequenceEqual(tools) || !prior.Skills.SequenceEqual(skills))) return false;
        Skills = skills;
        Tools = tools;
        Checked = prior.Checked;
        Refresh();
        return true;
    }

    internal ProjectRow CopyForReview()
    {
        var copy = (ProjectRow)MemberwiseClone();
        copy.PropertyChanged = null;
        copy.ChoicesOnHold = false;
        return copy;
    }

    // Refresh the pending skill choice without writing to the project.
    public void SetSkills(IEnumerable<string> skills)
    {
        if (!CanEdit) return;
        Skills = skills.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        Refresh();
    }

    public bool HasPendingSkillChange { get; private set; }

    private void Refresh()
    {
        IsUpdate = false;
        HasPendingSkillChange = false;
        StatusKind = ProjectStatusKind.Attention;
        try
        {
            if (ChoicesOnHold)
            {
                Status = "On hold";
                Message = "Choose Apply framework to review the pending choices for this project.";
            }
            else if (Info.Issue != null) throw new InvalidDataException(Info.Issue);
            else if (Info.Recovery)
            {
                Status = "Interrupted";
                Message = "Review the interrupted operation before making other changes.";
            }
            else
            {
                if (Info.Conflict != null)
                {
                    Status = "Conflict";
                    Message = Info.Conflict;
                }
                else if (Info.Selection == ReleaseSelection.Newer)
                {
                    Status = "Newer installed";
                    Message = "The installed release is newer than the selected bundle. Preview an individual downgrade or select a different release.";
                }
                else
                {
                    bool fresh = Info.Version == null;
                    if (Info.Selection == ReleaseSelection.Upgrade) manager.CheckSkillCompatibility(Skills,Tools);
                    IsUpdate = Info.Selection == ReleaseSelection.Upgrade;
                    bool changed = HasSkillEdits;
                    bool standardsUpdate = !fresh && !Info.UsesSkillSelection;
                    HasPendingSkillChange = !fresh && changed;
                    Status = fresh ? "Unmanaged" : IsUpdate ? "Update available" :
                        HasToolEdits ? "Tool change" : HasPendingSkillChange ? "Skill change" :
                        standardsUpdate ? "Standards update" : "Current";
                    Message = fresh ? "Choose skills, then review the proposed installation." :
                        HasToolEdits ? "Review the changes to the installed coding tools." :
                        !IsUpdate && !changed && !standardsUpdate ? "The installed files match the selected release and skills." :
                        "Choose Apply framework to preview the proposed skills and standards.";
                    StatusKind = fresh ? ProjectStatusKind.Unmanaged : ProjectStatusKind.Managed;
                }
                if (Info.LocalEdits.Count > 0)
                {
                    Status += " · Local edits";
                    StatusKind = ProjectStatusKind.Attention;
                    Message = (Info.Conflict != null || Info.Selection == ReleaseSelection.Newer ? Message + "\n" : "") +
                        "Preview changes to review local edits.\n" + string.Join("\n",Info.LocalEdits);
                }
            }
        }
        catch (Exception e) { Status = "Check project"; Message = e.Message; }
        PropertyChanged?.Invoke(this,new(null));
    }
}
