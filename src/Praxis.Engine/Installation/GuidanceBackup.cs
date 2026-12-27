using System.Globalization;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Identifies the original document and this particular installation across upgrades and restarts.
internal sealed record GuidanceReview(string Adoption,string Backup,string OriginalHash)
{
    internal string Receipt => $"guidance-reviewed-{Adoption}.txt";
}

// Restricts extra transaction paths to collision-free, byte-for-byte copies of project instructions.
internal static class GuidanceBackup
{
    private const string BaseName = "AGENTS.bak";

    internal static bool IsBackup(string path)
    {
        if (path == BaseName) return true;
        if (!path.StartsWith(BaseName + ".",StringComparison.Ordinal)) return false;
        var suffix = path[(BaseName.Length + 1)..];
        return int.TryParse(suffix,NumberStyles.None,CultureInfo.InvariantCulture,out var number) &&
            number > 0 && suffix == number.ToString(CultureInfo.InvariantCulture);
    }

    internal static Image Copy(string root,byte[] content)
    {
        for (int index = 0; index < int.MaxValue; index++)
        {
            var name = index == 0 ? BaseName : BaseName + "." + index.ToString(CultureInfo.InvariantCulture);
            var path = Resolve(root,name);
            if (Directory.Exists(path) || File.Exists(path)) continue;
            return new(name,null,content,RestoreAccess:ProjectFileAccess.Read(Resolve(root,LegacySkills.GuidancePath)));
        }
        throw new IOException("No available name for the AGENTS.md backup.");
    }

    internal static GuidanceReview? Pending(Journal? adoption,Checkout checkout)
    {
        if (adoption?.Backup is not { } backup) return null;
        var review = new GuidanceReview(adoption.Id,backup.Path,Hash(backup.After!));
        return Read(checkout.History,review.Receipt) is { } bytes && bytes.AsSpan().SequenceEqual(Utf8.GetBytes(backup.Path))
            ? null : review;
    }

    // On removal, save any merged document before bringing back the archived original.
    internal static bool Restore(string root,Image guidance,byte[]? active,string[] tools,List<Image> images)
    {
        if (active == null || !LegacySkills.HasExactRouting(active,tools)) return false;
        if (!active.AsSpan().SequenceEqual(LegacySkills.WithRouting(null,tools)))
            images.Add(Copy(root,active));
        images.Add(new(LegacySkills.GuidancePath,active,guidance.Before,RestoreAccess:guidance.BeforeAccess));
        return true;
    }

    internal static void Validate(Journal journal,bool installing,Image guidance,string[] tools)
    {
        var original = installing ? guidance.Before : guidance.After;
        var active = installing ? guidance.After : guidance.Before;
        var backups = journal.Images.Where(i => IsBackup(i.Path)).ToArray();
        Require(original != null && active != null && guidance.PinnedBefore == null &&
            backups.All(i => i.PinnedBefore == null),"Incomplete AGENTS.md history.");
        var fresh = Digest(active) == Digest(LegacySkills.WithRouting(null,tools));
        var expected = installing || fresh ? 1 : 2;
        Require(backups.Length == expected && (fresh || !installing && LegacySkills.HasExactRouting(active,tools)),
            "Invalid replacement guidance in project history.");
        var saved = backups[0];
        Require(installing ? saved.Before == null && Digest(saved.After) == Digest(original)
                           : saved.After == null && Digest(saved.Before) == Digest(original),
            "The backup differs from the original AGENTS.md.");
        if (expected == 2)
            Require(backups[1].Before == null && Digest(backups[1].After) == Digest(active),
                "The saved merge differs from the active AGENTS.md.");
    }
}
