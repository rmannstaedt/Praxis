using System.Collections.Immutable;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Identifies the action being authorised so review and execution agree.
public enum Operation { Install, Update, Rollback, Recover, Downgrade, Uninstall, Move }
// Describes the effect on one path so conflicts and preserved files remain visible.
public enum Change { Add, Update, Unchanged, Retire, Conflict, Preserve, InvalidPackage, Archive, Restore }

// Carries before and after identities to support review of individual files.
public record FileChange(string Path, Change Kind, string? Before, string? After);
// Relates installed and chosen versions to distinguish upgrades from downgrades.
public enum ReleaseSelection { Missing, Same, Upgrade, Newer }
// Captures observed installation state so the UI can offer applicable operations.
public record ProjectInfo(string Root, string? Version, string[] Modules, bool Configured,
    string? UndoVersion, bool Recovery, string? Issue, string? ProfileHash = null, string? UndoIssue = null,
    string? CheckoutToken = null)
{
    public bool CanUninstall { get; init; }
    public bool HasOriginalInstallationHistory { get; init; }
    public string? HistoryWarning { get; init; }
    internal GuidanceReview? PendingGuidance { get; init; }
    public bool CanPreviewRollback { get; init; }
    public string[] InstalledTools { get; init; } = [];
    public string[] UndoTools { get; init; } = [];
    public string? Integration => InstalledTools.Length == 1 ? InstalledTools[0] : null;
    public string? LockHash { get; init; }
    public string? Conflict { get; init; }
    public IReadOnlyList<string> LocalEdits { get; init; } = [];
    public string? BackupFolder { get; init; }
    public string[] RouteWarnings { get; init; } = [];
    public ReleaseSelection Selection { get; init; }
    public string[] InstalledSkills { get; init; } = [];
    public bool UsesSkillSelection { get; init; }
}

// Records file images for recovery. Legacy access fields retain journal checksums and support setup repair.
internal record Image(string Path, byte[]? Before, byte[]? After,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? BeforeAccess = null,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? RestoreAccess = null,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] byte[]? PinnedBefore = null,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? InPlaceFileKey = null,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool LocalBefore = false,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool LocalAfter = false);

// Gives the conflict dialog independent copies of the observed and proposed contents.
public sealed record FileConflict(byte[]? Local,byte[]? Proposed,bool CanReplace);

// Identifies the transaction that determines applicable recovery rules.
[JsonConverter(typeof(JsonStringEnumConverter<JournalKind>))]
internal enum JournalKind { Adoption, Upgrade, Modules, Downgrade, Move, Rollback, Uninstall }
// Binds recovery images to the physical checkout that authorised the operation. Revision is legacy data.
internal record Journal(int SchemaVersion, string Project, string CheckoutId, string? Revision, string Id, JournalKind Kind,
    string? PreviousId, Image[] Images, string[]? LegacyPaths)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? ReturningConflicts { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool PreservesGuidance { get; init; }
    internal Image? Backup => Images.FirstOrDefault(image => GuidanceBackup.IsBackup(image.Path));
}
// Keeps a checksum with the journal to detect damaged recovery data.
internal record Envelope(string Checksum, Journal Transaction);

// Freezes proposed changes and evidence so execution can detect stale approval.
public sealed class Preview
{
    private readonly string? sourceId;
    private Preview? original;
    private ImmutableDictionary<string,string> backups = ImmutableDictionary<string,string>.Empty;
    public string Project { get; }
    public string? Installed { get; }
    public IReadOnlyList<string> SourceTools { get; }
    public IReadOnlyList<string> TargetTools { get; }
    public IReadOnlyList<string> TargetSkills { get; }
    public string? SourceIntegration => SourceTools.Count == 1 ? SourceTools[0] : null;
    public string? TargetIntegration => TargetTools.Count == 1 ? TargetTools[0] : null;
    public bool SwitchesIntegration => SourceTools.Count > 0 && TargetTools.Count > 0 && !SourceTools.SequenceEqual(TargetTools);
    internal string? GuidanceHash { get; }
    internal ProjectRoutingChange? ProjectRouting { get; }
    internal Image? GuidanceImage => Images.SingleOrDefault(image => image.Path == LegacySkills.GuidancePath);
    internal string? RouteProof { get; }
    public string? Target { get; }
    public ImmutableArray<string> Modules { get; }
    public Operation Operation { get; }
    /// <summary>Indicates that this operation must be reviewed and applied to one project at a time.</summary>
    public bool RequiresIndividualReview => Operation is not (Operation.Install or Operation.Update or Operation.Rollback);
    internal string? BackupPath => Images.FirstOrDefault(i => GuidanceBackup.IsBackup(i.Path) && i.After != null)?.Path;
    internal bool ReplacesGuidance => Operation == Operation.Install && BackupPath != null;
    internal bool ReplacesLocalWorkflows => Operation == Operation.Install && (LegacyFileCount > 0 || ReplacesGuidance);
    internal bool SupportsAssessment => ReplacesLocalWorkflows || Operation == Operation.Uninstall ||
        Operation == Operation.Update && Changes.Any(change => change.Kind != Change.Unchanged);
    internal AdoptionEvidence? Assessment { get; private set; }

    internal Preview WithAssessment(AdoptionEvidence evidence)
    {
        evidence.Verify(this);
        var reviewed = (Preview)MemberwiseClone();
        reviewed.Assessment = evidence;
        return reviewed;
    }
    public ImmutableArray<FileChange> Changes { get; private set; }
    public ImmutableArray<FileChange> LocalEdits { get; }
    internal bool? BackupLocalEdits { get; private set; }

    /// <summary>Includes reviewed changes to receipt-owned files. Other conflicts still require reconciliation.</summary>
    public Preview ReviewLocalEdits(bool backUp = true)
    {
        if (LocalEdits.IsEmpty) return this;
        var reviewed = (Preview)MemberwiseClone();
        reviewed.BackupLocalEdits = backUp;
        reviewed.Changes = Changes.Select(change => LocalEdits.FirstOrDefault(edit => edit.Path == change.Path) ?? change)
            .ToImmutableArray();
        return reviewed;
    }
    public string Id { get; }
    public string? Issue { get; }
    public string? HistoryWarning { get; }
    public IReadOnlyList<string> RouteWarnings { get; }
    internal bool PreservesGuidance { get; }
    public int LegacyFileCount => LegacyPaths?.Length ?? 0;
    public bool Blocked => Issue != null || Changes.Any(c => c.Kind == Change.Conflict);
    public bool CanApply => !Blocked && (Operation == Operation.Recover || Changes.Any(c => c.Kind != Change.Unchanged));
    internal Image[] Images { get; }
    internal string[] Requested { get; }
    public IReadOnlyList<string> RequestedModules => Array.AsReadOnly(Requested);
    internal Checkout Checkout { get; }
    public string? ProfileHash { get; }
    public bool Configured => ProfileHash != null;
    public string CheckoutToken => Checkout.Token;
    public string HistoryLocation => Operation == Operation.Recover ? Checkout.History : Checkout.Destination;
    public string? InstalledHash => Digest(Images[^1].Before);
    public bool RestoresOriginalInstallation { get; }

