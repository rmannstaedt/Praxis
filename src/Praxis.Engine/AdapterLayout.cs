using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Produce a distinct destination inventory from the exact selected kit. No checkout
// writes, client launches or implicit change of framework, modules or project identity.
internal sealed record AdapterLayout(Package Package, IReadOnlyDictionary<string,byte[]> Contents)
{
    internal const string Rule = ".claude/rules/praxis.md";
    internal const string ClaudePrefix = ".claude/skills/";
    internal const string CodexPrefix = ".agents/skills/";
    private const string RuleMarker = "For this checkout use the active Claude Code entries under `.claude/skills/`.";
    internal static readonly byte[] RuleBytes = Utf8.GetBytes($"""
        # Praxis engineering workflows

        {RuleMarker}
        Follow the project's CLAUDE.md and AGENTS.md when present. Keep the project's
        verification commands, approval requirements and local instructions in force.
        Start with the [shared guidance](../../.agents/framework/start.md). Resolve each
        optional skill companion at `.agents/skills/<skill>/references/project-guidance.md`
        from the project root. If project instructions conflict, stop and ask.
        """.ReplaceLineEndings("\n") + "\n");

    private const string CompanionMarker = "For this integration, the sibling companion named in the shared guidance resolves to ";

    // A copy in either client's discovery path can come from either layout.
    // The generated rule and the AGENTS.md routing section share the same heading.
    // Check an engineering name only when the file references our framework.
    internal static bool IsGenerated(byte[] bytes) =>
        bytes.AsSpan().IndexOf("# Praxis engineering workflows"u8) >= 0 ||
        bytes.AsSpan().IndexOf(Utf8.GetBytes(RuleMarker)) >= 0 ||
        bytes.AsSpan().IndexOf(Utf8.GetBytes(CompanionMarker)) >= 0 ||
        (bytes.AsSpan().IndexOf("../../framework/start.md"u8) >= 0 && LegacySkills.Name(bytes) != null);

    internal static string Destination(string path,string id) =>
        id == "claude-code" && path.StartsWith(CodexPrefix,StringComparison.Ordinal)
            ? ClaudePrefix + path[CodexPrefix.Length..] : path;

    internal static Adapter Describe(string id,IEnumerable<string> paths)
    {
        Require(CodingTools.IsSupported(id),"Unsupported integration.");
        static string? Owner(string path) => path.StartsWith(CodexPrefix,StringComparison.Ordinal) ? CodingTools.Codex :
            path == Rule || path.StartsWith(ClaudePrefix,StringComparison.Ordinal) ? CodingTools.ClaudeCode : null;
        return new(id,"1.0.0",["project-skills","shared-guidance"],
            paths.Where(p => Owner(p) == id).Order(StringComparer.Ordinal).ToArray(),
            paths.Where(p => Owner(p) == null).Order(StringComparer.Ordinal).ToArray());
    }

    internal static AdapterLayout For(Bundle kit,string[] requested,params string[] tools)
        => Project(kit,Package.Select(kit,requested),tools);

    internal static AdapterLayout ForSkills(Bundle kit,string[] skills,params string[] tools)
        => Project(kit,Package.Select(kit,[],skills),tools);

    internal static AdapterLayout ForInstalled(Bundle kit,Package package,params string[] tools)
        => Project(kit,Package.Select(kit,package.Requested,package.SelectedSkills),tools);

    private static AdapterLayout Project(Bundle kit,Package canonical,string[] tools)
    {
        var selected = CodingTools.Normalize(tools);
        if (selected.Length == 1)
            return selected[0] == CodingTools.Codex ? Codex(kit,canonical) : Claude(kit,canonical);

        var contents = new Dictionary<string,byte[]>(Codex(kit,canonical).Contents,StringComparer.Ordinal);
        var files = new ManagedFiles(canonical.Files);
        var claude = Claude(kit,canonical);
        foreach (var (path,bytes) in claude.Contents)
        {
            if (contents.TryGetValue(path,out var shared))
                Require(shared.AsSpan().SequenceEqual(bytes),$"Coding tools require different bytes at {path}.");
            else
            {
                contents.Add(path,bytes);
                files.Add(path,claude.Package.Files[path]);
            }
        }
        var package = canonical with { Files = files, Integrations = selected.Select(id => Describe(id,files.Keys)).ToArray() };
        package.ValidateActivation();
        return new(package,contents);
    }

    internal static AdapterLayout Prepare(Bundle kit, Package current, params string[] destination)
    {
        current.ValidateActivation();
        var source = current.Integrations.Select(a => a.Id).ToArray();
        Require(!source.SequenceEqual(CodingTools.Normalize(destination)), "Already using that integration.");
        Require(Encode(current).SequenceEqual(Encode(ForInstalled(kit,current,source).Package)),
            "A move requires the exact installed release and adapter. Choose its verified kit first.");
        return ForInstalled(kit,current,destination);
    }

    private static AdapterLayout Codex(Bundle kit,Package original)
    {
        foreach (var path in original.Files.Keys.Where(p => p.EndsWith(".md",StringComparison.Ordinal)))
            _ = ProjectLinks(Utf8.GetString(kit.Files[path]),path,path,original,kit,projectToClaude:false);
        return new(original,original.Files.Keys.ToDictionary(p => p,p => kit.Files[p],StringComparer.Ordinal));
    }

