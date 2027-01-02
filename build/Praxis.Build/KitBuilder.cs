using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Praxis.Engine;
using static Praxis.Engine.KitInventory;

namespace Praxis.Build;

// The compiler has no dependency on Manager or a previously embedded kit.
// Source and archived kits use the same relative names and canonical text.
internal sealed class KitBuilder
{
    private static readonly UTF8Encoding Utf8 = new(false,true);
    private readonly SortedDictionary<string,byte[]> files = new(StringComparer.Ordinal);
    public string Version { get; }
    public string Id => Digest(files["manifest.json"]);
    private static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    // Binds a version to its manifest so the archive can detect replacement.
    private sealed record Release(string Version,string ManifestId);
    // Lists frozen releases for validation before extending the archive.
    private sealed record Index(int SchemaVersion,Release[] Kits);

    private static void Plain(string path)
    {
        if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
            throw new InvalidDataException($"Linked input or destination {path}.");
    }

    internal static IEnumerable<string> Inventory(string root)
    {
        Plain(root);
        foreach (var path in Directory.EnumerateFileSystemEntries(root))
        {
            Plain(path);
            if (Directory.Exists(path))
            {
                foreach (var child in Inventory(path)) yield return child;
            }
            else yield return path;
        }
    }

    private static byte[] Text(string path)
    {
        Plain(path);
        var text = Utf8.GetString(File.ReadAllBytes(path)).ReplaceLineEndings("\n");
        if (string.IsNullOrWhiteSpace(text) || text[0] == '\uFEFF' || text.Contains('\0'))
            throw new InvalidDataException($"Invalid text in {path}.");
        return Utf8.GetBytes(text);
    }

    private static byte[] ReadSource(string folder,string source)
    {
        var bytes = Text(Path.Combine(folder,source));
        if (source is not ("guidance/project.schema.json" or "guidance/review.schema.json")) return bytes;
        using var baseline = typeof(KitBuilder).Assembly.GetManifestResourceStream(source)
            ?? throw new InvalidDataException($"Missing approved schema {source}.");
        using var approved = new MemoryStream();
        baseline.CopyTo(approved);
        ValidateSchema(source,bytes,approved.ToArray());
        return bytes;
    }

    // Read the complete authoring inventory and fail on unrecognised or missing inputs.
    public static KitBuilder Read(string root) => new(Path.GetFullPath(root));

    private KitBuilder(string root)
    {
        var folder = Path.Combine(root,"framework");
        var paths = Inventory(folder).Select(p => Path.GetRelativePath(folder,p).Replace('\\','/')).ToArray();
        var catalog = JsonSerializer.Deserialize<Catalog>(Text(Path.Combine(folder,"catalog.json")),Json)
            ?? throw new InvalidDataException("Empty framework catalogue.");
        Version = catalog.FrameworkVersion;
        if (catalog.Contracts != Contracts.Current || !Supports(catalog.SchemaVersion) ||
            !Regex.IsMatch(Version,@"\A1\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z") ||
            !System.Version.TryParse(Version,out _))
            throw new InvalidDataException("Invalid catalogue or release version.");
        if (HasInventory(catalog.SchemaVersion))
        {
            foreach (var path in paths) files.Add(path,ReadSource(folder,path));
            var manifest = Describe(catalog,files.Select(file => KeyValuePair.Create(file.Key,Digest(file.Value))));
            foreach (var entry in manifest.Files.Where(entry => entry.Source.EndsWith("/SKILL.md",StringComparison.Ordinal)))
                KitInventory.ValidateSkill(catalog.SchemaVersion,entry.Path!,Utf8.GetString(files[entry.Source]));
            var destinations = manifest.Files.Where(entry => entry.Path != null)
                .ToDictionary(entry => entry.Path!,entry => files[entry.Source],StringComparer.Ordinal);
            if (catalog.SchemaVersion == Topics) TopicIndex.Validate(destinations);
            MarkdownAnchors.CheckClientLayouts(catalog.SchemaVersion,destinations);
            MarkdownAnchors.CheckTargets(destinations);
            files.Add("manifest.json",EncodeDocument(manifest));
            return;
        }
        var owners = LegacyOwnership(catalog.Modules);
        if (!owners.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(paths))
            throw new InvalidDataException("Incomplete or unexpected framework files: " +
                string.Join(", ",owners.Keys.Except(paths).Concat(paths.Except(owners.Keys))));
        var entries = new List<Entry>();
        foreach (var (source,(module,destination)) in owners.OrderBy(p => p.Key,StringComparer.Ordinal))
        {
            var bytes = ReadSource(folder,source);
            if (source.EndsWith("/SKILL.md",StringComparison.Ordinal))
                ValidateLegacySkill(source,bytes);
            files.Add(source,bytes);
            entries.Add(new(source,module,destination,Digest(bytes)));
        }
        files.Add("manifest.json",EncodeDocument(new Manifest(catalog.SchemaVersion,Version,Contracts.Current,catalog.Modules,entries.ToArray(),[])));
    }

