using System.IO;
using Praxis.Engine;

namespace Praxis.Desktop;

// Retains the saved release location and identity so Manager can detect later changes.
internal sealed record KitRegistration(string Manifest,string Version,string Digest)
{
    internal static KitRegistration Verify(Bundle kit,string expected)
    {
        if (kit.Source == null || !kit.Id.Equals(expected.Trim(),StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The saved framework does not match the reviewed version.");
        return new(kit.Source,kit.Version,kit.Id);
    }

    internal void Validate()
    {
        if (string.IsNullOrWhiteSpace(Manifest) || !Path.IsPathFullyQualified(Manifest) ||
            Manifest.StartsWith(@"\\",StringComparison.Ordinal) || Manifest != Path.GetFullPath(Manifest) ||
            Path.GetFileName(Manifest) != "manifest.json" || string.IsNullOrWhiteSpace(Version) ||
            !Bundle.SupportedVersion(Version) || Version == Bundle.BuiltIn.Version ||
            Digest is not {Length:64} || !Digest.All(char.IsAsciiHexDigitUpper))
            throw new InvalidDataException("Invalid local release registration.");
    }

    internal Bundle Open()
    {
        Validate();
        var kit = Bundle.Open(Manifest);
        if (kit.Version != Version || kit.Id != Digest)
            throw new InvalidDataException("The saved release has changed. Restore the original release files and select it again.");
        return kit;
    }
}
