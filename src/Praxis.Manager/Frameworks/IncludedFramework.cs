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
            throw new InvalidDataException($"The included framework is unavailable. Open its folder under Manage frameworks and check the files. {error.Message}",error);
        }
    }
}
