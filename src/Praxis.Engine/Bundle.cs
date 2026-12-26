using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Records project-owned module and verification choices so updates preserve local policy.
internal record Profile(int SchemaVersion, string[] Modules, string VerificationGuide,
    string InteractiveTests, string IndependentReview, bool FinalRequiresFull = false);

// Verifies kit content and resolves module dependencies before Manager plans any writes.
public sealed class Bundle
{
    private const string Compatibility = "compatibility/";
    private static readonly Lazy<Bundle> Default = new(() => new Bundle(null));
    private static readonly Lazy<Bundle> Original = new(() => new Bundle(null,Compatibility));
    public static Bundle BuiltIn => Default.Value;
    // Read and validate the whole selected kit before allowing it to supply project content.
    /// <summary>Opens a local manifest and checks the release inventory, ownership and file digests.</summary>
    public static Bundle Open(string manifestPath) => new(Path.GetFullPath(manifestPath));
    public string? Source { get; }
    public string Version => Data.FrameworkVersion;
    public string Id { get; }
    public string[] Options => Data.Modules.Keys.Where(m => m != "core").Order(StringComparer.Ordinal).ToArray();
    public string[] Skills => FrameworkInventory.SkillModules(Data.Modules).Keys.Order(StringComparer.Ordinal).ToArray();
    internal Manifest Data { get; }
    internal byte[] ManifestBytes { get; }
    internal Dictionary<string,byte[]> Sources { get; } = new(StringComparer.Ordinal);
    internal Dictionary<string, byte[]> Files { get; } = new(StringComparer.Ordinal);
    internal static readonly Contracts Supported = Contracts.Current;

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

