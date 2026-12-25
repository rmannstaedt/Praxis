using System.Text.Json;
using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

public sealed record EnvironmentMarker(string Integration,string Provider,string[] Paths);
public sealed record EnvironmentMatch(string Integration,string Provider,string[] Evidence);
public sealed record ModelSetting(string Path,string Name);
public sealed record ProjectEvidence(string[] ProjectFiles,EnvironmentMatch[] Environments,string[] SharedGuidance,
    ModelSetting[] Models,string[] Warnings);

// Recognise markers and simple top-level model names only. Never execute project code.
public static class EnvironmentDetection
{
    private static readonly EnvironmentMarker[] Known =
    [
        new("Codex","OpenAI",[".codex/config.toml",".codex/skills",".codex/agents"]),
        new("Claude Code","Anthropic",["CLAUDE.md","CLAUDE.local.md",".claude/CLAUDE.md",".claude/settings.json",
            ".claude/rules",".claude/commands",
            ".claude/settings.local.json",".claude/skills",".claude/agents"])
    ];

    public static ProjectEvidence Inspect(string folder,IEnumerable<EnvironmentMarker>? additional = null)
    {
        var root = Root(folder);
        var matches = new List<EnvironmentMatch>();
        var warnings = new List<string>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var marker in Known.Concat(additional ?? []))
        {
            Require(ids.Add(marker.Integration) && !string.IsNullOrWhiteSpace(marker.Integration) &&
                !string.IsNullOrWhiteSpace(marker.Provider),"Ambiguous detector.");
            var paths = marker.Paths.Where(Present).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (paths.Length > 0) matches.Add(new(marker.Integration,marker.Provider,paths));
        }
        List<string> files = [];
        try { files.AddRange(new DirectoryInfo(root).EnumerateFiles().Where(Projects.IsProjectFile).Select(f => f.Name)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { warnings.Add(e.Message); }
        if (Projects.HasGitMarker(root)) files.Add(".git");
        return new(files.Order(StringComparer.OrdinalIgnoreCase).ToArray(),matches.ToArray(),
            new[] { "AGENTS.md",".agents/skills",ProfilePath }.Where(Present).ToArray(),
            matches.SelectMany(match => match.Evidence).Distinct().Select(path => Model(root,path)).OfType<ModelSetting>().ToArray(),
            warnings.Distinct().ToArray());

        bool Present(string relative)
        {
            string location;
            try { location = Resolve(root,relative); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                warnings.Add($"Skipped {relative} — {e.Message}");
                return false;
            }
            if (relative is ".claude/skills" or ".claude/rules" or ".claude/commands")
            {
                // A move can leave empty skill folders behind. Those alone are
                // insufficient evidence of an installed Claude Code integration.
                try
                {
                    if (!Directory.Exists(location)) return false;
                    if (relative != ".claude/skills")
                        return Directory.EnumerateFiles(location,"*.md",new EnumerationOptions
                        {
                            RecurseSubdirectories = true, IgnoreInaccessible = false,
                            AttributesToSkip = FileAttributes.ReparsePoint
                        }).Any();
                    return new DirectoryInfo(location).EnumerateDirectories()
                        .Any(d => !d.Attributes.HasFlag(FileAttributes.ReparsePoint) &&
                            File.Exists(Resolve(root,relative + "/" + d.Name + "/SKILL.md")));
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    warnings.Add($"Skipped {relative} — {e.Message}");
                    return false;
                }
            }
            return relative switch
            {
                ".codex/skills" or ".codex/agents" or ".claude/agents" or ".agents/skills"
                    => Directory.Exists(location),
                ".codex/config.toml" or "CLAUDE.md" or "CLAUDE.local.md" or ".claude/CLAUDE.md" or ".claude/settings.json" or
                    ".claude/settings.local.json" or "AGENTS.md" or ProfilePath => File.Exists(location),
                _ => File.Exists(location) || Directory.Exists(location)
            };
        }
    }

    private static ModelSetting? Model(string root,string relative)
    {
        if (relative is not (".codex/config.toml" or ".claude/settings.json" or ".claude/settings.local.json")) return null;
        try
        {
            using var stream = File.Open(Resolve(root,relative),FileMode.Open,FileAccess.Read,FileShare.Read);
            if (stream.Length is 0 or > 65536) return null;
            var bytes = new byte[stream.Length];
            stream.ReadExactly(bytes);
            var text = Utf8.GetString(bytes).TrimStart('\uFEFF');
            string? name = null;
            if (relative.EndsWith(".toml"))
            {
                // Deliberately narrow TOML subset. Decline ambiguous or multiline values.
                foreach (var line in text.Split('\n').Select(l => l.Trim()))
                {
                    if (line.Length == 0 || line.StartsWith('#')) continue;
                    if (line.StartsWith('[')) break;
                    if (line.Contains("\"\"\"") || line.Contains("'''")) return null;
                    if (!line.StartsWith("model",StringComparison.Ordinal)) continue;
                    var match = Regex.Match(line,"^model\\s*=\\s*([\"'])([A-Za-z0-9._:/-]+)\\1\\s*(#.*)?$");
                    if (!match.Success) continue;
                    if (name != null) return null;
                    name = match.Groups[2].Value;
                }
            }
            else
            {
                using var document = JsonDocument.Parse(text,new JsonDocumentOptions { AllowDuplicateProperties = false });
                if (document.RootElement.ValueKind == JsonValueKind.Object &&
                    document.RootElement.TryGetProperty("model",out var field) && field.ValueKind == JsonValueKind.String)
                    name = field.GetString();
            }
            return name != null && Regex.IsMatch(name,@"\A[A-Za-z0-9][A-Za-z0-9._:/-]{0,95}\z")
                ? new(relative,name) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or JsonException)
        {
            return null;
        }
    }
}
