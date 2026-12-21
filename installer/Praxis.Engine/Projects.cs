namespace Praxis.Engine;

public record ScanResult(string[] Projects, string[] Skipped);

public static class Projects
{
    static readonly HashSet<string> Ignore = new(StringComparer.OrdinalIgnoreCase)
    {
        "bin","obj","node_modules","packages","artifacts","target","dist","Praxis-Lab","vendor"
    };

    internal static bool IsFramework(string path) =>
        File.Exists(Path.Combine(path,"Praxis.slnx")) && File.Exists(Path.Combine(path,"Build-Candidate.ps1"));

    internal static bool HasGitMarker(string path)
    {
        var marker = Path.Combine(path,".git");
        return File.Exists(marker) || Directory.Exists(marker);
    }

    internal static bool InsideNestedRepository(string root,string directory)
    {
        for (string? current = directory; current != null; current = Path.GetDirectoryName(current))
        {
            if (current.Equals(root,StringComparison.OrdinalIgnoreCase)) return false;
            if (HasGitMarker(current)) return true;
        }
        throw new IOException("The destination falls outside the selected project.");
    }

    public static ScanResult Discover(IEnumerable<string> folders)
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var visited = new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        var skipped = new List<string>();
        void Visit(string directory, int depth)
        {
            try
            {
                var path = Storage.Root(directory);
                if (visited.TryGetValue(path,out var priorDepth) && priorDepth <= depth) return;
                visited[path] = depth;
                if (IsFramework(path)) return;
                var dir = new DirectoryInfo(path);
                if (HasGitMarker(path) ||
                    File.Exists(Path.Combine(path, Storage.LockPath)) || File.Exists(Path.Combine(path, Storage.ProfilePath)) ||
                    dir.EnumerateFiles().Any(f => f.Extension.ToLowerInvariant() is ".sln" or ".slnx" or ".csproj" or
                        ".fsproj" or ".vbproj" || f.Name is "package.json" or "pyproject.toml" or "Cargo.toml"))
                {
                    found.Add(path);
                    return;
                }
                if (depth == 3) return;
                foreach (var child in dir.EnumerateDirectories())
                    if (!child.Name.StartsWith('.') && !Ignore.Contains(child.Name) &&
                        (child.Attributes & (FileAttributes.Hidden | FileAttributes.ReparsePoint)) == 0)
                        Visit(child.FullName, depth + 1);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                skipped.Add($"{directory} — {e.Message}");
            }
        }
        foreach (var folder in folders) Visit(folder, 0);
        return new(found.OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase).ToArray(), skipped.ToArray());
    }
}