    private static void ValidateLegacySkill(string source,byte[] bytes)
    {
        var name = source.Split('/')[1];
        var skill = Utf8.GetString(bytes);
        if (!skill.StartsWith($"---\nname: {name}\ndescription: ",StringComparison.Ordinal) ||
            !skill.Contains("](../../framework/start.md)",StringComparison.Ordinal) ||
            !skill.Contains("references/project-guidance.md",StringComparison.Ordinal))
            throw new InvalidDataException($"Missing skill contract in {source}.");
    }

    // Schema 1 archives use fixed paths and preserve their original inventory and ordering.
    private static Dictionary<string,(string? Module,string? Destination)> LegacyOwnership(Dictionary<string,Module> modules)
    {
        var owners = new Dictionary<string,(string?,string?)>(StringComparer.Ordinal)
        {
            ["LICENSE"] = ("core",".agents/framework/LICENSE"),
            ["catalog.json"] = (null,null),
            ["skills/code-review/references/code-review-checks.md"] = ("core",".agents/skills/code-review/references/code-review-checks.md")
        };
        foreach (var name in new[] {"start.md","policy.md","standards.md","project.schema.json","review.schema.json"})
            owners.Add($"guidance/{name}",("core",$".agents/framework/{name}"));
        var visiting = new HashSet<string>();
        var done = new HashSet<string>();
        void Visit(string name)
        {
            if (done.Contains(name)) return;
            if (!visiting.Add(name) || !modules.TryGetValue(name,out var module) ||
                !Regex.IsMatch(name,@"\A[a-z][a-z-]*\z") || module.Requires.Distinct().Count() != module.Requires.Length)
                throw new InvalidDataException($"Invalid, cyclic or missing module {name}.");
            foreach (var parent in module.Requires) Visit(parent);
            if (name != "core")
                owners.Add($"guidance/modules/{name}.md",(name,$".agents/framework/modules/{name}.md"));
            foreach (var skill in module.Skills)
            {
                if (!Regex.IsMatch(skill,@"\A[a-z][a-z-]*\z")) throw new InvalidDataException("Invalid skill name.");
                owners.Add($"skills/{skill}/SKILL.md",(name,$".agents/skills/{skill}/SKILL.md"));
            }
            visiting.Remove(name);
            done.Add(name);
        }
        Visit("core");
        foreach (var name in modules.Keys) Visit(name);
        return owners;
    }

    // Check both the paths and the exact canonical bytes so an added file cannot evade the digest checks.
    public void Verify(string path)
    {
        var names = Inventory(path).Select(file => Path.GetRelativePath(path,file).Replace('\\','/'));
        if (!files.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(names))
            throw new InvalidDataException($"Different file inventory in {path}.");
        foreach (var (name,bytes) in files)
            if (!File.ReadAllBytes(Path.Combine(path,name)).AsSpan().SequenceEqual(bytes))
                throw new InvalidDataException($"Different contents in {path}/{name}. Use a fresh release version.");
    }

    // Stage a new kit beside its destination. An existing version must already match exactly.
    public void Save(string path)
    {
        if (Directory.Exists(path)) { Verify(path); return; }
        var parent = Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        Plain(parent.FullName);
        var stage = parent.CreateSubdirectory(".stage-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var (name,bytes) in files)
            {
                var file = Path.Combine(stage.FullName,name);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllBytes(file,bytes);
            }
            Verify(stage.FullName);
            Directory.Move(stage.FullName,path);
        }
        finally { if (Directory.Exists(stage.FullName)) stage.Delete(true); }
    }

