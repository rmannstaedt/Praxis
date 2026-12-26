using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Praxis.Engine;

// Connects a proposed module to the source signal that justifies it.
public sealed record ModuleEvidence(string Module,string Path,string Signal);
// Reports incomplete scans alongside recommendations so omissions remain visible.
public sealed record ModuleScanResult(ModuleEvidence[] Evidence,string[] Warnings);

// Inspects project sources to recommend guidance without executing project code.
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

    // This convenience view omits warnings. Use Scan when a caller must explain incomplete results.
    public static ModuleEvidence[] Inspect(string root,CancellationToken token = default) => Scan(root,token).Evidence;

    // Retain partial evidence alongside warnings so an unreadable path cannot imply a negative match.
    /// <summary>Collects module signals and reports eligible files or directories that could not be inspected.</summary>
    public static ModuleScanResult Scan(string root,CancellationToken token = default)
    {
        root = Storage.Root(root);
        var evidence = new Dictionary<string,(ModuleEvidence Evidence,bool Manifest,string Path)>(StringComparer.Ordinal);
        List<string> warnings = [];
        foreach (var file in FindFiles(root,Report,token))
        {
            token.ThrowIfCancellationRequested();
            var relative = Path.GetRelativePath(root,file.FullName).Replace(Path.DirectorySeparatorChar,'/');
            var manifest = IsManifest(file.Name);
            if (IsManagedProject(file.Name))
                Record("dotnet",".NET project file");
            if (!Signals.Any(signal => Preferred(signal.Module))) continue;
            string content;
            try { content = ReadText(file.FullName,token); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                Report(file.FullName,error);
                continue;
            }
            // XML values are evidence only. Never load MSBuild targets or run a build.
            if (IsManagedProject(file.Name))
            {
                try { content = XDocument.Parse(content).ToString(SaveOptions.DisableFormatting); }
                catch (System.Xml.XmlException error)
                {
                    Report(file.FullName,error);
                    continue;
                }
            }
            foreach (var (module,signal,pattern) in Signals)
            {
                token.ThrowIfCancellationRequested();
                if (Preferred(module) && pattern.IsMatch(content)) Record(module,signal);
            }

            bool Preferred(string module) => !evidence.TryGetValue(module,out var prior) ||
                (manifest != prior.Manifest ? manifest : StringComparer.OrdinalIgnoreCase.Compare(file.FullName,prior.Path) < 0);

            void Record(string module,string signal)
            {
                if (Preferred(module)) evidence[module] = (new(module,relative,signal),manifest,file.FullName);
            }
        }
        return new(evidence.Values.Select(item => item.Evidence).OrderBy(item => item.Module,StringComparer.Ordinal).ToArray(),
            warnings.Distinct().Order(StringComparer.OrdinalIgnoreCase).ToArray());

        void Report(string path,Exception error) =>
            warnings.Add($"Module scan skipped {Path.GetRelativePath(root,path)} — {error.Message}");
    }

    private static IEnumerable<FileInfo> FindFiles(string root,Action<string,Exception> report,CancellationToken token)
    {
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new(root));
        while (pending.TryPop(out var directory))
        {
            token.ThrowIfCancellationRequested();
            IEnumerator<FileSystemInfo> entries;
            try
            {
                if (!directory.FullName.Equals(root,StringComparison.OrdinalIgnoreCase) && Projects.HasGitMarker(directory.FullName)) continue;
                entries = directory.EnumerateFileSystemInfos().GetEnumerator();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                report(directory.FullName,error);
                continue;
            }
            using (entries)
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    FileSystemInfo entry;
                    try
                    {
                        if (!entries.MoveNext()) break;
                        entry = entries.Current;
                    }
                    catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                    {
                        report(directory.FullName,error);
                        break;
                    }
                    try
                    {
                        if (entry.Name.StartsWith('.') || (entry.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    }
                    catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                    {
                        report(entry.FullName,error);
                        continue;
                    }
                    if (entry is DirectoryInfo subdirectory && !Exclude.Contains(entry.Name)) pending.Push(subdirectory);
                    if (entry is FileInfo file && IsCandidate(file)) yield return file;
                }
            }
        }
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
