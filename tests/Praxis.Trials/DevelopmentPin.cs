using System.IO;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Trials;

// Compares the checkout's skills with their receipt independently of the bundled release.
public static class DevelopmentPin
{
    public static string Verify(string directory)
    {
        var root = Root(directory);
        var bytes = Read(root,LockPath) ?? throw new InvalidDataException("Missing development lock.");
        // The reviewed project receipt advances with its managed files. The
        // bundled kit and its release verification have their own inputs.
        var pin = Pin.Read(bytes)!;
        Require(Encode(pin).AsSpan().SequenceEqual(bytes),"The development lock differs from a Manager receipt.");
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
