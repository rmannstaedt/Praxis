using System.Text.Json;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.LegacyRepair;

// Setup-only entry point: no window, coding client, framework change or saved preference update.
internal static class Program
{
    internal const string Argument = "--repair-legacy-permissions";

    internal static int Main(string[] args)
    {
        if (args.Length != 2 && (args.Length != 4 || args[3] != "--temporary-session") || args[0] != Argument)
            return 2;
        if (args.Length == 2 && typeof(Program).Assembly.GetName().Version is not { Major:1,Minor:9,Build:10 })
            return 2;
        try
        {
            string? fixture = args.Length == 4 ? Root(args[2]) : null;
            using var isolation = fixture == null ? null : HistoryLocation.Isolate(fixture,fixture);
            var profile = fixture ?? ManagerProfile.Local;
            string data = ManagerProfile.Directory(profile,legacy:true);
            // Create the setup response before starting: an unwritable report must not conceal repairs.
            using var response = new StreamWriter(new FileStream(args[1],FileMode.CreateNew,FileAccess.Write,FileShare.Read),Utf8) { AutoFlush = true };
            var report = new LegacyPermissionReport(LegacyPermissionRepair.Directory,LegacyPermissionRepair.File,response.WriteLine);
            report.Try(data,() =>
            {
                Manager.RepairLegacyProfilePermissions(data,report,fixture);
                return false;
            });
            report.Try(Path.Combine(data,"workspaces.json"),() =>
            {
                foreach (var project in SavedProjects(data)) Manager.RepairLegacyProjectPermissions(project,report,fixture);
                return false;
            });
            response.WriteLine($"Legacy Praxis permissions: {report.Repaired.Count} repaired, {report.Warnings.Count} outstanding.");
            if (report.Warnings.Count != 0 && Directory.Exists(data))
            {
                var details = Resolve(Root(data),$"legacy-permissions-repair-{Guid.NewGuid():N}.txt");
                using var output = new StreamWriter(new FileStream(details,FileMode.CreateNew,FileAccess.Write,FileShare.Read),Utf8);
                foreach (var warning in report.Warnings) output.WriteLine(warning);
                response.WriteLine($"Details: {details}");
            }
            return report.Warnings.Count == 0 ? 0 : 1;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
        {
            Console.Error.WriteLine(error.Message);
            return 2;
        }
    }

    // Read only the original explicit-project list. The repair never loads the WPF
    // preference manager or changes saved preferences; journals still prove each target.
    private static string[] SavedProjects(string data)
    {
        if (!Directory.Exists(data)) return [];
        var bytes = Read(Root(data),"workspaces.json");
        if (bytes == null) return [];
        using var document = JsonDocument.Parse(bytes,new JsonDocumentOptions { AllowDuplicateProperties = false });
        var root = document.RootElement;
        Require(root.GetProperty("schemaVersion").GetInt32() == 1,"Unrecognised workspace settings.");
        var projects = root.GetProperty("projects").EnumerateArray().Select(p => p.GetString()).ToArray();
        Require(projects.All(p => p != null && Path.IsPathFullyQualified(p) && !p.StartsWith(@"\\",StringComparison.Ordinal) &&
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(p)) == p && Directory.GetParent(p) != null),"Unrecognised saved project path.");
        return projects.Select(p => p!).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }
}
