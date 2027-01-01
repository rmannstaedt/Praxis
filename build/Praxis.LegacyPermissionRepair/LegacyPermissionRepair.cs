using System.Security.AccessControl;
using System.Security.Principal;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.LegacyRepair;

// Reverses only the exact protective ACLs set by old Praxis releases on proven Praxis objects.
// Normal file operations never call an ACL setter. This is a deliberately bounded compatibility repair.
internal static class LegacyPermissionRepair
{
    private const AccessControlSections Sections = AccessControlSections.Owner | AccessControlSections.Access;
    private static readonly SecurityIdentifier SystemAccount = new(WellKnownSidType.LocalSystemSid,null);
    private static readonly SecurityIdentifier Administrators = new(WellKnownSidType.BuiltinAdministratorsSid,null);

    internal static bool Matches(FileSystemSecurity security,SecurityIdentifier user,bool directory)
    {
        if (!security.AreAccessRulesProtected || security.GetOwner(typeof(SecurityIdentifier)) is not SecurityIdentifier owner) return false;
        var trusted = new HashSet<SecurityIdentifier> { user,SystemAccount,Administrators };
        if (!trusted.Contains(owner)) return false;
        var raw = new RawSecurityDescriptor(security.GetSecurityDescriptorBinaryForm(),0);
        if (raw.DiscretionaryAcl == null || raw.DiscretionaryAcl.Cast<GenericAce>().Any(ace =>
                ace is not CommonAce { IsCallback:false,AceQualifier:AceQualifier.AccessAllowed })) return false;
        var rules = security.GetAccessRules(true,true,typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>().ToArray();
        if (raw.DiscretionaryAcl.Count != rules.Length) return false;
        var inheritance = directory ? InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit : InheritanceFlags.None;
        if (rules.Any(rule => rule.IsInherited || rule.AccessControlType != AccessControlType.Allow ||
                rule.FileSystemRights != FileSystemRights.FullControl || rule.InheritanceFlags != inheritance ||
                rule.PropagationFlags != PropagationFlags.None)) return false;
        var identities = rules.Select(rule => (SecurityIdentifier)rule.IdentityReference).ToArray();
        return identities.Length == trusted.Count && trusted.SetEquals(identities) ||
            !directory && identities.Length == 1 && identities[0] == user;
    }

    // Called only for a structurally identified old Manager history or assessment directory.
    internal static bool Directory(string path)
    {
        var directory = new DirectoryInfo(Root(path));
        var identity = Checkout.DirectoryKey(directory.FullName);
        using var held = Checkout.HoldDirectory(directory.FullName);
        Require(Checkout.FileSystemKey(held,path) == identity,"The legacy directory changed before repair.");
        using var user = WindowsIdentity.GetCurrent();
        var security = directory.GetAccessControl(Sections);
        if (!security.AreAccessRulesProtected) return false;
        Require(Matches(security,user.User!,directory:true),$"Left customised or unrecognised folder permissions unchanged at {path}.");
        Require(Checkout.DirectoryKey(Root(path)) == identity,"The legacy directory changed before repair.");
        var latest = directory.GetAccessControl(Sections);
        Require(latest.GetSecurityDescriptorSddlForm(Sections) == security.GetSecurityDescriptorSddlForm(Sections),
            $"Permissions changed before legacy repair. Check {path}.");
        VerifyInheritingChildren(directory);
        var expected = InheritedDirectory(directory.Parent!.FullName);
        EnableInheritance(latest);
        directory.SetAccessControl(latest);
        VerifyInherited(directory.GetAccessControl(Sections),security,expected,path);
        return true;
    }

    // The calling transaction must prove this exact file was created by legacy Praxis.
    internal static bool File(string path,byte[] expected)
    {
        using var user = WindowsIdentity.GetCurrent();
        var info = new FileInfo(path);
        var identity = Checkout.PayloadFileKey(path);
        var observed = info.GetAccessControl(Sections);
        if (!observed.AreAccessRulesProtected) return false;
        Require(Matches(observed,user.User!,directory:false),$"Left customised or unrecognised file permissions unchanged at {path}.");
        using var file = info.Create(FileMode.Open,FileSystemRights.Read | FileSystemRights.ChangePermissions,
            FileShare.Read,4096,FileOptions.None,fileSecurity:null);
        ProjectTransfer.RequireSingleLink(file);
        Require(Checkout.FileSystemKey(file.SafeFileHandle,path) == identity,"The legacy file changed before repair.");
        var security = file.GetAccessControl();
        Require(security.GetSecurityDescriptorSddlForm(Sections) == observed.GetSecurityDescriptorSddlForm(Sections),
            $"Permissions changed before legacy repair. Check {path}.");
        Require(file.Length == expected.Length && Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(file)) == Hash(expected),
            $"The legacy managed file changed. Check {path}.");
        var inherited = InheritedFile(info.DirectoryName!);
        EnableInheritance(security);
        file.SetAccessControl(security);
        VerifyInherited(file.GetAccessControl(),observed,inherited,path);
        return true;
    }

