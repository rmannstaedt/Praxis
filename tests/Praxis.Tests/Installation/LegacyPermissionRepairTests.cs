using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Praxis.Engine;
using Praxis.LegacyRepair;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises the one-time 1.9.9 ACL exception using only disposable, deliberately protected objects.
public sealed partial class InstallerTests
{
    [Fact]
    public void LegacyPermissionSignatureDoesNotMatchCustomisedOrInheritedPermissions()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var user = identity.User!;
        var directory = LegacyDirectoryAcl(user);
        Assert.True(LegacyPermissionRepair.Matches(directory,user,true));
        directory.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid,null),
            FileSystemRights.ReadAndExecute,InheritanceFlags.ObjectInherit,PropagationFlags.None,AccessControlType.Allow));
        Assert.False(LegacyPermissionRepair.Matches(directory,user,true));
        var file = LegacyFileAcl(user);
        Assert.True(LegacyPermissionRepair.Matches(file,user,false));
        file.SetAccessRuleProtection(false,false);
        Assert.False(LegacyPermissionRepair.Matches(file,user,false));
    }

    [Fact]
    public void LegacyRepairReturnsProvenDirectoryToOrdinaryInheritance()
    {
        var root = Project();
        using var identity = WindowsIdentity.GetCurrent();
        var user = identity.User!;
        var folder = new DirectoryInfo(Resolve(root,"legacy-folder"));
        folder.Create(LegacyDirectoryAcl(user));
        var ordinary = Directory.CreateDirectory(Resolve(root,"ordinary-folder"));
        Assert.True(folder.GetAccessControl().AreAccessRulesProtected);
        var owner = folder.GetAccessControl().GetOwner(typeof(SecurityIdentifier));
        Assert.True(LegacyPermissionRepair.Directory(folder.FullName));
        var restored = folder.GetAccessControl();
        Assert.False(restored.AreAccessRulesProtected);
        Assert.Equal(owner,restored.GetOwner(typeof(SecurityIdentifier)));
        Assert.Equal(ordinary.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access),
            restored.GetSecurityDescriptorSddlForm(AccessControlSections.Access));
        Assert.False(LegacyPermissionRepair.Directory(folder.FullName));
        Directory.Delete(folder.FullName);
        Assert.False(Directory.Exists(folder.FullName));
    }

    [Fact]
    public void LegacyRepairReturnsProvenFileToOrdinaryInheritance()
    {
        var root = Project();
        using var identity = WindowsIdentity.GetCurrent();
        var user = identity.User!;
        var path = Resolve(root,"legacy-file.txt");
        byte[] content = Utf8.GetBytes("retained bytes");
        using (var file = new FileInfo(path).Create(FileMode.CreateNew,FileSystemRights.FullControl,FileShare.None,4096,FileOptions.None,LegacyFileAcl(user)))
            file.Write(content);
        string physical = Checkout.PayloadFileKey(path);
        Assert.True(new FileInfo(path).GetAccessControl().AreAccessRulesProtected);
        Assert.True(LegacyPermissionRepair.File(path,content));
        Assert.False(new FileInfo(path).GetAccessControl().AreAccessRulesProtected);
        Assert.Equal(physical,Checkout.PayloadFileKey(path));
        Assert.Equal(content,File.ReadAllBytes(path));
        Assert.False(LegacyPermissionRepair.File(path,content));
        File.Delete(path);
        Assert.False(File.Exists(path));
    }

    [Fact]
    public void LegacyRepairLeavesUnprovedPrivateFolderAndCustomisedFileUnchanged()
    {
        var root = Project();
        using var identity = WindowsIdentity.GetCurrent();
        var security = LegacyFileAcl(identity.User!);
        security.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid,null),
            FileSystemRights.Read,AccessControlType.Allow));
        var file = new FileInfo(Resolve(root,"custom.txt"));
        using (var stream = file.Create(FileMode.CreateNew,FileSystemRights.FullControl,FileShare.None,4096,FileOptions.None,security))
            stream.Write(Utf8.GetBytes("custom"));
        string before = file.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access);
        Assert.Throws<InvalidDataException>(() => LegacyPermissionRepair.File(file.FullName,Utf8.GetBytes("custom")));
        Assert.Equal(before,file.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access));

        var data = Resolve(root,"Praxis/Manager");
        var folder = new DirectoryInfo(Resolve(data,"History/v3/" + new string('A',64)));
        Directory.CreateDirectory(folder.Parent!.FullName);
        folder.Create(LegacyDirectoryAcl(identity.User!));
        var original = folder.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access);
        var report = new LegacyPermissionReport(LegacyPermissionRepair.Directory,LegacyPermissionRepair.File);
        Manager.RepairLegacyProfilePermissions(data,report,root);
        Assert.Empty(report.Repaired);
        Assert.NotEmpty(report.Warnings);
        Assert.Equal(original,folder.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access));
    }

    [Fact]
    public void StandaloneLegacyRepairEmptyFixtureLeavesNoProfile()
    {
        var root = Project("Empty repair fixture");
        var result = Resolve(root,"result.txt");
        Assert.Equal(0,Praxis.LegacyRepair.Program.Main(["--repair-legacy-permissions",result,root,"--temporary-session"]));
        Assert.Contains("0 repaired, 0 outstanding",File.ReadAllText(result));
        Assert.False(Directory.Exists(Resolve(root,"Praxis")));
    }

    [Fact]
    public void StandaloneLegacyRepairRejectsProjectOutsideFixtureWithoutRewritingPreferences()
    {
        var root = Project("Repair scope");
        var outside = Project("Outside repair scope");
        string data = Directory.CreateDirectory(Resolve(root,"Praxis/Manager")).FullName;
        string settings = Resolve(data,"workspaces.json");
        var bytes = Encode(new { SchemaVersion = 1, Projects = new[] { outside } });
        File.WriteAllBytes(settings,bytes);
        string result = Resolve(root,"result.txt");
        Assert.Equal(1,Praxis.LegacyRepair.Program.Main(["--repair-legacy-permissions",result,root,"--temporary-session"]));
        Assert.Contains("outside its fixture",File.ReadAllText(result));
        Assert.Equal(bytes,File.ReadAllBytes(settings));
        Assert.False(Directory.Exists(Resolve(outside,"Praxis")));
    }

    private static DirectorySecurity LegacyDirectoryAcl(SecurityIdentifier user)
    {
        var security = new DirectorySecurity();
        security.SetOwner(user);
        security.SetAccessRuleProtection(true,false);
        foreach (var account in new[] { user,new SecurityIdentifier(WellKnownSidType.LocalSystemSid,null),
            new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid,null) })
            security.AddAccessRule(new FileSystemAccessRule(account,FileSystemRights.FullControl,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,PropagationFlags.None,AccessControlType.Allow));
        return security;
    }

    private static FileSecurity LegacyFileAcl(SecurityIdentifier user)
    {
        var security = new FileSecurity();
        security.SetOwner(user);
        security.SetAccessRuleProtection(true,false);
        security.AddAccessRule(new FileSystemAccessRule(user,FileSystemRights.FullControl,AccessControlType.Allow));
        return security;
    }
}
