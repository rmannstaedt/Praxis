using System.Text.Json.Serialization;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Records entry points and capabilities so installed routing can be verified.
internal sealed record Adapter(string Id, string Version, string[] Capabilities, string[] Entries, string[] Shared);

// The JSON reader must reconstruct the same ordering as the writer, regardless of Windows locale.
internal sealed class ManagedFiles() : SortedDictionary<string,string>(StringComparer.Ordinal)
{
    internal ManagedFiles(ManagedFiles source) : this()
    {
        foreach (var item in source) Add(item.Key,item.Value);
    }
}

// Captures the selected release and file hashes to establish ownership offline.
internal sealed record Package(int SchemaVersion, string FrameworkVersion, string ManifestId, Contracts Contracts,
    string[] Requested, string[] Modules, ManagedFiles Files, Adapter[] Integrations)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Manifest? Inventory { get; init; }

    // Older receipts record module selection only. An explicit empty list
    // installs shared standards without installing any framework skill.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? SelectedSkills { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IncludedBase { get; init; }

    internal static string? SkillName(Entry entry) => entry.Source.StartsWith("skills/",StringComparison.Ordinal)
        ? entry.Source.Split('/')[1] : null;

    internal string[] SkillNames() => Files.Keys.Where(path => path.EndsWith("/SKILL.md",StringComparison.Ordinal))
        .Select(path => path.Split('/')[2]).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();

    internal static IEnumerable<Entry> SelectFiles(Manifest manifest,string[] modules,string[]? skills) =>
        manifest.Files.Where(entry => entry.Module != null && modules.Contains(entry.Module) &&
            (skills == null || SkillName(entry) is not { } name || skills.Contains(name)));

    internal static Package Select(Bundle kit, string[] requested,string[]? skills = null)
    {
        if (skills != null)
        {
            Require(skills.All(kit.Skills.ToHashSet(StringComparer.Ordinal).Contains),"A selected skill is absent from this release.");
            requested = kit.Options;
        }
        var modules = kit.ResolveModules(requested);
        var files = new ManagedFiles();
        foreach (var item in SelectFiles(kit.Data,modules,skills))
            files.Add(item.Path!,item.Sha256);
        return new(kit.Data.SchemaVersion,kit.Version,kit.Id,Bundle.Supported,requested,modules,files,
            [AdapterLayout.Describe("codex",files.Keys)])
        {
            Inventory = KitInventory.HasInventory(kit.Data.SchemaVersion) || kit.IncludedBase != null ? kit.Data : null,
            SelectedSkills = skills,
            IncludedBase = kit.IncludedBase
        };
    }

    // Ownership is many-to-one for shared files. Entry points are exclusive to one integration.
    internal void ValidateOwnership()
    {
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var exclusive = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var shared = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Require(Files.Keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() == Files.Count,
            "Ambiguous managed paths.");
        foreach (var adapter in Integrations)
        {
            Require(ids.Add(adapter.Id) && (SelectedSkills != null || KitInventory.HasInventory(SchemaVersion) || adapter.Entries.Length > 0) &&
                adapter.Shared.Distinct(StringComparer.OrdinalIgnoreCase).Count() == adapter.Shared.Length,
                "Ambiguous integration.");
            foreach (var path in adapter.Entries)
                Require(Files.ContainsKey(path) && exclusive.Add(path),"Ambiguous entry point.");
            foreach (var path in adapter.Shared)
            {
                Require(Files.ContainsKey(path),"Missing shared file.");
                shared.Add(path);
            }
        }
        Require(!shared.Overlaps(exclusive) && shared.Count + exclusive.Count == Files.Count,
            "Shared and exclusive ownership disagree.");
    }

    internal Adapter Resolve(string id, params string[] required)
    {
        ValidateOwnership();
        var adapter = Integrations.SingleOrDefault(a => a.Id == id)
            ?? throw new InvalidDataException($"Unknown integration {id}.");
        Require(required.All(adapter.Capabilities.Contains),$"Missing required capability for {id}.");
        return adapter;
    }

    // Pure ownership projection. File changes and activation remain separate decisions.
    internal Package Without(string id)
    {
        var retiring = Resolve(id);
        var remaining = Integrations.Where(a => a.Id != id).ToArray();
        var files = new ManagedFiles(Files);
        foreach (var path in retiring.Entries) files.Remove(path);
        foreach (var path in retiring.Shared)
            if (!remaining.Any(a => a.Shared.Contains(path))) files.Remove(path);
        var result = this with { Files = files, Integrations = remaining };
        result.ValidateOwnership();
        return result;
    }

    internal void ValidateActivation()
    {
        var includesInventory = KitInventory.HasInventory(SchemaVersion) || IncludedBase != null;
        Require((Inventory != null) == includesInventory && KitInventory.Supports(SchemaVersion) && Integrations.All(adapter => adapter != null) &&
            ToolIds().SequenceEqual(CodingTools.Normalize(ToolIds())),
            "Expected supported coding tool integrations in canonical order.");
        ValidateOwnership();
        foreach (var adapter in Integrations)
            Require(Encode(adapter).SequenceEqual(Encode(AdapterLayout.Describe(adapter.Id,Files.Keys))),"Unsupported integration contract.");
    }

    internal string[] ToolIds() => Integrations.Select(a => a.Id).ToArray();
}