    // Verify each archived skill before reporting its history so local edits cannot masquerade as releases.
    public static void History(string directory,string skill)
    {
        if (!IsSkillName(skill)) throw new ArgumentException("Invalid skill name.");
        Plain(directory);
        var index = ReadIndex(Path.Combine(directory,"index.json"));
        var rows = new List<string>();
        foreach (var release in index.Kits)
        {
            var folder = Path.Combine(directory,release.Version);
            Plain(folder);
            var path = Path.Combine(folder,"manifest.json");
            Plain(path);
            var bytes = File.ReadAllBytes(path);
            if (Digest(bytes) != release.ManifestId) throw new InvalidDataException($"Changed manifest {path}.");
            var kit = JsonSerializer.Deserialize<Manifest>(bytes,Json)!;
            if (kit.FrameworkVersion != release.Version) throw new InvalidDataException($"Unexpected version in {path}.");
            var entries = kit.Files.Where(f => f.Source.StartsWith($"skills/{skill}/",StringComparison.Ordinal))
                .OrderBy(f => f.Source,StringComparer.Ordinal).ToArray();
            if (entries.Length == 0) continue;
            var skillFolder = Path.Combine(folder,"skills",skill);
            Plain(Path.Combine(folder,"skills"));
            var actual = Inventory(skillFolder).ToDictionary(file => Path.GetRelativePath(folder,file).Replace('\\','/'),
                StringComparer.Ordinal);
            if (!actual.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(entries.Select(file => file.Source)))
                throw new InvalidDataException($"Different file inventory in {skillFolder}.");
            foreach (var entry in entries)
                if (Digest(File.ReadAllBytes(actual[entry.Source])) != entry.Sha256)
                    throw new InvalidDataException($"Different contents in {Path.Combine(folder,entry.Source)}.");
            var identity = string.Join('\n',entries.Select(f => $"{f.Source}={f.Sha256}"));
            rows.Add($"{release.Version}  {Digest(Utf8.GetBytes(identity))}  {entries.Length} files  {path}");
        }
        if (rows.Count == 0) throw new InvalidDataException($"No archived skill named {skill}.");
        foreach (var row in rows) Console.WriteLine(row);
    }

    private static Index ReadIndex(string path,byte[]? original = null)
    {
        Plain(path);
        var index = JsonSerializer.Deserialize<Index>(original ?? File.ReadAllBytes(path),Json)!;
        if (index.SchemaVersion != 1 || index.Kits.DistinctBy(k => k.Version).Count() != index.Kits.Length ||
            index.Kits.Any(k => !Regex.IsMatch(k.Version,@"\A1\.[0-9]+\.[0-9]+\z") ||
                !Regex.IsMatch(k.ManifestId,@"\A[0-9A-F]{64}\z")))
            throw new InvalidDataException("Invalid release index.");
        return index;
    }

    internal static void VerifyIndexedManifest(string directory,string version)
    {
        Plain(directory);
        var index = ReadIndex(Path.Combine(directory,"index.json"));
        var release = index.Kits.SingleOrDefault(kit => kit.Version == version)
            ?? throw new InvalidDataException($"The approved index has no framework {version}.");
        var folder = Path.Combine(directory,release.Version);
        Plain(folder);
        var manifest = Path.Combine(folder,"manifest.json");
        Plain(manifest);
        if (Digest(File.ReadAllBytes(manifest)) != release.ManifestId)
            throw new InvalidDataException($"The framework {version} manifest differs from the approved index.");
    }

    // Verification is read-only. Publishing can add a version but never replace a different release.
    public void Archive(string directory,bool publish)
    {
        if (publish) Directory.CreateDirectory(directory);
        Plain(directory);
        var indexPath = Path.Combine(directory,"index.json");
        var kit = Path.Combine(directory,Version);
        var original = File.Exists(indexPath) ? File.ReadAllBytes(indexPath) : null;
        var index = original == null ? new Index(1,[]) : ReadIndex(indexPath,original);
        var entry = new Release(Version,Id);
        if (index.Kits.Any(k => k.Version == Version))
        {
            if (!index.Kits.Contains(entry)) throw new InvalidDataException("Release version already used.");
            Verify(kit);
            return;
        }
        if (!publish) throw new InvalidDataException("Missing release.");
        var pending = Path.Combine(directory,".publish");
        using (var guard = new FileStream(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose))
        {
            if (original == null ? File.Exists(indexPath) : !File.ReadAllBytes(indexPath).SequenceEqual(original))
                throw new IOException("Index changed. Retry.");
            Save(kit);
            var temp = Path.Combine(directory,".index-" + Guid.NewGuid().ToString("N"));
            try
            {
                File.WriteAllBytes(temp,EncodeDocument(index with { Kits = [.. index.Kits,entry] }));
                File.Move(temp,indexPath,original != null);
            }
            finally { File.Delete(temp); }
        }
        Archive(directory,publish:false);
    }
}
