using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

internal record Contracts(int Manifest, int Project, int Policy, int Review, int Installer);
internal record Module(string[] Requires, string[] Skills);
internal record Entry(string Source, string? Module, string? Path, string Sha256);
internal record Manifest(int SchemaVersion, string FrameworkVersion, Contracts Contracts, string MinimumPowerShell,
    Dictionary<string, Module> Modules, Entry[] Files, string[] Retired);
internal record Catalog(string FrameworkVersion, int SchemaVersion, Contracts Contracts, string MinimumPowerShell,
    Dictionary<string, Module> Modules);
internal record Profile(int SchemaVersion, string[] Modules, string VerificationAdapter,
    string InteractiveTests, string IndependentReview, bool FinalRequiresFull = false);

public sealed class Bundle
{
    private static readonly Lazy<Bundle> Default = new(() => new Bundle(null));
    public static Bundle BuiltIn => Default.Value;
    public static Bundle Open(string manifestPath) => new(Path.GetFullPath(manifestPath));
    public string? Source { get; }
    public string Version => Data.FrameworkVersion;
    public string Id { get; }
    public string[] Options => Data.Modules.Keys.Where(m => m != "core").Order(StringComparer.Ordinal).ToArray();
    internal Manifest Data { get; }
    internal Dictionary<string, byte[]> Files { get; } = new(StringComparer.Ordinal);
    internal static readonly Contracts Supported = new(1,1,1,2,1);

    internal static byte[] Resource(string name)
    {
        var assembly = typeof(Bundle).Assembly;
        var key = assembly.GetManifestResourceNames().SingleOrDefault(n => n.Replace('\\','/') == name)
                  ?? throw new InvalidDataException($"Missing bundled file {name}.");
        using var input = assembly.GetManifestResourceStream(key)!;
        using var output = new MemoryStream();
        input.CopyTo(output);
        return Normalize(output.ToArray());
    }

    // Only the reviewed destination and source pairs can become managed files.
    internal static readonly Manifest Baseline = Decode<Manifest>(Resource("manifest.json"));
    internal static readonly Dictionary<string,Entry> Owners = Baseline.Files
        .Where(e => e.Path != null).ToDictionary(e => e.Path!, StringComparer.Ordinal);

    private static readonly byte[] AlphaManifest = Resource("0.1.0-alpha.1.manifest.json");
    internal static readonly Manifest Alpha = Decode<Manifest>(AlphaManifest);
    internal static readonly string AlphaManifestId = Hash(AlphaManifest);
    internal static readonly Dictionary<string,Entry> AlphaOwners = Alpha.Files
        .Where(e => e.Path != null).ToDictionary(e => e.Path!, StringComparer.Ordinal);

    // The 0.x packages and their saved rollback records predate the managed license.
    internal static Manifest LayoutFor(string version) =>
        version.StartsWith("0.",StringComparison.Ordinal) ? Alpha : Baseline;

