using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Checks transitions across releases to keep interrupted changes reversible.
public sealed partial class InstallerTests
{
    const string Former = ".ai/skills/Old review/SKILL.md";
    const string Flat = ".codex/skills/architecture-review.md";

    string MixedAdoption(string name = "Mixed")
    {
        var path = Project(name);
        Write(path,Former,LegacyEntry("code-review"));
        Write(path,".ai/skills/Old review/references/list.txt","Previous checklist.");
        Write(path,Runner,LegacyEntry("plan-runner"));
        Write(path,Flat,LegacyEntry("architecture-review"));
        Write(path,Companion,"Local requirements.");
        Write(path,".agents/skills/creative/SKILL.md",LegacyEntry("creative"));
        Write(path,"AGENTS.md","Keep verification controls.\r\n");
        Write(path,"docs/Verify.md","Independent control.");
        return path;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FullLifecycleUsesUnusedOlderReleaseThenRestoresDirectly(bool modules)
    {
        var path = MixedAdoption();
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Assert.Null(Read(path,Former));
        Assert.Null(Read(path,Flat));
        Assert.Equal(manager.Kit.Files[Runner],Read(path,Runner));
        if (modules) manager.Apply(manager.Plan(path,["wpf"]), TestContext.Current.CancellationToken);
        var newest = new Manager(Bundle.Open(NextKit(version:LaterRelease)));
        newest.Apply(newest.Plan(path), TestContext.Current.CancellationToken);
        var atC = Snapshot(path);
        var middle = new Manager(Bundle.Open(NextKit()));
        Assert.Throws<InvalidDataException>(() => middle.Plan(path));
        Assert.Throws<InvalidDataException>(() => newest.Downgrade(path));
        var downgrade = middle.Downgrade(path);
        Assert.Equal(Operation.Downgrade,downgrade.Operation);
        Assert.Equal(modules,downgrade.Modules.Contains("wpf"));
        Assert.Equal(atC,Snapshot(path));
        middle.Apply(downgrade, TestContext.Current.CancellationToken);
        Assert.Equal(NextRelease,manager.Inspect(path).Version);
        Assert.Equal(LaterRelease,manager.Inspect(path).UndoVersion);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(atC,Snapshot(path));
        var restarted = new Manager(Bundle.BuiltIn);
        Assert.True(restarted.Inspect(path).CanUninstall);
        var removal = restarted.Uninstall(path);
        Assert.Equal(Operation.Uninstall,removal.Operation);
        Assert.Contains(removal.Changes,x => x.Path == Former && x.Kind == Change.Restore);
        Assert.Equal(atC,Snapshot(path));
        restarted.Apply(removal, TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
        Assert.Null(manager.Inspect(path).Version);
        Assert.Throws<IOException>(() => manager.Undo(path));
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FullLifecycleRefusesStaleRestorationAndOffersRemovalWithPartialHistory(bool afterRollback)
    {
        var path = MixedAdoption();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        if (afterRollback) next.Apply(next.Undo(path),TestContext.Current.CancellationToken);
        var latest = JournalAt(JournalPath(path));
        var latestBytes = File.ReadAllBytes(JournalPath(path));
        var stale = manager.Uninstall(path);
        Write(path,Flat,LegacyEntry("other"));
        var changed = Snapshot(path);
        Assert.Throws<InvalidDataException>(() => manager.Apply(stale, TestContext.Current.CancellationToken));
        Assert.Contains(manager.Uninstall(path).Changes,c => c.Path == Flat && c.Kind == Change.Conflict);
        Assert.Equal(changed,Snapshot(path));
        var archive = Directory.GetFiles(Manager.History(path),"archive-*.json").Single();
        File.Move(archive,archive+".missing");
        Assert.Equal(changed,Snapshot(path));
        Assert.True(manager.Inspect(path).CanUninstall);
        var managed = Read(path,Runner)!;
        File.WriteAllBytes(Resolve(path,Runner),[..new byte[] { 0xEF,0xBB,0xBF },..managed]);
        Assert.Contains(manager.Uninstall(path).Changes,c => c.Path == Runner && c.Kind == Change.Conflict);
        File.WriteAllBytes(Resolve(path,Runner),managed);
        var partial = manager.Uninstall(path);
        Assert.True(partial.CanApply,partial.Issue);
        Assert.False(partial.RestoresOriginalInstallation);
        manager.Apply(partial,TestContext.Current.CancellationToken);
        Assert.Equal(LegacyEntry("other"),Utf8.GetString(Read(path,Flat)!));
        Assert.True(File.Exists(archive+".missing"));
        Assert.Equal(latestBytes,Read(Manager.History(path),$"archive-{latest.Id}.json"));
        Assert.Null(manager.Inspect(path).Version);
    }

    [Fact]
    public void FullLifecycleRechecksWhichArchivedRecordIsMissingBeforeRemoval()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        manager.Apply(manager.Plan(path,["wpf"]),cancellation);
        manager.Apply(manager.Plan(path,["ui"]),cancellation);
        var history = Manager.History(path);
        var latest = JournalAt(JournalPath(path));
        var previousPath = Resolve(history,$"archive-{latest.PreviousId}.json");
        var previous = JournalAt(previousPath);
        var original = manager.Uninstall(path);
        Assert.True(original.CanApply,original.Issue);
        File.Delete(Resolve(history,$"archive-{previous.PreviousId}.json"));
        Assert.Contains("preview is stale",Assert.Throws<InvalidDataException>(() => manager.Apply(original,cancellation)).Message);

        var partial = manager.Uninstall(path);
        Assert.True(partial.CanApply,partial.Issue);
        Assert.False(partial.RestoresOriginalInstallation);
        var before = Snapshot(path);
        File.Delete(previousPath);
        Assert.Contains("preview is stale",Assert.Throws<InvalidDataException>(() => manager.Apply(partial,cancellation)).Message);
        Assert.Equal(before,Snapshot(path));
        Assert.True(manager.Uninstall(path).CanApply);
    }

    [Theory]
    [InlineData(false,false)]
    [InlineData(true,false)]
    [InlineData(false,true)]
    [InlineData(true,true)]
    public void FullLifecyclePreservesEditedOrAmbiguousGuidanceOnRemoval(bool uninstall,bool ambiguous)
    {
        var path = MixedAdoption();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var installed = Utf8.GetString(Read(path,"AGENTS.md")!);
        Preview Remove() => uninstall ? manager.Uninstall(path) : manager.Undo(path);
        var active = ambiguous ? installed + installed : "New note.\r\n"+installed+"Keep this too.";
        Write(path,"AGENTS.md",active);
        var removal = Remove();
        Assert.True(removal.CanApply,removal.Issue);
        Assert.Equal(ambiguous,removal.PreservesGuidance);
        manager.Apply(removal, TestContext.Current.CancellationToken);
        var expected = ambiguous ? active : "New note.\r\nKeep verification controls.\r\nKeep this too.";
        Assert.Equal(expected,Utf8.GetString(Read(path,"AGENTS.md")!));
        Assert.Null(manager.Inspect(path).Issue);
    }

    [Fact]
    public void FullLifecycleRejectsContradictorySkillNamesAndBatchDowngrades()
    {
        var path = Project();
        Write(path,Flat,LegacyEntry("code-review"));
        var before = Snapshot(path);
        Assert.Throws<InvalidDataException>(() => manager.Plan(path));
        Assert.Equal(before,Snapshot(path));
        Write(path,Flat,LegacyEntry("architecture-review"));
        var other = Project("Second");
        var next = new Manager(Bundle.Open(NextKit()));
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        next.Apply(next.Plan(other), TestContext.Current.CancellationToken);
        var first = Snapshot(path);
        var second = Snapshot(other);
        Assert.Throws<InvalidDataException>(() => manager.ApplyBatch([manager.Downgrade(path),manager.Downgrade(other)]));
        Assert.Throws<InvalidDataException>(() => manager.ApplyBatch([manager.Uninstall(path),manager.Uninstall(other)]));
        Assert.Equal(first,Snapshot(path));
        Assert.Equal(second,Snapshot(other));
    }

    [Fact]
    public void FullLifecycleRecoversFromFreshProcess()
    {
        bool exhaustive = Environment.GetEnvironmentVariable("PRAXIS_RECOVERY_MATRIX") == "1";
        _ = NextKit(version:LaterRelease);
        var releases = Path.Combine(lab,"New Kit");
        Directory.Move(releases,Path.Combine(lab,"Newest"));
        var latest = new Manager(Bundle.Open(Path.Combine(lab,"Newest","manifest.json")));
        var previous = new Manager(Bundle.Open(NextKit()));
        var cases = new Dictionary<string,string[]>();
        foreach (var operation in new[] {"adopt","upgrade","modules","downgrade","undo","uninstall","toClaude","toCodex","undoMove"})
        {
            int length = 1;
            for (var index = 0; index < length; index++)
            foreach (var point in new[] {"parked","published"})
            {
                var path = MixedTools($"{operation} {index} {point}");
                if (operation != "adopt") manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
                if (operation is "downgrade" or "undo" or "uninstall") latest.Apply(latest.Plan(path,["ui"]), TestContext.Current.CancellationToken);
                if (operation is "toCodex" or "undoMove") manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
                var (engine,preview) = operation switch
                {
                    "adopt" => (manager,manager.Plan(path)),
                    "upgrade" => (latest,latest.Plan(path)),
                    "modules" => (manager,manager.Plan(path,["ui"])),
                    "downgrade" => (previous,previous.Downgrade(path)),
                    "toClaude" => (manager,manager.Move(path,"claude-code")),
                    "toCodex" => (manager,manager.Move(path,"codex")),
                    "undoMove" => (manager,manager.Undo(path)),
                    "undo" => (manager,manager.Undo(path)),
                    _ => (manager,manager.Uninstall(path))
                };
                var writes = preview.Changes.Where(c => c.Kind != Change.Unchanged).ToArray();
                length = exhaustive ? writes.Length : 1;
                var file = writes[exhaustive ? index : point == "parked" ? writes.Length - 1 : 0].Path;
                cases.Add(path,Snapshot(path));
                Assert.Throws<InterruptedWrite>(() => engine.Execute(preview, (step,i) =>
                {
                    if (point == step && preview.Changes[i].Path == file) throw new InterruptedWrite();
                }, TestContext.Current.CancellationToken));
                Assert.True(manager.Inspect(path).Recovery);
                var presentation = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Recover);
                Assert.True(presentation.Ready,presentation.Detail);
                Assert.Equal(preview.Installed,presentation.Preview!.Target);
                Assert.Equal(preview.SourceIntegration,presentation.Preview.TargetIntegration);
                if (preview.SwitchesIntegration)
                {
                    Assert.True(presentation.Preview.SwitchesIntegration);
                    Assert.Equal(preview.TargetIntegration,presentation.Preview.SourceIntegration);
                }
            }
        }

        // Reopen every interrupted project in a process with no live Manager objects or selected kits.
        var roots = Path.Combine(lab,"cases.txt");
        File.WriteAllLines(roots,cases.Keys);
        Run(lab,"dotnet",typeof(TestEntryPoint).Assembly.Location,TestEntryPoint.RecoverArgument);
        foreach (var (path,expected) in cases)
        {
            var status = manager.Inspect(path);
            Assert.False(status.Recovery);
            Assert.Null(status.Issue);
            Assert.Equal(expected,Snapshot(path));
        }
        Console.WriteLine($"Verified {cases.Count} interrupted writes in a fresh recovery process.");
    }

    [Fact]
    public void FullLifecycleChecksBackupWithoutActivatingItOrTrustingAnotherClone()
    {
        var path = MixedAdoption();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var latest = new Manager(Bundle.Open(NextKit()));
        latest.Apply(latest.Plan(path), TestContext.Current.CancellationToken);
        var history = Manager.History(path);
        var backup = Path.Combine(lab,"Backup");
        Directory.Move(history,backup);
        var other = Project("Other");
        foreach (var file in Directory.EnumerateFiles(path,"*",SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(path,file);
            if (relative.StartsWith(".git" + Path.DirectorySeparatorChar,StringComparison.Ordinal)) continue;
            var target = Path.Combine(other,relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file,target);
        }
        var original = Snapshot(lab);
        Assert.True(manager.Inspect(path).CanUninstall);
        Assert.False(manager.Uninstall(path).RestoresOriginalInstallation);
        Assert.Equal(history,manager.VerifyBackup(path,backup));
        Assert.Throws<InvalidDataException>(() => manager.VerifyBackup(other,backup));
        Assert.Equal(original,Snapshot(lab));
        Directory.Move(backup,history);
        Assert.True(manager.Inspect(path).CanUninstall);
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Null(manager.Inspect(path).Version);
        Assert.NotNull(manager.Inspect(other).Version);
    }

    [Fact]
    public void FullLifecycleMatchesDeclaredFlatIdentityAndRefusesAmbiguousOwnership()
    {
        var path = Project();
        const string renamed = ".codex/skills/old-workflow.md";
        const string personal = ".codex/skills/notes.md";
        Write(path,renamed,LegacyEntry("code-review"));
        Write(path,personal,LegacyEntry("meeting-notes"));
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Assert.Null(Read(path,renamed));
        Assert.NotNull(Read(path,personal));
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
        Write(path,".ai/skills/notes/reference.md",LegacyEntry("code-review"));
        Assert.Throws<InvalidDataException>(() => manager.Plan(path));
    }

    [Fact]
    public void FullLifecycleDowngradeRejectsChangedKitAndUnavailableModules()
    {
        var path = Project();
        var latest = new Manager(Bundle.Open(NextKit(version:LaterRelease)));
        latest.Apply(latest.Plan(path,["services"]), TestContext.Current.CancellationToken);
        var original = Snapshot(path);
        var middle = new Manager(Bundle.Open(NextKit(true)));
        Assert.Throws<InvalidDataException>(() => middle.Downgrade(path));
        var file = NextKit();
        var complete = new Manager(Bundle.Open(file));
        var down = complete.Downgrade(path);
        File.AppendAllText(file," ");
        Assert.Throws<InvalidDataException>(() => complete.Downgrade(path));
        Assert.Throws<InvalidDataException>(() => complete.Apply(down, TestContext.Current.CancellationToken));
        Assert.Equal(original,Snapshot(path));
    }

    [Fact]
    public void FullLifecycleRefusesDiscoveryRootAsSkillOwner()
    {
        var path = Project();
        Write(path,".codex/skills/SKILL.md",LegacyEntry("code-review"));
        Write(path,".codex/skills/creative.md",LegacyEntry("creative"));
        Write(path,".codex/skills/notes.txt","Keep personal notes.");
        var original = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Plan(path));
        Assert.False(ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Update).Ready);
        Assert.Equal(original,Snapshot(lab));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FullLifecycleRemovalRechecksDeclarationsAndAdapters(bool uninstall)
    {
        var path = Project();
        Write(path,ProfilePath,ProfileText);
        Write(path,"docs/Verify.md","original");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var selected = new ProjectRow(manager,path);
        var plan = uninstall ? manager.Uninstall(path) : manager.Undo(path);
        Write(path,"docs/Verify.md","changed");
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Apply(plan, TestContext.Current.CancellationToken));
        Assert.False(ReviewItem.Prepare(manager,selected,uninstall ? Operation.Uninstall : Operation.Rollback).Ready);
        Assert.Equal(before,Snapshot(lab));
        Write(path,"docs/Verify.md","original");
        Write(path,ProfilePath,ProfileText.Replace("explicit","disabled"));
        Assert.False(ReviewItem.Prepare(manager,selected,uninstall ? Operation.Uninstall : Operation.Rollback).Ready);
        Write(path,ProfilePath,ProfileText);
        Assert.Throws<InvalidDataException>(() => manager.Execute(plan, (phase,index) =>
        {
            if (phase == "published" && index == plan.Changes.Length-1)
                Write(path,"docs/Verify.md","keep external edit");
        }, TestContext.Current.CancellationToken));
        Assert.NotNull(Read(path,LockPath));
        Assert.Equal("keep external edit",Utf8.GetString(Read(path,"docs/Verify.md")!));
    }

