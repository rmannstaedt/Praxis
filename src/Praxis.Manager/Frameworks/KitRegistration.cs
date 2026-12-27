using System.IO;
using System.Text.Json.Serialization;
using Praxis.Engine;

namespace Praxis.Desktop;

// Retains the saved release location and identity so Manager can detect later changes.
internal sealed record KitRegistration(string Manifest,string Version,string Digest)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Alias { get; init; }

    internal static KitRegistration Verify(Bundle kit,string expected)
    {
        if (!kit.Id.Equals(expected.Trim(),StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The saved framework does not match the reviewed version.");
        return FromLocal(kit);
    }

    internal static KitRegistration FromLocal(Bundle kit) =>
        new(kit.Source ?? throw new InvalidDataException("Choose a local framework release."),kit.Version,kit.Id);

    internal static KitRegistration InspectLocal(string manifest)
    {
        manifest = Path.GetFullPath(manifest);
        var (version,id) = Bundle.InspectLocal(manifest);
        return new(manifest,version,id);
    }

    internal void Validate()
    {
        ValidateSavedChoice();
        if (!Bundle.SupportedVersion(Version))
            throw new InvalidDataException($"Framework {Version} is no longer supported.");
        if (Version == Bundle.BuiltIn.Version)
            throw new InvalidDataException("This version is included with Manager.");
    }

    // Older Manager versions could register a release that is now included.
    internal void ValidateSavedChoice()
    {
        if (string.IsNullOrWhiteSpace(Manifest) || !Path.IsPathFullyQualified(Manifest) ||
            Manifest.StartsWith(@"\\",StringComparison.Ordinal) || Manifest != Path.GetFullPath(Manifest) ||
            Path.GetFileName(Manifest) != "manifest.json" || string.IsNullOrWhiteSpace(Version) ||
            !Bundle.RecognizedVersion(Version) ||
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

    internal FrameworkDraft.ReleaseEdits? InspectEdits()
    {
        Validate();
        return FrameworkDraft.InspectReleaseEdits(Manifest,Version,Digest);
    }
}
