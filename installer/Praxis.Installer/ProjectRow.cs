using System.ComponentModel;
using System.IO;
using Praxis.Engine;

namespace Praxis.Installer;

internal sealed class ProjectRow : INotifyPropertyChanged
{
    readonly Manager manager;
    public ProjectInfo Info { get; }
    public string Name => Path.GetFileName(Root);
    public string Root => Info.Root;
    public string Installed => Info.Version ?? (Info.Issue != null && File.Exists(Path.Combine(Root, ".agents/framework.lock.json"))
        ? "Unknown" : "Not installed");
    public string[] Options { get; private set; }
    public string Status { get; private set; } = "";
    public string Message { get; private set; } = "";
    public string Tint { get; private set; } = "";
    public string Tone { get; private set; } = "";
    public Preview? Plan { get; private set; }
    public bool IsUpdate => Plan is { CanApply: true, Installed: not null } && Plan.Installed != Plan.Target;
    public bool CanEdit => !Info.Configured && !Info.Recovery && Info.Issue == null;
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
        Options = Info.Modules;
        Refresh();
    }

    public void SetOptions(string[] options)
    {
        if (!CanEdit) return;
        Options = options;
        Refresh();
    }

    private void Refresh()
    {
        Plan = null;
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
                Plan = manager.Plan(Root,Options);
                if (Plan.Blocked)
                {
                    var conflicts = Plan.Changes.Where(c => c.Kind == Change.Conflict).ToArray();
                    Status = "Conflict";
                    Message = $"{conflicts.Length} local or unowned file(s) need attention. {conflicts[0].Path}";
                }
                else
                {
                    var fresh = Plan.Installed == null;
                    Status = fresh ? (Plan.LegacyFileCount == 0 ? "Ready to install" : "Ready to adopt") : !Plan.CanApply ? "Current" :
                        Plan.Target == Plan.Installed ? "Module change" : "Update available";
                    Tone = fresh ? "#365773" : "#076C60";
                    Tint = fresh ? "#E9F0F7" : "#DDF3EB";
                    Message = Plan.CanApply
                        ? $"{Plan.Changes.Count(c => c.Kind != Change.Unchanged)} file changes for Praxis {Plan.Target}. Review before applying."
                        : "The installed files match the selected release and modules.";
                }
            }
        }
        catch (Exception e) { Status = "Check project"; Message = e.Message; }
        PropertyChanged?.Invoke(this,new(null));
    }
}
