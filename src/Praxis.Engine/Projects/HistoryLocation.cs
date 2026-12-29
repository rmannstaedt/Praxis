using System.Collections.Concurrent;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Keeps the private checkout index in the current user's Manager data.
internal static class HistoryLocation
{
    private const string RelativeIndex = "Praxis/Manager/History/v3";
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

    internal static string Index(string project)
    {
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.DoNotVerify);
        if (!profiles.IsEmpty)
            for (var dir = new DirectoryInfo(project); dir != null; dir = dir.Parent)
                if (profiles.TryGetValue(dir.FullName,out var scoped)) { profile = scoped; break; }
        Require(Path.IsPathFullyQualified(profile),"Windows local application data is unavailable.");
        return Resolve(profile,RelativeIndex);
    }

    internal static string Display(Checkout checkout) =>
        Path.Combine("%LOCALAPPDATA%",RelativeIndex.Replace('/',Path.DirectorySeparatorChar),Path.GetFileName(checkout.Destination));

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
            if (Checkout.Exists(Path.Combine(dir.FullName,".git")) || Checkout.Exists(Path.Combine(dir.FullName,LockPath)) ||
                Checkout.Exists(Path.Combine(dir.FullName,ProfilePath)))
                throw new IOException("Private history cannot be placed inside a worktree.");
            if (dir.FullName.Equals(boundary,StringComparison.OrdinalIgnoreCase)) break;
        }
    }
}