// Only these generated IDs need to survive a restart while an installation is under review.
internal sealed record InstallationIdentity(Guid ProjectId,Guid AdoptionId);

// Binds a package to a project and adoption so updates cannot reuse another adoption's history.
internal sealed record Pin(int SchemaVersion, Guid ProjectId, Guid AdoptionId, Package Package)
{
    internal InstallationIdentity Identity => new(ProjectId,AdoptionId);
    internal string[] ToolIds => Package.ToolIds();
    internal string StartPath => KitInventory.StartPath(Package.SchemaVersion);
    internal string FrameworkVersion => Package.FrameworkVersion;
    internal string ManifestId => Package.ManifestId;
    internal string[] Requested => Package.Requested;
    internal string[] Modules => Package.Modules;
    internal SortedDictionary<string,string> Files => Package.Files;

    internal string[] ResolveModules(IEnumerable<string> modules) =>
        Bundle.ResolveModules(Package.Inventory?.Modules ?? Bundle.Legacy.Modules,modules);

    internal static Pin Create(Package package, Pin? previous = null,InstallationIdentity? proposed = null) =>
        new(2,previous?.ProjectId ?? proposed?.ProjectId ?? Guid.NewGuid(),
            previous?.AdoptionId ?? proposed?.AdoptionId ?? Guid.NewGuid(),package);

    internal static Pin? Read(byte[]? bytes)
    {
        if (bytes == null) return null;
        var pin = Decode<Pin>(bytes);
        Require(pin.SchemaVersion == 2 && pin.ProjectId != Guid.Empty && pin.AdoptionId != Guid.Empty &&
            pin.Package.Contracts == Bundle.Supported && Bundle.SupportedVersion(pin.FrameworkVersion) && IsHash(pin.ManifestId),
            "Unsupported version or module lock.");
        pin.Package.ValidateActivation();
        var inventory = pin.Package.Inventory;
        var embedded = Bundle.Embedded(pin.FrameworkVersion);
        pin.ValidateInventory(embedded);
        Require(!pin.Requested.Contains("core") && pin.Requested.SequenceEqual(pin.Requested.Distinct().Order(StringComparer.Ordinal)) &&
            pin.ResolveModules(pin.Requested).SequenceEqual(pin.Modules),"Invalid requested or resolved modules in the project lock.");
        var tools = pin.ToolIds;
        var catalog = inventory ?? Bundle.Legacy;
        var skills = pin.Package.SelectedSkills;
        if (skills != null)
        {
            var available = KitInventory.SkillModules(catalog.Modules);
            Require(skills.SequenceEqual(skills.Distinct().Order(StringComparer.Ordinal)) &&
                skills.All(name => name != null && available.TryGetValue(name,out var owner) && pin.Modules.Contains(owner)) &&
                (inventory == null || pin.Modules.ToHashSet(StringComparer.Ordinal).SetEquals(catalog.Modules.Keys)),
                "Invalid skill selection or missing standards in the project lock.");
        }
        var entries = Package.SelectFiles(catalog,pin.Modules,skills).ToArray();
        var owners = entries.SelectMany(entry => tools.Select(tool => AdapterLayout.Destination(entry.Path!,tool)));
        if (tools.Contains(CodingTools.ClaudeCode))
        {
            owners = owners.Append(AdapterLayout.Rule);
            Require(pin.Files.GetValueOrDefault(AdapterLayout.Rule) == Hash(AdapterLayout.RuleFor(pin.Package.SchemaVersion)),"Unknown Claude guidance.");
        }
        Require(pin.Files.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(owners) && pin.Files.Values.All(IsHash),
            "The project lock has missing or unrecognised files.");
        if (inventory != null)
            foreach (var entry in entries.Where(item => tools.Contains(CodingTools.Codex) ||
                !item.Path!.StartsWith(AdapterLayout.CodexPrefix,StringComparison.Ordinal)))
                Require(pin.Files[entry.Path!] == entry.Sha256,$"The project lock differs from the framework at {entry.Path}.");
        if (embedded != null && pin.Package.IncludedBase == null)
            Require(Encode(pin.Package).SequenceEqual(Encode(AdapterLayout.ForInstalled(embedded,pin.Package,tools).Package)),
                "The installed lock differs from the bundled version.");
        return pin;
    }

    private void ValidateInventory(Bundle? embedded)
    {
        if (Package.IncludedBase is { } original)
            Require(IsHash(original) && original != ManifestId && (embedded == null || original == embedded.Id),
                "Invalid locally revised framework identity.");
        if (Package.Inventory is not { } inventory) return;
        Require(inventory.SchemaVersion == Package.SchemaVersion && inventory.FrameworkVersion == FrameworkVersion &&
            Hash(KitInventory.EncodeDocument(inventory)) == ManifestId,"The receipt inventory differs from its manifest identity.");
        Bundle.ValidateManifest(inventory);
    }
}
