using System.ComponentModel;
using System.IO;
using Praxis.Engine;

namespace Praxis.Installer;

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
    internal static string Client(string? id) => id switch
    {
        "codex" => "Codex", "claude-code" => "Claude Code", _ => "Unknown"
    };
    public string Destination => Info.Integration == "codex" ? "claude-code" : "codex";
    public string Managed => Info.Integration == "claude-code" ? "Claude Code  ·  Anthropic" : Info.Integration == "codex" ? "Codex  ·  OpenAI" :
        Info.Issue != null || Info.Recovery ? "Managed integration unknown" : "No active Praxis integration";
    public string EvidenceText { get; }
    public string[] Options { get; private set; }
    public string[] ActiveModules { get; private set; } = [];
    public string Status { get; private set; } = "";
    public string Message { get; private set; } = "";
    public string Tint { get; private set; } = "";
    public string Tone { get; private set; } = "";
    public bool IsUpdate { get; private set; }
    public bool HasModuleEdits => !Options.Order(StringComparer.Ordinal).SequenceEqual(Info.Modules.Order(StringComparer.Ordinal));
    public bool CanEdit => !Info.Configured && !Info.Recovery && Info.Issue == null && Info.Selection != ReleaseSelection.Newer;
    public bool Selectable => !Info.Recovery && Info.Issue == null && Info.CheckoutToken != null;
    bool check;
    public bool Checked
    {
        get => check;
        set { check = value; PropertyChanged?.Invoke(this,new(nameof(Checked))); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ProjectRow(Manager manager, string folder)
    {
        this.manager = manager;
        Info = manager.Inspect(folder);
        Evidence = EnvironmentDetection.Inspect(Info.Root);
        var detected = Evidence.Environments.Select(m => m.Integration).ToList();
        if (Info.Integration != null && !detected.Contains(Client(Info.Integration)))
            detected.Insert(0,Client(Info.Integration));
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
        lines.Add($"Selected release  —  {manager.Kit.Version}");
        if (manager.Kit.Version != Bundle.BuiltIn.Version)
            lines.Add($"Included release  —  {Bundle.BuiltIn.Version}");
        EvidenceText = string.Join("\n",lines);
        Options = Info.Modules;
        Refresh();
    }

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
                        HasPendingModuleChange ? "Module change" : "Current";
                    Message = fresh ? "Review first installation to check for existing engineering skills and local conflicts." :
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
