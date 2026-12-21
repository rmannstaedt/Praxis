using System.Text;
using System.Text.RegularExpressions;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

internal sealed class LegacySkills
{
    internal const string GuidancePath = "AGENTS.md";
    private static readonly string[] Roots = [".agents/skills", ".ai/skills", ".codex/skills", ".github/skills", "skills"];
    private static readonly HashSet<string> Engineering = Bundle.Baseline.Modules.Values.SelectMany(m => m.Skills)
        .ToHashSet(StringComparer.Ordinal);

    internal SortedDictionary<string,byte[]> Files { get; } = new(StringComparer.Ordinal);
    internal HashSet<string> Names { get; } = new(StringComparer.Ordinal);

    internal static LegacySkills Find(string root)
    {
        var result = new LegacySkills();
        foreach (var location in Roots)
        {
            var directory = Resolve(root,location);
            if (Directory.Exists(directory) && !Projects.InsideNestedRepository(root,directory))
                Visit(directory, null, false);
        }
        return result;

        void Visit(string directory, string? owner, bool inPackage)
        {
            var entry = Path.Combine(directory,"SKILL.md");
            if (File.Exists(entry))
            {
                inPackage = true;
                var relative = Relative(entry);
                var bytes = Read(root,relative)!;
                owner = Name(bytes);
                if (owner != null) Add(relative,bytes,owner);
            }
            foreach (var file in new DirectoryInfo(directory).EnumerateFiles())
            {
                if (file.Name.Equals("SKILL.md",StringComparison.OrdinalIgnoreCase)) continue;
                if (file.Name.StartsWith('.') || file.Attributes.HasFlag(FileAttributes.ReparsePoint)) continue;
                var relative = Relative(file.FullName);
                if (owner != null && !IsProjectCompanion(relative))
                    result.Files.Add(relative,Read(root,relative)!);
                else if (!inPackage && IsFlatEntry(relative))
                {
                    var bytes = Read(root,relative)!;
                    if (Name(bytes) == Path.GetFileNameWithoutExtension(relative))
                        Add(relative,bytes,Path.GetFileNameWithoutExtension(relative));
                }
            }
            foreach (var child in new DirectoryInfo(directory).EnumerateDirectories())
            {
                if (child.Name.StartsWith('.') || child.Name is "bin" or "obj" or "node_modules" ||
                    child.Attributes.HasFlag(FileAttributes.ReparsePoint) || Projects.HasGitMarker(child.FullName)) continue;
                Visit(child.FullName,owner,inPackage);
            }
        }

        string Relative(string path) => Path.GetRelativePath(root,path).Replace('\\','/');
        void Add(string path, byte[] bytes, string name)
        {
            result.Files.Add(path,bytes);
            result.Names.Add(name);
        }
    }

    private static string? Name(byte[] bytes)
    {
        var body = FrontMatter(bytes);
        var name = body == null ? null : ReadYamlName(body);
        return name != null && Engineering.Contains(name) ? name : null;
    }

    private static string? FrontMatter(byte[] bytes)
    {
        string text;
        try { text = Utf8.GetString(Normalize(bytes)); }
        catch (DecoderFallbackException) { return null; }
        var header = Regex.Match(text, @"\A---[ \t]*\n(?<body>[\s\S]*?)\n---[ \t]*(?:\n|\z)");
        return header.Success ? header.Groups["body"].Value : null;
    }

    private static bool IsArchivedSkill(byte[] bytes, string? expected = null)
    {
        var body = FrontMatter(bytes);
        if (body == null) return false;
        // Persisted journals from both earlier discovery rules may contain
        // declarations in otherwise invalid YAML. Keep those rules for reading archives.
        return Matches(ReadYamlName(body)) ||
            Matches(PreviousName(@"(?m)^name:[ \t]*(?<name>[-a-z]+|'[-a-z]+'|""[-a-z]+"")[ \t]*$")) ||
            Matches(PreviousName(@"(?m)^(?:name|'name'|""name"")[ \t]*:[ \t]+(?<name>[-a-z]+|'[-a-z]+'|""[-a-z]+"")(?:[ \t]+#[^\n]*)?[ \t]*$"));

        string PreviousName(string pattern) => Regex.Match(body,pattern).Groups["name"].Value.Trim('\'','"');
        bool Matches(string? name) => name != null && Engineering.Contains(name) && (expected == null || name == expected);
    }

