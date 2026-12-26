using System.IO;
using Microsoft.Win32;
using Praxis.Engine;

namespace Praxis.Desktop;

// Coordinates draft creation, editing and release selection independently of project installation.
public partial class MainWindow
{
    private async Task CreateDraftClickAsync()
    {
        var parent = FrameworkDraft.SiblingParent(manager.Kit);
        if (parent == null)
        {
            var dialog = new OpenFolderDialog { Title = "Choose a writable framework library for the draft" };
            if (dialog.ShowDialog(this) != true) return;
            parent = dialog.FolderName;
        }
        var draft = await CreateFrameworkDraftAsync(parent);
        if (draft != null) await EditDraftAsync(draft);
    }

    internal async Task<FrameworkDraft?> CreateFrameworkDraftAsync(string parent)
    {
        FrameworkDraft? draft = null;
        await RunAsync("Creating a framework draft…",async () =>
        {
            draft = await Task.Run(() => FrameworkDraft.Create(manager.Kit,parent));
            RememberDraft(draft);
        });
        return draft;
    }

    private Task ChooseDraftAsync()
    {
        var picker = CreateDraftPicker();
        picker.Owner = this;
        return picker.ShowDialog() == true && picker.SelectedPath is { } folder ? ResumeDraftAsync(folder) : Task.CompletedTask;
    }

    internal FrameworkDraftPicker CreateDraftPicker() => new(() => settings.FrameworkDrafts,ForgetDraft);

    private bool ForgetDraft(string folder) => SaveFrameworkChoices(settings with
    {
        FrameworkDrafts = settings.FrameworkDrafts.Where(path => !path.Equals(folder,StringComparison.OrdinalIgnoreCase)).ToArray()
    },"Could not remove the saved draft entry. Reload workspace choices and try again.");

    private async Task ResumeDraftAsync(string folder)
    {
        FrameworkDraft? draft = null;
        await RunAsync("Opening framework draft…",async () =>
        {
            draft = await Task.Run(() => FrameworkDraft.Open(folder));
            RememberDraft(draft);
        });
        if (draft != null) await EditDraftAsync(draft);
    }

    private async Task EditDraftAsync(FrameworkDraft draft)
    {
        var window = new FrameworkDraftWindow(draft) { Owner = this };
        if (window.ShowDialog() == true && window.Reviewed is { } reviewed) await SaveFrameworkVersionAsync(reviewed);
    }

    internal Task SaveFrameworkVersionAsync(FrameworkDraft.FrameworkDraftReview review) =>
        RunAsync("Saving a new framework version…",async () =>
        {
            if (PreferenceWarning.Visibility == System.Windows.Visibility.Visible)
                throw new IOException("Reload workspace choices before saving a version. The draft is available to reopen.");
            var location = Path.Combine(review.ReleaseFolder,"manifest.json");
            if (review.Version == Bundle.BuiltIn.Version || settings.Kits.Any(kit => kit.Version == review.Version &&
                (kit.Digest != review.Identity || !kit.Manifest.Equals(location,StringComparison.OrdinalIgnoreCase))))
                throw new InvalidDataException($"Framework {review.Version} is already in use. Choose another version.");

            var bundle = await Task.Run(review.Save);
            var registration = KitRegistration.Verify(bundle,review.Identity);
            var next = settings with { Kits = [..settings.Kits.Where(kit => kit.Version != bundle.Version),registration] };
            if (SaveFrameworkChoices(next,$"Framework {bundle.Version} was saved at {review.ReleaseFolder}. Reload workspace choices, then reopen the draft to retry registration."))
            {
                Notice.Text = $"Framework {bundle.Version} is ready under Choose bundle.";
                Notice.ToolTip = review.ReleaseFolder;
            }
        });

    private void RememberDraft(FrameworkDraft draft)
    {
        if (!settings.FrameworkDrafts.Contains(draft.Folder,StringComparer.OrdinalIgnoreCase) &&
            !SaveFrameworkChoices(settings with { FrameworkDrafts = [..settings.FrameworkDrafts,draft.Folder] },
                $"Draft available at {draft.Folder}. Use Resume draft and Browse to reopen it.")) return;
        Notice.Text = $"Framework draft from {draft.BaseVersion} is available.";
        Notice.ToolTip = draft.Folder;
    }

    private bool SaveFrameworkChoices(WorkspaceSettings next,string recovery)
    {
        try
        {
            if (PreferenceWarning.Visibility == System.Windows.Visibility.Visible)
                throw new IOException("Reload the workspace choices first.");
            store?.Save(next.Validate());
            settings = next;
            return true;
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            PreferenceIssue(error,false);
            Notice.Text = recovery;
            Notice.ToolTip = error.Message;
            return false;
        }
    }
}
