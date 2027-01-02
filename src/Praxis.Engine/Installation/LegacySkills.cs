using System.Text;
using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Identifies earlier guidance for explicit adoption while preserving unrelated skills.
internal sealed class LegacySkills
{
    internal const string GuidancePath = "AGENTS.md";
    private static readonly string[] Roots = [".agents/skills", ".ai/skills", ".codex/skills", ".github/skills", "skills"];
    private static readonly HashSet<string> Engineering = Bundle.Legacy.Modules.Values.SelectMany(m => m.Skills)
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

    internal static string? DeclaredName(byte[] bytes,bool requireDescription = false)
    {
        string text;
        try { text = Utf8.GetString(Normalize(bytes)); }
        catch (DecoderFallbackException) { return null; }
        return KitInventory.DeclaredSkillName(text,requireDescription);
    }

    // Domain Analysis has no legacy predecessor. A local skill with that name
    // must remain project-owned and surface as a conflict on adoption.
    private static string? LegacyName(byte[] bytes) =>
        Name(bytes) is { } name && name != "domain-analysis" ? name : null;

    private static bool IsArchivedSkill(byte[] bytes, string? expected = null)
    {
        var name = LegacyName(bytes);
        return name != null && (expected == null || name == expected);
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
    internal static bool IsProjectCompanion(string path) => KitInventory.IsProjectCompanion(path);

    internal static byte[] WithRouting(byte[]? original,Pin pin) =>
        WithRouting(original,pin.Package.SchemaVersion,pin.ToolIds);

    internal static byte[] WithRouting(byte[]? original,int schema,params string[] tools)
    {
        var start = KitInventory.StartPath(schema);
        var section = $"""

            ## Praxis engineering workflows

            For engineering workflows supplied by Praxis, use the installed entry points under `.agents/skills/`. This takes precedence over older routes to the archived copies of those workflows. Start with [{start}]({start}). Continue to apply this project's standards, project-specific companion guidance and verification controls.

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

    internal static bool RoutingChanged(Pin from,Pin to) =>
        from.StartPath != to.StartPath || !from.ToolIds.SequenceEqual(to.ToolIds);

    // Switch only the unique generated text and preserve the section's current
    // ending and surrounding project instructions.
    internal static bool TrySwitch(byte[]? active,Pin from,Pin to,out byte[]? result)
    {
        result = active;
        if (active == null || !RoutingChanged(from,to) ||
            LocateRouting(active,from.Package.SchemaVersion,from.ToolIds) is not { } route) return false;
        var replacement = WithRouting(route.Prefix,to).AsSpan(route.Prefix.Length)[..^route.OmittedEnding];
        result = [..active.AsSpan(0,route.Start), ..replacement, ..active.AsSpan(route.Start+route.Length)];
        return true;
    }

    internal static bool HasExactRouting(byte[]? active,Pin pin) =>
        active != null && LocateRouting(active,pin.Package.SchemaVersion,pin.ToolIds) != null;

    // The receipt does not identify any other part of the project's instructions.
    internal static bool TryRemoveRouting(byte[]? active,Pin pin,out byte[]? result)
    {
        result = active;
        if (active == null || LocateRouting(active,pin.Package.SchemaVersion,pin.ToolIds) is not { } route) return false;
        result = route.Length == active.Length ? null : WithoutRouting(active,route.Start,route.Length);
        return true;
    }

    // Delimit one complete generated paragraph and leave the project's other bytes intact.
    internal static ProjectRoutingChange? PlanProjectRouting(byte[]? active,Pin expected)
    {
        if (active == null || LocateGeneratedSection(active) is not { } route) return null;
        var before = active.AsSpan(route.Start,route.Length);
        var after = WithRouting(route.Prefix,expected).AsSpan(route.Prefix.Length)[..^route.OmittedEnding];
        return new(Utf8.GetString(before).Trim(),Utf8.GetString(after).Trim(),
            [..active.AsSpan(0,route.Start), ..after, ..active.AsSpan(route.Start+route.Length)]);
    }

    internal static (int Start,int Length,byte[] Prefix,int OmittedEnding)? LocateGeneratedSection(byte[] active)
    {
        foreach (var schema in new[] { 2, KitInventory.Topics })
        foreach (var binding in new string[][] { [CodingTools.Codex], [CodingTools.ClaudeCode], [..CodingTools.Supported] })
            if (LocateRouting(active,schema,binding) is { } route) return route;
        return null;
    }

    private static (int Start,int Length,byte[] Prefix,int OmittedEnding)? LocateRouting(byte[] active,int schema,string[] tools)
    {
        if (!CanIdentifySection(active)) return null;
        foreach (var prefix in new[] { "", "\r\n" })
        {
            var bytes = Utf8.GetBytes(prefix);
            var section = WithRouting(bytes,schema,tools).AsSpan(bytes.Length);
            if (FindRoutingSection(active,section) is { } location)
                return (location.Start,location.Length,bytes,section.Length-location.Length);
        }
        return null;
    }

    // The full generated text must match. Allow only missing final line breaks,
    // and only if the generated section reaches the end of the document.
    private static (int Start,int Length)? FindRoutingSection(ReadOnlySpan<byte> document,ReadOnlySpan<byte> section)
    {
        if (section.IsEmpty) return null;
        int exact = document.IndexOf(section);
        if (exact >= 0) return (exact,section.Length);
        int body = RoutingBody(section).Length;
        for (int length = section.Length-1; length >= body && body > 0; length--)
            if (document.EndsWith(section[..length])) return (document.Length-length,length);
        return null;
    }

    private static ReadOnlySpan<byte> RoutingBody(ReadOnlySpan<byte> section)
    {
        int length = section.Length;
        while (length > 0 && section[length-1] is 10 or 13) length--;
        return section[..length];
    }

    internal static bool ReverseGuidance(Image step,byte[]? active,Pin? from,Pin? to,out byte[]? restored)
    {
        if (from == null || to == null) return TryRestoreGuidance(step,active,out restored);
        // A copied project may have used a different client in its original section.
        // Restore that paragraph and retain the current line breaks around it.
        restored = active;
        if (active == null || step.Before == null || step.After == null ||
            LocateGeneratedSection(step.Before) is not { } previous ||
            LocateRouting(active,from.Package.SchemaVersion,from.ToolIds) is not { } current ||
            LocateRouting(step.After,from.Package.SchemaVersion,from.ToolIds) is not { } recorded) return false;
        var section = active.AsSpan(current.Start,current.Length);
        var body = RoutingBody(section);
        if (!body.SequenceEqual(RoutingBody(step.After.AsSpan(recorded.Start,recorded.Length)))) return false;
        var returning = RoutingBody(step.Before.AsSpan(previous.Start,previous.Length));
        restored = [..active.AsSpan(0,current.Start),..returning,..section[body.Length..],
            ..active.AsSpan(current.Start+current.Length)];
        return true;
    }

    // Only remove the exact, unique routing section installed by adoption.
    // Later text outside this region remains project-owned.
    internal static bool TryRestoreGuidance(Image adoption,byte[]? active,out byte[]? restored)
    {
        restored = adoption.Before;
        if (Digest(active) == Digest(adoption.After)) return true;
        if (active == null || adoption.After == null) return false;
        if (!CanIdentifySection(active)) return false;
        var section = adoption.After.AsSpan(adoption.Before?.Length ?? 0);
        if (FindRoutingSection(active,section) is not { } location) return false;
        restored = WithoutRouting(active,location.Start,location.Length);
        return true;
    }

    private static bool CanIdentifySection(byte[] active)
    {
        const string heading = "## Praxis engineering workflows";
        try
        {
            var text = Utf8.GetString(active);
            int first = text.IndexOf(heading,StringComparison.Ordinal);
            return first >= 0 && first == text.LastIndexOf(heading,StringComparison.Ordinal);
        }
        catch (DecoderFallbackException) { return false; }
    }

    private static byte[] WithoutRouting(byte[] active,int start,int length)
    {
        var prefix = active.AsSpan(0,start);
        var suffix = active.AsSpan(start + length);
        static bool Break(byte value) => value is 10 or 13;
        bool separate = !prefix.IsEmpty && !suffix.IsEmpty && !Break(prefix[^1]) && !Break(suffix[0]);
        var separator = separate ? active.AsSpan(start,active[start] == 13 ? 2 : 1) : default;
        return [..prefix,..separator,..suffix];
    }

    private static bool ValidRestoration(byte[]? active,byte[]? original,Pin pin)
    {
        if (active == null) return false;
        if (Digest(active) == Digest(WithRouting(original,pin))) return true;
        foreach (var prefix in new[] { "", "\r\n" })
        {
            var bytes = Utf8.GetBytes(prefix);
            if (TryRestoreGuidance(new(GuidancePath,bytes,WithRouting(bytes,pin)),active,out var result) &&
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
        Require(priorIsOriginal != nextIsOriginal &&
            (journal.LegacyPaths.Length > 0 || journal.Backup != null || journal.PreservesGuidance) &&
            journal.LegacyPaths.All(path => path != null) &&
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
        if (journal.PreservesGuidance) return allowed;
        Require(images.ContainsKey(GuidancePath), "Missing adoption routing history.");
        var guidance = images[GuidancePath];
        var active = priorIsOriginal ? guidance.After : guidance.Before;
        var pin = Pin.Read(priorIsOriginal ? journal.Images[^1].After : journal.Images[^1].Before)!;
        if (journal.Backup != null) GuidanceBackup.Validate(journal,priorIsOriginal,guidance,pin);
        else Require(priorIsOriginal ? Digest(active) == Digest(WithRouting(Original(guidance),pin)) :
            ValidRestoration(active,Original(guidance),pin),"Adoption routing differs from the original guidance.");
        return allowed;
    }
}

// Holds the reviewable paragraph and its proposed document without assigning ownership.
internal sealed record ProjectRoutingChange(string Before,string After,byte[] Document);