    private static string? ReadYamlName(string body)
    {
        var yaml = new YamlStream();
        using var reader = new StringReader(body);
        try { yaml.Load(reader); }
        catch (YamlException) { return null; }
        return yaml.Documents.Count == 1 && yaml.Documents[0].RootNode is YamlMappingNode mapping &&
            mapping.Children.TryGetValue(new YamlScalarNode("name"),out var name) && name is YamlScalarNode scalar
            ? scalar.Value : null;
    }

    private static bool IsFlatEntry(string path) => path.EndsWith(".md",StringComparison.Ordinal) &&
        Engineering.Contains(Path.GetFileNameWithoutExtension(path));

    private static bool IsProjectCompanion(string path) =>
        Regex.IsMatch(path, @"\A\.agents/skills/[^/]+/references/project-guidance\.md\z", RegexOptions.IgnoreCase);

    internal static byte[] WithRouting(byte[]? original)
    {
        const string section = """

            ## Praxis engineering workflows

            For engineering workflows supplied by Praxis, use the installed entry points under `.agents/skills/`. This takes precedence over older routes to the archived copies of those workflows. Start with [.agents/framework/start.md](.agents/framework/start.md). Continue to apply this project's standards, project-specific companion guidance and verification controls.

            """;
        var newline = original != null && Utf8.GetString(original).Contains("\r\n") ? "\r\n" : "\n";
        return [.. original ?? [], .. Utf8.GetBytes(("\n" + section + "\n").Replace("\n",newline))];
    }

    // Only the no-Praxis side of an adoption or its rollback may hold old skill bytes.
    // Validate the archive against the old entry points before restoring any path.
    internal static HashSet<string> Validate(Journal journal, bool priorIsOriginal, bool nextIsOriginal)
    {
        if (journal.LegacyPaths == null) return new(StringComparer.Ordinal);
        Require(priorIsOriginal != nextIsOriginal && journal.LegacyPaths.Length > 0 &&
            journal.LegacyPaths.Distinct(StringComparer.OrdinalIgnoreCase).Count() == journal.LegacyPaths.Length,
            "Invalid adoption history.");
        var images = journal.Images.ToDictionary(i => i.Path,StringComparer.OrdinalIgnoreCase);
        var allowed = journal.LegacyPaths.ToHashSet(StringComparer.Ordinal);
        var owners = new List<string>();
        byte[]? Original(Image image) => priorIsOriginal ? image.Before : image.After;
        foreach (var path in allowed)
        {
            Require(Roots.Any(r => path.StartsWith(r + "/",StringComparison.Ordinal)) &&
                path.Split('/').All(IsFileComponent) && !IsProjectCompanion(path) && images.ContainsKey(path),
                $"Invalid archived skill path {path}.");
            var bytes = Original(images[path]);
            Require(bytes != null, $"Missing archived bytes for {path}.");
            if (Path.GetFileName(path).Equals("SKILL.md",StringComparison.OrdinalIgnoreCase))
            {
                Require(IsArchivedSkill(bytes!),$"Unknown archived engineering skill {path}.");
                owners.Add(path[..(path.LastIndexOf('/') + 1)]);
            }
        }
        foreach (var path in allowed)
            Require(owners.Any(owner => path.StartsWith(owner,StringComparison.Ordinal)) ||
                (IsFlatEntry(path) && IsArchivedSkill(Original(images[path])!,Path.GetFileNameWithoutExtension(path))),
                $"Archived file does not belong to an engineering skill. {path}");
        Require(images.ContainsKey(GuidancePath), "Missing adoption routing history.");
        var guidance = images[GuidancePath];
        var active = priorIsOriginal ? guidance.After : guidance.Before;
        Require(Digest(active) == Digest(WithRouting(Original(guidance))),"Adoption routing differs from the original guidance.");
        return allowed;
    }
}