    [Fact]
    public void FullLifecycleRecoveryWithholdsLockUntilFilesAreBack()
    {
        var path = MixedAdoption();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var original = Snapshot(path);
        var removal = manager.Uninstall(path);
        InterruptAtLock(removal);
        var backup = Directory.GetFiles(Manager.History(path),"*-" + Hash(Utf8.GetBytes(Policy)) + ".old").Single();
        using (File.Open(backup,FileMode.Open,FileAccess.Read,FileShare.Read))
        {
            Assert.Throws<IOException>(() => manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken));
            Assert.True(manager.Inspect(path).Recovery);
            Assert.Null(Read(path,LockPath));
        }
        var fresh = new Manager(Bundle.BuiltIn);
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
        Assert.False(fresh.Inspect(path).Recovery);
    }

    [Theory]
    [InlineData(null,false)]
    [InlineData(null,true)]
    [InlineData("# Project",false)]
    [InlineData("# Project",true)]
    [InlineData("# Project\n",false)]
    [InlineData("# Project\r\n",true)]
    [InlineData("# Project\r\nText",true)]
    public void FullLifecycleGuidanceKeepsMarkdownLineBoundaries(string? initial,bool uninstall)
    {
        var path = Project();
        Write(path,Runner,LegacyEntry("plan-runner"));
        if (initial != null) Write(path,"AGENTS.md",initial);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        const string extra = "## Local rules\nRun verification.";
        File.AppendAllText(Path.Combine(path,"AGENTS.md"),extra);
        manager.Apply(uninstall ? manager.Uninstall(path) : manager.Undo(path), TestContext.Current.CancellationToken);
        var separator = initial == null || initial.EndsWith('\n') ? "" : initial.Contains("\r\n") ? "\r\n" : "\n";
        Assert.Equal(initial + separator + extra,Utf8.GetString(Read(path,"AGENTS.md")!));
        Assert.Null(manager.Inspect(path).Issue);
    }

    [Fact]
    public void FullLifecyclePreviewNamesRecoveryTargetSkills()
    {
        var path = Project();
        manager.Apply(manager.Plan(path,["wpf"]), TestContext.Current.CancellationToken);
        var update = manager.Plan(path,["services"]);
        InterruptAtLock(update);
        var recovery = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Recover);
        Assert.True(recovery.Ready,recovery.Detail);
        Assert.Contains("Praxis skills   Architecture Review",recovery.Detail);
        Assert.Contains("UI Review",recovery.Detail);
        manager.Apply(recovery.Preview!, TestContext.Current.CancellationToken);
        Assert.Equal(["wpf"],manager.Inspect(path).Modules);
    }

    [Theory]
    [InlineData("recovery-start")]
    [InlineData("restored")]
    public void FullLifecycleInterruptedRecoveryRestartsBeforePublishingLock(string stop)
    {
        var path = MixedAdoption();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var original = Snapshot(path);
        var next = new Manager(Bundle.Open(NextKit()));
        var plan = next.Plan(path);
        Assert.Throws<InterruptedWrite>(() => next.Execute(plan, (phase,index) =>
        {
            if (phase == "published" && index == plan.Changes.Length-1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Assert.Throws<InterruptedWrite>(() => manager.Execute(manager.Undo(path,true), (phase,index) =>
        {
            if (phase == stop) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Assert.True(manager.Inspect(path).Recovery);
        Assert.Null(Read(path,LockPath));
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
        Assert.False(restarted.Inspect(path).Recovery);
    }

    [Fact]
    public void FullLifecycleVerifiesRestoredBytesBeforeClearingPending()
    {
        var path = MixedAdoption();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var plan = manager.Uninstall(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan, (phase,index) =>
        {
            if (phase == "published" && index == plan.Changes.Length-1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var recovery = manager.Undo(path,true);
        Assert.Throws<InvalidDataException>(() => manager.Execute(recovery, (phase,index) =>
        {
            if (phase == "restored" && recovery.Changes[index].Path == Policy) Write(path,Policy,"keep this edit");
        }, TestContext.Current.CancellationToken));
        Assert.Equal("keep this edit",Utf8.GetString(Read(path,Policy)!));
        Assert.True(manager.Inspect(path).Recovery);
        Assert.Null(Read(path,LockPath));
        Assert.True(manager.Undo(path,true).Blocked);
        File.WriteAllBytes(Path.Combine(path,Policy),manager.Kit.Files[Policy]);
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.NotNull(Read(path,LockPath));
        Assert.False(manager.Inspect(path).Recovery);
    }

    [Theory]
    [InlineData(".codex/skills")]
    [InlineData(".ai/skills")]
    [InlineData(".agents/skills")]
    [InlineData(".github/skills")]
    [InlineData("skills")]
    public void FullLifecycleSharedDiscoveryRootDoesNotHideFlatWorkflow(string root)
    {
        var path = Project();
        Write(path,root + "/SKILL.md",LegacyEntry("creative"));
        Write(path,root + "/notes.md","Keep my notes.");
        var flat = root + "/architecture-review.md";
        Write(path,flat,LegacyEntry("architecture-review"));
        var original = Snapshot(path);
        var plan = manager.Plan(path);
        Assert.Contains(plan.Changes,x => x.Path == flat && x.Kind == Change.Archive);
        manager.Apply(plan, TestContext.Current.CancellationToken);
        Assert.Null(Read(path,flat));
        Assert.NotNull(Read(path,root + "/SKILL.md"));
        Assert.NotNull(Read(path,root + "/notes.md"));
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }

    [Theory]
    [InlineData(true,false)]
    [InlineData(false,false)]
    [InlineData(true,true)]
    [InlineData(false,true)]
    public void FullLifecycleRecoveryAcceptsReturnedOriginalMarker(bool removal,bool interruptedAgain)
    {
        var path = MixedAdoption();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var original = Snapshot(path);
        var prior = Read(path,LockPath)!;
        var change = removal ? manager.Uninstall(path) : manager.Plan(path,["wpf"]);
        InterruptAtLock(change);
        File.WriteAllBytes(Path.Combine(path,LockPath),prior);
        var fresh = new Manager(Bundle.BuiltIn);
        var recovery = fresh.Undo(path,true);
        Assert.True(recovery.CanApply);
        if (interruptedAgain)
        {
            Assert.Throws<InterruptedWrite>(() => fresh.Execute(recovery, (phase,_) =>
            {
                if (phase == "recovery-start") throw new InterruptedWrite();
            }, TestContext.Current.CancellationToken));
            Assert.Null(Read(path,LockPath));
            fresh = new Manager(Bundle.BuiltIn);
            recovery = fresh.Undo(path,true);
        }
        fresh.Apply(recovery, TestContext.Current.CancellationToken);
        Assert.False(fresh.Inspect(path).Recovery);
        Assert.Equal(original,Snapshot(path));
    }

    [Theory]
    [InlineData("old")]
    [InlineData("new")]
    public void FullLifecycleRecoveryRejectsDivergentMarkerCopies(string suffix)
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var prior = Read(path,LockPath)!;
        var change = manager.Plan(path,["wpf"]);
        InterruptAtLock(change);
        File.WriteAllBytes(Path.Combine(path,LockPath),prior);
        var backup = Directory.GetFiles(Manager.History(path),"*-" + Hash(Utf8.GetBytes(LockPath)) + ".old").Single();
        var conflict = Path.ChangeExtension(backup,suffix);
        File.WriteAllText(conflict,"Divergent content");
        var before = Snapshot(lab);
        var recovery = manager.Undo(path,true);
        Assert.True(recovery.Blocked);
        Assert.Contains(recovery.Changes,x => x.Path == LockPath && x.Kind == Change.Conflict);
        Assert.Equal(before,Snapshot(lab));
    }
}
