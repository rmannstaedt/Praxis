using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Praxis.Engine;

public sealed record ModuleEvidence(string Module,string Path,string Signal);

public static class ModuleDetection
{
    private static readonly HashSet<string> Exclude = new(StringComparer.OrdinalIgnoreCase)
    {
        "bin","obj","artifacts","node_modules","packages","vendor","dist","target","build",
        "tests","test","fixtures","bin64","obj64"
    };

    private static readonly (string Module,string Signal,Regex Pattern)[] Signals =
    [
        ("sqlite","SQLite dependency or connection",Pattern(@"Microsoft\.Data\.Sqlite|System\.Data\.SQLite|sqlite3|\bSqliteConnection\b")),
        ("sqlserver","SQL Server dependency or connection",Pattern(@"Microsoft\.Data\.SqlClient|System\.Data\.SqlClient|EntityFrameworkCore\.SqlServer|\bSqlConnection\b")),
        ("database","database access or persistence dependency",Pattern(@"EntityFrameworkCore|\bDbContext\b|\bNpgsql\b|\bDapper\b|\bIDbConnection\b|\bSQLAlchemy\b")),
        ("wpf","WPF build setting or reference",Pattern(@"<UseWPF>\s*true\s*</UseWPF>|PresentationFramework|Microsoft\.WindowsDesktop\.App\.WPF")),
        ("ui","user interface dependency or build setting",Pattern(@"<UseWindowsForms>\s*true\s*</UseWindowsForms>|\bAvalonia\b|\bMicrosoft\.Maui\b|""react""|""vue""|""@angular/core""|""svelte""")),
        ("services","web host or background worker",Pattern(@"Microsoft\.NET\.Sdk\.(Web|Worker)|\bWebApplication\.CreateBuilder\s*\(|\bIHostedService\b|\bBackgroundService\b|""express""|""fastify""")),
        ("durable-files","file write, replacement or staging operation",Pattern(
            @"\bFile\.(WriteAll(?:Text|Bytes|Lines)(?:Async)?|AppendAll(?:Text|Lines)(?:Async)?|Copy|Move|Replace|Create)\s*\(|\bFileMode\.(Create|CreateNew|OpenOrCreate|Append)\b|\b(?:writeFile|writeFileSync|renameSync|copyFileSync|write_text|write_bytes)\s*\("))
    ];

    private static Regex Pattern(string text) => new(text,RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    public static ModuleEvidence[] Inspect(string root,CancellationToken token = default)
    {
        root = Storage.Root(root);
        var evidence = new Dictionary<string,ModuleEvidence>(StringComparer.Ordinal);
        var candidates = FindFiles(root,token).OrderBy(file => !IsManifest(file.Name))
            .ThenBy(file => file.FullName,StringComparer.OrdinalIgnoreCase);
        foreach (var file in candidates)
        {
            token.ThrowIfCancellationRequested();
            var relative = Path.GetRelativePath(root,file.FullName).Replace(Path.DirectorySeparatorChar,'/');
            if (IsManagedProject(file.Name))
                evidence.TryAdd("dotnet",new("dotnet",relative,".NET project file"));
            string content;
            try { content = ReadText(file.FullName,token); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { continue; }
            // XML values are evidence only. Never load MSBuild targets or run a build.
            if (IsManagedProject(file.Name))
            {
                try { content = XDocument.Parse(content).ToString(SaveOptions.DisableFormatting); }
                catch (System.Xml.XmlException) { continue; }
            }
            foreach (var (module,signal,pattern) in Signals)
                if (!evidence.ContainsKey(module) && pattern.IsMatch(content))
                    evidence.Add(module,new(module,relative,signal));
        }
        return evidence.Values.OrderBy(item => item.Module,StringComparer.Ordinal).ToArray();
    }

    private static FileInfo[] FindFiles(string root,CancellationToken token)
    {
        var pending = new Queue<DirectoryInfo>();
        pending.Enqueue(new(root));
        var candidates = new List<FileInfo>();
        while (pending.TryDequeue(out var directory))
        {
            token.ThrowIfCancellationRequested();
            try
            {
                if (!directory.FullName.Equals(root,StringComparison.OrdinalIgnoreCase) && Projects.HasGitMarker(directory.FullName)) continue;
                foreach (var entry in directory.EnumerateFileSystemInfos())
                {
                    token.ThrowIfCancellationRequested();
                    if (entry.Name.StartsWith('.') || (entry.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    if (entry is DirectoryInfo subdirectory && !Exclude.Contains(entry.Name))
                        pending.Enqueue(subdirectory);
                    if (entry is FileInfo file && IsCandidate(file))
                        candidates.Add(file);
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
        return candidates.ToArray();
    }

    private static string ReadText(string path,CancellationToken token)
    {
        using var stream = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream,Encoding.UTF8,true);
        var text = new StringBuilder();
        Span<char> buffer = stackalloc char[4096];
        // A decoded character cannot consume less than one byte with the supported
        // encodings. An append during scanning must not keep this read open indefinitely.
        long remaining = stream.Length;
        while (remaining > 0)
        {
            token.ThrowIfCancellationRequested();
            int count = reader.Read(buffer[..(int)Math.Min(remaining,buffer.Length)]);
            if (count == 0) break;
            text.Append(buffer[..count]);
            remaining -= count;
        }
        return text.ToString();
    }

    private static bool IsManagedProject(string name) =>
        Path.GetExtension(name).ToLowerInvariant() is ".csproj" or ".fsproj" or ".vbproj";
    private static bool IsManifest(string name) => IsManagedProject(name) ||
        name.ToLowerInvariant() is "directory.build.props" or "directory.packages.props" or "package.json" or "pyproject.toml" or "cargo.toml";
    private static bool IsCandidate(FileInfo file) => IsManifest(file.Name) ||
        file.Extension.ToLowerInvariant() is ".cs" or ".fs" or ".vb" or ".py" or ".js" or ".ts" or ".rs";
}