    // The oldest supported ownership contract is independent of the kit offered for new installations.
    private static readonly byte[] DefaultManifest = Resource("manifest.json");
    private static readonly string DefaultVersion = Decode<Manifest>(DefaultManifest).FrameworkVersion;
    private static readonly string CompatibilityVersion = typeof(Bundle).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == "FrameworkCompatibilityVersion").Value!;
    private static readonly byte[] CompatibilityManifest = DefaultVersion == CompatibilityVersion
        ? DefaultManifest : Resource(Compatibility + "manifest.json");
    internal static readonly Manifest Baseline = Decode<Manifest>(CompatibilityManifest);
    internal static readonly Dictionary<string,Entry> Owners = Baseline.Files
        .Where(e => e.Path != null).ToDictionary(e => e.Path!, StringComparer.Ordinal);

    // Only the version range is checked here. Loading must still establish compatibility and integrity.
    public static bool SupportedVersion(string version) =>
        ValidVersion(version) && version.StartsWith("1.",StringComparison.Ordinal) &&
        CompareVersions(version,Baseline.FrameworkVersion) >= 0;

    private static string? EmbeddedId(string version) =>
        version == DefaultVersion ? Hash(DefaultManifest) :
        version == Baseline.FrameworkVersion ? Hash(CompatibilityManifest) : null;

    internal static Bundle? Embedded(string version) =>
        version == DefaultVersion ? BuiltIn :
        version == Baseline.FrameworkVersion ? Original.Value : null;

    private Bundle(string? source,string resourcePrefix = "") : this(source,SourceReader(source,resourcePrefix)) { }

    private static Func<string,byte[]> SourceReader(string? source,string resourcePrefix)
    {
        if (source == null) return name => Resource(resourcePrefix + name);
        Require(Path.GetFileName(source) == "manifest.json", "Choose the kit's manifest.json.");
        var folder = Root(Path.GetDirectoryName(source)!);
        return name => Read(folder,name) ?? throw new InvalidDataException($"Missing kit file {name}.");
    }

    private Bundle(string? source,Func<string,byte[]> load)
    {
        Source = source;
        ManifestBytes = load("manifest.json");
        Data = Decode<Manifest>(ManifestBytes);
        Id = Hash(ManifestBytes);
        ValidateManifest(Data);
        if (Data.SchemaVersion == FrameworkInventory.Version)
        {
            Require(ManifestBytes.AsSpan().SequenceEqual(FrameworkInventory.EncodeDocument(Data)),"Expected a canonical framework manifest.");
            if (source != null)
                Require(FrameworkInventory.FilesAt(Path.GetDirectoryName(source)!).ToHashSet(StringComparer.Ordinal)
                    .SetEquals(Data.Files.Select(file => file.Source).Append("manifest.json")),"Unexpected or missing framework files.");
        }
        foreach (var entry in Data.Files)
        {
            var content = load(entry.Source);
            Require(Hash(content) == entry.Sha256, $"Content differs from the manifest in {entry.Source}.");
            // The kit builder requires canonical UTF-8 for every source. A valid
            // digest alone cannot establish that the referenced guidance is readable.
            var text = Utf8.GetString(content);
            Require(!string.IsNullOrWhiteSpace(text) && text[0] != '\uFEFF' && !text.Contains('\r') && !text.Contains('\0'),
                $"Empty or noncanonical release text in {entry.Source}.");
            if (entry.Path != null)
            {
                ValidateManagedContent(entry.Source,entry.Path,content,text);
                Files.Add(entry.Path, content);
            }
            else if (entry.Source == "catalog.json")
                ValidateCatalogue(content);
            Sources.Add(entry.Source,content);
        }
        if (EmbeddedId(Version) is { } embedded)
            Require(Id == embedded, "The bundled version has a different identity.");
    }

    internal static Bundle Assemble(Manifest manifest,IReadOnlyDictionary<string,byte[]> files) =>
        new(null,name => name == "manifest.json" ? FrameworkInventory.EncodeDocument(manifest) : files[name]);

    internal static void ValidateManifest(Manifest manifest)
    {
        Require(manifest.SchemaVersion is 1 or FrameworkInventory.Version && manifest.Contracts == Supported &&
            SupportedVersion(manifest.FrameworkVersion),"Unsupported release or contract version.");
        if (manifest.SchemaVersion == FrameworkInventory.Version)
        {
            FrameworkInventory.Validate(manifest);
            return;
        }
        Require(manifest.Retired.Distinct().Count() == manifest.Retired.Length &&
                manifest.Retired.All(path => Owners.TryGetValue(path,out var item) && item.Module != "core"),
                "Invalid retirement or attempted retirement of a core file.");
        var expected = Baseline.Files.Where(entry => entry.Path == null || !manifest.Retired.Contains(entry.Path))
            .ToDictionary(entry => entry.Source,StringComparer.Ordinal);
        foreach (var entry in manifest.Files)
            Require(expected.Remove(entry.Source,out var spec) && entry.Path == spec.Path && entry.Module == spec.Module,
                $"Unknown or duplicate ownership in {entry.Source}.");
        Require(expected.Count == 0,"Incomplete kit. A missing file needs an explicit retirement.");
        foreach (var pair in Baseline.Modules)
        {
            var owned = Baseline.Files.Where(e => e.Module == pair.Key).ToArray();
            var removed = owned.Count(e => manifest.Retired.Contains(e.Path!));
            Require(removed == owned.Length ? !manifest.Modules.ContainsKey(pair.Key) :
                removed == 0 && manifest.Modules.TryGetValue(pair.Key,out var def) && Encode(def).SequenceEqual(Encode(pair.Value)),
                $"Incomplete or incompatible module {pair.Key}.");
        }
        Require(manifest.Modules.Keys.All(Baseline.Modules.ContainsKey),"Unknown technology module.");
        ResolveModules(manifest.Modules,manifest.Modules.Keys);
    }

    private void ValidateCatalogue(byte[] content)
    {
        var catalog = Decode<Catalog>(content);
        Require(catalog.SchemaVersion == Data.SchemaVersion && catalog.Contracts == Supported && catalog.FrameworkVersion == Version &&
            Encode(catalog.Modules).SequenceEqual(Encode(Data.Modules)), "The module catalogue and manifest disagree.");
    }

    private static void ValidateManagedContent(string source,string path,byte[] content,string text)
    {
        if (path.EndsWith("/SKILL.md",StringComparison.Ordinal))
        {
            var name = path.Split('/')[2];
            Require(LegacySkills.DeclaredName(content,requireDescription:true) == name,$"The declared skill name does not match {path}.");
            Require(text.StartsWith($"---\nname: {name}\ndescription: ",StringComparison.Ordinal) &&
                Regex.IsMatch(text,@"\A---\nname: [a-z][a-z0-9-]*\ndescription: [^\s\n][^\n]*\n---\n",RegexOptions.NonBacktracking) &&
                Regex.IsMatch(text,@"\]\(\.\./\.\./framework/start\.md(?:#[^)]*)?\)",RegexOptions.NonBacktracking) &&
                Regex.IsMatch(text,@"(?:^|[\s`(])references/project-guidance\.md(?:$|[\s`)]|\.(?:\s|$))",RegexOptions.NonBacktracking),
                $"Incomplete skill header or project guidance in {path}.");
        }
        if (path.EndsWith(".schema.json",StringComparison.Ordinal))
        {
            // These schemas implement the exact project and review contracts
            // declared in Supported. Allow JSON formatting, not contract drift.
            try
            {
                Require(JsonElement.DeepEquals(Decode<JsonElement>(content),Decode<JsonElement>(Resource(source))),
                    $"Unsupported schema contract in {path}.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException($"Invalid schema in {path}.",error);
            }
        }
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

    // Include required dependencies even when the caller supplied only the optional module names.
    public string[] ResolveModules(IEnumerable<string> modules) => ResolveModules(Data.Modules,modules);

    internal static string[] ResolveModules(Dictionary<string,Module> catalogue,IEnumerable<string> modules)
    {
        var result = new SortedSet<string>(StringComparer.Ordinal);
        void Add(string name)
        {
            if (!catalogue.TryGetValue(name, out var module)) throw new InvalidDataException($"Unavailable module {name}.");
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
