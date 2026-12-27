using System.Security.AccessControl;
using System.Security.Cryptography;

namespace Praxis.Engine;

// Checks paths and file handles to keep writes in the intended checkout.
internal static class ProjectFileAccess
{
    // Older history records contain the displaced bytes but no original permissions.
    // Keep an otherwise unknown restored original private rather than widening its access.
    internal const string KeepPrivate = "";
    private const AccessControlSections Access = AccessControlSections.Access;

    internal static string Read(string path) =>
        new FileInfo(path).GetAccessControl(Access).GetSecurityDescriptorSddlForm(Access);

    internal static void Apply(string path,string? saved,string expectedIdentity,byte[] expectedBytes)
    {
        if (saved == KeepPrivate) return;
        var permissions = new FileSecurity();
        if (saved != null)
        {
            Storage.Require(new RawSecurityDescriptor(saved).DiscretionaryAcl != null,
                "The saved project file permissions have no access list.");
            permissions.SetSecurityDescriptorSddlForm(saved,Access);
        }
        else
        {
            // An empty, unprotected DACL makes Windows reapply the destination's
            // inherited permissions after a same-volume move from private history.
            permissions.SetSecurityDescriptorSddlForm("D:",Access);
            permissions.SetAccessRuleProtection(false,false);
        }
        // The ACL update must target the same file that left the staging slot.
        // Hold one handle through identity, content and access checks.
        using var file = new FileInfo(path).Create(FileMode.Open,
            FileSystemRights.Read | FileSystemRights.ChangePermissions,FileShare.Read,4096,FileOptions.None,fileSecurity:null);
        Storage.Require(Checkout.FileSystemKey(file.SafeFileHandle,path) == expectedIdentity &&
            Convert.ToHexString(SHA256.HashData(file)) == Storage.Hash(expectedBytes),
            $"The published file changed before its permissions were applied. Check {path}.");
        file.SetAccessControl(permissions);
    }
}
