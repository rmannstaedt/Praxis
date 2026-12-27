using System.Security.AccessControl;
using System.Security.Principal;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Restricts rollback data to trusted identities because it contains project file copies.
internal static class HistoryAccess
{
    private static readonly SecurityIdentifier SystemAccount = new(WellKnownSidType.LocalSystemSid,null);
    private static readonly SecurityIdentifier Administrators = new(WellKnownSidType.BuiltinAdministratorsSid,null);
    private const AccessControlSections Sections = AccessControlSections.Owner | AccessControlSections.Access;

    internal static void Prepare(string history)
    {
        using var identity = WindowsIdentity.GetCurrent();
        var user = identity.User ?? throw new IOException("Cannot establish the Windows identity for private project history.");
        var trusted = new HashSet<SecurityIdentifier> { user,SystemAccount,Administrators };
        var directory = new DirectoryInfo(history);
        if (!directory.Exists)
        {
            Directory.CreateDirectory(directory.Parent!.FullName);
            Resolve(directory.Parent.FullName,directory.Name);
            var permissions = new DirectorySecurity();
            permissions.SetAccessRuleProtection(true,false);
            foreach (var account in trusted)
                permissions.AddAccessRule(new FileSystemAccessRule(account,FileSystemRights.FullControl,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,PropagationFlags.None,AccessControlType.Allow));
            directory.Create(permissions);
        }

        Root(history);
        Check(directory.GetAccessControl(Sections),history,trusted,requireFileInheritance:true);
        foreach (var file in directory.EnumerateFiles())
        {
            // Renamed project payloads retain the ACL they had in the project
            // until recovery finishes. The private journal copies stay protected.
            if (file.Extension.ToLowerInvariant() is ".old" or ".new") continue;
            Resolve(history,file.Name);
            Check(file.GetAccessControl(Sections),file.FullName,trusted);
        }
    }

    private static void Check(FileSystemSecurity permissions,string path,HashSet<SecurityIdentifier> trusted,
        bool requireFileInheritance = false)
    {
        var owner = (SecurityIdentifier?)permissions.GetOwner(typeof(SecurityIdentifier));
        var rules = permissions.GetAccessRules(true,true,typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>();
        var grants = rules.Where(rule => rule.AccessControlType == AccessControlType.Allow).ToArray();
        Require(owner != null && trusted.Contains(owner) && grants.Length > 0 &&
                grants.All(rule => trusted.Contains((SecurityIdentifier)rule.IdentityReference)) &&
                (!requireFileInheritance || grants.Any(rule => rule.InheritanceFlags.HasFlag(InheritanceFlags.ObjectInherit))),
            $"Restrict Windows permissions on private Praxis history before making changes. Check {path}.");
    }
}
