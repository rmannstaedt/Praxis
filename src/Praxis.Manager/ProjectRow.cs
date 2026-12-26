using System.ComponentModel;
using System.IO;
using Praxis.Engine;

namespace Praxis.Desktop;

// Tracks per-project choices separately from observations to reconcile edits on refresh.
internal sealed class ProjectRow : INotifyPropertyChanged
{
    readonly Manager manager;
    public ProjectInfo Info { get; }
    public ProjectEvidence Evidence { get; }
    public string Name => Path.GetFileName(Root);
    public string Root => Info.Root;
    public string Installed => Info.Version ?? (Info.Issue != null || Info.Recovery
        ? "Unknown" : "Not installed");
    public string Detected { get; }
    internal static string Client(string? id) => CodingTools.Name(id);
    internal static string ToolNames(IEnumerable<string> tools) => string.Join(" + ",tools.Select(Client));
    public string Destination => Info.Integration == CodingTools.Codex ? CodingTools.ClaudeCode : CodingTools.Codex;
    public string Managed => Info.InstalledTools.Length > 0 ? ToolNames(Info.InstalledTools) :
        Info.Issue != null || Info.Recovery ? "Managed integration unknown" : "No active Praxis integration";
    public string EvidenceText { get; }
    public string ConfiguredModelText { get; }
    public ModuleEvidence[] Suggestions { get; }
    internal string[] ToolChoices { get; }
    internal string[] UndetectedToolChoices { get; }
    public string[] Tools { get; private set; }
    private readonly string[] initialTools;
    private readonly string[] initialOptions;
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
    public string[] Options { get; private set; }
    public string[] ActiveModules { get; private set; } = [];
    public string Status { get; private set; } = "";
    public string Message { get; private set; } = "";
    public string Tint { get; private set; } = "";
    public string Tone { get; private set; } = "";
    public bool IsUpdate { get; private set; }
    public bool HasModuleEdits => !Options.Order(StringComparer.Ordinal).SequenceEqual(initialOptions.Order(StringComparer.Ordinal));
    public bool HasToolEdits => !Tools.SequenceEqual(initialTools);
    public bool HasEdits => HasModuleEdits || HasToolEdits;
    public bool CanChooseTools => ToolChoices.Length > 0 && Selectable && Info.Conflict == null &&
        (Info.Version == null || Info.CanUninstall && Info.Selection == ReleaseSelection.Same);
    public bool CanEdit => !Info.Configured && !Info.Recovery && Info.Issue == null && Info.Selection != ReleaseSelection.Newer;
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
        var inventory = EnvironmentDetection.Inspect(Info.Root,cancellation:token);
        if (Info.Version == null && !Info.Configured && !Info.Recovery && Info.Issue == null)
        {
            var scan = ModuleDetection.Scan(Info.Root,token);
            Suggestions = scan.Evidence.Where(item => manager.Kit.Options.Contains(item.Module)).ToArray();
            Evidence = inventory with { Warnings = [..inventory.Warnings,..scan.Warnings] };
        }
        else
        {
            Suggestions = [];
            Evidence = inventory;
        }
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
        foreach (var model in Evidence.Models) lines.Add($"Configured model  —  {model.Name} · {model.Path}");
        lines.Add(Evidence.Models.Length == 0 ? "Model unknown. File markers cannot identify a live session." :
            "The live session’s model is unknown. Settings can be overridden.");
        var localModels = Evidence.Models.Select(model =>
            (Tool: model.Path.StartsWith(".codex/",StringComparison.Ordinal) ? CodingTools.Codex : CodingTools.ClaudeCode, model.Name));
        ConfiguredModelText = string.Join(" · ",localModels.Where(model => detectedTools.Contains(model.Tool))
            .Select(model => $"{Client(model.Tool)}: {model.Name}"));
        foreach (var evidence in Suggestions) lines.Add($"Suggested {evidence.Module} — {evidence.Signal} in {evidence.Path}");
        lines.Add($"Selected release  —  {manager.Kit.Version}");
        if (manager.Kit.Version != Bundle.BuiltIn.Version)
            lines.Add($"Included release  —  {Bundle.BuiltIn.Version}");
        EvidenceText = string.Join("\n",lines);
        initialOptions = Options = Suggestions.Length > 0 ? Suggestions.Select(s => s.Module).ToArray() : Info.Modules;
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
        Options = initialOptions;
        Tools = initialTools;
        Refresh();
    }

    // Refresh the pending module choice without writing to the project.
    public void SetOptions(string[] options)
    {
        if (!CanEdit) return;
        Options = options;
        Refresh();
    }

    public bool HasPendingModuleChange { get; private set; }

    private void Refresh()
    {
        IsUpdate = false;
        HasPendingModuleChange = false;
        Tone = "#92500C";
        Tint = "#FFF0D7";
        try
        {
            if (Info.Issue != null) throw new InvalidDataException(Info.Issue);
            if (Info.Recovery)
            {
                Status = "Interrupted";
                Message = "Review the interrupted operation before making other changes.";
            }
            else
            {
                ActiveModules = manager.Kit.ResolveModules(Options);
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
                    manager.CheckCompatibility(Info,Options);
                    bool fresh = Info.Version == null;
                    IsUpdate = Info.Selection == ReleaseSelection.Upgrade;
                    bool changed = !Options.Where(name => name != "core").Order(StringComparer.Ordinal).SequenceEqual(Info.InstalledRequests);
                    HasPendingModuleChange = !fresh && !IsUpdate && changed;
                    Status = fresh ? "Unmanaged" : IsUpdate ? "Update available" :
                        HasToolEdits ? "Tool change" : HasPendingModuleChange ? "Module change" : "Current";
                    Message = fresh ? "Review first installation to check for existing engineering skills and local conflicts." :
                        HasToolEdits ? "Review the changes to the installed coding tools." :
                        !IsUpdate && !changed ? "The installed files match the selected release and modules." :
                        "Review the proposed files and module choices before applying changes.";
                    Tone = fresh ? "#365773" : "#076C60";
                    Tint = fresh ? "#E9F0F7" : "#DDF3EB";
                }
            }
        }
        catch (Exception e) { Status = "Check project"; Message = e.Message; }
        PropertyChanged?.Invoke(this,new(null));
    }
}
