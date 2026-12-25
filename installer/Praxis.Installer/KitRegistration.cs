using System.IO;
using Praxis.Engine;

namespace Praxis.Installer;

// Store an explicit local trust decision. A manifest's own file hashes cannot establish its origin.
internal sealed record KitRegistration(string Manifest,string Version,string Digest)
{
    internal static KitRegistration Verify(Bundle kit,string expected)
    {
        if (kit.Source == null || !kit.Id.Equals(expected.Trim(),StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("This manifest does not match the independently supplied SHA-256.");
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
            throw new InvalidDataException("The selected release has changed. Check its source and re-import it.");
        return kit;
    }
}
