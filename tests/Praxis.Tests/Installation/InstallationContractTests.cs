using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.RegularExpressions;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Checks package and receipt contracts to reject invalid ownership before writing.
public sealed partial class InstallerTests
{
    static Pin InstalledPin(string folder) => Pin.Read(Read(folder,LockPath))!;
    static string JournalPath(string root) => Path.Combine(Manager.History(root),"previous.json");
    static Journal JournalAt(string path) => Decode<Envelope>(File.ReadAllBytes(path)).Transaction;
    static void SaveJournal(string path,Journal journal) =>
        File.WriteAllBytes(path,Encode(new Envelope(Hash(Encode(journal)),journal)));

    static string ReadAccess(string path)
    {
        const AccessControlSections sections = AccessControlSections.Access | AccessControlSections.Owner;
        return new FileInfo(path).GetAccessControl(sections).GetSecurityDescriptorSddlForm(sections);
    }

    [Fact]
    public void HistoryCopiesUseWindowsPermissionsInASharedFolder()
    {
        var path = Project(Path.Combine(new string('p',86),"ACL fixture"));
        Write(path,Runner,LegacyEntry("plan-runner"));
        var world = new SecurityIdentifier(WellKnownSidType.WorldSid,null);
        var project = new DirectoryInfo(path);
        var sharedProject = project.GetAccessControl();
        sharedProject.AddAccessRule(new FileSystemAccessRule(world,FileSystemRights.ReadAndExecute,
            InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,PropagationFlags.None,AccessControlType.Allow));
        project.SetAccessControl(sharedProject);
        var originalSkill = new FileInfo(Resolve(path,Runner));
        using var identity = WindowsIdentity.GetCurrent();
        var originalAccess = new FileSecurity();
        originalAccess.SetAccessRuleProtection(true,false);
        originalAccess.AddAccessRule(new FileSystemAccessRule(identity.User!,FileSystemRights.FullControl,AccessControlType.Allow));
        originalSkill.SetAccessControl(originalAccess);
        var recordedAccess = ReadAccess(originalSkill.FullName);
        var preview = manager.Plan(path);
        Assert.Contains(preview.Images,image => image.Path == Runner && image.Before != null);
        var originalBytes = File.ReadAllBytes(originalSkill.FullName);
        var shared = Directory.CreateDirectory(preview.HistoryLocation);
        var access = shared.GetAccessControl();
        access.AddAccessRule(new FileSystemAccessRule(world,FileSystemRights.ReadAndExecute,
            InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,PropagationFlags.None,AccessControlType.Allow));
        shared.SetAccessControl(access);
        var ordinary = Path.Combine(shared.FullName,"ordinary.txt");
        File.WriteAllText(ordinary,"ordinary");
        var inherited = ReadAccess(ordinary);
        File.Delete(ordinary);
        Assert.NotEqual(recordedAccess,inherited);

        var result = Assert.Single(manager.ApplyBatch([preview]));
        Assert.True(result.Succeeded,result.Detail);
        Assert.Equal(originalBytes,JournalAt(JournalPath(path)).Images.Single(image => image.Path == Runner).Before);
        Assert.Equal(inherited,ReadAccess(JournalPath(path)));
        Assert.False(File.Exists(Path.Combine(preview.HistoryLocation,"pending.json")));
        Assert.Equal(access.GetSecurityDescriptorSddlForm(AccessControlSections.Access),shared.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access));
    }

    [Theory]
    [InlineData("update")]
    [InlineData("skills")]
    [InlineData("tools")]
    [InlineData("downgrade")]
    [InlineData("rollback")]
    [InlineData("uninstall")]
    public void ProjectFileChangesUseWindowsDestinationPermissions(string action)
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        var older = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.7","manifest.json")));
        older.Apply(older.Plan(path),cancellation);
        if (action is "skills" or "downgrade" or "rollback") manager.Apply(manager.Plan(path),cancellation);
        var active = action == "downgrade" ? older : manager;
        var preview = action switch
        {
            "skills" => active.PlanSkills(path,active.Kit.Skills.Where(skill => skill != "plan-runner"),[CodingTools.Codex]),
            "tools" => active.ChangeTools(path,CodingTools.Supported),
            "downgrade" => active.DowngradeSkills(path),
            "rollback" => active.Undo(path),
            "uninstall" => active.Uninstall(path),
            _ => active.Plan(path)
        };
        Assert.True(preview.CanApply,preview.Issue);
        var marker = new FileInfo(Resolve(path,LockPath));
        RestrictForAnotherAccount(marker);
        using var identity = WindowsIdentity.GetCurrent();
        var markerAccess = marker.GetAccessControl();
        markerAccess.AddAccessRule(new FileSystemAccessRule(identity.User!,FileSystemRights.WriteData,AccessControlType.Deny));
        marker.SetAccessControl(markerAccess);
        Assert.Throws<UnauthorizedAccessException>(() => new FileStream(marker.FullName,FileMode.Open,FileAccess.Write).Dispose());
        var access = ReadAccess(marker.FullName);
        var sibling = Path.Combine(marker.DirectoryName!,"ordinary.txt");
        File.WriteAllText(sibling,"ordinary");
        var inherited = ReadAccess(sibling);
        File.Delete(sibling);
        Assert.NotEqual(access,inherited);

        var completed = Assert.Single(active.ApplyBatch([preview]));
        Assert.True(completed.Succeeded,completed.Detail);
        Assert.Equal(preview.Target,active.Inspect(path).Version);
        Assert.Equal(preview.TargetTools,active.Inspect(path).InstalledTools);
        if (preview.Target != null) Assert.Equal(inherited,ReadAccess(marker.FullName));
    }

    [Fact]
    public void WindowsRefusalToSaveHistoryReportsThePathBeforeChangingTheProject()
    {
        var path = Project();
        manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken);
        var preview = manager.Plan(path,["wpf"]);
        var history = new DirectoryInfo(Manager.History(path));
        var before = Snapshot(path);
        var restricted = history.GetAccessControl();
        using var identity = WindowsIdentity.GetCurrent();
        var deny = new FileSystemAccessRule(identity.User!,FileSystemRights.CreateFiles,AccessControlType.Deny);
        restricted.AddAccessRule(deny);
        history.SetAccessControl(restricted);
        try
        {
            var result = Assert.Single(manager.ApplyBatch([preview]));
            Assert.False(result.Succeeded);
            Assert.Contains(history.FullName,result.Detail,StringComparison.OrdinalIgnoreCase);
            Assert.Equal(before,Snapshot(path));
            Assert.False(Checkout.HasPending(path));
        }
        finally
        {
            var restored = history.GetAccessControl();
            restored.RemoveAccessRuleSpecific(deny);
            history.SetAccessControl(restored);
        }
        manager.Apply(preview,TestContext.Current.CancellationToken);
        Assert.Contains("wpf",manager.Inspect(path).Modules);
    }

    [Fact]
    public void RecoveryRestoresALegacyInPlaceLockWithoutComparingPermissions()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        var marker = new FileInfo(Resolve(path,LockPath));
        RestrictForAnotherAccount(marker);
        var before = Snapshot(path);
        var access = ReadAccess(marker.FullName);
        var identity = Checkout.PayloadFileKey(marker.FullName);
        var change = manager.Plan(path,["wpf"]);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(change,(phase,index) =>
        {
            if (phase == "before" && change.Images[index].Path == LockPath) throw new InterruptedWrite();
        },cancellation));
        var pending = Path.Combine(change.HistoryLocation,"pending.json");
        var journal = JournalAt(pending);
        var original = journal.Images[^1];
        Assert.Null(original.BeforeAccess);
        Assert.Null(original.RestoreAccess);
        Assert.Null(original.InPlaceFileKey);
        // Earlier releases recorded the original object's identity before rewriting its bytes.
        journal.Images[^1] = original with { BeforeAccess = access, InPlaceFileKey = identity };
        SaveJournal(pending,journal);
        Create(Path.Combine(change.HistoryLocation,journal.Id + "-" + Hash(Utf8.GetBytes(LockPath)) + ".old"),original.Before!);
        File.WriteAllBytes(marker.FullName,original.After!);
        Assert.Equal(identity,Checkout.PayloadFileKey(marker.FullName));
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(path,true),cancellation);
        Assert.Equal(before,Snapshot(path));
        Assert.Equal(identity,Checkout.PayloadFileKey(marker.FullName));
        Assert.Equal(access,ReadAccess(marker.FullName));
        Assert.False(Checkout.HasPending(path));
    }

    private static void RestrictForAnotherAccount(FileInfo file)
    {
        using var identity = WindowsIdentity.GetCurrent();
        var acl = new FileSecurity();
        acl.SetAccessRuleProtection(true,false);
        acl.AddAccessRule(new FileSystemAccessRule(identity.User!,FileSystemRights.FullControl,AccessControlType.Allow));
        acl.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.AnonymousSid,null),
            FileSystemRights.ReadData,AccessControlType.Deny));
        file.SetAccessControl(acl);
    }

    [Fact]
    public void CreatedProjectAndHistoryFilesInheritOrdinaryDestinationPermissions()
    {
        var path = Project();
        var preview = manager.Plan(path);
        var cancellation = TestContext.Current.CancellationToken;
        var historySibling = Directory.CreateDirectory(Path.Combine(Path.GetDirectoryName(preview.HistoryLocation)!,"ordinary"));
        string ordinary = Path.Combine(historySibling.FullName,"ordinary.txt");
        File.WriteAllText(ordinary,"ordinary");
        manager.Apply(preview,cancellation);
        Assert.Equal(historySibling.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access),
            new DirectoryInfo(preview.HistoryLocation).GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access));
        Assert.Equal(ReadAccess(ordinary),ReadAccess(JournalPath(path)));
        var lockPath = Resolve(path,LockPath);
        string ordinaryProject = Path.Combine(Path.GetDirectoryName(lockPath)!,"ordinary.txt");
        File.WriteAllText(ordinaryProject,"ordinary");
        Assert.Equal(ReadAccess(ordinaryProject),ReadAccess(lockPath));
        manager.Apply(manager.Uninstall(path),cancellation);
        Assert.Equal("ordinary",File.ReadAllText(ordinaryProject));
    }

    [Fact]
    public void RollbackFollowsVersionTwoHistoryFromAFormatThreeOperation()
    {
        var path = Project();
        Write(path,Runner,LegacyEntry("plan-runner"));
        var original = Snapshot(path);
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        var installed = Snapshot(path);
        var adoption = JournalAt(JournalPath(path));
        SaveJournal(JournalPath(path),adoption with { SchemaVersion = 2,
            Images = adoption.Images.Select(image => image with { BeforeAccess = null, RestoreAccess = null }).ToArray() });
        manager.Apply(manager.Plan(path,["wpf"]),cancellation);
        Assert.Equal(3,JournalAt(JournalPath(path)).SchemaVersion);
        manager.Apply(manager.Undo(path),cancellation);
        Assert.Equal(installed,Snapshot(path));
        manager.Apply(manager.Undo(path),cancellation);
        Assert.Equal(original,Snapshot(path));
    }

    [Fact]
    public void CancelledInventoryPropagatesCancellationWithoutChangingReceiptOrHistory()
    {
        var path = Project();
        manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var history = Snapshot(Manager.History(path));
        Assert.Throws<OperationCanceledException>(() => manager.InspectForScan(path,new CancellationToken(true)));
        Assert.Equal(before,Snapshot(path));
        Assert.Equal(history,Snapshot(Manager.History(path)));
    }

    [Fact]
    public void UnknownContractsAreRefusedBeforePayloadOrProjectAccess()
    {
        string path = Path.Combine(lab,"manifest.json");
        var original = Encode(Bundle.Baseline with { SchemaVersion = 999 });
        foreach (var bytes in new byte[][] { original, [.. original, 10] })
        {
            File.WriteAllBytes(path,bytes);
            Assert.Contains("Unsupported release",Assert.Throws<InvalidDataException>(() => Bundle.Open(path)).Message);
        }
        Assert.False(Directory.Exists(Path.Combine(lab,".praxis-history")));
    }

    [Fact]
    public void PendingRecoveryRequiresTheOriginalDirectoryNotBranch()
    {
        var path = Project();
        string head = File.ReadAllText(Path.Combine(path,".git","HEAD"));
        var before = Snapshot(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(manager.Plan(path), (phase,i) =>
        {
            if (phase == "published" && i == 2) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Write(path,".git/HEAD","ref: refs/heads/unrelated\n");
        var interrupted = Snapshot(path);
        Assert.Throws<InvalidDataException>(() => manager.Plan(path));
        Assert.Equal(interrupted,Snapshot(path));
        var recovery = manager.Undo(path,true);
        string moved = Path.Combine(lab,"retained");
        Directory.Move(path,moved);
        Project();
        var clean = Snapshot(path);
        Assert.Throws<IOException>(() => manager.Apply(recovery, TestContext.Current.CancellationToken));
        Assert.Equal(clean,Snapshot(path));
        Directory.Move(path,Path.Combine(lab,"unrelated"));
        Directory.Move(moved,path);
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal("ref: refs/heads/unrelated\n",File.ReadAllText(Path.Combine(path,".git","HEAD")));
        Write(path,".git/HEAD",head);
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void ReplacingCheckoutWithTheSamePinCannotRestoreTheDisplacedOriginal()
    {
        var path = Project();
        Write(path,Runner,LegacyEntry("plan-runner"));
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var old = JournalAt(JournalPath(path));
        var undo = manager.Undo(path);
        string moved = Path.Combine(lab,"Original");
        Directory.Move(path,moved);
        Assert.Contains("could not be verified",manager.Inspect(moved).HistoryWarning);
        Assert.Equal(Operation.Uninstall,manager.PreviewRollback(moved).Operation);
        Project();
        foreach (var image in old.Images.Where(i => i.After != null))
        {
            var target = Path.Combine(path,image.Path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.WriteAllBytes(target,image.After!);
        }
        var copy = Snapshot(path);
        var copied = manager.Plan(path);
        Assert.False(copied.CanApply);
        // A matching Praxis paragraph is already current. Recognising it confers no ownership.
        Assert.False(copied.Blocked);
        Assert.Null(copied.Issue);
        Assert.NotNull(copied.ProjectRouting);
        Assert.Equal(copied.ProjectRouting.Before,copied.ProjectRouting.After);
        Assert.All(copied.Changes,change => Assert.Equal(Change.Unchanged,change.Kind));
        Assert.Throws<InvalidDataException>(() =>
            manager.PlanSkills(path,manager.Kit.Skills,[CodingTools.Codex],replaceGuidance:true));
        Assert.Equal(copy,Snapshot(path));
        Assert.False(manager.Inspect(path).HasOriginalInstallationHistory);
        Assert.Null(manager.Inspect(path).UndoVersion);
        Assert.Throws<IOException>(() => manager.Undo(path));
        Assert.Throws<IOException>(() => manager.Apply(undo, TestContext.Current.CancellationToken));
        Directory.CreateDirectory(Manager.History(path));
        SaveJournal(JournalPath(path),old);
        Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Equal(copy,Snapshot(path));
    }

    [Fact]
    public void AdoptedIdentitySurvivesUpgradeAndUndoButIsNeverSharedBetweenProjects()
    {
        var a = Project("A");
        var b = Project("B");
        manager.Apply(manager.Plan(a), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(b), TestContext.Current.CancellationToken);
        var first = InstalledPin(a);
        Assert.NotEqual(first.ProjectId,InstalledPin(b).ProjectId);
        Assert.NotEqual(first.AdoptionId,InstalledPin(b).AdoptionId);
        var next = new Manager(Bundle.Open(NextKit()));
        next.Apply(next.Plan(a), TestContext.Current.CancellationToken);
        var upgraded = InstalledPin(a);
        Assert.Equal(first.ProjectId,upgraded.ProjectId);
        Assert.Equal(first.AdoptionId,upgraded.AdoptionId);
        Assert.Equal(JournalKind.Upgrade,JournalAt(JournalPath(a)).Kind);
        manager.Apply(manager.Undo(a), TestContext.Current.CancellationToken);
        Assert.Equal(Encode(first),Encode(InstalledPin(a)));
        Assert.Equal(JournalKind.Rollback,JournalAt(JournalPath(a)).Kind);
        Assert.Equal("Not installed",manager.Inspect(a).UndoVersion);
    }

    [Fact]
    public void StaleFirstInstallRefusesReplacedDirectory()
    {
        var path = Project();
        var preview = manager.Plan(path);
        Directory.Move(path,Path.Combine(lab,"moved"));
        Project();
        var before = Snapshot(path);
        Assert.Throws<InvalidDataException>(() => manager.Apply(preview, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(path));
        Assert.False(Directory.Exists(Manager.History(path)));
    }

    [Fact]
    public void FirstInstallSurvivesBranchChange()
    {
        var path = Project();
        var preview = manager.Plan(path);
        Write(path,".git/HEAD","ref: refs/heads/another\n");
        var before = Snapshot(path);
        manager.Apply(preview,TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void ProvenLegacyHistoryRemainsReadableAfterGitRemoval()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        Write(path,Runner,LegacyEntry("plan-runner"));
        var before = Snapshot(path).Where(entry => !entry.StartsWith(".git\\",StringComparison.Ordinal)).ToArray();
        manager.Apply(manager.Plan(path),cancellation);
        var checkout = Checkout.Inspect(path,cancellation);
        var formerId = checkout.KnownIds().Single(id => id != checkout.Id);
        var original = JournalAt(JournalPath(path));
        SaveJournal(JournalPath(path),original with { CheckoutId = formerId,Revision = "original branch" });
        var legacy = UseLegacyHistory(path,lab);
        Manager.MigrateHistory(path,legacy);
        Assert.True(File.Exists(Resolve(Manager.History(path),Checkout.LegacyIdentityRecord)));
        Assert.Equal(formerId,JournalAt(JournalPath(path)).CheckoutId);
        Directory.Move(Path.Combine(path,".git"),Path.Combine(lab,"retired-git"));
        manager.Apply(manager.Undo(path),cancellation);
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void RemovingGitBeforeLegacyIdentityIsProvenDoesNotAdoptUnmatchedHistory()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        var checkout = Checkout.Inspect(path,cancellation);
        var formerId = checkout.KnownIds().Single(id => id != checkout.Id);
        SaveJournal(JournalPath(path),JournalAt(JournalPath(path)) with { CheckoutId = formerId });
        Directory.Move(Path.Combine(path,".git"),Path.Combine(lab,"retired-git"));
        var before = Snapshot(path);
        var history = Snapshot(Manager.History(path));
        Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Equal(before,Snapshot(path));
        Assert.Equal(history,Snapshot(Manager.History(path)));
    }

    [Fact]
    public void GitMarkerInsideManagedPathDoesNotByItselfPreventRollback()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        var nested = Resolve(path,".agents/framework");
        Run(nested,"git","init","--template=","--quiet");
        var marker = Snapshot(nested).Where(entry => entry.StartsWith(".git\\",StringComparison.Ordinal)).ToArray();
        manager.Apply(manager.Undo(path),cancellation);
        Assert.Equal(marker,Snapshot(nested));
    }

    [Theory]
    [InlineData("project")]
    [InlineData("repository")]
    [InlineData("worktree")]
    public void NestedTargetsKeepPendingAndCompletedHistoryOutsideAllWorktrees(string kind)
    {
        var outer = Project("Parent");
        var path = Directory.CreateDirectory(Path.Combine(outer,"src","Child")).FullName;
        if (kind == "worktree")
            Run(outer,"git","-c","core.hooksPath=NUL","worktree","add","--orphan","-b","child",path);
        if (kind == "repository") Run(path,"git","init","--template=","--quiet");
        Write(path,"test.csproj","<Project/>");
        Write(path,Runner,LegacyEntry("plan-runner"));
        Assert.Single(Projects.Discover([path], cancellation: TestContext.Current.CancellationToken).Projects);
        var before = Snapshot(outer);
        var history = Manager.History(path);
        Assert.StartsWith(Path.Combine(lab,".test-profile","Praxis by Mannstaedt","Manager","History","v3") + Path.DirectorySeparatorChar,history);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(manager.Plan(path), (phase,i) =>
        {
            if (phase == "published" && i == 1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Assert.True(File.Exists(Path.Combine(history,"pending.json")));
        Assert.Empty(Directory.GetDirectories(outer,".praxis-history",SearchOption.AllDirectories));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(outer));
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Assert.True(File.Exists(JournalPath(path)));
        Assert.Empty(Directory.GetDirectories(outer,".praxis-history",SearchOption.AllDirectories));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(outer));
    }

    [Fact]
    public void ReftableCheckoutUsesOrdinaryFrameworkLifecycle()
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Alternate")).FullName;
        Run(path,"git","init","--template=","--quiet","--ref-format=reftable");
        var before = Snapshot(path);
        manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(true,false,false)]
    [InlineData(false,false,true)]
    [InlineData(true,true,true)]
    [InlineData(false,true,false)]
    public void NonGitAncestorCannotHideChildHistory(bool parentFirst,bool pending,bool gitChild)
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Parent")).FullName;
        Write(parent,"Parent.csproj","<Project/>");
        var path = Directory.CreateDirectory(Path.Combine(parent,"Child")).FullName;
        if (gitChild) Run(path,"git","init","--template=","--quiet");
        Write(path,"package.json","{}");
        Write(path,Runner,LegacyEntry("plan-runner"));
        var before = Snapshot(parent);
        if (parentFirst) manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        var child = manager.Plan(path);
        if (pending)
            Assert.Throws<InterruptedWrite>(() => manager.Execute(child, (phase,i) =>
            {
                if (phase == "published" && i == child.Changes.Length - 1) throw new InterruptedWrite();
            }, TestContext.Current.CancellationToken));
        else manager.Apply(child, TestContext.Current.CancellationToken);
        if (parentFirst) manager.Apply(manager.Undo(parent), TestContext.Current.CancellationToken);
        else manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);

        var restarted = new Manager(Bundle.BuiltIn);
        Assert.Contains(path,Projects.Discover([parent,path], cancellation: TestContext.Current.CancellationToken).Projects);
        var state = restarted.Inspect(path);
        Assert.Null(state.Issue);
        if (pending)
        {
            Assert.True(state.Recovery);
            Assert.Throws<InvalidDataException>(() => restarted.Plan(path,["ui"]));
        }
        else Assert.Equal("Not installed",state.UndoVersion);
        Assert.Equal(child.Checkout.History,Manager.History(path));
        Assert.Empty(Directory.GetDirectories(parent,".praxis-history",SearchOption.AllDirectories));
        restarted.Apply(restarted.Undo(path,pending), TestContext.Current.CancellationToken);
        if (!parentFirst) restarted.Apply(restarted.Undo(parent), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(parent));
    }

    [Fact]
    public void WaitingForHistoryCanBeCancelledAndRetriedWithoutLeavingAStore()
    {
        var path = Project();
        var plan = manager.Plan(path);
        var before = Snapshot(lab);
        var project = Snapshot(path);
        using var held = new Mutex(false,plan.Checkout.WriterName);
        Assert.True(held.WaitOne(TimeSpan.FromSeconds(10)));
        try
        {
            using var interrupted = new CancellationTokenSource();
            Exception? result = null;
            var other = new Thread(() =>
            {
                result = Record.Exception(() => manager.Execute(plan,cancellation:interrupted.Token,
                    beforeReservation:() => interrupted.CancelAfter(80)));
            });
            other.Start();
            Assert.True(other.Join(TimeSpan.FromSeconds(8)));
            Assert.IsType<OperationCanceledException>(result);
            Assert.Equal(before,Snapshot(lab));
            Assert.False(Directory.Exists(plan.Checkout.History));
        }
        finally { held.ReleaseMutex(); }
        manager.Apply(plan, TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(project,Snapshot(path));
    }

    [Fact]
    public void AbandonedReservationStillRequiresRecoveryAndIsReleasedAfterFailure()
    {
        var path = Project();
        var plan = manager.Plan(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan, (phase,i) =>
        {
            if (phase == "published" && i == 2) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var pending = Snapshot(lab);
        var recovery = manager.Undo(path,true);
        using var abandoned = new Mutex(false,plan.Checkout.WriterName);
        var prior = new Thread(() => abandoned.WaitOne());
        prior.Start();
        Assert.True(prior.Join(TimeSpan.FromSeconds(10)));
        Assert.Throws<InvalidDataException>(() => manager.Execute(recovery, beforeReservation:() => Write(path,ProfilePath,"{\"schemaVersion\":1,\"modules\":[]}"), cancellation: TestContext.Current.CancellationToken));
        Assert.True(File.Exists(Path.Combine(plan.Checkout.History,"pending.json")));
        bool released = false;
        var retry = new Thread(() =>
        {
            released = abandoned.WaitOne(TimeSpan.FromSeconds(10));
            if (released) abandoned.ReleaseMutex();
        });
        retry.Start();
        Assert.True(retry.Join(TimeSpan.FromSeconds(12)));
        Assert.True(released);
        File.Delete(Path.Combine(path,ProfilePath));
        Assert.Equal(pending,Snapshot(lab));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.False(manager.Inspect(path).Recovery);
    }

    [Fact]
    public void DelayedParentCannotCreateAWriterAfterAChildAdopts()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"Child")).FullName;
        var stale = manager.Plan(parent);
        Assert.Throws<IOException>(() => manager.Execute(stale, beforeReservation:() =>
        {
            manager.Apply(manager.Plan(path));
            UseLegacyHistory(path,parent);
        }, cancellation: TestContext.Current.CancellationToken));
        Assert.False(Directory.Exists(stale.Checkout.History));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DelayedChildCannotCreateASecondHistoryAfterParentAdopts(bool pending)
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"Child")).FullName;
        Write(path,Runner,LegacyEntry("plan-runner"));
        var before = Snapshot(parent);
        var stale = manager.Plan(path);
        var concurrent = new Manager(Bundle.BuiltIn);
        var error = Record.Exception(() => manager.Execute(stale, beforeReservation:() =>
        {
            concurrent.Apply(concurrent.Plan(parent));
            var fresh = concurrent.Plan(path);
            if (!pending) concurrent.Apply(fresh);
            else Assert.Throws<InterruptedWrite>(() => concurrent.Execute(fresh, (step,index) =>
            {
                if (step == "published" && index == fresh.Changes.Length - 1) throw new InterruptedWrite();
            }, TestContext.Current.CancellationToken));
        }, cancellation: TestContext.Current.CancellationToken));
        Assert.IsType<InvalidDataException>(error);
        Assert.Equal(stale.Checkout.History,Manager.History(path));
        Assert.True(Directory.Exists(stale.Checkout.History));
        Assert.Null(manager.Inspect(path).Issue);
        Assert.Equal(pending,manager.Inspect(path).Recovery);
        manager.Apply(manager.Undo(path,pending), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(parent), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(parent));
    }

    [Fact]
    public void DelayedUpdateRefusesAnEnclosedStoreBeforeChangingAnyFiles()
    {
        var parent = Project();
        manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        var update = manager.Plan(parent,["ui"]);
        Write(parent,"lib/.praxis-history/v2/example/previous.json","unrelated archive");
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Apply(update, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        Assert.False(manager.Inspect(parent).Recovery);
    }

    [Theory]
    [InlineData("parked")]
    [InlineData("published")]
    public void AdoptionRechecksForUnexpectedStoresAroundPublication(string transition)
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var plan = manager.Plan(parent);
        const string archive = "lib/.praxis-history/v2/example/previous.json";
        Assert.Throws<IOException>(() => manager.Execute(plan, (phase,i) =>
        {
            if (phase == transition && i == plan.Changes.Length - 1) Write(parent,archive,"unrelated archive");
        }, TestContext.Current.CancellationToken));
        Assert.Null(Read(parent,LockPath));
        Assert.False(manager.Inspect(parent).Recovery);
        Assert.Single(Snapshot(parent));
        Assert.Equal("unrelated archive",File.ReadAllText(Path.Combine(parent,archive)));
    }

    [Fact]
    public void ParentCannotRestoreItsLockOverAnUnexpectedStore()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        var undo = manager.Undo(parent);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(undo, (phase,i) =>
        {
            if (phase == "published" && i == undo.Changes.Length - 1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var recover = manager.Undo(parent,true);
        var unexpected = Directory.CreateDirectory(Path.Combine(parent,"lib",".praxis-history")).FullName;
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Apply(recover, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        Assert.True(manager.Inspect(parent).Recovery);
        Directory.Move(unexpected,Path.Combine(lab,"retained-external-store"));
        manager.Apply(manager.Undo(parent,true), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(parent), TestContext.Current.CancellationToken);
        Assert.Empty(Snapshot(parent));
    }

    [Theory]
    [InlineData(true,true)]
    [InlineData(true,false)]
    [InlineData(false,true)]
    [InlineData(false,false)]
    public void PendingParentReservesBoundaryWhileItsOnlyMarkerIsAbsent(bool rollback,bool pendingChild)
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"lib","Child")).FullName;
        Write(parent,Runner,LegacyEntry("plan-runner") + " parent");
        Write(path,Runner,LegacyEntry("plan-runner") + " child");
        var before = Snapshot(parent);
        manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        var change = rollback ? manager.Undo(parent) : manager.Plan(parent,["wpf"]);
        void AdoptChild()
        {
            Assert.Null(Read(parent,LockPath));
            var concurrent = new Manager(Bundle.BuiltIn);
            var child = concurrent.Plan(path);
            if (pendingChild)
                Assert.Throws<InterruptedWrite>(() => concurrent.Execute(child,(phase,i) =>
                {
                    if (phase == "published" && i == child.Changes.Length - 1) throw new InterruptedWrite();
                }));
            else concurrent.Apply(child);
        }
        var restarted = new Manager(Bundle.BuiltIn);
        if (rollback)
        {
            Assert.Throws<InterruptedWrite>(() => manager.Execute(change, (phase,i) =>
            {
                if (phase == "published" && i == change.Changes.Length - 1) throw new InterruptedWrite();
            }, TestContext.Current.CancellationToken));
            AdoptChild();
            Assert.True(restarted.Inspect(parent).Recovery);
            restarted.Apply(restarted.Undo(parent,true), TestContext.Current.CancellationToken);
        }
        else
        {
            manager.Execute(change, (phase,i) =>
            {
                if (phase == "parked" && i == change.Changes.Length - 1) AdoptChild();
            }, TestContext.Current.CancellationToken);
        }
        var state = restarted.Inspect(path);
        Assert.Null(state.Issue);
        Assert.Equal(pendingChild,state.Recovery);
        if (pendingChild) Assert.Throws<InvalidDataException>(() => restarted.Plan(path,["ui"]));
        else Assert.Equal("Not installed",state.UndoVersion);
        Assert.Empty(Directory.GetDirectories(parent,".praxis-history",SearchOption.AllDirectories));
        restarted.Apply(restarted.Undo(path,pendingChild), TestContext.Current.CancellationToken);
        if (!rollback) restarted.Apply(restarted.Undo(parent), TestContext.Current.CancellationToken);
        restarted.Apply(restarted.Undo(parent), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(parent));
    }

    [Fact]
    public void ManualAncestorCannotAbsorbAnExistingPrivateStore()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"lib","Child")).FullName;
        var preview = manager.Plan(parent);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        UseLegacyHistory(path,parent);
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Apply(preview, TestContext.Current.CancellationToken));
        Assert.Throws<IOException>(() => manager.Plan(parent));
        Assert.Equal(before,Snapshot(lab));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
    }

    [Fact]
    public void RemovedManualParentKeepsPreviouslyEstablishedChildStore()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"lib","Child")).FullName;
        manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        string original = Manager.History(path);
        manager.Apply(manager.Undo(parent), TestContext.Current.CancellationToken);
        Assert.Equal(original,Manager.History(path));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Empty(Snapshot(parent));
    }

    [Fact]
    public void NewOuterBoundaryCannotConcealPendingHistory()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"Child")).FullName;
        var plan = manager.Plan(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan, (phase,i) =>
        {
            if (phase == "published" && i == plan.Changes.Length - 1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        UseLegacyHistory(path,parent);
        Write(parent,"Parent.slnx","<Solution/>");
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Plan(path,["ui"]));
        Assert.NotNull(manager.Inspect(path).Issue);
        Assert.Equal(before,Snapshot(lab));
        File.Delete(Path.Combine(parent,"Parent.slnx"));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Empty(Snapshot(path));
        Assert.False(manager.Inspect(path).Recovery);
    }

    [Fact]
    public void PendingFirstAdoptionReservesItsBoundaryForAConcurrentChild()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"Child")).FullName;
        var preview = manager.Plan(parent);
        manager.Execute(preview, (phase,i) =>
        {
            if (phase == "parked" && i == preview.Changes.Length - 1) manager.Apply(manager.Plan(path));
        }, TestContext.Current.CancellationToken);
        Assert.NotNull(Read(parent,LockPath));
        Assert.False(manager.Inspect(parent).Recovery);
        Assert.Equal("Not installed",manager.Inspect(path).UndoVersion);
        Assert.Empty(Directory.GetDirectories(parent,".praxis-history",SearchOption.AllDirectories));
        manager.Apply(manager.Undo(parent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Empty(Snapshot(parent));
    }

    [Fact]
    public void AmbiguousStoreCannotBeSelectedByDistance()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Manual")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"Child")).FullName;
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        string original = UseLegacyHistory(path,parent);
        Directory.CreateDirectory(Path.Combine(lab,Path.GetRelativePath(parent,original)));
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Plan(path));
        Assert.Throws<IOException>(() => manager.Undo(path));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void AddedGitMarkerCannotHideAPendingTransaction()
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Parent")).FullName;
        var path = Directory.CreateDirectory(Path.Combine(parent,"Child")).FullName;
        Write(parent,"Parent.csproj","<Project/>");
        var plan = manager.Plan(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan, (phase,i) =>
        {
            if (phase == "published" && i == plan.Changes.Length - 1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Run(path,"git","init","--template=","--quiet");
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Plan(path,["ui"]));
        Assert.True(manager.Inspect(path).Recovery);
        Assert.Equal(before,Snapshot(lab));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Directory.Move(Path.Combine(path,".git"),Path.Combine(lab,"detached-marker"));
        File.Delete(Path.Combine(parent,"Parent.csproj"));
        Assert.Empty(Snapshot(parent));
    }

    [Fact]
    public void LinkedBranchChangeAllowsPreviewAndPendingRecovery()
    {
        var parent = Project("Primary");
        var path = Path.Combine(lab,"Linked");
        Run(parent,"git","-c","core.hooksPath=NUL","worktree","add","--orphan","-b","original",path);
        void Switch(string name) =>
            Run(path,"git","-c","core.hooksPath=NUL","symbolic-ref","HEAD","refs/heads/" + name);
        var first = manager.Plan(path);
        Switch("other");
        manager.Apply(first, TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(manager.Plan(path), (phase,i) =>
        {
            if (phase == "published" && i == 2) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var recovery = manager.Undo(path,true);
        Switch("original");
        manager.Apply(recovery, TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ChangedBranchTipDoesNotInvalidatePreview(bool packed)
    {
        var path = Project();
        Write(path,".git/HEAD","ref: refs/heads/task\n");
        void SetTip(char id)
        {
            var value = new string(id,40);
            if (packed) Write(path,".git/packed-refs",value + " refs/heads/task\n");
            else Write(path,".git/refs/heads/task",value + "\n");
        }
        SetTip('a');
        var preview = manager.Plan(path);
        SetTip('b');
        var before = Snapshot(path);
        manager.Apply(preview,TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ChangedAdapterInvalidatesManagedRollback(bool missing)
    {
        var path = Project();
        const string adapter = "docs/Verify.md";
        Write(path,ProfilePath,ProfileText);
        Write(path,adapter,"original");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        var row = new ProjectRow(next,path);
        var undo = next.Undo(path);
        if (missing) File.Delete(Path.Combine(path,adapter));
        else Write(path,adapter,"different");
        var before = Snapshot(path);
        Assert.Throws<InvalidDataException>(() => next.Apply(undo, TestContext.Current.CancellationToken));
        Assert.False(ReviewItem.Prepare(next,row,Operation.Rollback).Ready);
        Assert.Equal(before,Snapshot(path));
        Write(path,adapter,"original");
        next.Apply(next.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(manager.Kit.Version,manager.Inspect(path).Version);
    }

    [Fact]
    public void BrokenLinkedGitRegistrationDoesNotPreventFrameworkLifecycle()
    {
        var parent = Project("Primary");
        var path = Path.Combine(lab,"Linked");
        Run(parent,"git","-c","core.hooksPath=NUL","worktree","add","--orphan","-b","original",path);
        Write(parent,".git/worktrees/Linked/gitdir",Path.Combine(lab,"Elsewhere",".git") + "\n");
        var before = Snapshot(path);
        manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RollbackRechecksAdapterAndRecoveryPreservesExternalEdits(bool interrupt)
    {
        var path = Project();
        const string adapter = "docs/Verify.md";
        Write(path,ProfilePath,ProfileText);
        Write(path,adapter,"original");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var undo = next.Undo(path);
        void Change(string phase,int index)
        {
            if (phase != "published" || index != undo.Changes.Length - 1) return;
            File.Delete(Path.Combine(path,adapter));
            if (interrupt) throw new InterruptedWrite();
        }
        if (interrupt)
        {
            Assert.Throws<InterruptedWrite>(() => next.Execute(undo, Change, TestContext.Current.CancellationToken));
            var restarted = new Manager(Bundle.BuiltIn);
            Assert.True(restarted.Inspect(path).Recovery);
            restarted.Apply(restarted.Undo(path,true), TestContext.Current.CancellationToken);
        }
        else Assert.Throws<InvalidDataException>(() => next.Execute(undo, Change, TestContext.Current.CancellationToken));
        Assert.Null(Read(path,adapter));
        Write(path,adapter,"original");
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void ReservedHistoryLocationCannotContainItsOwnProject()
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,".praxis-history")).FullName;
        Write(path,"Project.csproj","<Project/>");
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Plan(path));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void HistoryPathCannotContainAnExistingRegularFile()
    {
        var path = Project();
        Write(lab,".praxis-history","local file");
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Plan(path));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void PrivateDirectoryCannotBecomeAProject()
    {
        var path = Project();
        var preview = manager.Plan(path);
        Write(lab,".praxis-history/.git","gitdir: external");
        var before = Snapshot(lab);
        Assert.Throws<IOException>(() => manager.Apply(preview, TestContext.Current.CancellationToken));
        Assert.Throws<IOException>(() => manager.Plan(path));
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData("cycle")]
    [InlineData("unrelated")]
    [InlineData("version")]
    [InlineData("operation")]
    public void DamagedLinkedRecordStillOffersVerifiedRollbackAndUpdate(string damage)
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(path,["ui"]), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(path,["wpf"]), TestContext.Current.CancellationToken);
        var head = JournalAt(JournalPath(path));
        Assert.Equal(JournalKind.Modules,head.Kind);
        string previous = Path.Combine(Manager.History(path),$"archive-{head.PreviousId}.json");
        var child = JournalAt(previous);
        var oldest = Path.Combine(Manager.History(path),$"archive-{child.PreviousId}.json");
        switch (damage)
        {
            case "cycle": SaveJournal(previous,child with { PreviousId = head.Id }); break;
            case "unrelated": SaveJournal(oldest,JournalAt(oldest) with { CheckoutId = Guid.NewGuid().ToString("N") }); break;
            case "version": SaveJournal(previous,child with { SchemaVersion = 99 }); break;
            case "operation": SaveJournal(previous,child with { Kind = JournalKind.Rollback }); break;
        }
        var before = Snapshot(path);
        var rollback = manager.Undo(path);
        var update = manager.Plan(path,["sqlite"]);
        Assert.NotNull(rollback.HistoryWarning);
        Assert.NotNull(update.HistoryWarning);
        Assert.True(rollback.CanApply,rollback.Issue);
        Assert.True(update.CanApply,update.Issue);
        Assert.Equal(before,Snapshot(path));
        var damaged = damage == "unrelated" ? oldest : previous;
        var bytes = File.ReadAllBytes(damaged);
        manager.Apply(update,TestContext.Current.CancellationToken);
        Assert.Equal(bytes,File.ReadAllBytes(damaged));
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DamagedLatestRecordIsPreservedBeforeAConfirmedChange(bool malformedEntry)
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        var before = Snapshot(path);
        var journal = JournalPath(path);
        if (malformedEntry) SaveJournal(journal,JournalAt(journal) with { LegacyPaths = [null!] });
        else File.WriteAllBytes(journal,"{ corrupted history"u8.ToArray());
        var damaged = File.ReadAllBytes(journal);
        var info = manager.Inspect(path);
        Assert.Null(info.Issue);
        Assert.Contains("could not be verified",info.HistoryWarning);
        var rollback = manager.PreviewRollback(path);
        Assert.Equal(Operation.Uninstall,rollback.Operation);
        Assert.True(rollback.CanApply,rollback.Issue);
        Assert.Contains("will be preserved",rollback.HistoryWarning);
        var update = manager.Plan(path,["wpf"]);
        Assert.True(update.CanApply,update.Issue);
        Assert.Equal(damaged,File.ReadAllBytes(JournalPath(path)));
        Assert.Equal(before,Snapshot(path));

        var changed = "{ changed during publication"u8.ToArray();
        Assert.Throws<InvalidDataException>(() => manager.Execute(update,(phase,index) =>
        {
            if (phase == "published" && update.Changes[index].Path == LockPath)
                File.WriteAllBytes(JournalPath(path),changed);
        },cancellation));
        Assert.Equal(changed,File.ReadAllBytes(JournalPath(path)));
        Assert.Equal(before,Snapshot(path));

        manager.Apply(manager.Plan(path,["wpf"]),cancellation);
        Assert.Equal(damaged,Read(Manager.History(path),$"unverified-{Hash(damaged)}.json"));
        Assert.Equal(changed,Read(Manager.History(path),$"unverified-{Hash(changed)}.json"));
        manager.Apply(manager.Undo(path),cancellation);
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void MissingOlderArchiveKeepsVerifiedChangesAndRollbacksAvailable()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        var old = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.6","manifest.json")));
        old.Apply(old.PlanSkills(path,["plan-runner"],[CodingTools.Codex]),cancellation);
        var first = Snapshot(path);
        old.Apply(old.PlanSkills(path,["plan-runner","code-review"],[CodingTools.Codex]),cancellation);
        var second = Snapshot(path);
        var adoption = JournalAt(JournalPath(path)).PreviousId;
        var stale = manager.PlanSkills(path,["plan-runner","code-review"],[CodingTools.Codex]);
        Assert.True(stale.CanApply,stale.Issue);
        File.Delete(Resolve(Manager.History(path),$"archive-{adoption}.json"));
        Assert.Contains("preview is stale",Assert.Throws<InvalidDataException>(() => manager.Apply(stale,cancellation)).Message);
        Assert.Equal(second,Snapshot(path));

        Preview Upgrade() => manager.PlanSkills(path,["plan-runner","code-review"],[CodingTools.Codex]);
        InterruptAtLock(Upgrade());
        var fresh = new Manager(manager.Kit);
        fresh.Apply(fresh.Undo(path,true),cancellation);
        Assert.Equal(second,Snapshot(path));
        fresh.Apply(Upgrade(),cancellation);
        var upgraded = Snapshot(path);
        fresh.Apply(fresh.PlanSkills(path,["plan-runner"],[CodingTools.Codex]),cancellation);
        var fewerSkills = Snapshot(path);
        old.Apply(old.DowngradeSkills(path),cancellation);
        Assert.Equal("1.7.6",fresh.Inspect(path).Version);
        foreach (var expected in new[] { fewerSkills,upgraded,second,first })
        {
            var status = fresh.Inspect(path);
            Assert.Contains("is missing",status.HistoryWarning);
            Assert.True(status.CanPreviewRollback);
            fresh.Apply(fresh.Undo(path),cancellation);
            Assert.Equal(expected,Snapshot(path));
        }
        var earliest = fresh.Inspect(path);
        Assert.Contains("is missing",earliest.HistoryWarning);
        Assert.False(earliest.CanPreviewRollback);
        Assert.True(Upgrade().CanApply);
        Assert.True(fresh.Uninstall(path).CanApply);
        var noExactTarget = fresh.PreviewRollback(path);
        Assert.Equal(Operation.Uninstall,noExactTarget.Operation);
        Assert.True(noExactTarget.CanApply,noExactTarget.Issue);
    }

    [Theory]
    [InlineData("added")]
    [InlineData("removed")]
    [InlineData("replaced")]
    [InlineData("adapter")]
    public void ChangedDeclarationRequiresRescanBeforeConfirmation(string change)
    {
        var path = Project();
        Write(path,"docs/Verify.md","unused");
        if (change != "added") Write(path,ProfilePath,ProfileText);
        var stale = new ProjectRow(manager,path);
        if (change == "removed") File.Delete(Path.Combine(path,ProfilePath));
        if (change == "added") Write(path,ProfilePath,ProfileText);
        if (change == "replaced") Write(path,ProfilePath,ProfileText.Replace("wpf","ui"));
        if (change == "adapter") Write(path,"docs/Verify.md","changed");
        var before = Snapshot(path);
        var refused = ReviewItem.Prepare(manager,stale,Operation.Update);
        Assert.False(refused.Ready);
        Assert.Contains("Refresh",refused.Detail);
        var fresh = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Update);
        Assert.True(fresh.Ready);
        Assert.Equal(change == "removed",fresh.Detail.Contains("no project verification guide"));
        Assert.Equal(before,Snapshot(path));
        if (change != "removed")
        {
            Write(path,"docs/Verify.md","later change");
            Assert.Throws<InvalidDataException>(() => manager.Apply(fresh.Preview!, TestContext.Current.CancellationToken));
        }
    }

    [Theory]
    [InlineData("crlf")]
    [InlineData("bom")]
    [InlineData("edit")]
    public void CurrentVersionAndRollbackEligibilityAreSeparate(string edit)
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        string file = Path.Combine(path,Runner);
        var original = File.ReadAllBytes(file);
        var text = Utf8.GetString(original);
        Write(path,Runner,edit switch { "crlf" => text.Replace("\n","\r\n"), "bom" => "\uFEFF" + text, _ => text + "edit" });
        var row = new ProjectRow(manager,path);
        Assert.Equal("Standards update · Local edits",row.Status);
        Assert.Equal(manager.Kit.Version,row.Installed);
        Assert.Equal("Not installed",row.Info.UndoVersion);
        Assert.True(row.Info.CanPreviewRollback);
        Assert.Null(row.Info.UndoIssue);
        Assert.Contains(Runner,row.Info.LocalEdits);
        Assert.True(ReviewItem.Prepare(manager,row,Operation.Rollback).Ready);
        Assert.True(manager.Undo(path).Blocked);
        File.WriteAllBytes(file,original);
        Assert.Null(manager.Inspect(path).UndoIssue);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.False(File.Exists(file));
    }

    [Fact]
    public void TwoInertConsumersShareOneFrameworkWithoutActivatingASecondIntegration()
    {
        var single = Package.Select(manager.Kit,["wpf"]);
        var codex = single.Resolve("codex","project-skills");
        var other = new Adapter("fixture","1.2.0",["read"],[".fixture/entry.md"],codex.Shared);
        var both = single with
        {
            Files = new(single.Files) { [other.Entries.Single()] = Hash("fixture"u8.ToArray()) },
            Integrations = [codex,other]
        };
        var loaded = Decode<Package>(Encode(both));
        const string shared = ".agents/framework/standards.md";
        Assert.Contains(shared,loaded.Resolve("codex","project-skills").Shared);
        Assert.Contains(shared,loaded.Resolve("fixture","read").Shared);
        Assert.Throws<InvalidDataException>(() => loaded.Resolve("fixture","unverified"));
        Assert.Throws<InvalidDataException>(loaded.ValidateActivation);
        var remaining = loaded.Without("codex");
        Assert.False(remaining.Files.ContainsKey(Runner));
        Assert.True(loaded.Files.ContainsKey(Runner));
        Assert.Empty(remaining.Without("fixture").Files);
        Assert.Contains(shared,remaining.Resolve("fixture","read").Shared);
        Assert.Equal(single.Files[shared],remaining.Files[shared]);
        Assert.Equal("1.2.0",remaining.Integrations.Single().Version);
        Assert.Throws<InvalidDataException>(() => remaining.Resolve("codex"));
    }

    [Fact]
    public void AmbiguousOwnershipAndUnrecognisedContractsAreRefused()
    {
        var package = Package.Select(manager.Kit,["ui"]);
        var codex = package.Integrations.Single();
        Assert.Throws<InvalidDataException>((package with { Integrations = [codex,codex with { Id = "other" }] }).ValidateOwnership);
        var collision = codex with { Shared = [..codex.Shared,Runner] };
        Assert.Throws<InvalidDataException>((package with { Integrations = [collision] }).ValidateOwnership);
        var pin = Pin.Create(package);
        Assert.Throws<InvalidDataException>(() => Pin.Read(Encode(pin with { SchemaVersion = 999 })));
        Assert.Throws<InvalidDataException>(() => Pin.Read(Encode(pin with { ProjectId = Guid.Empty })));
        Assert.Throws<InvalidDataException>(() => Pin.Read(Encode(pin with
        {
            Package = package with { Integrations = [codex with { Version = "2.0.0" }] }
        })));
    }

    [Fact]
    public void ReproducibleExampleMatchesEverySelectedPathAndTheInstalledReader()
    {
        var original = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.2","manifest.json")));
        var package = Package.Select(original.Kit,["durable-files","wpf"]);
        var pin = new Pin(2,Guid.Parse("11111111-1111-4111-8111-111111111111"),
            Guid.Parse("22222222-2222-4222-8222-222222222222"),package);
        var fixture = File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"example-lock.json"));
        Assert.Equal(Utf8.GetString(Encode(pin)),fixture.Replace("\r\n","\n").TrimEnd());
        var reopened = Pin.Read(Utf8.GetBytes(fixture))!;
        Assert.Equal(Encode(package),Encode(reopened.Package));
        var folder = Project();
        Write(folder,ProfilePath,ProfileText.Replace("sqlite","durable-files"));
        Write(folder,"docs/Verify.md","Project verification");
        Write(folder,Companion,"Application guidance");
        original.Apply(original.Plan(folder), TestContext.Current.CancellationToken);
        Assert.Equal(Encode(package),Encode(InstalledPin(folder).Package));
        Assert.Equal(9,package.Integrations.Single().Entries.Count(p => p.EndsWith("/SKILL.md")));
        foreach (string relative in package.Files.Keys.Where(p => p.EndsWith(".md")))
        {
            var full = Path.Combine(folder,relative);
            var text = File.ReadAllText(full);
            foreach (Match link in Regex.Matches(text,@"\]\(([^)]+)\)"))
            {
                string target = Path.GetFullPath(link.Groups[1].Value,Path.GetDirectoryName(full)!);
                Assert.Contains(Path.GetRelativePath(folder,target).Replace('\\','/'),package.Files.Keys);
            }
            if (relative.EndsWith("/SKILL.md")) Assert.Contains("references/project-guidance.md",text);
        }
        Assert.Equal("Application guidance",File.ReadAllText(Path.Combine(folder,Companion)));
        Assert.False(original.Plan(folder).CanApply);
    }
}