    /// <summary>Returns the contents captured by this review for a conflicting path.</summary>
    public FileConflict InspectConflict(string path)
    {
        Require(Changes.Any(change => change.Path == path && change.Kind == Change.Conflict) ||
            LocalEdits.Any(edit => edit.Path == path),"Select a conflicting file.");
        var image = Images.Single(item => item.Path == path);
        return new(image.Before?.ToArray(),image.After?.ToArray(),
            BackupLocalEdits == null && Operation == Operation.Update && image.PinnedBefore != null && image.Before != null &&
            image.After != null && Issue == null);
    }

    /// <summary>Approves one reviewed replacement after verifying a separate copy of the user's bytes.</summary>
    public Preview WithConflictBackup(string path,string backupFile)
    {
        Require(InspectConflict(path).CanReplace,"This conflict needs manual reconciliation.");
        return (original ?? this).ResolveBackups(backups.SetItem(path,Path.GetFullPath(backupFile)));
    }

    /// <summary>Saves a separate copy of the exact local bytes shown in the conflict review.</summary>
    public void SaveConflictCopy(string path,string destination)
    {
        var local = InspectConflict(path).Local ?? throw new InvalidDataException("There is no local file to copy.");
        Create(ConflictCopyPath(destination),local);
    }

    private string ConflictCopyPath(string file)
    {
        var full = Path.GetFullPath(file);
        var folder = Root(Path.GetDirectoryName(full)!);
        Require(!Within(folder,Checkout.History) && !Within(folder,Checkout.Destination),
            "Choose a location outside the project's private history.");
        if (Within(folder,Project))
        {
            var relative = Path.GetRelativePath(Project,full).Replace('\\','/');
            Require(!Images.Any(image => image.Path.Equals(relative,StringComparison.OrdinalIgnoreCase)),
                "Choose a separate filename outside the paths being reviewed.");
        }
        return Resolve(folder,Path.GetFileName(full));

        static bool Within(string path,string root) => path.Equals(root,StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith(root + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
    }

    internal Preview RecheckBackups(Preview approved)
    {
        if (approved.original == null) return this;
        Require(Id == approved.original.Id,"The preview is stale. Review the project again.");
        return ResolveBackups(approved.backups);
    }

    private Preview ResolveBackups(ImmutableDictionary<string,string> saved)
    {
        var conflicts = Changes.Where(change => change.Kind == Change.Conflict).Select(change => change.Path).ToHashSet(StringComparer.Ordinal);
        foreach (var (path,backup) in saved)
        {
            var file = InspectConflict(path);
            var copy = ConflictCopyPath(backup);
            Require(Digest(Read(Path.GetDirectoryName(copy)!,Path.GetFileName(copy))) == Digest(file.Local),
                $"The saved copy is missing or differs from the reviewed local file. Check {backup}.");
            conflicts.Remove(path);
        }
        return new Preview(Project,Checkout,Operation,Installed,Target,Requested,[..Modules],Images,
            conflicts,ProfileHash,sourceId,Issue,LegacyPaths,RouteProof,guidanceHash:GuidanceHash,
            projectRouting:ProjectRouting,routeWarnings:RouteWarnings,historyWarning:HistoryWarning,preservesGuidance:PreservesGuidance)
        {
            original = this,
            backups = saved
        };
    }
    internal string[]? LegacyPaths { get; }

    internal Preview(string project, Checkout checkout, Operation operation, string? installed, string? target, string[] requested,
        string[] modules, Image[] images, HashSet<string> conflicts, string? profileHash, string? sourceId,
        string? issue = null, string[]? legacyPaths = null, string? routeProof = null, Pin? interrupted = null,
        string? guidanceHash = null,ProjectRoutingChange? projectRouting = null,IEnumerable<string>? routeWarnings = null,
        bool restoresOriginalInstallation = false,string? historyWarning = null,bool preservesGuidance = false)
    {
        Project = project;
        this.sourceId = sourceId;
        Checkout = checkout;
        Operation = operation;
        Installed = installed;
        Target = target;
        Requested = requested;
        Modules = modules.ToImmutableArray();
        Images = images;
        ProfileHash = profileHash;
        Issue = issue;
        HistoryWarning = historyWarning;
        LegacyPaths = legacyPaths;
        RouteProof = routeProof;
        RouteWarnings = Array.AsReadOnly(routeWarnings?.Distinct().ToArray() ?? []);
        GuidanceHash = guidanceHash;
        PreservesGuidance = preservesGuidance;
        ProjectRouting = projectRouting;
        RestoresOriginalInstallation = restoresOriginalInstallation;
        LocalEdits = images.Where(i => i.LocalBefore && conflicts.Contains(i.Path) && Digest(i.Before) != Digest(i.After))
            .Select(i => new FileChange(i.Path,i.After == null ? Change.Retire : i.Before == null ? Change.Add : Change.Update,
                Digest(i.Before),Digest(i.After))).ToImmutableArray();
        SourceTools = Array.AsReadOnly((interrupted ?? Pin.Read(images[^1].Before))?.ToolIds ?? []);
        var targetPin = Pin.Read(images[^1].After);
        TargetTools = Array.AsReadOnly(targetPin?.ToolIds ?? []);
        TargetSkills = Array.AsReadOnly(targetPin?.Package.SkillNames() ?? []);
        Changes = images.Select(i => new FileChange(i.Path,
            conflicts.Contains(i.Path) ? Change.Conflict :
            Digest(i.Before) == Digest(i.After) ? Change.Unchanged :
            legacyPaths?.Contains(i.Path,StringComparer.Ordinal) == true && operation == Operation.Install ? Change.Archive :
            legacyPaths?.Contains(i.Path,StringComparer.Ordinal) == true && target == null ? Change.Restore :
            i.After == null ? Change.Retire : i.Before == null ? Change.Add : Change.Update,
            Digest(i.Before), Digest(i.After))).ToImmutableArray();
        // Keep the identity of earlier previews that carried no access metadata.
        var restoreAccess = Array.Empty<object>();
        var previewSource = preservesGuidance ? sourceId + "/preserved-guidance" : sourceId;
        Id = Hash(Encode(new { project, checkout, operation, installed, target, requested, modules, Changes, profileHash, sourceId = previewSource,
            issue, legacyPaths, routeProof, guidanceHash, SourceTools, TargetTools, restoreAccess }));
    }
}

// Builds read-only previews so users can inspect project effects before committing to writes.
public sealed partial class Manager(Bundle kit)
{
    public Bundle Kit { get; } = kit;

    // Drop an old optional selection only if the new kit explicitly retired it.
    // A project-owned declaration is never rewritten or silently relaxed.
    private string[] Defaults(Pin? pin) => pin?.Requested.Where(m =>
        !Kit.Data.Retired.Any(path => Bundle.Owners[path].Module == m)).ToArray() ?? [];

    internal static Change Decide(bool reserved, string? pinned, string? current, string? incoming)
    {
        if (reserved && (incoming != null || pinned != null)) return Change.InvalidPackage;
        if (pinned == null) return incoming == null ? Change.Preserve : current == null ? Change.Add : Change.Conflict;
        if (pinned != current) return Change.Conflict;
        if (incoming == null) return Change.Retire;
        return pinned == incoming ? Change.Unchanged : Change.Update;
    }

    internal static Profile? ReadProfile(byte[]? bytes)
    {
        if (bytes == null) return null;
        var p = Decode<Profile>(bytes);
        Require(p.SchemaVersion == 1 && p.InteractiveTests is "explicit" or "disabled" &&
            p.IndependentReview is "requiredForImplementation" or "requiredForAll" &&
            Regex.IsMatch(p.VerificationGuide, @"\Adocs/[A-Za-z0-9_-]+\.md\z") &&
            p.Modules.Distinct().Count() == p.Modules.Length, "Incompatible .agents/framework.json.");
        return p;
    }

    static string? ProfileIdentity(string root, byte[]? bytes, Profile? profile,bool allowMissingGuide = false,
        CancellationToken cancellation = default)
    {
        if (profile == null) return null;
        var guide = ReadCancellable(root,profile.VerificationGuide,cancellation);
        Require(allowMissingGuide || guide != null,$"Missing verification guide {profile.VerificationGuide}.");
        return Hash(Encode(new { declaration = Digest(bytes), guide = Digest(guide) }));
    }

    // A deliberate reset can restore the original files while keeping local history.
    // Residual framework metadata or still-installed bytes are a different case.
    private static string? MissingLockIssue(string root,Journal? latest,CancellationToken cancellation = default,
        ICollection<string>? warnings = null)
    {
        const string message = "Praxis files remain without an installation lock. Reconcile this checkout before adoption.";
        if (IntegrationRoutes.OrphanedClaudeEntry(root,cancellation,warnings) is { } path)
            return $"{message} Check {path}.";
        if (ReadCancellable(root,".agents/framework/catalog.json",cancellation) != null ||
            ReadCancellable(root,KitInventory.LegacyRoot + "start.md",cancellation) != null ||
            ReadCancellable(root,KitInventory.TopicRoot + "start.md",cancellation) != null)
            return message;
        if (latest?.Images[^1].After != null && latest.Images.Any(i =>
            i.After != null && i.Path != LockPath && Digest(i.Before) != Digest(i.After) &&
            Digest(ReadCancellable(root,i.Path,cancellation)) == Digest(i.After))) return message;
        return null;
    }

    public ProjectInfo Inspect(string folder) => InspectForScan(folder,CancellationToken.None);

    // For a valid root, report unreadable project metadata and conflicts without changing project files.
    public ProjectInfo InspectForScan(string folder,CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var root = Root(folder);
        Pin? pin = null;
        Profile? profile = null;
        bool pending = false;
        try
        {
            var checkout = Checkout.Inspect(root,cancellation);
            pending = ReadJournal(root,"pending.json",observed:checkout,cancellation:cancellation) != null;
            var lockBytes = ReadCancellable(root,LockPath,cancellation);
            pin = Pin.Read(lockBytes);
            if (pending) return new(root, pin?.FrameworkVersion, [], false, null, true, null,
                CheckoutToken:checkout.Token) { LockHash = Digest(lockBytes) };
            var declaration = ReadCancellable(root,ProfilePath,cancellation);
            profile = ReadProfile(declaration);
            var profileHash = ProfileIdentity(root,declaration,profile,cancellation:cancellation);
            var history = ReadInstalledHistory(root,lockBytes,observed:checkout,cancellation:cancellation);
            var previous = history.Undo;
            var adoption = history.Adoption;
            string? undo = null;
            var prior = previous == null ? null : Pin.Read(previous.Images[^1].Before);
            string? warning = null;
            if (previous != null)
            {
                var mismatch = previous.Images.FirstOrDefault(image =>
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (image.Path == LegacySkills.GuidancePath || GuidanceBackup.IsBackup(image.Path)) return false;
                    if (WithinNestedProject(root,image.Path)) return true;
                    if (pin!.Files.ContainsKey(image.Path)) return false;
                    return Digest(ReadCancellable(root,image.Path,cancellation)) != Digest(image.After);
                });
                if (mismatch != null)
                    warning = $"Rollback unavailable. Check the exact file bytes and location of {mismatch.Path}.";
                else undo = prior?.FrameworkVersion ?? "Not installed";
            }
            var selected = profile?.Modules ?? Defaults(pin);
            var info = new ProjectInfo(root,pin?.FrameworkVersion,selected,profile != null,undo,false,null,
                profileHash,warning,checkout.Token) { CanPreviewRollback = previous != null, HistoryWarning = history.Gap?.Warning,
                BackupFolder = LocalCopies.Existing(checkout) };
            if (pin == null)
            {
                var warnings = new List<string>();
                return info with { Issue = MissingLockIssue(root,history.Latest,cancellation,warnings), RouteWarnings = warnings.ToArray() };
            }
            string? conflict = null;
            var routeWarnings = new List<string>();
            var selection = SelectionFor(pin);
            if (selection == ReleaseSelection.Same && pin.ManifestId != Kit.Id) conflict = "Same version with a different manifest.";
            var preservesGuidance = adoption?.LegacyPaths != null &&
                !ValidRouting(adoption,pin,ReadCancellable(root,LegacySkills.GuidancePath,cancellation));
            if (conflict == null)
            {
                try
                {
                    var existingRoute = adoption == null && LegacySkills.PlanProjectRouting(
                        ReadCancellable(root,LegacySkills.GuidancePath,cancellation),pin) != null;
                    IntegrationRoutes.Inspect(root,pin.Files.Keys.Select(p => new Image(p,null,null)),
                        !preservesGuidance && (adoption?.LegacyPaths != null || existingRoute),inventory:pin,
                        cancellation:cancellation,warnings:routeWarnings,preservesGuidance:preservesGuidance);
                }
                catch (InvalidDataException e) { conflict = e.Message; }
            }
            var available = pin.ManifestId == Kit.Id ? AdapterLayout.ForInstalled(Kit,pin.Package,pin.ToolIds).Contents : null;
            List<string> edits = [];
            foreach (var file in pin.Files)
            {
                cancellation.ThrowIfCancellationRequested();
                if (conflict != null) break;
                if (WithinNestedProject(root,file.Key) ||
                    (available != null && (!available.TryGetValue(file.Key,out var bytes) || Hash(bytes) != file.Value)))
                    conflict = $"The installed file differs from its pin or location. Check {file.Key}.";
                else if (Digest(ReadCancellable(root,file.Key,cancellation)) != file.Value) edits.Add(file.Key);
            }
            cancellation.ThrowIfCancellationRequested();
            return info with
            {
                CanUninstall = true,
                HasOriginalInstallationHistory = adoption?.Kind == JournalKind.Adoption,
                PendingGuidance = GuidanceBackup.Pending(adoption,checkout),
                InstalledTools = pin.ToolIds, UndoTools = prior?.ToolIds ?? [], LockHash = Hash(lockBytes!),
                Conflict = conflict,
                LocalEdits = edits.AsReadOnly(),
                RouteWarnings = routeWarnings.ToArray(),
                InstalledSkills = pin.Package.SkillNames(), UsesSkillSelection = pin.Package.SelectedSkills != null,
                Selection = selection
            };
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            return new(root, pin?.FrameworkVersion, [], profile != null, null, pending, error.Message);
        }
    }

    private ReleaseSelection SelectionFor(Pin pin) => Bundle.CompareVersions(Kit.Version,pin.FrameworkVersion) switch
    {
        > 0 => ReleaseSelection.Upgrade,
        < 0 => ReleaseSelection.Newer,
        _ when pin.ManifestId != Kit.Id && Kit.CanRevise(pin) => ReleaseSelection.Upgrade,
        _ => ReleaseSelection.Same
    };

    private const string RoutingIssue = "AGENTS.md changed after preview. Review the project again.";

    static bool ValidRouting(Journal? adoption,Pin pin,byte[]? active)
    {
        if (adoption?.LegacyPaths == null) return true;
        var original = adoption.Images.Single(i => i.Path == LegacySkills.GuidancePath);
        if (adoption.Backup != null) return LegacySkills.HasExactRouting(active,pin);
        var owned = original with { After = LegacySkills.WithRouting(original.Before,pin) };
        return LegacySkills.TryRestoreGuidance(owned,active,out _);
    }

    // Recheck the kit before computing the file decisions. Approval must refer to this exact preview.
    /// <summary>Prepares a project change without applying it. Check the returned conflicts before approval.</summary>
    public Preview Plan(string folder, IEnumerable<string>? options = null, IEnumerable<string>? tools = null)
    {
        Kit.Recheck();
        return Plan(folder,options,null,requestedTools:tools);
    }

    /// <summary>Previews the selected skills and all standards supplied by this release.</summary>
    public Preview PlanSkills(string folder,IEnumerable<string> skills,IEnumerable<string> tools) =>
        PlanSkills(folder,skills,tools,false);

    /// <summary>Optionally back up and replace the root AGENTS.md during first installation.</summary>
    public Preview PlanSkills(string folder,IEnumerable<string> skills,IEnumerable<string> tools,bool replaceGuidance)
        => PlanSkills(folder,skills,tools,replaceGuidance,null);

    // Reuse only the proposed project and adoption IDs when resuming an assessment.
    // The package, destination files and checkout evidence are always planned afresh.
    internal Preview PlanSkills(string folder,IEnumerable<string> skills,IEnumerable<string> tools,bool replaceGuidance,InstallationIdentity? proposal)
    {
        Kit.Recheck();
        return Plan(folder,null,proposal,requestedTools:tools,requestedSkills:skills,replaceGuidance:replaceGuidance);
    }

    /// <summary>Checks that the selected skills and standards can be read by the chosen tools.</summary>
    public void CheckSkillCompatibility(string[] skills,string[] tools)
        => _ = AdapterLayout.ForSkills(Kit,skills,tools);

    /// <summary>Previews an older release with the installed skills available in that release.</summary>
    public Preview DowngradeSkills(string folder)
    {
        Kit.Recheck();
        return Plan(folder,null,null,true,keepAvailableSkills:true);
    }

    // Preview an explicit older release separately from undoing the last local transaction.
    public Preview Downgrade(string folder)
    {
        Kit.Recheck();
        return Plan(folder,null,null,true);
    }

    // Replace the entire client selection with one destination. Use ChangeTools to keep multiple clients.
    public Preview Move(string folder,string destination) => ChangeTools(folder,[destination]);

    // Prepare a routing change separately so installed module choices remain intact.
    public Preview ChangeTools(string folder,IEnumerable<string> tools)
    {
        Kit.Recheck();
        return Plan(folder,null,null,requestedTools:tools,requireMove:true);
    }

    private static (string Root,Checkout Checkout) OpenForChange(string folder)
    {
        var root = Root(folder);
        Require(!Projects.IsProtectedReleasePath(root),Projects.ProtectedRelease);
        var checkout = Checkout.Inspect(root);
        Require(LoadJournal(root,true) == null, "Recover the interrupted change first.");
        return (root,checkout);
    }

    private void CheckReleaseSelection(Pin? pinned,bool moving,bool downgrade)
    {
        Require(!moving || pinned != null,"Changing coding tools requires an installed project.");
        Require(!downgrade || pinned != null,"A downgrade requires an installed version.");
        if (pinned != null)
        {
            int order = Bundle.CompareVersions(Kit.Version,pinned.FrameworkVersion);
            Require(downgrade ? order < 0 : order >= 0, downgrade ? "Select an older release." :
                moving ? "Choose the installed release or a newer release before changing coding tools." :
                "A newer version is installed. Use the individual downgrade preview.");
            Require(Kit.Version != pinned.FrameworkVersion || pinned.ManifestId == Kit.Id || (!moving && Kit.CanRevise(pinned)),
                "Same version with a different manifest.");
            if (pinned.ManifestId == Kit.Id)
                Require(Encode(pinned.Package).SequenceEqual(Encode(AdapterLayout.ForInstalled(Kit,pinned.Package,pinned.ToolIds).Package)),
                    "Lock differs from this release.");
        }
    }

    private (List<Image> Images,HashSet<string> Conflicts) PlanPackageFiles(string root,Pin? pinned,
        LegacySkills legacy, AdapterLayout layout, bool moving, Journal? previous,bool selectionOnly)
    {
        var incoming = layout.Package.Files;
        var old = pinned?.Files ?? new(StringComparer.Ordinal);
        AdapterLayout? installed = null;
        List<Image> images = [];
        HashSet<string> conflicts = [];
        var paths = old.Keys.Union(incoming.Keys).Union(legacy.Files.Keys).ToArray();
        Require(paths.Distinct(StringComparer.OrdinalIgnoreCase).Count() == paths.Length,
            "The same path has different casing in the project and the bundle. Reconcile those names before adoption.");
        foreach (var path in paths.OrderBy(p => !legacy.Files.ContainsKey(p) || incoming.ContainsKey(p))
                                  .ThenBy(p => p,StringComparer.Ordinal))
        {
            Require(!WithinNestedProject(root,path),$"The managed destination belongs to a nested Git project. {path}");
            bool adopted = legacy.Files.TryGetValue(path,out var original);
            var current = adopted ? original : Read(root,path);
            var hash = incoming.GetValueOrDefault(path);
            var prior = old.GetValueOrDefault(path);
            var action = adopted ? Change.Archive : Decide(false,prior,Digest(current),hash);
            // A complete versioned inventory declares what that release owns. Older
            // fixed-layout releases require their original explicit retirement rule.
            if (!moving && action == Change.Retire && Kit.Data.SchemaVersion == 1 && pinned?.Package.Inventory == null)
            {
                var source = path.StartsWith(AdapterLayout.ClaudePrefix,StringComparison.Ordinal)
                    ? AdapterLayout.CodexPrefix + path[AdapterLayout.ClaudePrefix.Length..] : path;
                Require(Kit.Files.ContainsKey(source) || Kit.Data.Retired.Contains(source), $"Missing retirement for {path}.");
            }
            var target = action == Change.Unchanged ? current : hash == null ? null : layout.Contents[path];
            if (action != Change.Conflict || prior == null)
            {
                if (action == Change.Conflict) conflicts.Add(path);
                images.Add(new(path,current,target));
                continue;
            }
            if (selectionOnly && prior == hash) target = current;
            var supplied = previous?.Images.SingleOrDefault(image => image.Path == path);
            if (pinned?.ManifestId == Kit.Id && prior != hash &&
                Digest(supplied?.After) != prior && Digest(supplied?.PinnedBefore) != prior)
            {
                // A missing history record need not lose a deselected skill's
                // original content when this exact release is still selected.
                installed ??= AdapterLayout.ForInstalled(Kit,pinned.Package,pinned.ToolIds);
                supplied = new(path,null,installed.Contents[path]);
            }
            images.Add(ReviewManaged(path,current,target,prior,supplied,conflicts,hash));
        }
        return (images,conflicts);
    }

    // Only the installed receipt can give this path local-edit treatment. Keep actual
    // bytes for recovery even when earlier history cannot supply clean rollback bytes.
    private static Image ReviewManaged(string path,byte[]? actual,byte[]? target,string hash,Image? recorded,
        HashSet<string> conflicts,string? targetHash = null)
    {
        var edited = Digest(actual) != hash;
        if (edited && Digest(actual) != Digest(target)) conflicts.Add(path);
        var supplied = recorded?.After;
        if (Digest(supplied) != hash) supplied = recorded?.PinnedBefore;
        if (Digest(supplied) != hash) supplied = Digest(target) == hash ? target : null;
        // A BOM or checkout line-ending conversion still represents the supplied
        // text. A later rollback should reproduce that exact representation.
        if (edited && hash != targetHash && SameSuppliedText(actual,hash)) supplied = null;
        return new(path,actual,target,PinnedBefore:edited ? supplied : null,LocalBefore:edited,
            LocalAfter:targetHash != null && !SameSuppliedText(target,targetHash));
    }

    private static bool SameSuppliedText(byte[]? content,string expected)
    {
        try { return TextHash(content) == expected; }
        catch (System.Text.DecoderFallbackException) { return false; }
    }

    private Preview Plan(string folder, IEnumerable<string>? options, InstallationIdentity? proposed, bool downgrade = false,
        IEnumerable<string>? requestedTools = null,bool requireMove = false,
        IEnumerable<string>? requestedSkills = null,bool keepAvailableSkills = false,bool replaceGuidance = false)
    {
        var (root,checkout) = OpenForChange(folder);
        var lockBytes = Read(root, LockPath);
        var pinned = Pin.Read(lockBytes);
        var projectBytes = Read(root, ProfilePath);
        var profile = ReadProfile(projectBytes);
        var profileHash = ProfileIdentity(root,projectBytes,profile);
        var tools = requestedTools == null ? pinned?.ToolIds ?? [CodingTools.Codex] : CodingTools.Normalize(requestedTools);
        bool moving = pinned != null && !pinned.ToolIds.SequenceEqual(tools);
        var history = ReadInstalledHistory(root,lockBytes);
        var latest = history.Latest;
        var previous = history.Undo;
        var adoption = history.Adoption;
        CheckReleaseSelection(pinned,moving || requireMove,downgrade);
        Require(!requireMove || moving,"Already using that integration.");
        if (!moving && (keepAvailableSkills || options == null && requestedSkills == null && pinned?.Package.SelectedSkills != null))
            requestedSkills = pinned!.Package.SkillNames().Intersect(Kit.Skills,StringComparer.Ordinal);
        var skills = requestedSkills?.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var layout = SelectLayout(root,pinned,profile,options,skills,tools,moving,downgrade,out var legacy);
        var package = layout.Package;
        var next = Pin.Create(package,pinned,proposed);
        // A newly selected entry can collide with an alias archived by an
        // earlier release even when there is no file left in the checkout.
        _ = RestorationPaths(next,adoption?.LegacyPaths ?? []);
        var recorded = moving || history.Gap != null ? latest : previous;
        // Moving an older receipt to all standards can add files even with no
        // selection change. In that case Apply is still an explicit reapply.
        bool selectionOnly = pinned?.ManifestId == Kit.Id && (moving ||
            !pinned.Package.SkillNames().SequenceEqual(package.SkillNames()) ||
            skills == null && !pinned.Modules.SequenceEqual(package.Modules));
        var (images,conflicts) = PlanPackageFiles(root,pinned,legacy,layout,moving,recorded,selectionOnly);
        if (replaceGuidance)
        {
            Require(pinned == null,"Replacing AGENTS.md is available only on first installation.");
            var original = Read(root,LegacySkills.GuidancePath) ?? throw new IOException("AGENTS.md is missing. Refresh the preview.");
            images.Add(GuidanceBackup.Copy(root,original));
            images.Add(new(LegacySkills.GuidancePath,original,LegacySkills.WithRouting(null,next)));
        }
        else if (legacy.Files.Count > 0)
        {
            var guidance = Read(root,LegacySkills.GuidancePath);
            Require(guidance == null || !Utf8.GetString(guidance).Contains("## Praxis engineering workflows",StringComparison.Ordinal),
                "Existing Praxis routing in AGENTS.md needs reconciliation before adoption.");
            images.Add(new(LegacySkills.GuidancePath,guidance,LegacySkills.WithRouting(guidance,next)));
        }
        string? guidanceHash = null;
        ProjectRoutingChange? projectRouting = null;
        bool preservesGuidance = false;
        if (pinned != null && adoption?.LegacyPaths != null)
        {
            var active = Read(root,LegacySkills.GuidancePath);
            if (!ValidRouting(adoption,pinned,active)) preservesGuidance = true;
            else if (!LegacySkills.RoutingChanged(pinned,next)) guidanceHash = Digest(active);
            else if (LegacySkills.TrySwitch(active,pinned,next,out var routed))
                images.Add(new(LegacySkills.GuidancePath,active,routed));
            else preservesGuidance = true;
        }
        else if (pinned != null && moving && adoption == null)
        {
            var active = Read(root,LegacySkills.GuidancePath);
            if (LegacySkills.TrySwitch(active,pinned,next,out var routed))
                images.Add(new(LegacySkills.GuidancePath,active,routed));
        }
        else if (pinned != null && adoption == null)
        {
            // A copied receipt can identify unchanged client routes without establishing ownership of AGENTS.md.
            var active = Read(root,LegacySkills.GuidancePath);
            if (downgrade && pinned.StartPath == next.StartPath)
            {
                if (LegacySkills.HasExactRouting(active,pinned)) guidanceHash = Digest(active);
            }
            else if (next.Files.ContainsKey(next.StartPath) &&
                LegacySkills.PlanProjectRouting(active,next) is { } reviewed)
            {
                projectRouting = reviewed;
                if (active!.AsSpan().SequenceEqual(reviewed.Document)) guidanceHash = Digest(active);
                else images.Add(new(LegacySkills.GuidancePath,active,reviewed.Document));
            }
        }
        var encoded = Encode(next);
        _ = Pin.Read(encoded); // The next process must be able to consume the exact bytes being proposed.
        bool publish = TextHash(encoded) != TextHash(lockBytes);
        if (publish || projectRouting != null && guidanceHash == null || images.Any(i => i.LocalBefore)) Checkout.CheckHistoryBoundary(root);
        images.Add(new(LockPath, lockBytes, publish ? encoded : lockBytes));
        if (moving) images = IntegrationRoutes.Order(images);
        string? proof = null;
        var routeWarnings = new List<string>();
        var issue = pinned == null ? MissingLockIssue(root,latest,warnings:routeWarnings) : null;
        try { if (issue == null) proof = IntegrationRoutes.Inspect(root,images,guidanceHash != null,
            warnings:routeWarnings,preservesGuidance:preservesGuidance); }
        catch (InvalidDataException e) when (pinned != null && adoption == null && !publish)
        {
            // A copied pin has no authority over the old checkout's guidance. Keep
            // the read-only, no-change preview available with a reconciliation note.
            issue = e.Message;
        }
        // Ask for fresh approval if a linked history record becomes unavailable.
        var sourceId = Kit.Id + latest?.Id + history.GapId;
        return new(root,checkout,moving ? Operation.Move : downgrade ? Operation.Downgrade : pinned == null ? Operation.Install : Operation.Update,pinned?.FrameworkVersion,Kit.Version,
            package.Requested,package.Modules,images.ToArray(),conflicts,profileHash,sourceId,
            issue:issue,
            legacyPaths:legacy.Files.Count == 0 && !replaceGuidance ? null : legacy.Files.Keys.ToArray(),routeProof:proof,guidanceHash:guidanceHash,
            projectRouting:projectRouting,routeWarnings:routeWarnings,historyWarning:history.Gap?.Warning,preservesGuidance:preservesGuidance);
    }

    // Keep older declarations readable for established installations and
    // history. A reviewed skill selection supplies the new installation choices.
    private AdapterLayout SelectLayout(string root,Pin? pinned,Profile? profile,IEnumerable<string>? options,
        string[]? skills,string[] tools,bool moving,bool downgrade,out LegacySkills legacy)
    {
        legacy = new();
        if (moving)
        {
            var installedSkills = pinned!.Package.SkillNames();
            Require(skills == null || skills.SequenceEqual(installedSkills),
                "Review skill changes separately from coding tool changes.");
            if (Bundle.CompareVersions(Kit.Version,pinned.FrameworkVersion) > 0)
                return AdapterLayout.ForSkills(Kit,installedSkills,tools);
            if (pinned.Package.SelectedSkills == null)
                Require(Kit.ResolveModules(profile?.Modules ?? options ?? Defaults(pinned)).SequenceEqual(pinned.Modules),
                    "Reconcile the module declaration before moving.");
            return AdapterLayout.Prepare(Kit,pinned.Package,tools);
        }
        if (skills != null)
        {
            if (pinned == null) legacy = LegacySkills.Find(root,skills.ToHashSet(StringComparer.Ordinal));
            return AdapterLayout.ForSkills(Kit,skills,tools);
        }

        var editable = KitInventory.HasInventory(Kit.Data.SchemaVersion);
        if (pinned == null && !editable) legacy = LegacySkills.Find(root);
        var requested = profile?.Modules ?? options ?? (downgrade ? pinned!.Requested : Defaults(pinned));
        if (profile == null && legacy.Names.Contains("ui-review")) requested = requested.Append("ui");
        var selected = requested.Where(n => n != "core").Distinct().Order(StringComparer.Ordinal).ToArray();
        var layout = AdapterLayout.For(Kit,selected,tools);
        Require(!legacy.Names.Contains("ui-review") || layout.Package.Modules.Contains("ui"),
            "The project declaration omits UI review. Resolve the legacy UI workflow before adoption.");
        if (pinned == null && editable)
            legacy = LegacySkills.Find(root,layout.Package.SkillNames().ToHashSet(StringComparer.Ordinal));
        return layout;
    }

    private static List<string> RestorationPaths(Pin installed,string[] legacy)
    {
        var paths = installed.Files.Keys.Union(legacy,StringComparer.Ordinal).ToList();
        if (legacy.Length != 0) paths.Add(LegacySkills.GuidancePath);
        Require(paths.Distinct(StringComparer.OrdinalIgnoreCase).Count() == paths.Count,
            "Ambiguous restoration destinations. Restore the original installation and reconcile casing first.");
        return paths;
    }

    // Restore the original and retire its saved copy together, or leave both files alone.
    private static bool RestoreReplacedGuidance(string root,Image original,Image backup,Pin pin,List<Image> images)
    {
        if (WithinNestedProject(root,original.Path) || WithinNestedProject(root,backup.Path)) return false;
        var saved = Read(root,backup.Path);
        if (Digest(saved) != Digest(backup.After)) return false;
        List<Image> restoration = [new(backup.Path,saved,null)];
        if (!GuidanceBackup.Restore(root,original,Read(root,original.Path),pin,restoration)) return false;
        images.AddRange(restoration);
        return true;
    }

    // Restore only the active package and the displaced originals. A file retired by
    // an intermediate version may now belong to the project and must stay untouched.
    public Preview Uninstall(string folder)
    {
        var (root,checkout) = OpenForChange(folder);
        var lockBytes = Read(root,LockPath);
        var installed = Pin.Read(lockBytes) ?? throw new IOException("Praxis is not installed.");
        var history = ReadInstalledHistory(root,lockBytes);
        // An interrupted removal must be able to publish the previous lock.
        Checkout.CheckHistoryBoundary(root);
        return history.Adoption == null ? PlanReceiptRemoval(root,checkout,installed,lockBytes!,history) :
            PlanOriginalRestoration(root,checkout,installed,history.Undo!,history.Adoption);
    }

    private static Preview PlanReceiptRemoval(string root,Checkout checkout,Pin installed,byte[] lockBytes,InstalledHistory history)
    {
        HashSet<string> conflicts = [];
        List<Image> images = [];
        var active = history.Latest?.Images.ToDictionary(i => i.Path,StringComparer.Ordinal);
        foreach (var (path,hash) in installed.Files.OrderBy(file => file.Key,StringComparer.Ordinal))
        {
            var actual = Read(root,path);
            if (WithinNestedProject(root,path)) conflicts.Add(path);
            else
            {
                images.Add(ReviewManaged(path,actual,null,hash,active?.GetValueOrDefault(path),conflicts));
                continue;
            }
            images.Add(new(path,actual,null));
        }
        var guidance = Read(root,LegacySkills.GuidancePath);
        if (LegacySkills.TryRemoveRouting(guidance,installed,out var retained))
            images.Add(new(LegacySkills.GuidancePath,guidance,retained));
        if (WithinNestedProject(root,LockPath) || active != null && Digest(lockBytes) != Digest(active[LockPath].After))
            conflicts.Add(LockPath);
        images.Add(new(LockPath,lockBytes,null));
        var sourceId = history.GapId == null ? history.Latest?.Id : $"{history.Latest?.Id}/unverified/{history.GapId}";
        return ReviewRemoval(root,checkout,installed,images,conflicts,sourceId,historyWarning:history.Gap?.Warning);
    }

    private static Preview PlanOriginalRestoration(string root,Checkout checkout,Pin installed,Journal current,Journal original)
    {
        var active = current.Images.ToDictionary(i => i.Path,StringComparer.Ordinal);
        var originals = original.Images.ToDictionary(i => i.Path,StringComparer.Ordinal);
        var legacy = original.LegacyPaths ?? [];
        HashSet<string> conflicts = [];
        List<Image> images = [];
        var paths = RestorationPaths(installed,legacy);
        bool preservesGuidance = original.Backup is { } saved &&
            !RestoreReplacedGuidance(root,originals[LegacySkills.GuidancePath],saved,installed,images);
        foreach (var path in paths.Append(LockPath))
        {
            if (path == LegacySkills.GuidancePath && original.Backup != null) continue;
            var actual = Read(root,path);
            var expected = active.GetValueOrDefault(path)?.After;
            byte[]? target = null;
            if (path == LegacySkills.GuidancePath)
            {
                var originalGuidance = originals[path];
                var owned = originalGuidance with { After = LegacySkills.WithRouting(originalGuidance.Before,installed) };
                if (!LegacySkills.TryRestoreGuidance(owned,actual,out target))
                {
                    preservesGuidance = true;
                    continue;
                }
            }
            else
            {
                if (legacy.Contains(path,StringComparer.Ordinal))
                    target = originals[path].Before;
                if (installed.Files.TryGetValue(path,out var hash) && !WithinNestedProject(root,path))
                {
                    images.Add(ReviewManaged(path,actual,target,hash,active.GetValueOrDefault(path),conflicts));
                    continue;
                }
                if (Digest(actual) != Digest(expected)) conflicts.Add(path);
            }
            if (WithinNestedProject(root,path)) conflicts.Add(path);
            images.Add(new(path,actual,target));
        }
        return ReviewRemoval(root,checkout,installed,images,conflicts,current.Id + original.Id,original,
            preservesGuidance:preservesGuidance);
    }

    private static Preview ReviewRemoval(string root,Checkout checkout,Pin installed,List<Image> images,
        HashSet<string> conflicts,string? sourceId,Journal? original = null,string? historyWarning = null,
        bool preservesGuidance = false)
    {
        var declaration = Read(root,ProfilePath);
        // A removal must be safe to reverse even after its last write. Never
        // freeze an instruction conflict into an unrecoverable pending journal.
        string? proof = null, issue = null;
        var routeWarnings = new List<string>();
        try { proof = IntegrationRoutes.Inspect(root,images,false,warnings:routeWarnings,preservesGuidance:preservesGuidance); }
        catch (InvalidDataException e) { issue = e.Message; }
        return new(root,checkout,Operation.Uninstall,installed.FrameworkVersion,null,[],[],images.ToArray(),
            conflicts,ProfileIdentity(root,declaration,ReadProfile(declaration)),sourceId,
            issue:issue,legacyPaths:original?.LegacyPaths,routeProof:proof,routeWarnings:routeWarnings,
            restoresOriginalInstallation:original != null,historyWarning:historyWarning,preservesGuidance:preservesGuidance);
    }

    // Recovery addresses a pending transaction. Normal rollback uses the last matching local history.
    /// <summary>Previews the recorded rollback, or a separately confirmed downgrade or removal when the record is unavailable.</summary>
    public Preview PreviewRollback(string folder)
    {
        var (root,_) = OpenForChange(folder);
        var lockBytes = Read(root,LockPath);
        var installed = Pin.Read(lockBytes) ?? throw new IOException("Praxis is not installed.");
        if (ReadInstalledHistory(root,lockBytes).Undo != null) return Undo(root);
        return Bundle.CompareVersions(Kit.Version,installed.FrameworkVersion) < 0 ? DowngradeSkills(root) : Uninstall(root);
    }

    /// <summary>Previews restoration for this checkout. Only applying the preview changes project files.</summary>
    public Preview Undo(string folder, bool recover = false)
    {
        var root = Root(folder);
        Require(!Projects.IsProtectedReleasePath(root),Projects.ProtectedRelease);
        var checkout = Checkout.Inspect(root);
        if (!recover) Require(LoadJournal(root,true) == null, "Recover the interrupted change first.");
        var history = recover ? default : ReadInstalledHistory(root,Read(root,LockPath));
        if (!recover && history.Undo == null && history.Gap is { Digest: not null } unusable)
            throw new InvalidDataException(unusable.Warning);
        var journal = (recover ? LoadJournal(root,true) : history.Undo) ??
                      throw new IOException("No local history for this operation.");

        List<Image> images = [];
        HashSet<string> conflicts = [];
        var prior = Pin.Read(journal.Images[^1].Before);
        var applied = Pin.Read(journal.Images[^1].After);
        var replacement = recover ? null : journal.Backup;
        bool preservesGuidance = recover ? journal.PreservesGuidance : replacement != null &&
            !RestoreReplacedGuidance(root,journal.Images.Single(i => i.Path == LegacySkills.GuidancePath),
                replacement,applied!,images);
        foreach (var step in journal.Images)
        {
            if (replacement != null && (step.Path == LegacySkills.GuidancePath || step.Path == replacement.Path)) continue;
            var actual = Read(root,step.Path);
            // The supplied baseline proves the receipt. An existing before image
            // is the file the project actually had, including any local edit.
            var target = step.Before ?? (recover ? null : step.PinnedBefore);
            if (!recover && applied!.Files.TryGetValue(step.Path,out var hash) && !WithinNestedProject(root,step.Path))
            {
                var previousHash = prior?.Files.GetValueOrDefault(step.Path);
                // Rolling back a selection should leave unrelated project changes alone.
                if (previousHash == hash && applied.ManifestId == prior!.ManifestId)
                    target = actual;
                images.Add(ReviewManaged(step.Path,actual,target,hash,step,conflicts,previousHash));
                continue;
            }
            if (!recover && step.Path == LegacySkills.GuidancePath &&
                !LegacySkills.ReverseGuidance(step,actual,applied,prior,out target))
            {
                preservesGuidance = true;
                continue;
            }
            bool valid = recover ? RecoveryState(checkout.History,journal,step,actual) != Restoration.Conflict :
                step.Path == LegacySkills.GuidancePath || Digest(actual) == Digest(step.After);
            if (WithinNestedProject(root,step.Path) || !valid) conflicts.Add(step.Path);
            var restoringEdit = !recover && step.LocalBefore &&
                prior != null && !SameSuppliedText(target,prior.Files[step.Path]);
            images.Add(new(step.Path,actual,target,LocalAfter:restoringEdit));
        }
        var from = recover && conflicts.Contains(LockPath) ? null : Pin.Read(images[^1].Before);
        var to = Pin.Read(images[^1].After);
        if (to != null || !recover) Checkout.CheckHistoryBoundary(root);
        var profileBytes = Read(root,ProfilePath);
        string? issue = null;
        var profileHash = Digest(profileBytes);
        if (!recover && ReadProfile(profileBytes) is { } profile)
        {
            profileHash = ProfileIdentity(root,profileBytes,profile);
            if (to != null && to.Package.SelectedSkills == null && !to.ResolveModules(profile.Modules).SequenceEqual(to.Modules))
                issue = "The previous installation does not match the modules in .agents/framework.json. Reconcile the project declaration before rolling back.";
        }
        bool switching = applied != null && prior != null && !prior.ToolIds.SequenceEqual(applied.ToolIds);
        string? proof = null, guidanceHash = null;
        var routeWarnings = new List<string>();
        if (switching && !recover) images = IntegrationRoutes.Order(images);
        if (prior != null)
        {
            // Recover from the recorded pair even when the marker and routing file
            // are parked. Ordinary updates leave managed guidance outside the images.
            try
            {
                if (recover)
                {
                    // Previously missing external files stay missing during a same-client
                    // restoration. Any change after preview needs fresh confirmation.
                    profileHash = ProfileIdentity(root,profileBytes,ReadProfile(profileBytes),allowMissingGuide:!switching);
                    history = ReadInstalledHistory(root,journal.Images[^1].Before);
                }
                if (!preservesGuidance && history.Adoption?.LegacyPaths != null && !images.Any(i => i.Path == LegacySkills.GuidancePath))
                {
                    var active = Read(root,LegacySkills.GuidancePath);
                    if (ValidRouting(history.Adoption,prior,active)) guidanceHash = Digest(active);
                    else preservesGuidance = true;
                }
                else if (!preservesGuidance && history.Adoption == null && applied != null && !switching && !images.Any(i => i.Path == LegacySkills.GuidancePath) &&
                    prior.Files.ContainsKey(prior.StartPath))
                {
                    var active = Read(root,LegacySkills.GuidancePath);
                    if (LegacySkills.HasExactRouting(active,prior)) guidanceHash = Digest(active);
                }
                proof = IntegrationRoutes.Inspect(root,recover ? journal.Images : images,guidanceHash != null,warnings:routeWarnings,
                    restoring:recover,acceptedConflicts:recover ? journal.ReturningConflicts : null,preservesGuidance:preservesGuidance);
            }
            catch (InvalidDataException e) when (recover) { issue = e.Message; }
        }
        else
        {
            try
            {
                if (recover) IntegrationRoutes.CheckFirstAdoptionRecoveryLinks(root,journal.Images,warnings:routeWarnings);
                else proof = IntegrationRoutes.Inspect(root,images,false,warnings:routeWarnings,preservesGuidance:preservesGuidance);
            }
            catch (InvalidDataException e) { issue = e.Message; }
        }
        return new(root,checkout,recover ? Operation.Recover : Operation.Rollback,from?.FrameworkVersion,to?.FrameworkVersion,
            to?.Requested ?? [],to?.Modules ?? [],images.ToArray(),conflicts,profileHash,journal.Id + history.GapId,issue,
            journal.LegacyPaths,routeProof:proof,interrupted:recover ? applied : null,guidanceHash:guidanceHash,routeWarnings:routeWarnings,
            historyWarning:history.Gap?.Warning,preservesGuidance:preservesGuidance);
    }
}
