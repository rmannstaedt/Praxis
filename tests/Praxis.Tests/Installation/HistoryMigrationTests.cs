using System.IO;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises the old checkout layout without touching the workstation's private history.
public sealed partial class InstallerTests
{
    [Fact]
    public void FormerProfileRecoversInPlaceThenMigratesOnlyItsVerifiedCheckout()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        var before = Snapshot(path);
        var current = Manager.History(path);
        var formerIndex = HistoryLocation.FormerIndex(path)!;
        Directory.CreateDirectory(formerIndex);
        var former = Path.Combine(formerIndex,Path.GetFileName(current));
        var unrelated = Path.Combine(formerIndex,"unrelated.txt");
        File.WriteAllText(unrelated,"Preserve this file.");
        InterruptAtLock(manager.Plan(path,["wpf"]));
        Directory.Move(current,former);

        var fresh = new Manager(Bundle.BuiltIn);
        Assert.True(Checkout.PendingInScope(lab)(path));
        var recovery = fresh.Undo(path,true);
        Assert.Equal(former,recovery.HistoryLocation);
        fresh.Apply(recovery,cancellation);
        Assert.Equal(before,Snapshot(path));
        var update = fresh.Plan(path,["wpf"]);
        Assert.Equal(current,update.HistoryLocation);
        Assert.Equal(former,Manager.History(path));
        fresh.Apply(update,cancellation);
        Assert.False(Directory.Exists(former));
        Assert.True(Directory.Exists(current));
        Assert.Equal("Preserve this file.",File.ReadAllText(unrelated));
        fresh.Apply(fresh.Undo(path),cancellation);
        Assert.Equal(before,Snapshot(path));
    }

    // Set PRAXIS_TRIAL_TEMP to a second volume's temporary directory to exercise real volume changes.
    [Fact]
    public void UpgradeOnlyHistoryMigratesAndRecoversAcrossDrives()
    {
        var temp = Root(Environment.GetEnvironmentVariable("PRAXIS_TRIAL_TEMP") ?? lab);
        var trial = Directory.CreateDirectory(Path.Combine(temp,"Praxis migration " + Guid.NewGuid().ToString("N")));
        var cancellation = TestContext.Current.CancellationToken;
        try
        {
            var path = trial.CreateSubdirectory("Disposable").FullName;
            Run(path,"git","init","--template=","--quiet");
            string[] first,second,third;
            string legacy;
            using (HistoryLocation.Isolate(trial.FullName))
            {
                var start = Release("1.7.2");
                start.Apply(start.PlanSkills(path,start.Kit.Skills,[CodingTools.Codex]),cancellation);
                first = Snapshot(path);
                // This simulates a checkout whose original adoption journal did not travel with it.
                File.Delete(JournalPath(path));
                var next = Release("1.7.5");
                next.Apply(next.Plan(path),cancellation);
                second = Snapshot(path);
                manager.Apply(manager.Plan(path),cancellation);
                third = Snapshot(path);
                legacy = UseLegacyHistory(path,trial.FullName);
            }
            using var isolated = HistoryLocation.Isolate(trial.FullName,Path.Combine(lab,"New profile"));
            if (Environment.GetEnvironmentVariable("PRAXIS_TRIAL_TEMP") != null)
                Assert.False(Checkout.SameVolume(path,lab));
            var snapshot = Snapshot(legacy);
            var approved = manager.Undo(path);
            Assert.False(manager.Inspect(path).HasOriginalInstallationHistory);
            Assert.False(Directory.Exists(approved.HistoryLocation));
            Assert.Throws<InvalidDataException>(() => Manager.MigrateHistory(path,trial.FullName));
            Assert.Equal(approved.HistoryLocation,Manager.MigrateHistory(path,legacy));
            var checkout = Checkout.Inspect(path,cancellation);
            Assert.Equal(snapshot,Snapshot(checkout.History));
            Assert.False(Directory.Exists(legacy));
            Assert.Equal(third,Snapshot(path));
            var permissions = ReadAccess(Resolve(path,LockPath));
            InterruptAtLock(manager.Undo(path));
            Assert.True(Checkout.HasPending(path));
            if (!Checkout.SameVolume(path,checkout.History))
            {
                // Simulate process exit after the final rename but before the private source closes.
                var journal = JournalAt(Path.Combine(checkout.History,"pending.json"));
                string slot = journal.Id + "-" + Hash(Utf8.GetBytes(LockPath));
                Create(Resolve(checkout.History,slot + ".new"),journal.Images[^1].After!);
                var stage = Resolve(path,".agents/.praxis-" + slot + ".old.tmp");
                Create(stage,journal.Images[^1].Before!);
                Create(Resolve(checkout.History,slot + ".old.id"),Utf8.GetBytes(Checkout.PayloadFileKey(stage)));
            }
            var restarted = new Manager(Bundle.BuiltIn);
            restarted.Apply(restarted.Undo(path,true),cancellation);
            Assert.Equal(third,Snapshot(path));
            Assert.Equal(permissions,ReadAccess(Resolve(path,LockPath)));
            restarted.Apply(restarted.Undo(path),cancellation);
            Assert.Equal(second,Snapshot(path));
            restarted.Apply(restarted.Undo(path),cancellation);
            Assert.Equal(first,Snapshot(path));
            Assert.False(Directory.Exists(Path.Combine(trial.FullName,".praxis-history")));
            Assert.False(Checkout.HasPending(path));
            VerifyCompetingArrival(trial.FullName);
            VerifyUnchangedLockRecovery(trial.FullName);
        }
        finally
        {
            if (trial.Parent?.FullName == temp && trial.Name.StartsWith("Praxis migration ",StringComparison.Ordinal))
                trial.Delete(recursive:true);
        }

        static Manager Release(string version) =>
            new(Bundle.Open(Path.Combine(Repository.Root,"kits",version,"manifest.json")));
    }

    private void VerifyUnchangedLockRecovery(string root)
    {
        var path = Directory.CreateDirectory(Path.Combine(root,"Routing")).FullName;
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        File.Delete(JournalPath(path));
        Create(Resolve(path,"AGENTS.md"),LegacySkills.WithRouting(null,Bundle.BuiltIn.Data.SchemaVersion,CodingTools.ClaudeCode));
        var before = Snapshot(path);
        var access = ReadAccess(Resolve(path,LockPath));
        var update = manager.Plan(path);
        Assert.True(update.CanApply,update.Issue);
        Assert.Equal(update.Images[^1].Before,update.Images[^1].After);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(update,(phase,i) =>
        {
            if (phase == "published" && update.Images[i].Path == "AGENTS.md") throw new InterruptedWrite();
        },cancellation));
        var history = Manager.History(path);
        var journal = JournalAt(Resolve(history,"pending.json"));
        Assert.Null(journal.Images[^1].BeforeAccess);
        if (!Checkout.SameVolume(history,path))
        {
            var slot = journal.Id + "-" + Hash(Utf8.GetBytes(LockPath)) + ".old";
            var stage = Resolve(path,".agents/.praxis-" + slot + ".tmp");
            Create(stage,journal.Images[^1].Before!);
            Create(Resolve(history,slot + ".id"),Utf8.GetBytes(Checkout.PayloadFileKey(stage)));
        }
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(path,true),cancellation);
        Assert.Equal(before,Snapshot(path));
        Assert.Equal(access,ReadAccess(Resolve(path,LockPath)));
    }

    private void VerifyCompetingArrival(string root)
    {
        var path = Directory.CreateDirectory(Path.Combine(root,"Collision")).FullName;
        var plan = manager.Plan(path);
        var first = plan.Images.First(image => image.Before == null && image.After != null);
        var target = Resolve(path,first.Path);
        string? identity = null;
        Assert.Throws<IOException>(() => manager.Execute(plan,(phase,i) =>
        {
            if (phase != "parked" || plan.Images[i] != first) return;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            Create(target,first.After!);
            identity = Checkout.PayloadFileKey(target);
        },TestContext.Current.CancellationToken));
        Assert.NotNull(identity);
        Assert.Equal(identity,Checkout.PayloadFileKey(target));
        Assert.Equal(first.After,File.ReadAllBytes(target));
        var restarted = new Manager(Bundle.BuiltIn);
        Assert.True(restarted.Undo(path,true).Blocked);
        Assert.Equal(identity,Checkout.PayloadFileKey(target));
    }

    static string UseLegacyHistory(string path,string parent)
    {
        var source = Manager.History(path);
        var target = Path.Combine(parent,".praxis-history","v2",Path.GetFileName(source));
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        Directory.Move(source,target);
        return target;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MigrationPreservesAvailableHistoryForToolChangeOrUninstall(bool uninstall)
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        manager.Apply(manager.Plan(path,["wpf"]),cancellation);
        var latest = JournalAt(JournalPath(path));
        var legacy = UseLegacyHistory(path,lab);
        var stale = uninstall ? manager.Uninstall(path) : manager.ChangeTools(path,CodingTools.Supported);
        Assert.True(stale.CanApply,stale.Issue);
        File.Delete(Resolve(legacy,$"archive-{latest.PreviousId}.json"));
        var before = Snapshot(path);
        var afterArchiveLoss = Snapshot(lab);
        Assert.Contains("preview is stale",Assert.Throws<InvalidDataException>(() => manager.Apply(stale,cancellation)).Message);
        Assert.Equal(afterArchiveLoss,Snapshot(lab));
        var partial = manager.Inspect(path);
        Assert.Contains("is missing",partial.HistoryWarning);
        Assert.True(partial.CanPreviewRollback);
        Assert.True(manager.Undo(path).CanApply);
        var change = uninstall ? manager.Uninstall(path) : manager.ChangeTools(path,CodingTools.Supported);
        Assert.True(change.CanApply,change.Issue);
        InterruptAtLock(change);
        var fresh = new Manager(Bundle.BuiltIn);
        fresh.Apply(fresh.Undo(path,true),cancellation);
        Assert.Equal(before,Snapshot(path));
        Assert.False(Directory.Exists(legacy));
        fresh.Apply(uninstall ? fresh.Uninstall(path) : fresh.ChangeTools(path,CodingTools.Supported),cancellation);
        Assert.True(File.Exists(Resolve(Manager.History(path),$"archive-{latest.Id}.json")));
        if (uninstall) Assert.Null(fresh.Inspect(path).Version);
        else
        {
            Assert.Equal(CodingTools.Supported,fresh.Inspect(path).InstalledTools);
            fresh.Apply(fresh.Undo(path),cancellation);
            Assert.Equal(before,Snapshot(path));
        }
    }

    [Theory]
    [InlineData("previous.json")]
    [InlineData("copied")]
    [InlineData("retired-previous.json")]
    [InlineData("retired-writer")]
    public void MigrationResumesBeforeAndAfterPromotion(string stop)
    {
        var project = Project();
        manager.Apply(manager.Plan(project),TestContext.Current.CancellationToken);
        var initial = Snapshot(project);
        manager.Apply(manager.Plan(project,["wpf"]),TestContext.Current.CancellationToken);
        var profile = Manager.History(project);
        var legacy = UseLegacyHistory(project,lab);
        var adjacent = Path.Combine(Path.GetDirectoryName(legacy)!,"other-checkout");
        Write(adjacent,"previous.json","untouched");
        var before = Snapshot(lab);
        var preview = manager.Undo(project);
        Assert.Equal(profile,preview.HistoryLocation);
        Assert.Contains("verify and move",Praxis.Desktop.ReviewItem.Prepare(manager,
            new Praxis.Desktop.ProjectRow(manager,project),Operation.Rollback).Detail);
        Assert.Equal(before,Snapshot(lab));
        Assert.Throws<InterruptedWrite>(() => Manager.MigrateReserved(project,preview.Checkout,name =>
        {
            if (name == stop) throw new InterruptedWrite();
        }));
        Assert.True(File.Exists(Path.Combine(legacy,"previous.json")) || File.Exists(Path.Combine(profile,"previous.json")));
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(project),TestContext.Current.CancellationToken);
        Assert.Equal(initial,Snapshot(project));
        Assert.False(Directory.Exists(legacy));
        Assert.Equal("untouched",File.ReadAllText(Resolve(adjacent,"previous.json")));
        Assert.False(File.Exists(Resolve(profile,"migration.json")));
        Assert.Equal(profile,Manager.History(project));
        restarted.Apply(restarted.Undo(project),TestContext.Current.CancellationToken);
        Assert.Null(Read(project,LockPath));
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("different")]
    [InlineData("corrupt")]
    public void MigrationRefusesUnverifiedContents(string condition)
    {
        var project = Project();
        manager.Apply(manager.Plan(project),TestContext.Current.CancellationToken);
        var profile = Manager.History(project);
        var legacy = UseLegacyHistory(project,lab);
        if (condition == "unknown") Write(legacy,"personal.txt","retain");
        if (condition == "different") Write(profile,"previous.json","different");
        if (condition == "corrupt") Write(legacy,"previous.json","broken");
        var before = Snapshot(lab);
        if (condition == "unknown")
        {
            Assert.Throws<InvalidDataException>(() => Manager.MigrateHistory(project,legacy));
            Assert.Equal(before,Snapshot(lab));
            var applied = Assert.Single(manager.ApplyBatch([manager.Uninstall(project)]));
            Assert.True(applied.Succeeded,applied.Detail);
            Assert.Equal("retain",File.ReadAllText(Resolve(legacy,"personal.txt")));
            Assert.Null(Read(project,LockPath));
            return;
        }
        Assert.NotNull(Record.Exception(() => manager.Apply(manager.Undo(project),TestContext.Current.CancellationToken)));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void FormerHistoryCanMoveToAFolderWithDifferentWindowsPermissions()
    {
        var path = Project();
        manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken);
        var destination = Manager.History(path);
        var index = HistoryLocation.FormerIndex(path)!;
        Directory.CreateDirectory(index);
        var former = Path.Combine(index,Path.GetFileName(destination));
        Directory.Move(destination,former);
        var writer = new FileInfo(Resolve(former,"writer"));
        RestrictForAnotherAccount(writer);
        var access = ReadAccess(writer.FullName);

        var moved = Assert.Single(manager.ApplyBatch([manager.ChangeTools(path,CodingTools.Supported)]));
        Assert.True(moved.Succeeded,moved.Detail);
        Assert.Equal(destination,Manager.History(path));
        Assert.False(Directory.Exists(former));
        Assert.NotEqual(access,ReadAccess(Resolve(destination,"writer")));
        Assert.Equal(CodingTools.Supported,manager.Inspect(path).InstalledTools);
    }

    [Fact]
    public void MigrationPreservesAnArchivedUninstallAfterReadoption()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        manager.Apply(manager.Uninstall(path),cancellation);
        var removal = JournalAt(JournalPath(path));
        manager.Apply(manager.Plan(path),cancellation);
        var saved = Snapshot(path);
        var legacy = UseLegacyHistory(path,lab);
        var archive = $"archive-{removal.Id}.json";
        var original = File.ReadAllBytes(Resolve(legacy,archive));
        manager.Apply(manager.Plan(path,["wpf"]),cancellation);
        Assert.Equal(original,Read(Manager.History(path),archive));
        manager.Apply(manager.Undo(path),cancellation);
        Assert.Equal(saved,Snapshot(path));
        Assert.True(manager.Inspect(path).CanUninstall);
    }

    [Fact]
    public void ProfileAndProjectCannotEncloseEachOther()
    {
        var path = Project();
        using var unsafeProfile = HistoryLocation.Isolate(path,Path.Combine(path,"profile"));
        Assert.Throws<IOException>(() => manager.Plan(path));
        Assert.False(Directory.Exists(Path.Combine(path,"profile")));
        var nested = Directory.CreateDirectory(Path.Combine(HistoryLocation.Index(lab),"Nested project"));
        Assert.Throws<IOException>(() => manager.Plan(nested.FullName));
    }

    [Theory]
    [InlineData("copied")]
    [InlineData("retired-previous.json")]
    public void MigrationDoesNotRetireChangedOrLockedHistory(string stop)
    {
        var path = Project();
        manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken);
        var legacy = UseLegacyHistory(path,lab);
        var plan = manager.Undo(path);
        using (File.Open(Path.Combine(legacy,"writer"),FileMode.Open,FileAccess.Write,FileShare.None))
            Assert.Throws<IOException>(() => manager.Apply(plan,TestContext.Current.CancellationToken));
        Assert.False(Directory.Exists(plan.HistoryLocation));
        var before = Snapshot(path);
        Assert.Throws<IOException>(() => Manager.MigrateReserved(path,plan.Checkout,step =>
        {
            if (step == stop)
            {
                Write(legacy,"new-user-file","retain");
            }
        }));
        Assert.Equal(before,Snapshot(path));
        Assert.True(File.Exists(Path.Combine(legacy,"previous.json")) || File.Exists(Path.Combine(plan.HistoryLocation,"previous.json")));
        Assert.True(File.Exists(Path.Combine(legacy,"new-user-file")));
        Assert.Throws<IOException>(() => manager.Plan(path));
        Assert.True(File.Exists(Resolve(plan.HistoryLocation,"migration.json")));
        File.Move(Resolve(legacy,"new-user-file"),Resolve(lab,"preserved-file"));
        Assert.Equal(plan.HistoryLocation,Manager.MigrateHistory(path,legacy));
        Assert.Equal("retain",File.ReadAllText(Resolve(lab,"preserved-file")));
        Assert.False(Directory.Exists(legacy));
        Assert.Equal(before,Snapshot(path));
    }
}
