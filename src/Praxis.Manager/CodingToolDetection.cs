using System.IO;
using System.Runtime.InteropServices;
using Praxis.Engine;

namespace Praxis.Desktop;

// Checks local installations to seed tool choices without starting clients.
internal static class CodingToolDetection
{
    private const string CodexPackage = "OpenAI.Codex_2p2nqsd0c76g0";

    internal static string[] Inspect()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var paths = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator)
            .Select(path => path.Trim().Trim('"'))
            .Append(Path.Combine(home,".local","bin"))
            .Append(Path.Combine(appData,"npm"))
            .Where(path => Path.IsPathFullyQualified(path) && Path.GetPathRoot(path)?.Length == 3)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        return Find(paths,HasCodexPackage());
    }

    internal static string[] Find(IReadOnlyCollection<string> paths,bool codexPackage)
    {
        var tools = new List<string>();
        if (codexPackage || paths.Any(path => HasExecutable(path,"codex.exe") ||
            HasNpmCommand(path,"codex","@openai","codex")))
            tools.Add(CodingTools.Codex);
        if (paths.Any(path => HasExecutable(path,"claude.exe") ||
            HasNpmCommand(path,"claude","@anthropic-ai","claude-code")))
            tools.Add(CodingTools.ClaudeCode);
        return tools.ToArray();
    }

    private static bool HasExecutable(string directory,string name)
    {
        try { return new FileInfo(Path.Combine(directory,name)) is { Exists: true, Length: > 0 }; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return false; }
    }

    private static bool HasNpmCommand(string directory,string command,string scope,string package) =>
        File.Exists(Path.Combine(directory,command + ".cmd")) &&
        File.Exists(Path.Combine(directory,"node_modules",scope,package,"package.json"));

    private static bool HasCodexPackage()
    {
        const int insufficientBuffer = 122;
        uint count = 0, length = 0;
        // The size query is enough to confirm a package registered for this user.
        return GetPackagesByPackageFamily(CodexPackage,ref count,IntPtr.Zero,ref length,IntPtr.Zero) == insufficientBuffer &&
            count > 0;
    }

    [DllImport("kernel32.dll",CharSet = CharSet.Unicode,ExactSpelling = true)]
    private static extern int GetPackagesByPackageFamily(string family,ref uint count,IntPtr names,
        ref uint length,IntPtr buffer);
}