    // Authoring and registration can see the full library, including destinations outside an individual skill selection.
    internal static void CheckLinkTargets(Bundle kit)
    {
        var package = Package.Select(kit,[],kit.Skills);
        var documents = package.Files.Keys.Where(path => path.EndsWith(".md",StringComparison.OrdinalIgnoreCase))
            .ToDictionary(path => path,path => MarkdownAnchors.WithoutCodeBlocks(Utf8.GetString(kit.Files[path])),StringComparer.Ordinal);
        var anchors = documents.ToDictionary(pair => pair.Key,pair => MarkdownAnchors.Read(pair.Value),StringComparer.Ordinal);
        foreach (var (path,text) in documents)
            _ = ProjectLinks(MarkdownAnchors.WithoutCodeSpans(text),path,path,package,kit,projectToClaude:false,anchors:anchors);
    }

    // Resolve kit links as portable, case-sensitive package paths. No checkout lookup.
    // Keep references to another workflow even when that workflow is supplied
    // by the project or omitted. Shared standards and skill companions must resolve.
    private static string ProjectLinks(string text,string path,string dest,Package original,Bundle kit,bool projectToClaude = true,
        IReadOnlyDictionary<string,HashSet<string>>? anchors = null)
    {
        string unsupported = projectToClaude ? "The skill needs a reviewed Claude Code link mapping."
            : $"The selected kit lacks a local link target from {path}.";
        // Reference definitions require a separate Markdown mapping. Never leave
        // a relative definition pointing at an entry that will be retired.
        if (projectToClaude) Require(!text.Contains("]:",StringComparison.Ordinal),unsupported);
        return Regex.Replace(text,@"\]\(([^)]*)\)",match =>
        {
            var link = match.Groups[1].Value;
            if (link.StartsWith("https://",StringComparison.OrdinalIgnoreCase)) return match.Value;
            if (link.StartsWith('#'))
            {
                CheckAnchor(anchors,path,path,link);
                return match.Value;
            }
            int hash = link.IndexOf('#');
            string anchor = hash < 0 ? "" : link[hash..];
            var source = path.Split('/')[..^1].ToList();
            foreach (var segment in (hash < 0 ? link : link[..hash]).Split('/'))
            {
                if (segment == ".") continue;
                if (segment == "..")
                {
                    Require(source.Count > 0,unsupported);
                    source.RemoveAt(source.Count-1);
                }
                else source.Add(segment);
            }
            var key = string.Join('/',source);
            bool optionalWorkflow = original.SelectedSkills != null &&
                path.StartsWith(CodexPrefix,StringComparison.Ordinal) &&
                key.StartsWith(CodexPrefix,StringComparison.Ordinal) &&
                key.EndsWith("/SKILL.md",StringComparison.Ordinal) && key.Split('/').Length == 4 &&
                kit.Files.ContainsKey(key);
            Require(original.Files.ContainsKey(key) || optionalWorkflow,
                projectToClaude ? unsupported : $"{unsupported} Link: {link}");
            CheckAnchor(anchors,path,key,anchor);
            if (!projectToClaude) return match.Value;
            var mapped = Destination(key,"claude-code");
            if (path == dest)
            {
                Require(mapped == key,"A shared document links to a skill that would be retired. Choose a compatible kit.");
                return match.Value;
            }
            var target = mapped.Split('/');
            var folder = dest.Split('/')[..^1];
            int common = 0;
            while (common < folder.Length && common < target.Length && folder[common] == target[common]) common++;
            return "](" + string.Concat(Enumerable.Repeat("../",folder.Length-common)) +
                string.Join('/',target[common..]) + anchor + ")";
        },RegexOptions.NonBacktracking);
    }

    private static void CheckAnchor(IReadOnlyDictionary<string,HashSet<string>>? anchors,string source,string target,string fragment)
    {
        if (fragment.Length > 1 && anchors?.TryGetValue(target,out var headings) == true)
            Require(headings.Contains(Uri.UnescapeDataString(fragment[1..])),
                $"Broken local link in {source}. No heading or anchor {fragment} in {target}.");
    }

    private static AdapterLayout Claude(Bundle kit,Package original)
    {
        var codex = original.Resolve("codex","project-skills","shared-guidance");
        var files = new ManagedFiles();
        var contents = new Dictionary<string,byte[]>(StringComparer.Ordinal);
        files.Add(Rule,Hash(RuleBytes));
        contents.Add(Rule,RuleBytes);
        foreach (var shared in codex.Shared)
        {
            if (shared.EndsWith(".md",StringComparison.OrdinalIgnoreCase))
                _ = ProjectLinks(Utf8.GetString(kit.Files[shared]),shared,shared,original,kit);
            files.Add(shared,original.Files[shared]);
            contents.Add(shared,kit.Files[shared]);
        }
        foreach (var path in codex.Entries)
        {
            var tail = path[CodexPrefix.Length..];
            var dest = Destination(path,"claude-code");
            var text = Utf8.GetString(kit.Files[path]);
            text = ProjectLinks(text,path,dest,original,kit);
            if (path.EndsWith("/SKILL.md",StringComparison.Ordinal))
            {
                const string companion = "`references/project-guidance.md`";
                Require(text.Contains("](../../../.agents/framework/start.md)",StringComparison.Ordinal) &&
                    text.Contains(companion,StringComparison.Ordinal),"The skill needs a reviewed Claude Code mapping.");
                var canonical = "`../../../.agents/skills/" + tail.Split('/')[0] + "/references/project-guidance.md`";
                text = text.Replace(companion,canonical,StringComparison.Ordinal);
                text += "\n" + CompanionMarker +
                    canonical + " relative to this skill. Read it if present and preserve the project's commands and restrictions.\n";
            }
            var bytes = Utf8.GetBytes(text);
            contents.Add(dest,bytes);
            files.Add(dest,Hash(bytes));
        }
        var adapter = Describe("claude-code",files.Keys);
        var package = original with { Files = files, Integrations = [adapter] };
        package.ValidateOwnership();
        return new(package,contents);
    }
}
