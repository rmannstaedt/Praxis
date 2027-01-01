using System.IO;
using Praxis.Desktop;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises opt-in guidance replacement from preview through a later merge and removal.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void UninstallWithoutHistoryKeepsProjectInstructionsAndBackupAndCanRecover(string newline)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var path = Project();
        Write(path,"AGENTS.md","Original project instructions.\r\n");
        manager.Apply(manager.PlanSkills(path,["plan-runner"],CodingTools.Supported,true),cancellation);
        var backup = File.ReadAllBytes(Resolve(path,"AGENTS.bak"));
        var guidance = Resolve(path,"AGENTS.md");
        var prefix = $"# Local rules{newline}Keep these instructions.";
        var suffix = $"# Later project rules{newline}Build before release.{newline}";
        File.WriteAllBytes(guidance,[..LegacySkills.WithRouting(Utf8.GetBytes(prefix),[..CodingTools.Supported]),..Utf8.GetBytes(suffix)]);
        Directory.Move(Manager.History(path),Path.Combine(lab,"Offline history"));
        var installed = Snapshot(path);
        var status = manager.Inspect(path);
        Assert.True(status.CanUninstall);
        Assert.False(status.HasOriginalInstallationHistory);
        var remove = manager.Uninstall(path);
        Assert.True(remove.CanApply,remove.Issue);
        Assert.False(remove.RestoresOriginalInstallation);
        Assert.DoesNotContain(remove.Changes,change => change.Path == "AGENTS.bak");

        var managed = remove.Changes.First(change => change.Kind == Change.Retire && change.Path != LockPath).Path;
        var contents = File.ReadAllBytes(Resolve(path,managed));
        File.AppendAllText(Resolve(path,managed),"Project edit");
        Assert.Contains(manager.Uninstall(path).Changes,change => change.Path == managed && change.Kind == Change.Conflict);
        File.WriteAllBytes(Resolve(path,managed),contents);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(remove,(phase,index) =>
        {
            if (phase == "published" && remove.Changes[index].Path == LockPath) throw new InterruptedWrite();
        },cancellation));
        var fresh = new Manager(manager.Kit);
        Assert.True(fresh.Inspect(path).Recovery);
        fresh.Apply(fresh.Undo(path,true),cancellation);
        Assert.Equal(installed,Snapshot(path));

        fresh.Apply(fresh.Uninstall(path),cancellation);
        Assert.Equal(prefix+newline+suffix,File.ReadAllText(guidance));
        Assert.Equal(backup,File.ReadAllBytes(Resolve(path,"AGENTS.bak")));
        Assert.Null(fresh.Inspect(path).Version);
        Assert.Null(fresh.Inspect(path).Issue);
        Assert.Null(Read(path,".claude/skills/plan-runner/SKILL.md"));
    }

    [Theory]
    [InlineData(CodingTools.Codex,false)]
    [InlineData(CodingTools.ClaudeCode,true)]
    public void GuidanceBackupSurvivesRestartAndPreservesMergedRules(string client,bool uninstall)
    {
        var path = Project();
        Write(path,"AGENTS.md","# Local rules\r\nRun the migration checks.\r\n");
        RestrictForAnotherAccount(new FileInfo(Resolve(path,"AGENTS.md")));
        var originalAccess = ReadAccess(Resolve(path,"AGENTS.md"));
        Write(path,"AGENTS.bak","Keep existing backups");
        Write(path,"AGENTS.bak.1","Older instructions");
        if (!uninstall) Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var before = Snapshot(path);
        var normal = manager.PlanSkills(path,["code-review"],[client]);
        Assert.False(normal.ReplacesGuidance);
        var plan = manager.PlanSkills(path,["code-review"],[client],true);
        Assert.Equal("AGENTS.bak.2",plan.BackupPath);
        Assert.True(plan.CanApply,plan.Issue);
        Assert.Equal(before,Snapshot(path));
        manager.Apply(plan,TestContext.Current.CancellationToken);
        Assert.NotEqual(originalAccess,ReadAccess(Resolve(path,"AGENTS.bak.2")));
        var restarted = new Manager(Bundle.BuiltIn);
        var info = restarted.Inspect(path);
        Assert.Null(info.Issue);
        Assert.Null(info.Conflict);
        var pair = GuidanceDocuments.Open(restarted,info);
        Assert.Contains("migration checks",pair.Original);
        Assert.DoesNotContain("migration checks",pair.Active);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.PrepareMerge(restarted,pair,client);
        Assert.Contains("AGENTS.bak.2",store.Prompt(session));
        Assert.Contains((uninstall ? "/" : "$") + session.Name,store.Prompt(session));
        Assert.Contains("Merge project instructions",AssessmentStore.ReadPreparedSkill(session));
        Assert.Equal(session.Id,store.PrepareMerge(restarted,pair,client).Id);
        var merged = pair.Active + "\nRun the migration checks.\n";
        Write(path,"AGENTS.md",merged);
        Assert.Throws<InvalidDataException>(() => store.MarkReviewed(restarted,pair));
        var updated = GuidanceDocuments.Open(restarted,info);
        store.MarkReviewed(restarted,updated);
        Assert.Null(store.Resume(path));
        Assert.Null(restarted.Inspect(path).PendingGuidance);
        Assert.False(Directory.Exists(Resolve(path,session.SkillDirectory)));
        var restore = uninstall ? restarted.Uninstall(path) : restarted.Undo(path);
        Assert.True(restore.CanApply,restore.Issue);
        Assert.Equal("AGENTS.bak.3",restore.BackupPath);
        restarted.Apply(restore,TestContext.Current.CancellationToken);
        Assert.Equal(merged,File.ReadAllText(Resolve(path,"AGENTS.bak.3")));
        File.Delete(Resolve(path,"AGENTS.bak.3"));
        Assert.Equal(before,Snapshot(path));
        Assert.Null(restarted.Inspect(path).Issue);
    }

    [Fact]
    public void GuidanceBackupDeclinesStalePreviewAndEditedBackup()
    {
        var path = Project();
        Write(path,"AGENTS.md","Project rules");
        Preview Replace() => manager.PlanSkills(path,["code-review"],[CodingTools.Codex],true);
        var first = Replace();
        Write(path,"AGENTS.bak","Another user's file");
        var prior = Snapshot(path);
        Assert.Throws<InvalidDataException>(() => manager.Apply(first,TestContext.Current.CancellationToken));
        Assert.Equal(prior,Snapshot(path));
        manager.Apply(Replace(),TestContext.Current.CancellationToken);
        Assert.Throws<InvalidDataException>(() => Replace());
        Write(path,"AGENTS.bak.1","Edited copy");
        Assert.True(manager.Undo(path).Blocked);
        Assert.True(manager.Uninstall(path).Blocked);
        Assert.Throws<InvalidDataException>(() => GuidanceDocuments.Open(manager,manager.Inspect(path)));
        Write(path,"AGENTS.bak.1","Project rules");
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(prior,Snapshot(path));
    }

    [Fact]
    public void GuidanceBackupSurvivesSkillChangesAndToolMove()
    {
        var path = Project();
        Write(path,"AGENTS.md","Project requirements");
        Write(path,"AGENTS.override.md","Override");
        Preview Replace() => manager.PlanSkills(path,["code-review"],[CodingTools.Codex],true);
        Assert.Throws<InvalidDataException>(() => Replace());
        File.Delete(Resolve(path,"AGENTS.override.md"));
        var before = Snapshot(path);
        manager.Apply(Replace(),TestContext.Current.CancellationToken);
        var pending = manager.Inspect(path).PendingGuidance;
        Assert.NotNull(pending);
        manager.Apply(manager.PlanSkills(path,["code-review","plan-runner"],[CodingTools.Codex]),TestContext.Current.CancellationToken);
        manager.Apply(manager.ChangeTools(path,[CodingTools.ClaudeCode]),TestContext.Current.CancellationToken);
        Assert.Equal(pending,manager.Inspect(path).PendingGuidance);
        var removal = manager.Uninstall(path);
        Assert.True(removal.CanApply,removal.Issue);
        manager.Apply(removal,TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
        Assert.Null(manager.Inspect(path).PendingGuidance);
    }

    [Fact]
    public void GuidanceBackupRecoveryReturnsBothDocumentsAfterInterruptedRemoval()
    {
        var path = Project();
        Write(path,"AGENTS.md","Use .agents/skills/code-review/SKILL.md");
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex],true);
        manager.Apply(plan,TestContext.Current.CancellationToken);
        File.AppendAllText(Resolve(path,"AGENTS.md"),"\nKeep this merged rule.\n");
        var before = Snapshot(path);
        var removal = manager.Uninstall(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(removal,(phase,index) =>
        {
            if (phase == "published" && removal.Changes[index].Path == "AGENTS.md") throw new InterruptedWrite();
        },TestContext.Current.CancellationToken));
        var recovery = manager.Undo(path,true);
        Assert.True(recovery.CanApply,recovery.Issue);
        manager.Apply(recovery,TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
        Assert.NotNull(manager.Inspect(path).PendingGuidance);
        Write(path,"AGENTS.md","Praxis section removed");
        Assert.True(manager.Undo(path).Blocked);
        Assert.True(manager.Uninstall(path).Blocked);
    }

    [Fact]
    public void GuidanceBackupCanRecoverInterruptedReplacement()
    {
        var path = Project();
        Write(path,"AGENTS.md","## Praxis engineering workflows\nAn older section.");
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var before = Snapshot(path);
        Assert.Throws<InvalidDataException>(() => manager.PlanSkills(path,["code-review"],[CodingTools.Codex]));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex],true);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan,(phase,index) =>
        {
            if (phase == "published" && plan.Changes[index].Path == "AGENTS.md") throw new InterruptedWrite();
        },TestContext.Current.CancellationToken));
        manager.Apply(manager.Undo(path,true),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }
}
