using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

public enum Operation { Install, Update, Rollback, Recover }
public enum Change { Add, Update, Unchanged, Retire, Conflict, Preserve, InvalidPackage, Archive, Restore }

public record FileChange(string Path, Change Kind, string? Before, string? After);
public record ProjectInfo(string Root, string? Version, string[] Modules, bool Configured,
    string? UndoVersion, bool Recovery, string? Issue);

internal record Pin(int SchemaVersion, string FrameworkVersion, string ManifestId, Contracts Contracts,
    string[] Requested, string[] Modules, SortedDictionary<string,string> Files);
internal record Image(string Path, byte[]? Before, byte[]? After);
internal record HistoryLink(string? PreviousId, bool RolledBack);
internal record Journal(string Project, string Id, Image[] Images,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string[]? LegacyPaths = null,
    [property:JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] HistoryLink? History = null);
internal record Envelope(string Checksum, Journal Transaction);

public sealed class Preview
{
    public string Project { get; }
    public string? Installed { get; }
    public string? Target { get; }
    public string[] Modules { get; }
    public Operation Operation { get; }
    public FileChange[] Changes { get; }
    public string Id { get; }
    public string? Issue { get; }
    public int LegacyFileCount => LegacyPaths?.Length ?? 0;
    public bool Blocked => Issue != null || Changes.Any(c => c.Kind == Change.Conflict);
    public bool CanApply => !Blocked && (Operation == Operation.Recover || Changes.Any(c => c.Kind != Change.Unchanged));
    internal Image[] Images { get; }
    internal string[] Requested { get; }
    internal string? ProfileHash { get; }
    internal string[]? LegacyPaths { get; }

