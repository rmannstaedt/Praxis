using System.IO;
using System.Text.Json;
using Praxis.Engine;

namespace Praxis.Desktop;

// A verified release and the preference change that must succeed before the scan is published.
internal sealed record FrameworkChange(Manager Manager,bool Rescan,Action Save);

// Owns framework registration and selection decisions over the current workspace snapshot.
internal sealed class FrameworkWorkspace(WorkspaceStore? store,Func<WorkspaceSettings> snapshot,
    Action<WorkspaceSettings> publish,Func<bool> reloadRequired,Action<Exception> onSaveFailure)
{
    private WorkspaceSettings settings => snapshot();
    internal string[] DraftFolders => settings.FrameworkDrafts;
    internal bool HasSavedSelection => settings.CurrentFrameworkId != null;

    internal KitRegistration[] LocalFrameworks => settings.Kits.Where(kit => kit.Version != Bundle.BuiltIn.Version).ToArray();
    internal bool HasConflictingFramework => settings.Kits.Any(kit =>
        kit.Version == Bundle.BuiltIn.Version && kit.Digest != Bundle.BuiltIn.Id);

    internal string? GetFrameworkAlias(string version) => version == Bundle.BuiltIn.Version
        ? settings.IncludedAlias is { } included && included.Version == version ? included.Alias : null
        : settings.Kits.FirstOrDefault(kit => kit.Version == version)?.Alias;

    internal string? SetFrameworkAlias(string version,string? alias)
    {
        alias = NormalizeAlias(alias);
        if (GetFrameworkAlias(version) == alias) return alias;
        if (version == Bundle.BuiltIn.Version)
            SaveFrameworkChoices(settings with { IncludedAlias = alias == null ? null : new(version,alias) });
        else
        {
            if (!settings.Kits.Any(kit => kit.Version == version))
                throw new InvalidDataException($"Framework {version} is no longer in the list.");
            var updated = settings.Kits.Select(kit => kit.Version == version ? kit with { Alias = alias } : kit).ToArray();
            SaveFrameworkChoices(settings with { Kits = updated });
        }
        return alias;
    }

    private void CheckRegistration(KitRegistration known)
    {
        if (!LocalFrameworks.Any(kit => kit.Version == known.Version && kit.Manifest == known.Manifest && kit.Digest == known.Digest))
            throw new InvalidDataException($"Framework {known.Version} is no longer in the list.");
    }

    internal async Task<KitRegistration> AddReleaseAsync(string manifest,string version,string? alias)
    {
        var registration = await Task.Run(() => KitRegistration.InspectLocal(manifest));
        if (registration.Version != version)
            throw new InvalidDataException("The selected release version changed. Choose the release again.");
        CheckFrameworkVersion(registration.Version);
        RegisterFramework(registration,alias);
        return registration;
    }

    internal async Task<FrameworkDraft> CreateFrameworkDraftAsync(Bundle source,string parent)
    {
        var draft = await Task.Run(() => FrameworkDraft.Create(source,parent));
        RememberDraft(draft);
        return draft;
    }

    internal string? EditedFrameworkLibrary(FrameworkDraft.ReleaseEdits source)
    {
        CheckFrameworkPreferences();
        if (store == null) return null;
        var parent = Path.GetDirectoryName(source.Folder)!;
        return Projects.IsProtectedReleasePath(parent) ? store.OpenFrameworkLibrary() : parent;
    }

    internal async Task<FrameworkDraft> CreateEditedFrameworkDraftAsync(FrameworkDraft.ReleaseEdits source,string parent)
    {
        CheckFrameworkPreferences();
        Func<string>? alternateLibrary = store != null &&
            parent.Equals(Path.GetDirectoryName(source.Folder),StringComparison.OrdinalIgnoreCase) ? store.OpenFrameworkLibrary : null;
        var draft = await Task.Run(() => source.CreateDraft(parent,alternateLibrary));
        RememberDraft(draft);
        return draft;
    }

    internal bool ForgetDraft(string folder)
    {
        try
        {
            SaveFrameworkChoices(settings with
            {
                FrameworkDrafts = settings.FrameworkDrafts.Where(path => !path.Equals(folder,StringComparison.OrdinalIgnoreCase)).ToArray()
            });
            return true;
        }
        catch (IOException) { return false; }
    }

    internal async Task<FrameworkDraft> OpenFrameworkDraftAsync(string folder)
    {
        var draft = await Task.Run(() => FrameworkDraft.Open(folder));
        RememberDraft(draft);
        return draft;
    }

    internal async Task SaveFrameworkVersionAsync(FrameworkDraft.FrameworkDraftReview review,string? alias)
    {
        CheckFrameworkPreferences();
        var before = settings;
        var location = Path.Combine(review.ReleaseFolder,"manifest.json");
        var existing = before.Kits.SingleOrDefault(kit => kit.Version == review.Version);
        if (existing == null || existing.Digest != review.Identity ||
            !existing.Manifest.Equals(location,StringComparison.OrdinalIgnoreCase))
            CheckFrameworkVersion(review.Version);

        var bundle = await Task.Run(review.Save);
        var registration = KitRegistration.Verify(bundle,review.Identity);
        try
        {
            CheckSnapshot(before);
            RegisterFramework(registration,alias);
        }
        catch (IOException error)
        {
            throw new IOException($"Framework {review.Version} was saved at {review.ReleaseFolder}. Reload workspace choices, then reopen the draft to retry adding it to the list.",error);
        }
    }

    private void RegisterFramework(KitRegistration registration,string? alias)
    {
        registration = registration with { Alias = NormalizeAlias(alias) };
        SaveFrameworkChoices(settings with { Kits = [..settings.Kits.Where(kit => kit.Version != registration.Version),registration] });
    }

    private static string? NormalizeAlias(string? alias) => string.IsNullOrWhiteSpace(alias) ? null : alias.Trim();

    private void CheckFrameworkVersion(string version)
    {
        if (version == Bundle.BuiltIn.Version || settings.Kits.Any(kit => kit.Version == version))
            throw new InvalidDataException($"Framework {version} is already in the list. Choose another version.");
    }

    internal void RememberDraft(FrameworkDraft draft)
    {
        if (settings.FrameworkDrafts.Contains(draft.Folder,StringComparer.OrdinalIgnoreCase)) return;
        try { SaveFrameworkChoices(settings with { FrameworkDrafts = [..settings.FrameworkDrafts,draft.Folder] }); }
        catch (IOException error)
        {
            throw new IOException($"Draft available at {draft.Folder}. Reload workspace choices, then use Browse to reopen it.",error);
        }
    }

    internal async Task<FrameworkChange> SelectAsync(KitRegistration? known,Func<KitRegistration?,Task<Bundle>> open)
    {
        if (known != null) CheckRegistration(known);
        var before = settings;
        var kit = await open(known);
        // Opening the bundled release can save its explicit content acceptance.
        if (known == null) before = settings;
        var next = before with { CurrentFrameworkId = known?.Digest };
        return new(new Manager(kit),true,() =>
        {
            CheckSnapshot(before);
            SaveFrameworkChoices(next);
        });
    }

    internal async Task<FrameworkChange> RemoveAsync(Manager current,KitRegistration known,Func<KitRegistration?,Task<Bundle>> open)
    {
        CheckRegistration(known);
        var removingCurrent = known.Version == current.Kit.Version;
        var manager = removingCurrent ? new Manager(await open(null)) : current;
        var before = settings;
        CheckRegistration(known);
        var clearingChoice = before.CurrentFrameworkId == known.Digest;
        var next = before with
        {
            Kits = before.Kits.Where(kit => kit.Version != known.Version).ToArray(),
            CurrentFrameworkId = clearingChoice ? null : before.CurrentFrameworkId
        };
        return new(manager,removingCurrent || clearingChoice,() =>
        {
            CheckSnapshot(before);
            SaveFrameworkChoices(next);
        });
    }

    internal async Task<(Manager Manager,string? Issue)> RestoreAsync(Manager current,Func<KitRegistration?,Task<Bundle>> open,
        CancellationToken cancel)
    {
        string? issue = null;
        if (settings.CurrentFrameworkId is { } selected)
        {
            var registered = LocalFrameworks.SingleOrDefault(kit => kit.Digest == selected);
            if (registered == null) issue = "The saved framework is no longer in the list.";
            else
            {
                if (registered.Digest == current.Kit.Id && registered.Manifest == current.Kit.Source) return (current,null);
                try
                {
                    var kit = await open(registered);
                    cancel.ThrowIfCancellationRequested();
                    return (new Manager(kit),null);
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or JsonException)
                {
                    issue = $"Framework {registered.Version} could not be restored. {error.Message}";
                }
            }
        }
        var included = await open(null);
        return (current.Kit.Installed && current.Kit.Id == included.Id ? current : new Manager(included),issue);
    }

    internal void AcceptIncluded(Bundle kit,Func<bool> confirm)
    {
        var before = settings;
        var acceptance = new IncludedFrameworkAcceptance(Bundle.BuiltIn.Id,kit.Id);
        var prior = before.AcceptedIncluded;
        if (acceptance == prior || (kit.IncludedBase == null && prior?.Release != acceptance.Release)) return;
        if (!confirm()) throw new InvalidDataException("Framework changes were declined. Open its folder to inspect the files or select another release.");
        CheckSnapshot(before);
        SaveFrameworkChoices(before with { AcceptedIncluded = acceptance });
    }

    private void CheckSnapshot(WorkspaceSettings expected)
    {
        if (!ReferenceEquals(expected,settings)) throw new IOException("Workspace choices changed. Review the framework selection again.");
    }

    private void CheckFrameworkPreferences()
    {
        if (reloadRequired()) throw new IOException("Reload the workspace choices in Manager before changing the framework list.");
    }

    private void SaveFrameworkChoices(WorkspaceSettings next)
    {
        CheckFrameworkPreferences();
        try { store?.Save(next.Validate()); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            onSaveFailure(error);
            throw new IOException($"Could not save workspace choices. Reload the workspace choices in Manager and try again. {error.Message}",error);
        }
        publish(next);
    }
}
