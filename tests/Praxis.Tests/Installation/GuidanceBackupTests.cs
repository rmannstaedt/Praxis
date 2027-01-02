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
        File.WriteAllBytes(guidance,[..LegacySkills.WithRouting(Utf8.GetBytes(prefix),Bundle.BuiltIn.Data.SchemaVersion,[..CodingTools.Supported]),..Utf8.GetBytes(suffix)]);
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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UninstallRecognisesGeneratedGuidanceWithAnEditedFileEnding(bool replace)
    {
        var path = Project();
        const string original = "# Project rules\r\nRun the project checks.\r\n";
        Write(path,"AGENTS.md",original);
        if (!replace) Write(path,AdoptionSkill,LegacyEntry("code-review"));
        manager.Apply(manager.PlanSkills(path,["code-review"],[CodingTools.Codex],replace),TestContext.Current.CancellationToken);
        var installed = Utf8.GetString(Read(path,"AGENTS.md")!);
        var trimmed = installed.TrimEnd('\r','\n');
        Assert.NotEqual(installed,trimmed);
        if (replace) trimmed = "# Recently added project rules\n" + trimmed;
        Write(path,"AGENTS.md",trimmed);

        var uninstall = manager.Uninstall(path).ReviewLocalEdits();
        Assert.True(uninstall.CanApply,uninstall.Issue);
        Assert.True(uninstall.RestoresOriginalInstallation);
        Assert.DoesNotContain(uninstall.Changes,change => change.Kind == Change.Conflict);
        manager.Apply(uninstall,TestContext.Current.CancellationToken);
        Assert.Equal(original,Utf8.GetString(Read(path,"AGENTS.md")!));
        Assert.Null(Read(path,LockPath));
        if (replace) Assert.Equal(trimmed,Utf8.GetString(Read(path,"AGENTS.bak.1")!));
    }

    [Theory]
    [InlineData(true,false)]
    [InlineData(false,false)]
    [InlineData(false,true)]
    public void RollbackRestoresGeneratedParagraphAndKeepsCurrentEnding(bool upgrade,bool addLineBreak)
    {
        var path = Project();
        Write(path,"AGENTS.md","Project rules");
        var before = upgrade ? new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.7","manifest.json"))) : manager;
        var after = upgrade && manager.Kit.Data.SchemaVersion != KitInventory.Topics ? new Manager(SyntheticTopics()) : manager;
        var token = TestContext.Current.CancellationToken;
        before.Apply(before.PlanSkills(path,["code-review"],[CodingTools.Codex],replaceGuidance:true),token);
        var initial = Utf8.GetString(Read(path,"AGENTS.md")!);
        if (addLineBreak) Write(path,"AGENTS.md",initial.TrimEnd('\r','\n'));
        var transition = upgrade ? after.Plan(path) : after.ChangeTools(path,[CodingTools.ClaudeCode]);
        Assert.True(transition.CanApply,transition.Issue);
        after.Apply(transition,token);
        var updated = Utf8.GetString(Read(path,"AGENTS.md")!);
        var ending = addLineBreak ? "\n" : "";
        Write(path,"AGENTS.md",updated.TrimEnd('\r','\n')+ending);

        var rollback = after.Undo(path);
        Assert.True(rollback.CanApply,rollback.Issue);
        after.Apply(rollback,token);
        Assert.Equal(initial.TrimEnd('\r','\n')+ending,Utf8.GetString(Read(path,"AGENTS.md")!));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GuidanceBackupDeclinesStalePreviewAndKeepsEditedBackupDuringRemoval(bool uninstall)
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
        Assert.Throws<InvalidDataException>(() => GuidanceDocuments.Open(manager,manager.Inspect(path)));
        var active = Read(path,"AGENTS.md");
        var removal = uninstall ? manager.Uninstall(path) : manager.Undo(path);
        Assert.True(removal.CanApply,removal.Issue);
        Assert.True(removal.PreservesGuidance);
        manager.Apply(removal,TestContext.Current.CancellationToken);
        Assert.Null(manager.Inspect(path).Version);
        Assert.Equal(active,Read(path,"AGENTS.md"));
        Assert.Equal("Edited copy",Utf8.GetString(Read(path,"AGENTS.bak.1")!));
        Assert.Equal("Another user's file",Utf8.GetString(Read(path,"AGENTS.bak")!));
    }

    [Fact]
    public void EditedReplacementCanUpgradeMoveRollBackAndUninstallWithoutSavedReview()
    {
        var path = Project();
        var token = TestContext.Current.CancellationToken;
        Write(path,"AGENTS.md","Original rules.");
        manager.Apply(manager.PlanSkills(path,["code-review"],[CodingTools.Codex],true),token);
        var next = new Manager(Bundle.Open(NextKit()));
        var stale = next.Plan(path);
        var active = Utf8.GetString(Read(path,"AGENTS.md")!).Replace("For engineering workflows","For my workflows");
        Write(path,"AGENTS.md",active + "\nManual reconciliation.\n");
        var edited = Read(path,"AGENTS.md");
        Assert.NotNull(next.Inspect(path).PendingGuidance);
        Assert.Null(next.Inspect(path).Conflict);
        Assert.Throws<InvalidDataException>(() => next.Apply(stale,token));
        var upgrade = next.Plan(path);
        Assert.True(upgrade.CanApply,upgrade.Issue);
        Assert.True(upgrade.PreservesGuidance);
        var prior = Snapshot(path);
        Assert.Throws<InterruptedWrite>(() => next.Execute(upgrade,(phase,index) =>
        {
            if (phase == "published" && upgrade.Changes[index].Path == LockPath) throw new InterruptedWrite();
        },token));
        var recovery = new Manager(next.Kit).Undo(path,true);
        Assert.True(recovery.PreservesGuidance);
        next.Apply(recovery,token);
        Assert.Equal(prior,Snapshot(path));

        next.Apply(next.Plan(path),token);
        next.Apply(next.ChangeTools(path,[CodingTools.ClaudeCode]),token);
        Assert.Equal([CodingTools.ClaudeCode],next.Inspect(path).InstalledTools);
        next.Apply(next.Undo(path),token);
        Assert.Equal([CodingTools.Codex],next.Inspect(path).InstalledTools);
        next.Apply(next.Undo(path),token);
        Assert.Equal(manager.Kit.Version,manager.Inspect(path).Version);
        manager.Apply(manager.Uninstall(path),token);
        Assert.Null(manager.Inspect(path).Version);
        Assert.Equal(edited,Read(path,"AGENTS.md"));
        Assert.Equal("Original rules.",Utf8.GetString(Read(path,"AGENTS.bak")!));
    }

    [Fact]
    public void GuidanceAdvisoryAllowsImmediateRecoveryAfterAWriteFailure()
    {
        var path = Project();
        var token = TestContext.Current.CancellationToken;
        Write(path,"AGENTS.md","Original rules.");
        manager.Apply(manager.PlanSkills(path,["code-review","ui-review"],[CodingTools.Codex],true),token);
        File.AppendAllText(Resolve(path,"AGENTS.md"),"\n[UI Review](.agents/skills/ui-review/SKILL.md)\n");
        var removal = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        Assert.True(removal.CanApply,removal.Issue);
        Assert.Contains(removal.RouteWarnings,message => message.Contains("will keep the file as it is"));
        var before = Snapshot(path);
        var failure = Assert.Throws<IOException>(() => manager.Execute(removal,(phase,index) =>
        {
            if (phase == "parked" && removal.Changes[index].Path == ".agents/skills/ui-review/SKILL.md")
                throw new IOException("Fixture write failure.");
        },token));
        Assert.Equal("Fixture write failure.",failure.Message);
        Assert.False(manager.Inspect(path).Recovery);
        Assert.Equal(before,Snapshot(path));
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
        Assert.True(manager.Undo(path).CanApply);
        Assert.True(manager.Uninstall(path).CanApply);
        Assert.True(manager.Uninstall(path).PreservesGuidance);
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
