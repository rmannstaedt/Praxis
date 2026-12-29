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
    internal GuidanceReview? PendingGuidance { get; init; }
    public bool CanPreviewRollback { get; init; }
    public string[] InstalledTools { get; init; } = [];
    public string[] UndoTools { get; init; } = [];
    public string? Integration => InstalledTools.Length == 1 ? InstalledTools[0] : null;
    public string? LockHash { get; init; }
    public string? Conflict { get; init; }
    public ReleaseSelection Selection { get; init; }
    public string[] InstalledSkills { get; init; } = [];
    public bool UsesSkillSelection { get; init; }
}

// Records file content and permissions needed to reverse a failed write.
internal record Image(string Path, byte[]? Before, byte[]? After,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? BeforeAccess = null,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? RestoreAccess = null,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] byte[]? PinnedBefore = null);

// Gives the conflict dialog independent copies of the observed and proposed contents.
public sealed record FileConflict(byte[]? Local,byte[]? Proposed,bool CanReplace);

// Identifies the transaction that determines applicable recovery rules.
[JsonConverter(typeof(JsonStringEnumConverter<JournalKind>))]
internal enum JournalKind { Adoption, Upgrade, Modules, Downgrade, Move, Rollback, Uninstall }
// Binds recovery images to the checkout and revision that authorised the operation.
internal record Journal(int SchemaVersion, string Project, string CheckoutId, string? Revision, string Id, JournalKind Kind,
    string? PreviousId, Image[] Images, string[]? LegacyPaths)
{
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
    public ImmutableArray<FileChange> Changes { get; }
    public string Id { get; }
    public string? Issue { get; }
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

    /// <summary>Returns the contents captured by this review for a conflicting path.</summary>
    public FileConflict InspectConflict(string path)
    {
        Require(Changes.Any(change => change.Path == path && change.Kind == Change.Conflict),"Select a conflicting file.");
        var image = Images.Single(item => item.Path == path);
        return new(image.Before?.ToArray(),image.After?.ToArray(),
            Operation == Operation.Update && image.PinnedBefore != null && Issue == null);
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
        var full = Path.GetFullPath(destination);
        var folder = ConflictCopyFolder(full);
        Create(Resolve(folder,Path.GetFileName(full)),local);
    }

    private string ConflictCopyFolder(string file)
    {
        var folder = Root(Path.GetDirectoryName(file)!);
        foreach (var root in new[]{Project,Checkout.History,Checkout.Destination})
            Require(!Within(folder,root),"Save the local copy outside the project and its private history.");
        return folder;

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
            var folder = ConflictCopyFolder(backup);
            Require(Digest(Read(folder,Path.GetFileName(backup))) == Digest(file.Local),
                $"The saved copy is missing or differs from the reviewed local file. Check {backup}.");
            conflicts.Remove(path);
        }
        return new Preview(Project,Checkout,Operation,Installed,Target,Requested,[..Modules],Images,
            conflicts,ProfileHash,sourceId,Issue,LegacyPaths,RouteProof,guidanceHash:GuidanceHash,
            projectRouting:ProjectRouting)
        {
            original = this,
            backups = saved
        };
    }
    internal string[]? LegacyPaths { get; }

    internal Preview(string project, Checkout checkout, Operation operation, string? installed, string? target, string[] requested,
        string[] modules, Image[] images, HashSet<string> conflicts, string? profileHash, string? sourceId,
        string? issue = null, string[]? legacyPaths = null, string? routeProof = null, Pin? interrupted = null,
        string? guidanceHash = null,ProjectRoutingChange? projectRouting = null)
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
        LegacyPaths = legacyPaths;
        RouteProof = routeProof;
        GuidanceHash = guidanceHash;
        ProjectRouting = projectRouting;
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
        var restoreAccess = images.Where(i => i.RestoreAccess != null).Select(i => new { i.Path,i.RestoreAccess });
        Id = Hash(Encode(new { project, checkout, operation, installed, target, requested, modules, Changes, profileHash, sourceId,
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
    private static string? MissingLockIssue(string root,Journal? latest,CancellationToken cancellation = default)
    {
        const string message = "Praxis files remain without an installation lock. Reconcile this checkout before adoption.";
        if (IntegrationRoutes.OrphanedClaudeEntry(root,cancellation) is { } path)
            return $"{message} Check {path}.";
        if (ReadCancellable(root,".agents/framework/catalog.json",cancellation) != null ||
            ReadCancellable(root,".agents/framework/start.md",cancellation) != null)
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
            var latest = ReadJournal(root,"previous.json",observed:checkout,cancellation:cancellation);
            var previous = UndoJournal(root,lockBytes,out var adoption,observed:checkout,cancellation:cancellation,latest:latest);
            string? undo = null;
            var prior = previous == null ? null : Pin.Read(previous.Images[^1].Before);
            string? warning = null;
            if (previous != null)
            {
                var mismatch = previous.Images.FirstOrDefault(image =>
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (WithinNestedProject(root,image.Path)) return true;
                    var actual = ReadCancellable(root,image.Path,cancellation);
                    if (image.Path == LegacySkills.GuidancePath && previous.Backup != null)
                        return !LegacySkills.HasExactRouting(actual,pin!.ToolIds);
                    return image.Path == LegacySkills.GuidancePath && !SameClientReconciliation(pin,prior)
                        ? !LegacySkills.ReverseGuidance(image,actual,pin,prior,out _)
                        : Digest(actual) != Digest(image.After);
                });
                if (mismatch != null)
                    warning = $"Rollback unavailable. Check the exact file bytes and location of {mismatch.Path}.";
                else undo = prior?.FrameworkVersion ?? "Not installed";
            }
            var selected = profile?.Modules ?? Defaults(pin);
            var info = new ProjectInfo(root,pin?.FrameworkVersion,selected,profile != null,undo,false,null,
                profileHash,warning,checkout.Token) { CanPreviewRollback = previous != null };
            if (pin == null) return info with { Issue = MissingLockIssue(root,latest,cancellation) };
            string? conflict = null;
            var selection = SelectionFor(pin);
            if (selection == ReleaseSelection.Same && pin.ManifestId != Kit.Id) conflict = "Same version with a different manifest.";
            else if (latest != null && !MatchesInstalledLock(latest,lockBytes))
                conflict = "Local history belongs to another installation. Reconcile this checkout.";
            if (adoption?.LegacyPaths != null &&
                !ValidRouting(adoption,pin,ReadCancellable(root,LegacySkills.GuidancePath,cancellation)))
            {
                conflict = warning = RoutingIssue;
                undo = null;
            }
            if (conflict == null)
            {
                try
                {
                    var existingRoute = adoption == null && LegacySkills.PlanProjectRouting(
                        ReadCancellable(root,LegacySkills.GuidancePath,cancellation),pin.ToolIds) != null;
                    IntegrationRoutes.Inspect(root,pin.Files.Keys.Select(p => new Image(p,null,null)),
                        adoption?.LegacyPaths != null || existingRoute,inventory:pin,cancellation:cancellation);
                }
                catch (InvalidDataException e) { conflict = e.Message; }
            }
            var available = pin.ManifestId == Kit.Id ? AdapterLayout.ForInstalled(Kit,pin.Package,pin.ToolIds).Contents : null;
            foreach (var file in pin.Files)
            {
                cancellation.ThrowIfCancellationRequested();
                if (conflict != null) break;
                if (WithinNestedProject(root,file.Key) || TextHash(ReadCancellable(root,file.Key,cancellation)) != file.Value ||
                    (available != null && (!available.TryGetValue(file.Key,out var bytes) || Hash(bytes) != file.Value)))
                    conflict = $"The installed file differs from its pin or location. Check {file.Key}.";
            }
            cancellation.ThrowIfCancellationRequested();
            return info with
            {
                CanUninstall = adoption?.Kind == JournalKind.Adoption,
                PendingGuidance = GuidanceBackup.Pending(adoption,checkout),
                InstalledTools = pin.ToolIds, UndoTools = prior?.ToolIds ?? [], LockHash = Hash(lockBytes!),
                Conflict = conflict,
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

    private const string RoutingIssue = "Reconcile the managed section of AGENTS.md before changing Praxis.";

    static bool ValidRouting(Journal? adoption,Pin pin,byte[]? active)
    {
        if (adoption?.LegacyPaths == null) return true;
        var original = adoption.Images.Single(i => i.Path == LegacySkills.GuidancePath);
        if (adoption.Backup != null) return LegacySkills.HasExactRouting(active,pin.ToolIds);
        var owned = original with { After = LegacySkills.WithRouting(original.Before,pin.ToolIds) };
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

    private void CheckReleaseSelection(Pin? pinned,Journal? previous,Journal? adoption,bool moving,bool downgrade)
    {
        Require(!moving || pinned != null && previous != null && adoption != null,
            "Moving requires an installed project and its verified adoption history.");
        Require(!downgrade || pinned != null,"A downgrade requires an installed version.");
        if (pinned != null)
        {
            int order = Bundle.CompareVersions(Kit.Version,pinned.FrameworkVersion);
            Require(!moving || order == 0,"Choose the exact installed release before moving.");
            Require(downgrade ? order < 0 : order >= 0, downgrade ? "Select an older release." :
                "A newer version is installed. Use the individual downgrade preview.");
            Require(Kit.Version != pinned.FrameworkVersion || pinned.ManifestId == Kit.Id || (!moving && Kit.CanRevise(pinned)),
                "Same version with a different manifest.");
            if (pinned.ManifestId == Kit.Id)
                Require(Encode(pinned.Package).SequenceEqual(Encode(AdapterLayout.ForInstalled(Kit,pinned.Package,pinned.ToolIds).Package)),
                    "Lock differs from this release.");
        }
    }

    private (List<Image> Images,HashSet<string> Conflicts) PlanPackageFiles(string root,Pin? pinned,
        LegacySkills legacy, AdapterLayout layout, bool moving, Journal? previous)
    {
        var incoming = layout.Package.Files;
        var old = pinned?.Files ?? new(StringComparer.Ordinal);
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
            var action = adopted ? Change.Archive : Decide(false,old.GetValueOrDefault(path),TextHash(current),hash);
            if (action == Change.Conflict) conflicts.Add(path);
            if (moving && old.ContainsKey(path) &&
                Digest(current) != Digest(previous!.Images.Single(i => i.Path == path).After)) conflicts.Add(path);
            // A complete versioned inventory declares what that release owns. Older
            // fixed-layout releases require their original explicit retirement rule.
            if (!moving && action == Change.Retire && Kit.Data.SchemaVersion == 1 && pinned?.Package.Inventory == null)
            {
                var source = path.StartsWith(AdapterLayout.ClaudePrefix,StringComparison.Ordinal)
                    ? AdapterLayout.CodexPrefix + path[AdapterLayout.ClaudePrefix.Length..] : path;
                Require(Kit.Files.ContainsKey(source) || Kit.Data.Retired.Contains(source), $"Missing retirement for {path}.");
            }
            var target = action == Change.Unchanged ? current : hash == null ? null : layout.Contents[path];
            // Verified history supplies the pinned bytes separately from the user's current edit.
            var pinnedBefore = !moving && action == Change.Conflict && current != null && target != null &&
                old.ContainsKey(path) ? previous?.Images.SingleOrDefault(image => image.Path == path)?.After : null;
            images.Add(new(path,current,target,PinnedBefore:pinnedBefore));
        }
        return (images,conflicts);
    }

    private Preview Plan(string folder, IEnumerable<string>? options, InstallationIdentity? proposed, bool downgrade = false,
        IEnumerable<string>? requestedTools = null,bool requireMove = false,
        IEnumerable<string>? requestedSkills = null,bool keepAvailableSkills = false,bool replaceGuidance = false)
    {
        var (root,checkout) = OpenForChange(folder);
        var latest = LoadJournal(root,false);
        var lockBytes = Read(root, LockPath);
        var pinned = Pin.Read(lockBytes);
        var projectBytes = Read(root, ProfilePath);
        var profile = ReadProfile(projectBytes);
        var profileHash = ProfileIdentity(root,projectBytes,profile);
        if (latest != null && pinned != null)
            Require(MatchesInstalledLock(latest,lockBytes),"Local history belongs to a different installation. Reconcile the checkout first.");
        var previous = UndoJournal(root,lockBytes,out var adoption);
        var tools = requestedTools == null ? pinned?.ToolIds ?? [CodingTools.Codex] : CodingTools.Normalize(requestedTools);
        bool moving = pinned != null && !pinned.ToolIds.SequenceEqual(tools);
        CheckReleaseSelection(pinned,previous,adoption,moving || requireMove,downgrade);
        Require(!requireMove || moving,"Already using that integration.");
        if (keepAvailableSkills || options == null && requestedSkills == null && pinned?.Package.SelectedSkills != null)
            requestedSkills = pinned!.Package.SkillNames().Intersect(Kit.Skills,StringComparer.Ordinal);
        var skills = requestedSkills?.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var layout = SelectLayout(root,pinned,profile,options,skills,tools,moving,downgrade,out var legacy);
        var package = layout.Package;
        var next = Pin.Create(package,pinned,proposed);
        // A newly selected entry can collide with an alias archived by an
        // earlier release even when there is no file left in the checkout.
        _ = RestorationPaths(next,adoption?.LegacyPaths ?? []);
        var (images,conflicts) = PlanPackageFiles(root,pinned,legacy,layout,moving,previous);
        if (replaceGuidance)
        {
            Require(pinned == null,"Replacing AGENTS.md is available only on first installation.");
            var original = Read(root,LegacySkills.GuidancePath) ?? throw new IOException("AGENTS.md is missing. Refresh the preview.");
            images.Add(GuidanceBackup.Copy(root,original));
            images.Add(new(LegacySkills.GuidancePath,original,LegacySkills.WithRouting(null,tools)));
        }
        else if (legacy.Files.Count > 0)
        {
            var guidance = Read(root,LegacySkills.GuidancePath);
            Require(guidance == null || !Utf8.GetString(guidance).Contains("## Praxis engineering workflows",StringComparison.Ordinal),
                "Existing Praxis routing in AGENTS.md needs reconciliation before adoption.");
            images.Add(new(LegacySkills.GuidancePath,guidance,LegacySkills.WithRouting(guidance,tools)));
        }
        string? guidanceHash = null;
        ProjectRoutingChange? projectRouting = null;
        if (pinned != null && adoption?.LegacyPaths != null)
        {
            var active = Read(root,LegacySkills.GuidancePath);
            Require(ValidRouting(adoption,pinned,active),RoutingIssue);
            if (moving)
            {
                if (!LegacySkills.TrySwitch(active,pinned.ToolIds,next.ToolIds,out var routed))
                    conflicts.Add(LegacySkills.GuidancePath);
                images.Add(new(LegacySkills.GuidancePath,active,routed));
            }
            else guidanceHash = Digest(active);
        }
        else if (pinned != null && adoption == null && !moving && !downgrade)
        {
            // A copied receipt can identify unchanged client routes without establishing ownership of AGENTS.md.
            var active = Read(root,LegacySkills.GuidancePath);
            if (next.Files.ContainsKey(".agents/framework/start.md") &&
                LegacySkills.PlanProjectRouting(active,pinned.ToolIds) is { } reviewed)
            {
                projectRouting = reviewed;
                if (active!.AsSpan().SequenceEqual(reviewed.Document)) guidanceHash = Digest(active);
                else images.Add(new(LegacySkills.GuidancePath,active,reviewed.Document));
            }
        }
        var encoded = Encode(next);
        _ = Pin.Read(encoded); // The next process must be able to consume the exact bytes being proposed.
        bool publish = TextHash(encoded) != TextHash(lockBytes);
        if (publish || projectRouting != null && guidanceHash == null) Checkout.CheckHistoryBoundary(root);
        images.Add(new(LockPath, lockBytes, publish ? encoded : lockBytes));
        if (moving) images = IntegrationRoutes.Order(images);
        var issue = pinned == null ? MissingLockIssue(root,latest) : null;
        string? proof = null;
        try { if (issue == null) proof = IntegrationRoutes.Inspect(root,images,guidanceHash != null); }
        catch (InvalidDataException e) when (pinned != null && adoption == null && !publish)
        {
            // A copied pin has no authority over the old checkout's guidance. Keep
            // the read-only, no-change preview available with a reconciliation note.
            issue = e.Message;
        }
        return new(root,checkout,moving ? Operation.Move : downgrade ? Operation.Downgrade : pinned == null ? Operation.Install : Operation.Update,pinned?.FrameworkVersion,Kit.Version,
            package.Requested,package.Modules,images.ToArray(),conflicts,profileHash,Kit.Id + latest?.Id,
            issue:issue,
            legacyPaths:legacy.Files.Count == 0 && !replaceGuidance ? null : legacy.Files.Keys.ToArray(),routeProof:proof,guidanceHash:guidanceHash,
            projectRouting:projectRouting);
    }

    // Keep older declarations readable for established installations and
    // history. A reviewed skill selection supplies the new installation choices.
    private AdapterLayout SelectLayout(string root,Pin? pinned,Profile? profile,IEnumerable<string>? options,
        string[]? skills,string[] tools,bool moving,bool downgrade,out LegacySkills legacy)
    {
        legacy = new();
        if (skills != null)
        {
            if (moving)
            {
                Require(skills.SequenceEqual(pinned!.Package.SkillNames()),
                    "Review skill changes separately from coding tool changes.");
                return AdapterLayout.Prepare(Kit,pinned!.Package,tools);
            }
            if (pinned == null) legacy = LegacySkills.Find(root,skills.ToHashSet(StringComparer.Ordinal));
            return AdapterLayout.ForSkills(Kit,skills,tools);
        }

        var editable = Kit.Data.SchemaVersion == KitInventory.Version;
        if (pinned == null && !editable) legacy = LegacySkills.Find(root);
        var requested = profile?.Modules ?? options ?? (downgrade ? pinned!.Requested : Defaults(pinned));
        if (profile == null && legacy.Names.Contains("ui-review")) requested = requested.Append("ui");
        var selected = requested.Where(n => n != "core").Distinct().Order(StringComparer.Ordinal).ToArray();
        if (moving)
        {
            Require(Kit.ResolveModules(selected).SequenceEqual(pinned!.Modules),
                "Reconcile the module declaration before moving.");
            return AdapterLayout.Prepare(Kit,pinned.Package,tools);
        }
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

    // Both first-install rollback and full uninstall preserve a later merge the same way.
    private static void RestoreReplacedGuidance(string root,Image original,byte[]? active,string[] tools,
        List<Image> images,HashSet<string> conflicts)
    {
        if (!WithinNestedProject(root,original.Path) && GuidanceBackup.Restore(root,original,active,tools,images)) return;
        conflicts.Add(original.Path);
        images.Add(new(original.Path,active,original.Before));
    }

    // Restore only the active package and the displaced originals. A file retired by
    // an intermediate version may now belong to the project and must stay untouched.
    public Preview Uninstall(string folder)
    {
        var (root,checkout) = OpenForChange(folder);
        var lockBytes = Read(root,LockPath);
        var installed = Pin.Read(lockBytes) ?? throw new IOException("Praxis is not installed.");
        var current = UndoJournal(root,lockBytes,out var original);
        if (current == null || original?.Kind != JournalKind.Adoption)
            throw new IOException("Full restoration needs the original adoption archive for this working copy.");
        // An interrupted removal must be able to publish the previous lock.
        Checkout.CheckHistoryBoundary(root);
        var active = current.Images.ToDictionary(i => i.Path,StringComparer.Ordinal);
        var originals = original.Images.ToDictionary(i => i.Path,StringComparer.Ordinal);
        var legacy = original.LegacyPaths ?? [];
        HashSet<string> conflicts = [];
        List<Image> images = [];
        var paths = RestorationPaths(installed,legacy);
        if (original.Backup is { } saved)
        {
            paths.Insert(0,saved.Path);
            if (!paths.Contains(LegacySkills.GuidancePath)) paths.Add(LegacySkills.GuidancePath);
        }
        foreach (var path in paths.Append(LockPath))
        {
            var actual = Read(root,path);
            var expected = path == original.Backup?.Path ? original.Backup.After : active.GetValueOrDefault(path)?.After;
            byte[]? target = null;
            string? restoreAccess = null;
            if (path == LegacySkills.GuidancePath)
            {
                var originalGuidance = originals[path];
                if (original.Backup != null)
                {
                    RestoreReplacedGuidance(root,originalGuidance,actual,installed.ToolIds,images,conflicts);
                    continue;
                }
                var owned = originalGuidance with { After = LegacySkills.WithRouting(originalGuidance.Before,installed.ToolIds) };
                if (!LegacySkills.TryRestoreGuidance(owned,actual,out target)) conflicts.Add(path);
            }
            else
            {
                if (Digest(actual) != Digest(expected)) conflicts.Add(path);
                if (legacy.Contains(path,StringComparer.Ordinal))
                {
                    target = originals[path].Before;
                    restoreAccess = originals[path].BeforeAccess ?? ProjectFileAccess.KeepPrivate;
                }
            }
            if (WithinNestedProject(root,path)) conflicts.Add(path);
            images.Add(new(path,actual,target,RestoreAccess:restoreAccess));
        }
        var declaration = Read(root,ProfilePath);
        // A removal must be safe to reverse even after its last write. Never
        // freeze an instruction conflict into an unrecoverable pending journal.
        string? proof = null, issue = null;
        try { proof = IntegrationRoutes.Inspect(root,images,false); }
        catch (InvalidDataException e) { issue = e.Message; }
        return new(root,checkout,Operation.Uninstall,installed.FrameworkVersion,null,[],[],images.ToArray(),
            conflicts,ProfileIdentity(root,declaration,ReadProfile(declaration)),current.Id + original.Id,
            issue:issue,legacyPaths:original.LegacyPaths,routeProof:proof);
    }

    // Recovery addresses a pending transaction. Normal rollback uses the last matching local history.
    /// <summary>Previews restoration for this checkout. Only applying the preview changes project files.</summary>
    public Preview Undo(string folder, bool recover = false)
    {
        var root = Root(folder);
        Require(!Projects.IsProtectedReleasePath(root),Projects.ProtectedRelease);
        var checkout = Checkout.Inspect(root);
        if (!recover) Require(LoadJournal(root,true) == null, "Recover the interrupted change first.");
        Journal? adoption = null;
        var journal = (recover ? LoadJournal(root,true) : UndoJournal(root,Read(root,LockPath),out adoption)) ??
                      throw new IOException("No local history for this operation.");

        List<Image> images = [];
        HashSet<string> conflicts = [];
        var prior = Pin.Read(journal.Images[^1].Before);
        var applied = Pin.Read(journal.Images[^1].After);
        foreach (var step in journal.Images)
        {
            var actual = Read(root,step.Path);
            if (!recover && journal.Backup != null && step.Path == LegacySkills.GuidancePath)
            {
                RestoreReplacedGuidance(root,step,actual,applied!.ToolIds,images,conflicts);
                continue;
            }
            var target = recover ? step.Before : step.PinnedBefore ?? step.Before;
            bool valid = recover ? RecoveryState(checkout.History,journal,step,actual) != Restoration.Conflict :
                step.Path == LegacySkills.GuidancePath && !SameClientReconciliation(applied,prior)
                    ? LegacySkills.ReverseGuidance(step,actual,applied,prior,out target)
                    : Digest(actual) == Digest(step.After);
            if (WithinNestedProject(root,step.Path) || !valid) conflicts.Add(step.Path);
            var original = applied != null && prior == null &&
                journal.LegacyPaths?.Contains(step.Path,StringComparer.Ordinal) == true;
            var restoreAccess = recover || step.Path == LegacySkills.GuidancePath || target == null ? null :
                step.BeforeAccess ?? (original ? ProjectFileAccess.KeepPrivate : null);
            images.Add(new(step.Path,actual,target,RestoreAccess:restoreAccess));
        }
        var from = Pin.Read(images[^1].Before);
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
                    UndoJournal(root,journal.Images[^1].Before,out adoption);
                }
                if (adoption?.LegacyPaths != null && !images.Any(i => i.Path == LegacySkills.GuidancePath))
                {
                    var active = Read(root,LegacySkills.GuidancePath);
                    if (!ValidRouting(adoption,prior,active)) issue = RoutingIssue;
                    guidanceHash = Digest(active);
                }
                else if (adoption == null && applied != null && !switching && !images.Any(i => i.Path == LegacySkills.GuidancePath) &&
                    prior.Files.ContainsKey(".agents/framework/start.md"))
                {
                    var active = Read(root,LegacySkills.GuidancePath);
                    if (LegacySkills.HasExactRouting(active,prior.ToolIds)) guidanceHash = Digest(active);
                }
                proof = IntegrationRoutes.Inspect(root,recover ? journal.Images : images,guidanceHash != null);
            }
            catch (InvalidDataException e) when (recover) { issue = e.Message; }
        }
        else if (!recover)
        {
            try { proof = IntegrationRoutes.Inspect(root,images,false); }
            catch (InvalidDataException e) { issue = e.Message; }
        }
        return new(root,checkout,recover ? Operation.Recover : Operation.Rollback,from?.FrameworkVersion,to?.FrameworkVersion,
            to?.Requested ?? [],to?.Modules ?? [],images.ToArray(),conflicts,profileHash,journal.Id,issue,
            journal.LegacyPaths,routeProof:proof,interrupted:recover ? applied : null,guidanceHash:guidanceHash);
    }
}
