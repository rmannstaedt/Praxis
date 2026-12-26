namespace Praxis.Engine;

// Reports skipped locations alongside projects to expose discovery gaps.
public record ScanResult(string[] Projects, string[] Skipped)
{
    public string[] Unavailable { get; init; } = [];
}

// Discovers project roots while protecting releases and authoring material from installation.
public static class Projects
{
    static readonly HashSet<string> Ignore = new(StringComparer.OrdinalIgnoreCase)
    {
        "bin","obj","node_modules","packages","artifacts","target","dist","Praxis-Lab","vendor"
    };

    private static readonly HashSet<string> ReleaseFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        "framework","kits","releases"
    };

    internal const string ProtectedRelease = "Praxis release and authoring folders are protected. Select the project root instead.";

    // The source checkout is a project. Its release material cannot be enrolled
    // as a separate project, even through an explicit or previously saved path.
    internal static bool IsProtectedReleasePath(string path,bool ignoreDraftMarkerAtRoot = false)
    {
        for (var folder = new DirectoryInfo(path); folder.Parent is { } parent; folder = parent)
        {
            bool ownDraft = ignoreDraftMarkerAtRoot && folder.FullName.Equals(path,StringComparison.OrdinalIgnoreCase);
            if (folder.Name.StartsWith(".praxis-framework-stage-",StringComparison.OrdinalIgnoreCase) ||
                !ownDraft && File.Exists(Path.Combine(folder.FullName,FrameworkInventory.DraftMarker)) ||
                File.Exists(Path.Combine(folder.FullName,"manifest.json")) && File.Exists(Path.Combine(folder.FullName,"catalog.json")) &&
                File.Exists(Path.Combine(folder.FullName,"guidance","start.md")))
                return true;
            if (ReleaseFolders.Contains(folder.Name) &&
                File.Exists(Path.Combine(parent.FullName,"Praxis.slnx")) &&
                File.Exists(Path.Combine(parent.FullName,"src","Praxis.Engine","Praxis.Engine.csproj")))
                return true;
        }
        return false;
    }

    internal static bool HasGitMarker(string path)
    {
        var marker = Path.Combine(path,".git");
        return File.Exists(marker) || Directory.Exists(marker);
    }

    internal static bool IsProjectFile(FileInfo file) =>
        file.Extension.ToLowerInvariant() is ".sln" or ".slnx" or ".csproj" or ".fsproj" or ".vbproj" ||
        file.Name.ToLowerInvariant() is "package.json" or "pyproject.toml" or "cargo.toml";

    internal static bool HasProjectFile(DirectoryInfo directory) => directory.EnumerateFiles().Any(IsProjectFile);

    internal static bool InsideNestedRepository(string root,string directory)
    {
        for (string? current = directory; current != null; current = Path.GetDirectoryName(current))
        {
            if (current.Equals(root,StringComparison.OrdinalIgnoreCase)) return false;
            if (HasGitMarker(current)) return true;
        }
        throw new IOException("The destination falls outside the selected project.");
    }

    internal static bool HasInstallation(string root) =>
        File.Exists(Storage.Resolve(root,Storage.LockPath)) || File.Exists(Storage.Resolve(root,".agents/framework/catalog.json"));

    // A Git parent's workflows are visible in its subprojects. Never introduce an
    // inherited second installation above an existing one in that discovery scope.
    // Called only for a chosen operation. Inventory keeps its normal scan limits.
    internal static void CheckNestedInstallations(string root,Func<string,bool> hasPending)
    {
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new(root));
        while (pending.TryPop(out var folder))
        {
            foreach (var child in folder.EnumerateDirectories())
            {
                if (child.Name.StartsWith('.') || Ignore.Contains(child.Name) ||
                    child.Attributes.HasFlag(FileAttributes.ReparsePoint) ||
                    HasGitMarker(child.FullName)) continue;
                Storage.Require(!hasPending(child.FullName) &&
                    (!Directory.Exists(Path.Combine(child.FullName,".agents")) || !HasInstallation(child.FullName)),
                    $"Praxis has a nested installation or pending change in this Git repository. Check {child.FullName}.");
                pending.Push(child);
            }
        }
    }

    // Report skipped paths alongside discovered roots so callers can distinguish an incomplete scan.
    public static ScanResult Discover(IEnumerable<string> folders,IEnumerable<string>? explicitRoots = null,
        IEnumerable<string>? excluded = null,CancellationToken cancellation = default)
    {
        var found = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        var visited = new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        var omitted = new HashSet<string>(excluded ?? [],StringComparer.OrdinalIgnoreCase);
        var skipped = new List<string>();
        var unavailable = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        cancellation.ThrowIfCancellationRequested();

        void Visit(string directory,int depth,bool manual = false)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                var path = Storage.Root(directory);
                if (IsProtectedReleasePath(path))
                {
                    if (depth == 0) skipped.Add($"{path} — {ProtectedRelease}");
                    return;
                }
                if (!manual && visited.TryGetValue(path,out var priorDepth) && priorDepth <= depth) return;
                visited[path] = depth;
                var dir = new DirectoryInfo(path);
                if (depth == 0)
                {
                    for (var parent = dir; parent != null; parent = parent.Parent)
                    {
                        if (parent.Name.StartsWith('.') || Ignore.Contains(parent.Name) ||
                            (parent == dir && parent.Attributes.HasFlag(FileAttributes.Hidden)))
                        {
                            skipped.Add($"{path} — outside the supported project locations.");
                            return;
                        }
                    }
                }
                if (manual || HasGitMarker(path) || File.Exists(Path.Combine(path,Storage.LockPath)) ||
                    File.Exists(Path.Combine(path,Storage.ProfilePath)) ||
                    File.Exists(Path.Combine(path,".agents/framework/catalog.json")) || HasProjectFile(dir) ||
                    Checkout.HasPending(path) || IntegrationRoutes.OrphanedClaudeEntry(path,cancellation) != null)
                {
                    if (manual) _ = dir.EnumerateFileSystemInfos().Any();
                    if (!omitted.Contains(path))
                        found.TryAdd(Checkout.DirectoryKey(path),path);
                    return;
                }
                if (depth == 3) return;
                foreach (var child in dir.EnumerateDirectories())
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (child.Name.StartsWith('.') || Ignore.Contains(child.Name)) continue;
                    if ((child.Attributes & FileAttributes.ReparsePoint) != 0)
                    {
                        skipped.Add($"{child.FullName} — linked folder.");
                        continue;
                    }
                    if ((child.Attributes & FileAttributes.Hidden) == 0)
                        Visit(child.FullName,depth + 1);
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or
                                      NotSupportedException or InvalidDataException)
            {
                unavailable.Add(directory);
                skipped.Add($"{directory} — {e.Message}");
            }
        }
        foreach (var folder in folders) Visit(folder,0);
        foreach (var folder in explicitRoots ?? []) Visit(folder,0,true);
        return new(found.Values.OrderBy(Path.GetFileName,StringComparer.OrdinalIgnoreCase)
            .ThenBy(p => p,StringComparer.OrdinalIgnoreCase).ToArray(),skipped.Distinct().ToArray()) { Unavailable = unavailable.ToArray() };
    }
}
