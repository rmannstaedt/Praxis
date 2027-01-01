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

    // Client/adoption metadata containers are inspected by the route reader at
    // their owning directory. An ordinary directory named "skills" can itself
    // contain a selected project and is not a client metadata container.
    private static readonly HashSet<string> RouteContainers = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".agents", ".claude", ".codex", ".praxis-history", ".ai", ".github"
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
        file.Name.ToLowerInvariant() is "package.json" or "pyproject.toml" or "cargo.toml" or "pom.xml" or
            "build.gradle" or "build.gradle.kts" or "settings.gradle" or "settings.gradle.kts";

    internal static bool HasProjectFile(DirectoryInfo directory) => directory.EnumerateFiles().Any(IsProjectFile);

    // A native, meaningful entry is a candidate indicator, not installation ownership.
    internal static bool HasLocalSkills(string root,string relative,CancellationToken cancellation)
    {
        var location = Storage.Resolve(root,relative);
        if (!Directory.Exists(location)) return false;
        bool codex = relative != ".claude/skills";
        return Visit(new DirectoryInfo(location),0);

        bool Visit(DirectoryInfo directory,int depth)
        {
            cancellation.ThrowIfCancellationRequested();
            if (depth > 0)
            {
                string path = Path.GetRelativePath(root,Path.Combine(directory.FullName,"SKILL.md")).Replace('\\','/');
                var entry = new FileInfo(Storage.Resolve(root,path));
                if (entry.Exists && entry.Length is > 0 and <= 65536 &&
                    LegacySkills.DeclaredName(Storage.ReadCancellable(root,path,cancellation)!,requireDescription:codex) != null)
                    return true;
            }
            if (depth == (codex ? 3 : 1)) return false;
            foreach (var child in directory.EnumerateDirectories())
            {
                cancellation.ThrowIfCancellationRequested();
                if (child.Name.StartsWith('.') || Ignore.Contains(child.Name) || child.Attributes.HasFlag(FileAttributes.ReparsePoint)) continue;
                if (Visit(child,depth + 1)) return true;
            }
            return false;
        }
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

    // Managed writes are guarded by actual nested installation ownership, not a Git marker.
    // Discovery of unowned legacy files separately avoids annexing foreign checkouts.
    internal static bool InsideNestedInstallation(string root,string directory)
    {
        for (string? current = directory; current != null; current = Path.GetDirectoryName(current))
        {
            if (current.Equals(root,StringComparison.OrdinalIgnoreCase)) return false;
            if (HasInstallation(current) || File.Exists(Storage.Resolve(current,Storage.ProfilePath))) return true;
            if (Directory.Exists(current) && Checkout.HasPending(current)) return true;
        }
        throw new IOException("The destination falls outside the selected project.");
    }

    internal static bool HasInstallation(string root) =>
        File.Exists(Storage.Resolve(root,Storage.LockPath)) || File.Exists(Storage.Resolve(root,".agents/framework/catalog.json"));

    // Enumerate in-scope physical descendants for preview, not automatic project suggestions.
    // A nested Git marker matters to the clients' discovery defaults, not project eligibility.
    internal static IEnumerable<(string Root,bool Visible)> RouteDescendants(string root,CancellationToken cancellation,ICollection<string> warnings)
    {
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new(root));
        while (pending.TryPop(out var folder))
        {
            cancellation.ThrowIfCancellationRequested();
            DirectoryInfo[] children;
            try { children = folder.GetDirectories(); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                warnings.Add($"Cannot inspect nested client routes in {folder.FullName}: {error.Message}");
                continue;
            }
            foreach (var child in children.OrderBy(d => d.FullName,StringComparer.OrdinalIgnoreCase))
            {
                cancellation.ThrowIfCancellationRequested();
                if (Ignore.Contains(child.Name) || RouteContainers.Contains(child.Name)) continue;
                if (child.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    warnings.Add($"Cannot inspect nested client routes through the linked directory {child.FullName}.");
                    continue;
                }
                bool visible = !HasGitMarker(child.FullName);
                yield return (child.FullName,visible);
                if (visible) pending.Push(child);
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
                    Checkout.HasPending(path) || IntegrationRoutes.OrphanedClaudeEntry(path,cancellation) != null ||
                    new[] {".agents/skills",".codex/skills",".claude/skills"}.Any(relative => HasLocalSkills(path,relative,cancellation)))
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
