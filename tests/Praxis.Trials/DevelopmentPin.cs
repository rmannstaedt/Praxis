using System.IO;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Trials;

public static class DevelopmentPin
{
    // Review this identity separately from any future change to Manager's default.
    private const string Approved = "4A5CEB2FC84225F6DB373C3BD9D399A91B82A010E46C8EFD8F353945069E1F05";

    public static string Verify(string directory)
    {
        var root = Root(directory);
        var bytes = Read(root,LockPath) ?? throw new InvalidDataException("Missing development lock.");
        Require(Hash(bytes) == Approved,"Unapproved development pin.");
        var pin = Decode<Pin>(bytes);
        foreach (var (file,hash) in pin.Files)
            Require(Digest(Read(root,file)) == hash,$"Development pin mismatch in {file}.");
        var profile = Decode<Profile>(Read(root,ProfilePath) ?? throw new InvalidDataException("Missing development profile."));
        Require(profile is { SchemaVersion:1, InteractiveTests:"explicit",IndependentReview:"requiredForImplementation",
                FinalRequiresFull:false,VerificationGuide:"docs/Verification.md" } &&
            pin.Requested.SequenceEqual(profile.Modules) && Read(root,profile.VerificationGuide) is { Length:>0 },
            "Development settings differ from the approved declaration.");
        return $"Verified {pin.FrameworkVersion}, {pin.Files.Count} files, " +
            $"{pin.Files.Keys.Count(p => p.EndsWith("/SKILL.md",StringComparison.Ordinal))} skills.";
    }
}
