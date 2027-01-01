using System.Collections.Concurrent;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Resolves the branded per-user data and the exact older Manager data location.
internal static class ManagerProfile
{
    internal const string Relative = "Praxis by Mannstaedt/Manager";
    private const string LegacyRelative = "Praxis/Manager";

    internal static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
        Environment.SpecialFolderOption.DoNotVerify);

    internal static string Directory(string profile,bool legacy = false)
    {
        Require(Path.IsPathFullyQualified(profile),"Windows local application data is unavailable.");
        return Path.Combine(profile,(legacy ? LegacyRelative : Relative).Replace('/',Path.DirectorySeparatorChar));
    }

    internal static string? FindFormerData(string profile,string relative)
    {
        // The shared former namespace may be another application’s junction.
        if (IsLink(Path.Combine(profile,"Praxis")) || IsLink(Directory(profile,legacy:true))) return null;
        return Resolve(profile,LegacyRelative + "/" + relative);

        static bool IsLink(string path)
        {
            try { return File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint); }
            catch (FileNotFoundException) { return false; }
            catch (DirectoryNotFoundException) { return false; }
        }
    }
}

// Keeps the private checkout index in the current user's Manager data.
internal static class HistoryLocation
{
    private const string IndexPath = "History/v3";
    private static readonly ConcurrentDictionary<string,string> profiles = new(StringComparer.OrdinalIgnoreCase);

    // Test hosts explicitly bind a disposable tree. A restarted host binds the same tree again.
    internal static IDisposable Isolate(string tree,string? profile = null)
    {
        var root = Root(tree);
        Require(profiles.TryAdd(root,profile ?? Path.Combine(root,".test-profile")),"Trial already registered.");
        return new Scope(root);
    }

    // Drop the exact binding when the disposable fixture is torn down.
    private sealed class Scope(string root) : IDisposable
    {
        public void Dispose() => profiles.TryRemove(root,out _);
    }

    private static string Profile(string project)
    {
        var profile = ManagerProfile.Local;
        if (!profiles.IsEmpty)
            for (var dir = new DirectoryInfo(project); dir != null; dir = dir.Parent)
                if (profiles.TryGetValue(dir.FullName,out var scoped)) { profile = scoped; break; }
        return profile;
    }

    internal static string Index(string project) => Resolve(ManagerProfile.Directory(Profile(project)),IndexPath);

    internal static string? FormerIndex(string project) =>
        ManagerProfile.FindFormerData(Profile(project),IndexPath);

    internal static string Display(Checkout checkout) =>
        Path.Combine("%LOCALAPPDATA%",(ManagerProfile.Relative + "/" + IndexPath).Replace('/',Path.DirectorySeparatorChar),
            Path.GetFileName(checkout.Destination));

    internal static void Validate(string project,string path)
    {
        var store = Directory.GetParent(path)!.Parent!.FullName;
        if (Under(project,store) || Under(store,project))
            throw new IOException("Private history and project directories must be separate.");
        CheckDirectories(path);

        static bool Under(string path,string parent) => path.Equals(parent,StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith(parent + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
    }

    internal static void CheckDirectories(string path,string? boundary = null)
    {
        for (var dir = new DirectoryInfo(path); dir != null; dir = dir.Parent)
        {
            if (Checkout.Exists(dir.FullName) && !dir.Exists)
                throw new IOException($"Expected a private history directory at {dir.FullName}.");
            if (Checkout.Exists(Path.Combine(dir.FullName,LockPath)) ||
                Checkout.Exists(Path.Combine(dir.FullName,ProfilePath)))
                throw new IOException("Private history cannot be placed inside a worktree.");
            if (dir.FullName.Equals(boundary,StringComparison.OrdinalIgnoreCase)) break;
        }
    }
}
