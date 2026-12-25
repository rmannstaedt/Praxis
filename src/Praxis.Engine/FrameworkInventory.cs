using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// The guidance and client contracts keep their established paths. A release supplies
// its own skill names, module membership and supporting Markdown inventory.
internal static class FrameworkInventory
{
    internal const int Version = 2;
    internal const string DraftMarker = ".praxis-draft.json";

    internal static byte[] EncodeDocument<T>(T value) => [..Encode(value),10];

    internal static bool IsSkillName(string name) => name is { Length: >0 and <=64 } && IsFileComponent(name) &&
        Regex.IsMatch(name,@"\A[a-z][a-z0-9]*(?:-[a-z0-9]+)*\z",RegexOptions.NonBacktracking);

    internal static Dictionary<string,string> SkillModules(Dictionary<string,Module> modules)
    {
        var result = new Dictionary<string,string>(StringComparer.Ordinal);
        foreach (var (module,definition) in modules)
        foreach (var name in definition.Skills)
            Require(IsSkillName(name) && result.TryAdd(name,module),$"Invalid or duplicate skill {name}.");
        return result;
    }

    internal static Dictionary<string,Entry> Guidance(Dictionary<string,Module> modules) => Bundle.Baseline.Files
        .Where(entry => !entry.Source.StartsWith("skills/",StringComparison.Ordinal) &&
            (entry.Module == null || modules.ContainsKey(entry.Module)))
        .ToDictionary(entry => entry.Source,StringComparer.Ordinal);

    internal static Entry SkillFile(string path,IReadOnlyDictionary<string,string> skills,string hash)
    {
        var parts = path.Split('/');
        Require(parts.Length >= 3 && parts[0] == "skills" && parts.All(part => IsFileComponent(part) && !part.StartsWith('.')) &&
            path.EndsWith(".md",StringComparison.OrdinalIgnoreCase) && !LegacySkills.IsProjectCompanion(path) &&
            (!parts[^1].Equals("SKILL.md",StringComparison.OrdinalIgnoreCase) || parts.Length == 3 && parts[^1] == "SKILL.md"),
            $"Expected a skill entry or supporting Markdown file at {path}. Project guidance is project-owned.");
        if (!skills.TryGetValue(parts[1],out var owner))
            throw new InvalidDataException($"Missing SKILL.md or module assignment for {parts[1]}.");
        return new(path,owner,".agents/" + path,hash);
    }

    internal static void Validate(Manifest manifest)
    {
        Require(manifest.Retired.Length == 0 && manifest.Modules.ContainsKey("core"),"Invalid framework inventory.");
        foreach (var (name,module) in manifest.Modules)
            Require(Bundle.Baseline.Modules.TryGetValue(name,out var original) &&
                original.Requires.SequenceEqual(module.Requires) && module.Requires.All(manifest.Modules.ContainsKey),
                $"Unknown module or incompatible dependencies for {name}.");

        var skills = SkillModules(manifest.Modules);
        var guidance = Guidance(manifest.Modules);
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var entries = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in manifest.Files)
        {
            Require(IsHash(file.Sha256) && paths.Add(file.Source),$"Invalid or duplicate framework file {file.Source}.");
            var expected = guidance.Remove(file.Source,out var guide) ? guide! : SkillFile(file.Source,skills,file.Sha256);
            Require(file.Module == expected.Module && file.Path == expected.Path,$"Invalid ownership for {file.Source}.");
            if (file.Source.StartsWith("skills/",StringComparison.Ordinal) && file.Source.EndsWith("/SKILL.md",StringComparison.Ordinal))
                entries.Add(file.Source.Split('/')[1]);
        }
        Require(guidance.Count == 0 && entries.SetEquals(skills.Keys),"The framework is missing required guidance or a skill entry.");
    }

    internal static IEnumerable<string> FilesAt(string root)
    {
        foreach (var file in Walk(Root(root))) yield return file;

        IEnumerable<string> Walk(string directory)
        {
            foreach (var entry in new DirectoryInfo(directory).EnumerateFileSystemInfos())
            {
                var path = Path.GetRelativePath(root,entry.FullName).Replace('\\','/');
                Require(!entry.Attributes.HasFlag(FileAttributes.ReparsePoint),$"Linked framework entry {path}.");
                if (entry is DirectoryInfo child)
                {
                    foreach (var file in Walk(child.FullName)) yield return file;
                }
                else yield return path;
            }
        }
    }
}
