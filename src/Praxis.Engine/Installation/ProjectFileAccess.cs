using System.Security.AccessControl;
using System.Security.Principal;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Observes access restrictions before copying or replacing data. Never modifies an ACL or owner.
internal static class ProjectFileAccess
{
    // Historic journals can mark original permissions as unknown. Do not replay saved ACLs.
    internal const string KeepPrivate = "";
    private const AccessControlSections Sections = AccessControlSections.Owner | AccessControlSections.Access;

    internal static string Read(string path) => new FileInfo(path).GetAccessControl(Sections).GetSecurityDescriptorSddlForm(Sections);
    internal static string Read(FileStream file) => file.GetAccessControl().GetSecurityDescriptorSddlForm(Sections);

    internal static void Same(string expected,string actual,string path)
    {
        Require(Equivalent(expected,actual),
            $"Current permissions would not be preserved by replacing {path}. No permissions were changed.");
    }

    internal static bool Equivalent(string expected,string actual)
    {
        var before = new RawSecurityDescriptor(expected);
        var after = new RawSecurityDescriptor(actual);
        return before.GetSddlForm(AccessControlSections.Access) == after.GetSddlForm(AccessControlSections.Access) &&
            (before.Owner == null || before.Owner == after.Owner);
    }

    // Test ordinary destination inheritance before retiring an existing file.
    internal static string Inherited(string directory)
    {
        var path = Resolve(directory,$".praxis-permissions-{Guid.NewGuid():N}.tmp");
        using var probe = new FileStream(path,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,4096,FileOptions.DeleteOnClose);
        return Read(probe);
    }

    // A copy must not broaden read access. Compare observed permissions instead of imposing
    // a fixed account list. The current user has already read the source; other principals
    // require corresponding grants. Decline an incompatible or uncertain access list.
    internal static void NoBroaderRead(string? source,string destination,string path)
    {
        if (string.IsNullOrEmpty(source)) return;
        var original = new RawSecurityDescriptor(source);
        var copy = new RawSecurityDescriptor(destination);
        using var identity = WindowsIdentity.GetCurrent();
        var current = identity.User;
        if ((original.Owner == copy.Owner || copy.Owner == current) &&
            original.GetSddlForm(AccessControlSections.Access) == copy.GetSddlForm(AccessControlSections.Access)) return;
        if (original.DiscretionaryAcl == null) return;
        Require(copy.DiscretionaryAcl != null &&
            original.DiscretionaryAcl.Cast<GenericAce>().All(ace => ace is CommonAce { IsCallback:false }) &&
            copy.DiscretionaryAcl.Cast<GenericAce>().All(ace => ace is CommonAce { IsCallback:false }),
            $"Cannot establish that copying to {path} would preserve access restrictions. No permissions were changed.");
        var before = original.DiscretionaryAcl.Cast<CommonAce>().ToArray();
        var after = copy.DiscretionaryAcl!.Cast<CommonAce>().ToArray();
        // A deny can be overridden by an earlier allow. Comparing unordered masks
        // cannot prove equivalent effective access when an ordered DACL differs.
        Require(!before.Any(ace => ace.AceQualifier == AceQualifier.AccessDenied && SensitiveRights(ace) != 0),
            $"Cannot establish that copying to {path} would preserve ordered access restrictions. No permissions were changed.");
        Require(after.Where(ace => ace.AceQualifier == AceQualifier.AccessAllowed).All(ace => ace.SecurityIdentifier == current ||
                (SensitiveRights(ace) & ~Rights(before,ace.SecurityIdentifier,AceQualifier.AccessAllowed)) == 0) &&
            (copy.Owner == null || copy.Owner == current || copy.Owner == original.Owner ||
                (Rights(before,copy.Owner,AceQualifier.AccessAllowed) & 0x40000) != 0),
            $"Copying to {path} would broaden access to project contents. No permissions were changed.");
    }

    // Include generic read/all and permissions that allow another principal to grant itself read access.
    private static uint SensitiveRights(CommonAce ace)
    {
        var mask = unchecked((uint)ace.AccessMask);
        if ((mask & 0x80000000) != 0) mask |= 0x20001;
        if ((mask & 0x10000000) != 0) mask |= 0xE0001;
        return (ace.AceFlags & AceFlags.InheritOnly) != 0 ? 0 : mask & 0xE0001;
    }

    private static uint Rights(IEnumerable<CommonAce> aces,SecurityIdentifier sid,AceQualifier qualifier) =>
        aces.Where(ace => ace.SecurityIdentifier == sid && ace.AceQualifier == qualifier)
            .Aggregate(0u,(rights,ace) => rights | SensitiveRights(ace));
}