    internal Preview(string project, Operation operation, string? installed, string? target, string[] requested,
        string[] modules, Image[] images, HashSet<string> conflicts, string? profileHash, string? sourceId,
        string? issue = null, string[]? legacyPaths = null)
    {
        Project = project;
        Operation = operation;
        Installed = installed;
        Target = target;
        Requested = requested;
        Modules = modules;
        Images = images;
        ProfileHash = profileHash;
        Issue = issue;
        LegacyPaths = legacyPaths;
        Changes = images.Select(i => new FileChange(i.Path,
            conflicts.Contains(i.Path) ? Change.Conflict :
            Digest(i.Before) == Digest(i.After) ? Change.Unchanged :
            legacyPaths?.Contains(i.Path,StringComparer.Ordinal) == true && operation == Operation.Install ? Change.Archive :
            legacyPaths?.Contains(i.Path,StringComparer.Ordinal) == true && target == null ? Change.Restore :
            i.After == null ? Change.Retire : i.Before == null ? Change.Add : Change.Update,
            Digest(i.Before), Digest(i.After))).ToArray();
        Id = Hash(Encode(new { project, operation, installed, target, requested, modules, Changes, profileHash, sourceId, issue, legacyPaths }));
    }
}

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

    static Pin? ReadPin(byte[]? bytes)
    {
        if (bytes == null) return null;
        var pin = Decode<Pin>(bytes);
        Require(pin.SchemaVersion == 1 && pin.Contracts == Bundle.Supported && Bundle.ValidVersion(pin.FrameworkVersion) &&
            IsHash(pin.ManifestId) && pin.Requested.Distinct().Count() == pin.Requested.Length &&
            Bundle.BuiltIn.ResolveModules(pin.Requested).SequenceEqual(pin.Modules), "Unsupported version or module lock.");
        var owners = Bundle.LayoutFor(pin.FrameworkVersion).Files
            .Where(entry => entry.Module != null && pin.Modules.Contains(entry.Module)).Select(entry => entry.Path!);
        Require(pin.Files.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(owners) && pin.Files.Values.All(IsHash),
            "The project lock has missing or unrecognised files.");
        if (pin.FrameworkVersion == Bundle.BuiltIn.Version)
            Require(pin.ManifestId == Bundle.BuiltIn.Id && pin.Files.All(p => Bundle.Owners[p.Key].Sha256 == p.Value),
                "The installed lock differs from the bundled version.");
        if (pin.FrameworkVersion == Bundle.Alpha.FrameworkVersion)
            Require(pin.ManifestId == Bundle.AlphaManifestId && pin.Files.All(p =>
                Bundle.AlphaOwners.TryGetValue(p.Key,out var entry) && entry.Sha256 == p.Value),
                "The installed lock differs from the previous Praxis alpha.");
        return pin;
    }

    static Profile? ReadProfile(byte[]? bytes)
    {
        if (bytes == null) return null;
        var p = Decode<Profile>(bytes);
        Require(p.SchemaVersion == 1 && p.InteractiveTests is "explicit" or "disabled" &&
            p.IndependentReview is "requiredForImplementation" or "requiredForAll" &&
            Regex.IsMatch(p.VerificationAdapter, @"\Atools/project/[A-Za-z0-9_-]+\.ps1\z") &&
            p.Modules.Distinct().Count() == p.Modules.Length, "Incompatible .agents/framework.json.");
        return p;
    }

    public ProjectInfo Inspect(string folder)
    {
        var root = Root(folder);
        Pin? pin = null;
        Profile? profile = null;
        bool pending = false;
        try
        {
            pending = LoadJournal(root, true) != null;
            var lockBytes = Read(root,LockPath);
            pin = ReadPin(lockBytes);
            if (pending) return new(root, pin?.FrameworkVersion, [], false, null, true, null);
            profile = ReadProfile(Read(root, ProfilePath));
            var previous = UndoJournal(root,lockBytes);
            var undo = previous == null ? null : ReadPin(previous.Images[^1].Before)?.FrameworkVersion ?? "Not installed";
            var selected = profile?.Modules ?? Defaults(pin);
            return new(root, pin?.FrameworkVersion, selected, profile != null, undo, false, null);
        }
        catch (Exception error)
        {
            return new(root, pin?.FrameworkVersion, [], profile != null, null, pending, error.Message);
        }
    }

    public Preview Plan(string folder, IEnumerable<string>? options = null)
    {
        var root = Root(folder);
        Require(!Projects.IsFramework(root), "The Praxis source project is excluded.");
        Require(LoadJournal(root,true) == null, "Recover the interrupted change first.");
        _ = LoadJournal(root,false);
        var lockBytes = Read(root, LockPath);
        var pinned = ReadPin(lockBytes);
        var projectBytes = Read(root, ProfilePath);
        var profile = ReadProfile(projectBytes);
        if (profile != null)
            Require(File.Exists(Resolve(root,profile.VerificationAdapter)), $"Missing adapter {profile.VerificationAdapter}.");
        if (pinned != null)
        {
            Require(Bundle.CompareVersions(Kit.Version, pinned.FrameworkVersion) >= 0, "A newer version is installed. Use rollback.");
            Require(Kit.Version != pinned.FrameworkVersion || pinned.ManifestId == Kit.Id, "Same version with a different manifest.");
            if (pinned.ManifestId == Kit.Id)
                Require(Kit.Version == pinned.FrameworkVersion && pinned.Files.All(p =>
                    Kit.Files.TryGetValue(p.Key,out var bytes) && Hash(bytes) == p.Value), "Lock differs from this release.");
            // ReadPin has already checked the exact prior alpha identity and file inventory.
            bool alphaToRc1 = pinned.FrameworkVersion == Bundle.Alpha.FrameworkVersion &&
                Kit.Version == "1.0.0-rc.1" && Kit.Id == Bundle.BuiltIn.Id;
            Require(alphaToRc1 || Kit.Version.Split('.')[0] == pinned.FrameworkVersion.Split('.')[0],
                "A major upgrade needs a migration.");
        }
        var legacy = pinned == null ? LegacySkills.Find(root) : new();
        IEnumerable<string> requested = profile?.Modules ?? options ?? Defaults(pinned);
        if (profile == null && legacy.Names.Contains("ui-review"))
            requested = requested.Append("ui");
        var selected = requested
            .Where(n => n != "core").Distinct().Order(StringComparer.Ordinal).ToArray();
        var modules = Kit.ResolveModules(selected);
        var incoming = new SortedDictionary<string,string>(StringComparer.Ordinal);
        foreach (var item in Kit.Data.Files.Where(e => e.Module != null && modules.Contains(e.Module)))
            incoming.Add(item.Path!,item.Sha256);
        var old = pinned?.Files ?? new(StringComparer.Ordinal);
        var next = new Pin(1,Kit.Version,Kit.Id,Bundle.Supported,selected,modules,incoming);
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
            if (action == Change.Conflict && !adopted) conflicts.Add(path);
            if (action == Change.Retire && !Kit.Files.ContainsKey(path))
                Require(Kit.Data.Retired.Contains(path), $"Missing retirement for {path}.");
            var target = action == Change.Unchanged ? current : hash == null ? null : Kit.Files[path];
            images.Add(new(path,current,target));
        }
        if (legacy.Files.Count > 0)
        {
            var guidance = Read(root,LegacySkills.GuidancePath);
            images.Add(new(LegacySkills.GuidancePath,guidance,LegacySkills.WithRouting(guidance)));
        }
        var encoded = Encode(next);
        images.Add(new(LockPath, lockBytes, TextHash(encoded) == TextHash(lockBytes) ? lockBytes : encoded));
        return new(root,pinned == null ? Operation.Install : Operation.Update,pinned?.FrameworkVersion,Kit.Version,
            selected,modules,images.ToArray(),conflicts,Digest(projectBytes),Kit.Id,
            legacyPaths:legacy.Files.Count == 0 ? null : legacy.Files.Keys.ToArray());
    }

    public Preview Undo(string folder, bool recover = false)
    {
        var root = Root(folder);
        Require(!Projects.IsFramework(root), "The Praxis source project is excluded.");
        if (!recover) Require(LoadJournal(root,true) == null, "Recover the interrupted change first.");
        var journal = (recover ? LoadJournal(root,true) : UndoJournal(root,Read(root,LockPath))) ??
                      throw new IOException("No local history for this operation.");
        if (!recover) PreviousInstallation(root,journal);
        List<Image> images = [];
        HashSet<string> conflicts = [];
        foreach (var step in journal.Images)
        {
            var actual = Read(root,step.Path);
            if (WithinNestedProject(root,step.Path) ||
                (recover ? RecoveryState(root,journal,step,actual) == Restoration.Conflict
                    : Digest(actual) != Digest(step.After))) conflicts.Add(step.Path);
            images.Add(new(step.Path,actual,step.Before));
        }
        var from = ReadPin(images[^1].Before);
        var to = ReadPin(images[^1].After);
        var profileBytes = Read(root,ProfilePath);
        string? issue = null;
        if (!recover && to != null && ReadProfile(profileBytes) is { } profile &&
            !Bundle.BuiltIn.ResolveModules(profile.Modules).SequenceEqual(to.Modules))
            issue = "The previous installation does not match the modules in .agents/framework.json. Reconcile the project declaration before rolling back.";
        return new(root,recover ? Operation.Recover : Operation.Rollback,from?.FrameworkVersion,to?.FrameworkVersion,
            to?.Requested ?? [],to?.Modules ?? [],images.ToArray(),conflicts,Digest(profileBytes),journal.Id,issue,
            journal.LegacyPaths);
    }
}