    private static void EnableInheritance(FileSystemSecurity security)
    {
        foreach (var rule in security.GetAccessRules(true,false,typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>())
            security.RemoveAccessRuleSpecific(rule);
        security.SetAccessRuleProtection(false,false);
    }

    // Windows will propagate the restored parent policy. Do not indirectly change
    // any inheriting descendant with additional explicit user-defined access rules.
    private static void VerifyInheritingChildren(DirectoryInfo folder)
    {
        foreach (var child in folder.EnumerateFileSystemInfos())
        {
            Require(!child.Attributes.HasFlag(FileAttributes.ReparsePoint),$"Linked legacy content was left unchanged: {child.FullName}.");
            var security = child is DirectoryInfo directory ? (FileSystemSecurity)directory.GetAccessControl(Sections) :
                ((FileInfo)child).GetAccessControl(Sections);
            if (security.AreAccessRulesProtected) continue; // An independent protected ACL is not inherited from this parent.
            var acl = new RawSecurityDescriptor(security.GetSecurityDescriptorBinaryForm(),0).DiscretionaryAcl;
            Require(acl != null && acl.Cast<GenericAce>().All(ace => ace.AceFlags.HasFlag(AceFlags.Inherited)),
                $"Custom access on an inheriting child was left unchanged: {child.FullName}.");
            if (child is DirectoryInfo nested) VerifyInheritingChildren(nested);
            else
            {
                using var file = ((FileInfo)child).Open(FileMode.Open,FileAccess.Read,FileShare.Read);
                ProjectTransfer.RequireSingleLink(file);
            }
        }
    }

    private static string InheritedDirectory(string parent)
    {
        var probe = new DirectoryInfo(Resolve(parent,$".praxis-inheritance-{Guid.NewGuid():N}"));
        Require(!Checkout.Exists(probe.FullName),"The inheritance probe already exists.");
        probe.Create();
        try { return probe.GetAccessControl(Sections).GetSecurityDescriptorSddlForm(Sections); }
        finally { probe.Delete(recursive:false); }
    }

    private static string InheritedFile(string parent)
    {
        var path = Resolve(parent,$".praxis-permissions-{Guid.NewGuid():N}.tmp");
        using var probe = new FileStream(path,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,4096,FileOptions.DeleteOnClose);
        return probe.GetAccessControl().GetSecurityDescriptorSddlForm(Sections);
    }

    private static void VerifyInherited(FileSystemSecurity actual,FileSystemSecurity original,string expected,string path)
    {
        Require(!actual.AreAccessRulesProtected && Equals(actual.GetOwner(typeof(SecurityIdentifier)),original.GetOwner(typeof(SecurityIdentifier))) &&
            actual.GetAccessRules(true,false,typeof(SecurityIdentifier)).Count == 0 &&
            actual.GetSecurityDescriptorSddlForm(AccessControlSections.Access) == new RawSecurityDescriptor(expected).GetSddlForm(AccessControlSections.Access),
            $"Windows did not complete the legacy Praxis inheritance repair. Check {path}. No elevation or further permission changes were attempted.");
    }
}
