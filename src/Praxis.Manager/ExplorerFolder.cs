using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace Praxis.Desktop;

// Opens an existing folder for manual inspection and reports Shell errors in the caller's window.
internal static class ExplorerFolder
{
    internal static string Open(string folder)
    {
        if (!Directory.Exists(folder)) return $"The folder is unavailable. {folder}";
        try
        {
            using var explorer = Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });
            return "";
        }
        catch (Exception error) when (error is Win32Exception or IOException or UnauthorizedAccessException)
        {
            return error.Message;
        }
    }
}
