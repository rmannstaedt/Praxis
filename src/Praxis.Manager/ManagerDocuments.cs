using System.Diagnostics;
using System.IO;

namespace Praxis.Desktop;

internal static class ManagerDocuments
{
    internal const string UserManual = "Praxis-User-Manual.pdf";
    internal const string AdministratorsGuide = "Praxis-Administrators-Guide.pdf";

    internal static void OpenGuide(string filename)
    {
        var path = Path.Combine(AppContext.BaseDirectory,filename);
        // Check the installed file before asking Windows to open it.
        _ = File.GetAttributes(path);
        using var process = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    internal static string ReadLicense(string filename)
    {
        try { return File.ReadAllText(Path.Combine(AppContext.BaseDirectory,filename)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return "The license file is missing or unreadable. Run Praxis Manager setup again to restore it.";
        }
    }
}
