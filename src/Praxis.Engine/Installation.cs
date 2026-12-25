using static Praxis.Engine.Storage;

namespace Praxis.Engine;

internal sealed record Adapter(string Id, string Version, string[] Capabilities, string[] Entries, string[] Shared);

// The JSON reader must reconstruct the same ordering as the writer, regardless of Windows locale.
internal sealed class ManagedFiles() : SortedDictionary<string,string>(StringComparer.Ordinal)
{
    internal ManagedFiles(ManagedFiles source) : this()
    {
        foreach (var item in source) Add(item.Key,item.Value);
    }
}

internal sealed record Package(int SchemaVersion, string FrameworkVersion, string ManifestId, Contracts Contracts,
    string[] Requested, string[] Modules, ManagedFiles Files, Adapter[] Integrations)
{
    internal static Package Select(Bundle kit, string[] requested)
    {
        var modules = kit.ResolveModules(requested);
        var files = new ManagedFiles();
        foreach (var item in kit.Data.Files.Where(e => e.Module != null && modules.Contains(e.Module)))
            files.Add(item.Path!,item.Sha256);
        return new(1,kit.Version,kit.Id,Bundle.Supported,requested,modules,files,[AdapterLayout.Describe("codex",files.Keys)]);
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
            Require(ids.Add(adapter.Id) && adapter.Entries.Length > 0 &&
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
        Require(SchemaVersion == 1 && ToolIds().SequenceEqual(CodingTools.Normalize(ToolIds())),
            "Expected supported coding tool integrations in canonical order.");
        ValidateOwnership();
        foreach (var adapter in Integrations)
            Require(Encode(adapter).SequenceEqual(Encode(AdapterLayout.Describe(adapter.Id,Files.Keys))),"Unsupported integration contract.");
    }

    internal string[] ToolIds() => Integrations.Select(a => a.Id).ToArray();
}

internal sealed record Pin(int SchemaVersion, Guid ProjectId, Guid AdoptionId, Package Package)
{
    internal string[] ToolIds => Package.ToolIds();
    internal string FrameworkVersion => Package.FrameworkVersion;
    internal string ManifestId => Package.ManifestId;
    internal string[] Requested => Package.Requested;
    internal string[] Modules => Package.Modules;
    internal SortedDictionary<string,string> Files => Package.Files;

    internal static Pin Create(Package package, Pin? previous = null) =>
        new(2,previous?.ProjectId ?? Guid.NewGuid(),previous?.AdoptionId ?? Guid.NewGuid(),package);

    internal static Pin? Read(byte[]? bytes)
    {
        if (bytes == null) return null;
        var pin = Decode<Pin>(bytes);
        Require(pin.SchemaVersion == 2 && pin.ProjectId != Guid.Empty && pin.AdoptionId != Guid.Empty &&
            pin.Package.Contracts == Bundle.Supported && Bundle.SupportedVersion(pin.FrameworkVersion) &&
            IsHash(pin.ManifestId) && !pin.Requested.Contains("core") &&
            pin.Requested.SequenceEqual(pin.Requested.Distinct().Order(StringComparer.Ordinal)) &&
            Bundle.BuiltIn.ResolveModules(pin.Requested).SequenceEqual(pin.Modules),"Unsupported version or module lock.");
        pin.Package.ValidateActivation();
        var tools = pin.ToolIds;
        var owners = Bundle.Baseline.Files.Where(entry => entry.Module != null && pin.Modules.Contains(entry.Module))
            .SelectMany(entry => tools.Select(tool => AdapterLayout.Destination(entry.Path!,tool)));
        if (tools.Contains(CodingTools.ClaudeCode))
        {
            owners = owners.Append(AdapterLayout.Rule);
            Require(pin.Files.GetValueOrDefault(AdapterLayout.Rule) == Hash(AdapterLayout.RuleBytes),"Unknown Claude guidance.");
        }
        Require(pin.Files.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(owners) && pin.Files.Values.All(IsHash),
            "The project lock has missing or unrecognised files.");
        if (pin.FrameworkVersion == Bundle.BuiltIn.Version)
            Require(Encode(pin.Package).SequenceEqual(Encode(AdapterLayout.For(Bundle.BuiltIn,pin.Requested,tools).Package)),
                "The installed lock differs from the bundled version.");
        return pin;
    }
}
