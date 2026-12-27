using System.Text;
using System.Text.RegularExpressions;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Identifies earlier guidance for explicit adoption while preserving unrelated skills.
internal sealed class LegacySkills
{
    internal const string GuidancePath = "AGENTS.md";
    private static readonly string[] Roots = [".agents/skills", ".ai/skills", ".codex/skills", ".github/skills", "skills"];
    private static readonly HashSet<string> Engineering = Bundle.Baseline.Modules.Values.SelectMany(m => m.Skills)
        .ToHashSet(StringComparer.Ordinal);

    internal static IEnumerable<string> Locations => Roots;
    internal static IEnumerable<string> EngineeringNames => Engineering;

    internal SortedDictionary<string,byte[]> Files { get; } = new(StringComparer.Ordinal);
    internal HashSet<string> Names { get; } = new(StringComparer.Ordinal);

    internal static LegacySkills Find(string root,IReadOnlySet<string>? replacements = null)
    {
        var result = new LegacySkills();
        foreach (var location in Roots)
        {
            var directory = Resolve(root,location);
            if (Directory.Exists(directory) && !Projects.InsideNestedRepository(root,directory))
                Visit(directory, null, false);
        }
        return result;

        string? ReplacementName(byte[] bytes)
        {
            var name = LegacyName(bytes);
            return name != null && (replacements == null || replacements.Contains(name)) ? name : null;
        }

        void Visit(string directory, string? owner, bool inPackage)
        {
            var entry = Path.Combine(directory,"SKILL.md");
            if (File.Exists(entry))
            {
                // A top-level marker cannot own or hide independent flat workflows.
                inPackage = !Roots.Contains(Relative(directory),StringComparer.OrdinalIgnoreCase);
                var relative = Relative(entry);
                var bytes = Read(root,relative)!;
                owner = ReplacementName(bytes);
                if (owner != null)
                {
                    Require(inPackage,
                        $"An engineering SKILL.md cannot claim a shared discovery folder. Reconcile {relative}.");
                    Add(relative,bytes,owner);
                }
            }
            foreach (var file in new DirectoryInfo(directory).EnumerateFiles())
            {
                if (file.Name.Equals("SKILL.md",StringComparison.OrdinalIgnoreCase)) continue;
                if (file.Name.StartsWith('.') || file.Attributes.HasFlag(FileAttributes.ReparsePoint)) continue;
                var relative = Relative(file.FullName);
                if (owner != null && !IsProjectCompanion(relative))
                    result.Files.Add(relative,Read(root,relative)!);
                else if (!inPackage && !IsProjectCompanion(relative) && IsFlatEntry(relative))
                {
                    var bytes = Read(root,relative)!;
                    if (ReplacementName(bytes) is { } name)
                    {
                        Require(MatchesFlatEntry(relative,name),
                            $"Ambiguous workflow path and declared name. Reconcile {relative} before adoption.");
                        Add(relative,bytes,name);
                    }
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
            // Reserve today's names on fresh adoption only. An older archive
            // may legitimately contain an alias predating a new skill.
            var identity = path.EndsWith("/SKILL.md",StringComparison.OrdinalIgnoreCase)
                ? Path.GetFileName(Path.GetDirectoryName(path)!) : Path.GetFileNameWithoutExtension(path);
            Require(!EngineeringNames.Contains(identity,StringComparer.OrdinalIgnoreCase) || identity == name,
                $"Ambiguous workflow path and declared name. Reconcile {path} before adoption.");
            result.Files.Add(path,bytes);
            result.Names.Add(name);
        }
    }

    internal static string? Name(byte[] bytes,bool requireDescription = false)
    {
        var name = DeclaredName(bytes,requireDescription);
        return name != null && Engineering.Contains(name) ? name : null;
    }

    internal static string? DeclaredName(byte[] bytes,bool requireDescription = false) =>
        FrontMatter(bytes) is { } body ? ReadYamlName(body,requireDescription) : null;

    // Domain Analysis has no legacy predecessor. A local skill with that name
    // must remain project-owned and surface as a conflict on adoption.
    private static string? LegacyName(byte[] bytes) =>
        Name(bytes) is { } name && name != "domain-analysis" ? name : null;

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
        var name = LegacyName(bytes);
        return name != null && (expected == null || name == expected);
    }

    private static string? ReadYamlName(string body,bool requireDescription)
    {
        var yaml = new YamlStream();
        using var reader = new StringReader(body);
        try { yaml.Load(reader); }
        catch (YamlException) { return null; }
        if (yaml.Documents.Count != 1 || yaml.Documents[0].RootNode is not YamlMappingNode mapping ||
            !mapping.Children.TryGetValue(new YamlScalarNode("name"),out var name) || name is not YamlScalarNode scalar)
            return null;
        // A legacy workflow can identify itself by name alone. An imported kit
        // must remain discoverable by the supported Codex client.
        if (requireDescription)
        {
            Require(mapping.Children.TryGetValue(new YamlScalarNode("description"),out var description) &&
                description is YamlScalarNode { Value: { } value } && !string.IsNullOrWhiteSpace(value) &&
                value.EnumerateRunes().Count() <= 1024,
                $"Expected a skill description of 1–1024 characters for {scalar.Value}.");
        }
        return scalar.Value;
    }

    private static bool IsFlatEntry(string path) => path.EndsWith(".md",StringComparison.OrdinalIgnoreCase);

    private static bool MatchesFlatEntry(string path,string? name)
    {
        if (name == null || !IsFlatEntry(path)) return false;
        var stem = Path.GetFileNameWithoutExtension(path);
        if (Engineering.Contains(stem)) return stem == name;
        return Roots.Contains(Path.GetDirectoryName(path)!.Replace('\\','/'));
    }

    // All callers already work inside a skill directory. The project owns
    // this file at every depth, including legacy aliases and nested workflows.
    internal static bool IsProjectCompanion(string path) =>
        path.EndsWith("/references/project-guidance.md",StringComparison.OrdinalIgnoreCase);

    internal static byte[] WithRouting(byte[]? original,params string[] tools)
    {
        const string section = """

            ## Praxis engineering workflows

            For engineering workflows supplied by Praxis, use the installed entry points under `.agents/skills/`. This takes precedence over older routes to the archived copies of those workflows. Start with [.agents/framework/start.md](.agents/framework/start.md). Continue to apply this project's standards, project-specific companion guidance and verification controls.

            """;
        var route = tools.Length > 1
            ? section.Replace("the installed entry points under `.agents/skills/`.",
                "the installed entry points for the current tool. Codex uses `.agents/skills/`. Claude Code uses `.claude/skills/`.",
                StringComparison.Ordinal)
            : tools.Contains(CodingTools.ClaudeCode)
            ? section.Replace("For engineering workflows supplied by Praxis,",
                "Praxis is enabled only in Claude Code. Other clients must not load the Praxis workflows. In Claude Code,",
                StringComparison.Ordinal).Replace(".agents/skills/",".claude/skills/",StringComparison.Ordinal)
            : section;
        var newline = original != null && Utf8.GetString(original).Contains("\r\n") ? "\r\n" : "\n";
        return [.. original ?? [], .. Utf8.GetBytes(("\n" + route + "\n").ReplaceLineEndings(newline))];
    }

    // Switch only the unique, exact section. The bytes surrounding it, including
    // additions since the last move, belong to the project in either direction.
    internal static bool TrySwitch(byte[]? active,string[] from,string[] to,out byte[]? result)
    {
        result = active;
        if (active == null || from.SequenceEqual(to) || LocateRouting(active,from) is not { } route) return false;
        var replacement = WithRouting(route.Prefix,to).AsSpan(route.Prefix.Length);
        result = [..active.AsSpan(0,route.Start), ..replacement, ..active.AsSpan(route.Start+route.Length)];
        return true;
    }

    internal static bool HasExactRouting(byte[]? active,string[] tools) =>
        active != null && LocateRouting(active,tools) != null;

    // Delimit one complete generated paragraph and leave the project's other bytes intact.
    internal static ProjectRoutingChange? PlanProjectRouting(byte[]? active,string[] expected)
    {
        if (active == null) return null;
        foreach (var binding in new string[][] { [CodingTools.Codex], [CodingTools.ClaudeCode], [..CodingTools.Supported] })
        {
            if (LocateRouting(active,binding) is not { } route) continue;
            var before = active.AsSpan(route.Start,route.Length);
            var after = WithRouting(route.Prefix,expected).AsSpan(route.Prefix.Length);
            return new(Utf8.GetString(before).Trim(),Utf8.GetString(after).Trim(),
                [..active.AsSpan(0,route.Start), ..after, ..active.AsSpan(route.Start+route.Length)]);
        }
        return null;
    }

    private static (int Start,int Length,byte[] Prefix)? LocateRouting(byte[] active,string[] tools)
    {
        const string heading = "## Praxis engineering workflows";
        var text = Utf8.GetString(active);
        if (text.IndexOf(heading,StringComparison.Ordinal) != text.LastIndexOf(heading,StringComparison.Ordinal)) return null;
        foreach (var prefix in new[] { "", "\r\n" })
        {
            var bytes = Utf8.GetBytes(prefix);
            var section = WithRouting(bytes,tools).AsSpan(bytes.Length);
            int start = active.AsSpan().IndexOf(section);
            if (start >= 0) return (start,section.Length,bytes);
        }
        return null;
    }

    internal static bool ReverseGuidance(Image step,byte[]? active,Pin? from,Pin? to,out byte[]? restored)
    {
        if (from != null && to != null)
        {
            restored = active;
            if (active == null || step.After == null) return false;
            foreach (var prefix in new[] { "", "\r\n" })
            {
                var bytes = Utf8.GetBytes(prefix);
                var owned = WithRouting(bytes,from.ToolIds).AsSpan(bytes.Length);
                if (step.After.AsSpan().IndexOf(owned) >= 0 && active.AsSpan().IndexOf(owned) >= 0)
                    return TrySwitch(active,from.ToolIds,to.ToolIds,out restored);
            }
            return false;
        }
        return TryRestoreGuidance(step,active,out restored);
    }

    // Only remove the exact, unique routing section installed by adoption.
    // Later text outside this region remains project-owned.
    internal static bool TryRestoreGuidance(Image adoption,byte[]? active,out byte[]? restored)
    {
        restored = adoption.Before;
        if (Digest(active) == Digest(adoption.After)) return true;
        if (active == null || adoption.After == null) return false;
        const string heading = "## Praxis engineering workflows";
        var text = Utf8.GetString(active);
        if (text.IndexOf(heading,StringComparison.Ordinal) != text.LastIndexOf(heading,StringComparison.Ordinal)) return false;
        var section = adoption.After.AsSpan(adoption.Before?.Length ?? 0);
        int start = active.AsSpan().IndexOf(section);
        if (start < 0 || start != active.AsSpan().LastIndexOf(section)) return false;
        var prefix = active.AsSpan(0,start);
        var suffix = active.AsSpan(start + section.Length);
        static bool Break(byte value) => value is 10 or 13;
        bool separate = !prefix.IsEmpty && !suffix.IsEmpty && !Break(prefix[^1]) && !Break(suffix[0]);
        var separator = separate ? section[..(section[0] == 13 ? 2 : 1)] : default;
        restored = [.. prefix, .. separator, .. suffix];
        return true;
    }

    private static bool ValidRestoration(byte[]? active,byte[]? original,string[] tools)
    {
        if (active == null) return false;
        if (Digest(active) == Digest(WithRouting(original,tools))) return true;
        foreach (var prefix in new[] { "", "\r\n" })
        {
            var bytes = Utf8.GetBytes(prefix);
            if (TryRestoreGuidance(new(GuidancePath,bytes,WithRouting(bytes,tools)),active,out var result) &&
                Digest(result) == Digest(original)) return true;
        }
        return false;
    }

    // Only the no-Praxis side of an adoption or its rollback may hold old skill bytes.
    // Validate the archive against the old entry points before restoring any path.
    internal static HashSet<string> Validate(Journal journal, bool priorIsOriginal, bool nextIsOriginal)
    {
        if (journal.LegacyPaths == null)
        {
            Require(journal.Backup == null,"Unexpected guidance backup.");
            return new(StringComparer.Ordinal);
        }
        Require(priorIsOriginal != nextIsOriginal && (journal.LegacyPaths.Length > 0 || journal.Backup != null) &&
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
                Require(!Roots.Contains(path[..path.LastIndexOf('/')],StringComparer.OrdinalIgnoreCase),
                    "A discovery root is not an individual skill package.");
                Require(IsArchivedSkill(bytes!),$"Unknown archived engineering skill {path}.");
                owners.Add(path[..(path.LastIndexOf('/') + 1)]);
            }
        }
        foreach (var path in allowed)
            Require(owners.Any(owner => path.StartsWith(owner,StringComparison.Ordinal)) ||
                MatchesFlatEntry(path,LegacyName(Original(images[path])!)),
                $"Archived file does not belong to an engineering skill. {path}");
        Require(images.ContainsKey(GuidancePath), "Missing adoption routing history.");
        var guidance = images[GuidancePath];
        var active = priorIsOriginal ? guidance.After : guidance.Before;
        var tools = Pin.Read(priorIsOriginal ? journal.Images[^1].After : journal.Images[^1].Before)!.ToolIds;
        if (journal.Backup != null) GuidanceBackup.Validate(journal,priorIsOriginal,guidance,tools);
        else Require(priorIsOriginal ? Digest(active) == Digest(WithRouting(Original(guidance),tools)) :
            ValidRestoration(active,Original(guidance),tools),"Adoption routing differs from the original guidance.");
        return allowed;
    }
}

// Holds the reviewable paragraph and its proposed document without assigning ownership.
internal sealed record ProjectRoutingChange(string Before,string After,byte[] Document);
