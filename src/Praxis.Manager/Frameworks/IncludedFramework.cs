using System.IO;
using System.Text.Json;
using Praxis.Engine;

namespace Praxis.Desktop;

// Resolves the installed framework folder and binds it to the included release identity.
internal static class IncludedFramework
{
    internal static string Folder => Path.Combine(AppContext.BaseDirectory,"frameworks",Bundle.BuiltIn.Version);
    internal static string Manifest => Path.Combine(Folder,"manifest.json");

    internal static Bundle Open() => OpenFolder(Folder);

    internal static Bundle OpenFolder(string folder)
    {
        try { return Bundle.InspectIncluded(Path.Combine(folder,"manifest.json")); }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or System.Text.DecoderFallbackException)
        {
            throw new InvalidDataException($"The included framework is unavailable. If bundled files are missing or an earlier private build is still installed, run the current Manager installer again. Open Manage frameworks to inspect the files or select another release. {error.Message}",error);
        }
    }
}
