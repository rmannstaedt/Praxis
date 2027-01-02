using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace Praxis.Engine;

// Identifies schema versions separately so incompatible kits are rejected before use.
internal record Contracts(int Manifest, int Project, int Policy, int Review, int Installer)
{
    internal static readonly Contracts Current = new(1,2,1,2,1);
}

// Groups skills and prerequisites so project selections can be expanded.
internal record Module(string[] Requires, string[] Skills);
// Connects a kit source to its destination and digest for ownership checks.
internal record Entry(string Source, string? Module, string? Path, string Sha256);
// Describes released and retired paths to distinguish removal from corruption.
internal record Manifest(int SchemaVersion, string FrameworkVersion, Contracts Contracts,
    Dictionary<string, Module> Modules, Entry[] Files, string[] Retired);
// Declares module composition and contract versions for framework construction.
internal record Catalog(string FrameworkVersion, int SchemaVersion, Contracts Contracts,
    Dictionary<string, Module> Modules);

// Defines the versioned inventory independently of the release that ships with Manager.
internal static class KitInventory
{
    internal const int Topics = 3;
    internal const string TopicRoot = ".agents/guidance/";
    internal const string LegacyRoot = ".agents/framework/";
    internal static string GuidanceRoot(int schema) => schema == Topics ? TopicRoot : LegacyRoot;
    internal static string StartPath(int schema) => GuidanceRoot(schema) + "start.md";
    internal static bool HasInventory(int schema) => schema is 2 or Topics;
    internal static bool Supports(int schema) => schema == 1 || HasInventory(schema);
    internal static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true,
        WriteIndented = true, NewLine = "\n"
    };

    private static readonly Dictionary<string,string[]> Dependencies = new(StringComparer.Ordinal)
    {
        ["core"] = [], ["database"] = ["core"], ["dotnet"] = ["core"], ["durable-files"] = ["core"],
        ["services"] = ["core"], ["sqlite"] = ["database"], ["sqlserver"] = ["database"], ["ui"] = ["core"],
        ["wpf"] = ["dotnet","ui"]
    };

    internal static byte[] EncodeDocument<T>(T value) => [..JsonSerializer.SerializeToUtf8Bytes(value,Json),10];

    // Both authoring routes must keep the schema associated with the supported contract.
    internal static void ValidateSchema(string path,byte[] content,byte[] approved)
    {
        var options = new JsonDocumentOptions { AllowDuplicateProperties = false };
        try
        {
            using var actual = JsonDocument.Parse(content,options);
            using var expected = JsonDocument.Parse(approved,options);
            Require(JsonElement.DeepEquals(actual.RootElement,expected.RootElement),$"Unsupported schema contract in {path}.");
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"Invalid schema in {path}.",error);
        }
    }

    internal static void ValidateSkill(int schema,string path,string text)
    {
        var name = path.Split('/')[2];
        Require(DeclaredSkillName(text,requireDescription:true) == name,$"The declared skill name does not match {path}.");
        Require(text.StartsWith($"---\nname: {name}\ndescription: ",StringComparison.Ordinal) &&
            Regex.IsMatch(text,@"\A---\nname: [a-z][a-z0-9-]*\ndescription: [^\s\n][^\n]*\n---\n",RegexOptions.NonBacktracking) &&
            Regex.IsMatch(text,$@"\]\(\.\./\.\./{(schema == Topics ? "guidance" : "framework")}/start\.md(?:#[^)]*)?\)",RegexOptions.NonBacktracking) &&
            Regex.IsMatch(text,@"(?:^|[\s`(])references/project-guidance\.md(?:$|[\s`)]|\.(?:\s|$))",RegexOptions.NonBacktracking),
            $"Incomplete skill header or project guidance in {path}.");
    }

    internal static string? DeclaredSkillName(string text,bool requireDescription)
    {
        var header = Regex.Match(text,@"\A---[ \t]*\n(?<body>[\s\S]*?)\n---[ \t]*(?:\n|\z)");
        if (!header.Success) return null;
        var yaml = new YamlStream();
        using var reader = new StringReader(header.Groups["body"].Value);
        try { yaml.Load(reader); }
        catch (YamlException) { return null; }
        if (yaml.Documents.Count != 1 || yaml.Documents[0].RootNode is not YamlMappingNode mapping ||
            !mapping.Children.TryGetValue(new YamlScalarNode("name"),out var node) || node is not YamlScalarNode name) return null;
        if (requireDescription)
            Require(mapping.Children.TryGetValue(new YamlScalarNode("description"),out var description) &&
                description is YamlScalarNode { Value: { } value } && !string.IsNullOrWhiteSpace(value) &&
                value.EnumerateRunes().Count() <= 1024,$"Expected a skill description of 1–1024 characters for {name.Value}.");
        return name.Value;
    }

    internal static bool IsSkillName(string name) => name is { Length: >0 and <=64 } && IsFileComponent(name) &&
        Regex.IsMatch(name,@"\A[a-z][a-z0-9]*(?:-[a-z0-9]+)*\z",RegexOptions.NonBacktracking);

    internal static bool IsFileComponent(string part) =>
        part.Length != 0 && !part.EndsWith('.') && !part.EndsWith(' ') &&
        !part.Any(c => c is '/' or '\\' || char.IsControl(c) || "<>:\"|?*".Contains(c)) &&
        !IsDeviceName(part.Split('.')[0].TrimEnd().ToUpperInvariant());

    private static bool IsDeviceName(string name) =>
        name is "CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$" ||
        (name.Length == 4 && (name.StartsWith("COM",StringComparison.Ordinal) ||
                              name.StartsWith("LPT",StringComparison.Ordinal)) &&
         "0123456789¹²³".Contains(name[3]));

    internal static bool IsProjectCompanion(string path) =>
        path.EndsWith("/references/project-guidance.md",StringComparison.OrdinalIgnoreCase);

    internal static Dictionary<string,string> SkillModules(Dictionary<string,Module> modules)
    {
        var result = new Dictionary<string,string>(StringComparer.Ordinal);
        foreach (var (module,definition) in modules)
        foreach (var name in definition.Skills)
            Require(IsSkillName(name) && result.TryAdd(name,module),$"Invalid or duplicate skill {name}.");
        return result;
    }

    private static Dictionary<string,Entry> Guidance(int schema,Dictionary<string,Module> modules)
    {
        var root = GuidanceRoot(schema);
        var files = new Dictionary<string,Entry>(StringComparer.Ordinal)
        {
            ["catalog.json"] = new("catalog.json",null,null,""),
            ["LICENSE"] = new("LICENSE","core",root + "LICENSE","")
        };
        foreach (var name in new[] {"start.md","policy.md","standards.md","project.schema.json","review.schema.json"})
            files.Add("guidance/" + name,new("guidance/" + name,"core",root + name,""));
        if (schema == Topics)
        {
            files.Add("guidance/index.md",new("guidance/index.md","core",root + "index.md",""));
            return files;
        }
        foreach (var module in modules.Keys.Where(name => name != "core"))
            files.Add($"guidance/modules/{module}.md",new($"guidance/modules/{module}.md",module,$"{root}modules/{module}.md",""));
        return files;
    }

    internal static Manifest Describe(Catalog catalogue,IEnumerable<KeyValuePair<string,string>> digests)
    {
        ValidateModules(catalogue.Modules);
        Require(HasInventory(catalogue.SchemaVersion),"Unsupported authoring format.");
        var entries = Inventory(catalogue.SchemaVersion,catalogue.Modules,digests.OrderBy(pair => pair.Key,StringComparer.Ordinal)).ToArray();
        return new(catalogue.SchemaVersion,catalogue.FrameworkVersion,catalogue.Contracts,catalogue.Modules,entries,[]);
    }

    internal static void Validate(Manifest manifest)
    {
        Require(manifest.Retired.Length == 0,"Invalid framework inventory.");
        ValidateModules(manifest.Modules);
        var declared = manifest.Files.Select(file => KeyValuePair.Create(file.Source,file.Sha256));
        Require(Inventory(manifest.SchemaVersion,manifest.Modules,declared).SequenceEqual(manifest.Files),"The framework manifest lists project file paths that this version of Manager cannot use.");
    }

    private static void ValidateModules(Dictionary<string,Module> modules)
    {
        Require(modules.ContainsKey("core"),"The framework is missing the core module.");
        foreach (var (name,module) in modules)
            Require(module != null && Dependencies.TryGetValue(name,out var original) &&
                original.SequenceEqual(module.Requires) && module.Requires.All(modules.ContainsKey),
                $"Unknown module or incompatible dependencies for {name}.");
    }

    private static IEnumerable<Entry> Inventory(int schema,Dictionary<string,Module> modules,IEnumerable<KeyValuePair<string,string>> digests)
    {
        var skills = SkillModules(modules);
        var guidance = Guidance(schema,modules);
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var entries = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (path,hash) in digests)
        {
            Require(hash is { Length: 64 } && hash.All(char.IsAsciiHexDigitUpper) && paths.Add(path),
                $"Invalid or duplicate framework file {path}.");
            if (guidance.Remove(path,out var guide))
            {
                yield return guide with { Sha256 = hash };
                continue;
            }
            if (schema == Topics && path.StartsWith("guidance/",StringComparison.Ordinal))
            {
                Require(IsTopic(path),$"Invalid shared topic {path}.");
                yield return new(path,"core",".agents/" + path,hash);
                continue;
            }
            var skill = SkillFile(path,skills,hash);
            if (path.EndsWith("/SKILL.md",StringComparison.Ordinal)) entries.Add(path.Split('/')[1]);
            yield return skill;
        }
        Require(guidance.Count == 0 && entries.SetEquals(skills.Keys),"The framework is missing required guidance or a skill entry.");
    }

    // Restrict new portable topic paths to stable, unambiguous directory and file names.
    internal static bool IsTopic(string path) =>
        Regex.IsMatch(path,@"\Aguidance/(?:[a-z0-9][a-z0-9_-]*/)*[a-z0-9][a-z0-9_-]*\.md\z",RegexOptions.NonBacktracking) &&
        path.Split('/').All(IsFileComponent) && !IsProjectCompanion(path) &&
        // The root licence is installed as a file, even on a case-insensitive volume.
        !path.StartsWith("guidance/license/",StringComparison.Ordinal) &&
        !path.EndsWith("/skill.md",StringComparison.Ordinal);

    // Draft deletion and package creation must agree on which Markdown belongs to a skill.
    internal static string SkillOwner(string path)
    {
        var parts = path.Split('/');
        Require(parts.Length >= 3 && parts[0] == "skills" && parts.All(part => IsFileComponent(part) && !part.StartsWith('.')) &&
            path.EndsWith(".md",StringComparison.OrdinalIgnoreCase) && !IsProjectCompanion(path) &&
            (!parts[^1].Equals("SKILL.md",StringComparison.OrdinalIgnoreCase) || parts.Length == 3 && parts[^1] == "SKILL.md"),
            $"Expected a skill entry or supporting Markdown file at {path}. Project guidance is project-owned.");
        return parts[1];
    }

    private static Entry SkillFile(string path,IReadOnlyDictionary<string,string> skills,string hash)
    {
        var skill = SkillOwner(path);
        if (!skills.TryGetValue(skill,out var owner))
            throw new InvalidDataException($"Missing SKILL.md or module assignment for {skill}.");
        return new(path,owner,".agents/" + path,hash);
    }

    private static void Require(bool condition,string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }
}
