using System.IO;
using System.Windows;
using Praxis.Engine;

namespace Praxis.Desktop;

// Coordinates workspace registrations and framework changes without writing to project files.
public partial class MainWindow
{
    internal string CurrentFrameworkVersion => manager.Kit.Version;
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
        if (version == CurrentFrameworkVersion) UpdateFrameworkLabel();
        return alias;
    }

    private void ManageFrameworksClick(object sender,RoutedEventArgs e) =>
        new FrameworkManagerWindow(this) { Owner = this }.ShowDialog();

    internal async Task<Bundle> OpenFrameworkAsync(KitRegistration? known,Window? owner = null,CancellationToken cancel = default)
    {
        if (known != null) return await Task.Run(known.Open);
        try
        {
            var kit = await Task.Run(readIncluded);
            cancel.ThrowIfCancellationRequested();
            var acceptance = new IncludedFrameworkAcceptance(Bundle.BuiltIn.Id,kit.Id);
            var prior = settings.AcceptedIncluded;
            if (acceptance == prior || (kit.IncludedBase == null && prior?.Release != acceptance.Release)) return kit;
            var use = confirmIncluded?.Invoke(kit) ?? MessageBox.Show(owner ?? this,
                $"The files in framework {kit.Version} have changed. Use the files now in this folder?\n\n{Path.GetDirectoryName(kit.Source)}",
                "Use changed framework files?",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No) == MessageBoxResult.Yes;
            if (!use) throw new InvalidDataException("Framework changes were declined. Open its folder to inspect the files or select another release.");
            SaveFrameworkChoices(settings with { AcceptedIncluded = acceptance });
            return kit;
        }
        catch (Exception error) when (error is not OperationCanceledException && (UsingIncludedFramework || manager.Kit.Source == null))
        {
            MarkProjectListStale();
            includedUnavailable = true;
            UpdateFrameworkLabel();
            throw;
        }
    }

    internal async Task SelectKitAsync(KitRegistration? known,Window? owner = null)
    {
        if (known != null) CheckRegistration(known);
        var kit = await OpenFrameworkAsync(known,owner);
        await LoadAsync(new Manager(kit),cancellable:false,beforePublish:() =>
        {
            if (settings.CurrentFrameworkId != known?.Digest)
                SaveFrameworkChoices(settings with { CurrentFrameworkId = known?.Digest });
            savedFrameworkIssue = null;
        });
    }

    internal async Task RemoveFrameworkAsync(KitRegistration known,Window? owner = null)
    {
        CheckRegistration(known);
        var removingCurrent = known.Version == CurrentFrameworkVersion;
        var clearingChoice = settings.CurrentFrameworkId == known.Digest;
        var next = removingCurrent ? new Manager(await OpenFrameworkAsync(null,owner)) : manager;
        var choices = settings with
        {
            Kits = settings.Kits.Where(kit => kit.Version != known.Version).ToArray(),
            CurrentFrameworkId = clearingChoice ? null : settings.CurrentFrameworkId
        };
        if (removingCurrent || clearingChoice)
            await LoadAsync(next,cancellable:false,beforePublish:() =>
            {
                SaveFrameworkChoices(choices);
                savedFrameworkIssue = null;
            });
        else
            SaveFrameworkChoices(choices);
    }

    private void CheckRegistration(KitRegistration known)
    {
        if (!LocalFrameworks.Any(kit => kit.Version == known.Version && kit.Manifest == known.Manifest && kit.Digest == known.Digest))
            throw new InvalidDataException($"Framework {known.Version} is no longer in the list.");
    }

    internal void AddFramework(KitRegistration registration,string? alias)
    {
        CheckFrameworkVersion(registration.Version);
        RegisterFramework(registration,alias);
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

    internal FrameworkDraftPicker CreateDraftPicker() => new(() => settings.FrameworkDrafts,ForgetDraft);

    private bool ForgetDraft(string folder)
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
        var location = Path.Combine(review.ReleaseFolder,"manifest.json");
        var existing = settings.Kits.SingleOrDefault(kit => kit.Version == review.Version);
        if (existing == null || existing.Digest != review.Identity ||
            !existing.Manifest.Equals(location,StringComparison.OrdinalIgnoreCase))
            CheckFrameworkVersion(review.Version);

        var bundle = await Task.Run(review.Save);
        var registration = KitRegistration.Verify(bundle,review.Identity);
        try { RegisterFramework(registration,alias); }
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

    private void RememberDraft(FrameworkDraft draft)
    {
        if (settings.FrameworkDrafts.Contains(draft.Folder,StringComparer.OrdinalIgnoreCase)) return;
        try { SaveFrameworkChoices(settings with { FrameworkDrafts = [..settings.FrameworkDrafts,draft.Folder] }); }
        catch (IOException error)
        {
            throw new IOException($"Draft available at {draft.Folder}. Reload workspace choices, then use Browse to reopen it.",error);
        }
    }

    private void CheckFrameworkPreferences()
    {
        if (PreferenceWarning.Visibility == Visibility.Visible)
            throw new IOException("Reload the workspace choices in Manager before changing the framework list.");
    }

    private void SaveFrameworkChoices(WorkspaceSettings next)
    {
        CheckFrameworkPreferences();
        try { store?.Save(next.Validate()); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            PreferenceIssue(error,false);
            throw new IOException($"Could not save workspace choices. Reload the workspace choices in Manager and try again. {error.Message}",error);
        }
        settings = next;
    }
}