    private Bundle(string? source)
    {
        Source = source;
        var folder = source == null ? null : Root(Path.GetDirectoryName(source)!);
        if (source != null) Require(Path.GetFileName(source) == "manifest.json", "Choose the kit's manifest.json.");
        byte[] Load(string name) => folder == null ? Resource(name) :
            Read(folder, name) ?? throw new InvalidDataException($"Missing kit file {name}.");
        var bytes = Load("manifest.json");
        Data = Decode<Manifest>(bytes);
        Id = Hash(bytes);
        Require(Data.SchemaVersion == 1 && Data.Contracts == Supported && Data.MinimumPowerShell == "7.4" &&
                ValidVersion(Version), "Unsupported release or contract version.");
        Require(Data.Retired.Distinct().Count() == Data.Retired.Length &&
                Data.Retired.All(p => Owners.TryGetValue(p, out var item) && item.Module != "core"),
                "Invalid retirement or attempted retirement of a core file.");
        var layout = LayoutFor(Version);
        var expected = layout.Files.Where(e => e.Path == null || !Data.Retired.Contains(e.Path))
            .ToDictionary(e => e.Source);
        foreach (var entry in Data.Files)
        {
            if (!expected.Remove(entry.Source, out var spec) || entry.Path != spec.Path || entry.Module != spec.Module)
                throw new InvalidDataException($"Unknown or duplicate ownership in {entry.Source}.");
            var content = Load(entry.Source);
            Require(Hash(content) == entry.Sha256, $"Content differs from the manifest in {entry.Source}.");
            if (entry.Path != null)
            {
                Require(TextHash(content) == entry.Sha256, $"Noncanonical release text in {entry.Source}.");
                Files.Add(entry.Path, content);
            }
            if (entry.Source == "framework/installer.json")
                Require(entry.Sha256 == spec.Sha256, "The installer contract has changed.");
        }
        Require(expected.Count == 0, "Incomplete kit. A missing file needs an explicit retirement.");
        var catalog = Decode<Catalog>(Files[".agents/framework/catalog.json"]);
        Require(catalog.SchemaVersion == 1 && catalog.Contracts == Supported && catalog.FrameworkVersion == Version &&
            catalog.MinimumPowerShell == Data.MinimumPowerShell &&
            Encode(catalog.Modules).SequenceEqual(Encode(Data.Modules)), "The module catalogue and manifest disagree.");
        foreach (var pair in layout.Modules)
        {
            var owned = layout.Files.Where(e => e.Module == pair.Key).ToArray();
            var removed = owned.Count(e => Data.Retired.Contains(e.Path!));
            Require(removed == owned.Length ? !Data.Modules.ContainsKey(pair.Key) :
                removed == 0 && Data.Modules.TryGetValue(pair.Key, out var def) && Encode(def).SequenceEqual(Encode(pair.Value)),
                $"Incomplete or incompatible module {pair.Key}.");
        }
        Require(Data.Modules.Keys.All(layout.Modules.ContainsKey), "Unknown technology module.");
        ResolveModules(Data.Modules.Keys);
        if (Version == Baseline.FrameworkVersion)
            Require(Id == Hash(Resource("manifest.json")), "The bundled version has a different identity.");
    }

    internal static bool ValidVersion(string version) =>
        Regex.IsMatch(version, @"\A(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-(?:alpha|beta|rc)\.(0|[1-9]\d*))?\z")
        && System.Version.TryParse(version.Split('-')[0], out _)
        && (!version.Contains('-') || int.TryParse(version.Split('.')[^1], out _));

    internal static int CompareVersions(string left, string right)
    {
        var a = left.Split('-');
        var b = right.Split('-');
        int result = System.Version.Parse(a[0]).CompareTo(System.Version.Parse(b[0]));
        if (result != 0) return result;
        if (a.Length != b.Length) return b.Length.CompareTo(a.Length);
        if (a.Length == 1) return 0;
        var x = a[1].Split('.');
        var y = b[1].Split('.');
        int label = string.CompareOrdinal(x[0], y[0]);
        return label != 0 ? label : int.Parse(x[1]).CompareTo(int.Parse(y[1]));
    }

    public string[] ResolveModules(IEnumerable<string> modules)
    {
        var result = new SortedSet<string>(StringComparer.Ordinal);
        void Add(string name)
        {
            if (!Data.Modules.TryGetValue(name, out var module)) throw new InvalidDataException($"Unavailable module {name}.");
            if (result.Add(name)) foreach (var dependency in module.Requires) Add(dependency);
        }
        Add("core");
        foreach (var name in modules) Add(name);
        return result.ToArray();
    }

    internal Bundle Recheck()
    {
        if (Source == null) return this;
        var current = Open(Source);
        Require(current.Id == Id, "The kit changed. Select it again and review a new preview.");
        return current;
    }
}
