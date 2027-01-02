using Praxis.Desktop;
using Praxis.Engine;
using System.IO;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises user approval, local backups and history across both actual skill layouts.
public sealed partial class InstallerTests
{
    private static Manager ArchivedRelease(string version) =>
        new(Bundle.Open(Path.Combine(Repository.Root,"kits",version,"manifest.json")));

    private static void EditInstalled(string root,string file) =>
        File.AppendAllText(Resolve(root,file),"\nFollow our local review checklist.\n");

    private static ReviewItem ReviewEdit(Manager owner,ProjectRow row,Operation operation,string skill)
    {
        var item = ReviewItem.Prepare(owner,row,operation);
        Assert.True(item.Ready,item.Detail);
        Assert.True(item.BackUpLocalEdits && item.CanBackUp);
        Assert.Equal(skill,Assert.Single(item.EditedFiles).Name);
        Assert.Equal(Read(row.Root,skill),item.Preview!.InspectConflict(skill).Local);
        return item;
    }

    private static async Task ApplyEdit(Manager owner,ReviewItem item)
    {
        var result = Assert.Single(await MainWindow.ApplyReviewedAsync(owner,[item],_ => false));
        Assert.True(result.Succeeded,result.Detail);
    }

    [Theory]
    [InlineData(CodingTools.Codex,Runner,true,false)]
    [InlineData(CodingTools.ClaudeCode,ClaudeRunner,true,false)]
    [InlineData(CodingTools.Codex,Runner,false,false)]
    [InlineData(CodingTools.Codex,Runner,true,true)]
    public async Task LocalEditRollbackRestoresTheFileFromBeforeUpgrade(string client,string skill,bool backUp,bool legacy)
    {
        var root = Project();
        var token = TestContext.Current.CancellationToken;
        var old = ArchivedRelease("1.7.8");
        old.Apply(old.PlanSkills(root,old.Kit.Skills,[client]),token);
        var originalReceipt = Read(root,LockPath);
        EditInstalled(root,skill);
        var edited = Read(root,skill);

        var upgrade = ReviewEdit(manager,new ProjectRow(manager,root),Operation.Update,skill);
        upgrade.BackUpLocalEdits = backUp;
        await ApplyEdit(manager,upgrade);
        Assert.False(Read(root,skill)!.SequenceEqual(edited!));
        if (backUp)
        {
            var backup = Assert.IsType<string>(manager.Inspect(root).BackupFolder);
            Assert.Equal(edited,Read(Assert.Single(Directory.GetDirectories(backup)),skill));
        }
        else Assert.Null(manager.Inspect(root).BackupFolder);
        if (legacy)
        {
            var path = JournalPath(root);
            var record = JournalAt(path);
            Assert.Contains(record.Images,image => image.Path == skill && image.PinnedBefore != null);
            SaveJournal(path,record with { SchemaVersion = 4,
                Images = record.Images.Select(image => image with { LocalBefore = false }).ToArray() });
        }

        var reopened = new Manager(manager.Kit);
        var rollback = ReviewItem.Prepare(reopened,new ProjectRow(reopened,root),Operation.Rollback);
        Assert.True(rollback.Ready,rollback.Detail);
        Assert.Contains("recorded local state",rollback.Detail);
        Assert.Contains(skill,rollback.Detail);
        await ApplyEdit(reopened,rollback);
        Assert.Equal(edited,Read(root,skill));
        Assert.Equal(originalReceipt,Read(root,LockPath));
        var result = reopened.Inspect(root);
        Assert.Equal("1.7.8",result.Version);
        Assert.Contains(skill,result.LocalEdits);
        Assert.Null(result.HistoryWarning);
    }

    [Theory]
    [InlineData(CodingTools.Codex,Runner)]
    [InlineData(CodingTools.ClaudeCode,ClaudeRunner)]
    public async Task LocalEditRollbackSkipsRepairsButKeepsSelectionChanges(string client,string skill)
    {
        var root = Project();
        var token = TestContext.Current.CancellationToken;
        var old = ArchivedRelease("1.7.8");
        old.Apply(old.PlanSkills(root,old.Kit.Skills,[client]),token);
        var original = Read(root,skill);
        manager.Apply(manager.PlanSkills(root,manager.Kit.Skills,[client]),token);
        var supplied = Read(root,skill);
        EditInstalled(root,skill);
        var edited = Read(root,skill);
        var row = new ProjectRow(manager,root);
        Assert.True(row.CanEdit && row.CanChooseTools);
        Assert.Equal("Current · Local edits",row.Status);
        Assert.True(ReviewEdit(manager,row,Operation.Rollback,skill).Ready);
        await ApplyEdit(manager,ReviewEdit(manager,row,Operation.Update,skill));
        Assert.Equal(supplied,Read(root,skill));
        Assert.Equal("1.7.8",manager.Inspect(root).UndoVersion);
        var copies = Assert.IsType<string>(manager.Inspect(root).BackupFolder);
        Assert.Equal(edited,Read(Assert.Single(Directory.GetDirectories(copies)),skill));

        EditInstalled(root,skill);
        var selection = new ProjectRow(manager,root);
        selection.SetSkills(selection.Skills.Where(name => name != "code-review"));
        var change = ReviewItem.Prepare(manager,selection,Operation.Update);
        Assert.False(change.HasLocalEdits);
        await ApplyEdit(manager,change);
        Assert.Equal(edited,Read(root,skill));
        Assert.DoesNotContain("code-review",manager.Inspect(root).InstalledSkills);
        manager.Apply(manager.PreviewRollback(root),token);
        Assert.Contains("code-review",manager.Inspect(root).InstalledSkills);
        Assert.Equal(edited,Read(root,skill));
        await ApplyEdit(manager,ReviewEdit(manager,new ProjectRow(manager,root),Operation.Rollback,skill));
        Assert.Equal("1.7.8",old.Inspect(root).Version);
        Assert.Equal(original,Read(root,skill));
        Assert.Equal(2,Directory.GetDirectories(copies).Length);
    }

    [Theory]
    [InlineData(CodingTools.Codex,Runner,"complete")]
    [InlineData(CodingTools.ClaudeCode,ClaudeRunner,"complete")]
    [InlineData(CodingTools.Codex,Runner,"missing")]
    [InlineData(CodingTools.ClaudeCode,ClaudeRunner,"missing")]
    [InlineData(CodingTools.Codex,Runner,"damaged")]
    [InlineData(CodingTools.ClaudeCode,ClaudeRunner,"damaged")]
    public async Task LocalEditOperationsDoNotRequireHistory(string client,string skill,string history)
    {
        var root = Project();
        var token = TestContext.Current.CancellationToken;
        var old = ArchivedRelease("1.7.8");
        old.Apply(old.PlanSkills(root,old.Kit.Skills,[client]),token);
        var clean = Read(root,skill);
        void ChangeHistory()
        {
            if (history == "missing") File.Delete(JournalPath(root));
            if (history == "damaged") File.WriteAllText(JournalPath(root),"{incomplete");
        }
        EditInstalled(root,skill);
        var edited = Read(root,skill);
        ChangeHistory();
        var row = new ProjectRow(manager,root);
        Assert.Equal("Update available · Local edits",row.Status);
        Assert.True(row.IsUpdate && row.CanEdit && row.CanChooseTools);
        var update = ReviewEdit(manager,row,Operation.Update,skill);
        Assert.Equal(history != "complete",update.Preview!.HistoryWarning != null);
        var refreshed = manager.Refresh(update.Preview);
        Assert.True(refreshed.CanApply);
        Assert.True(refreshed.BackupLocalEdits);
        Assert.True(refreshed.WithAssessment(AdoptionEvidence.Capture(refreshed)).CanApply);
        await ApplyEdit(manager,update);
        Assert.Equal(manager.Kit.Version,manager.Inspect(root).Version);
        EditInstalled(root,skill);
        File.AppendAllText(Resolve(root,skill),"A second edit.\n");
        var back = ReviewEdit(manager,new ProjectRow(manager,root),Operation.Rollback,skill);
        Assert.Contains("recorded local state",back.Detail);
        Assert.Contains(skill,back.Detail);
        await ApplyEdit(manager,back);
        Assert.Equal(edited,Read(root,skill));
        await ApplyEdit(manager,ReviewEdit(manager,new ProjectRow(manager,root),Operation.Update,skill));

        EditInstalled(root,skill);
        ChangeHistory();
        var older = new ProjectRow(old,root);
        if (history != "complete")
            Assert.Equal(Operation.Downgrade,ReviewEdit(old,older,Operation.Rollback,skill).Preview!.Operation);
        await ApplyEdit(old,ReviewEdit(old,older,Operation.Downgrade,skill));
        Assert.Equal(clean,Read(root,skill));
        EditInstalled(root,skill);
        ChangeHistory();
        if (history == "missing")
        {
            // The new record can prove what was edited but have no clean baseline.
            var otherSkill = new ProjectRow(old,root);
            otherSkill.SetSkills(otherSkill.Skills.Where(name => name != "code-review"));
            await ApplyEdit(old,ReviewItem.Prepare(old,otherSkill,Operation.Update));
            Assert.Equal(edited,Read(root,skill));
        }
        var beforeDeselection = Read(root,skill);
        var skills = new ProjectRow(old,root);
        skills.SetSkills(skills.Skills.Where(name => name != "plan-runner"));
        await ApplyEdit(old,ReviewEdit(old,skills,Operation.Update,skill));
        Assert.Null(Read(root,skill));
        old.Apply(old.PreviewRollback(root),token);
        Assert.Equal(beforeDeselection,Read(root,skill));
        EditInstalled(root,skill);
        ChangeHistory();
        var tools = new ProjectRow(old,root);
        string destination = client == CodingTools.Codex ? CodingTools.ClaudeCode : CodingTools.Codex;
        tools.SetTools([destination]);
        await ApplyEdit(old,ReviewEdit(old,tools,Operation.Move,skill));
        Assert.Null(Read(root,skill));
        string moved = destination == CodingTools.Codex ? Runner : ClaudeRunner;
        EditInstalled(root,moved);
        ChangeHistory();
        var remove = ReviewEdit(old,new ProjectRow(old,root),Operation.Uninstall,moved);
        var finalBytes = Read(root,moved);
        await ApplyEdit(old,remove);
        Assert.Null(Read(root,moved));
        Assert.Null(old.Inspect(root).Version);
        var copies = Directory.GetDirectories(Assert.IsType<string>(old.Inspect(root).BackupFolder));
        Assert.Contains(copies,folder => Read(folder,moved)?.SequenceEqual(finalBytes!) == true);
    }

    [Theory]
    [InlineData(true,false)]
    [InlineData(false,false)]
    [InlineData(true,true)]
    public async Task LocalEditBackupFailureAsksOnceAndRechecksOnlyTheFailedProject(bool proceed,bool concurrent)
    {
        var root = Project();
        var other = Project("Other project");
        var items = new[] { root,other }.Select(folder =>
        {
            manager.Apply(manager.PlanSkills(folder,manager.Kit.Skills,[CodingTools.Codex]),TestContext.Current.CancellationToken);
            EditInstalled(folder,Runner);
            return ReviewEdit(manager,new ProjectRow(manager,folder),Operation.Update,Runner);
        }).ToArray();
        var edit = Read(root,Runner);
        File.WriteAllText(Path.Combine(Manager.History(root),"Local edits"),"occupied");
        int decisions = 0;
        var outcomes = await MainWindow.ApplyReviewedAsync(manager,items,failure =>
        {
            decisions++;
            Assert.Equal(root,failure.Project);
            Assert.Equal(edit,Read(root,Runner));
            if (concurrent) EditInstalled(root,Runner);
            return proceed;
        });
        Assert.Equal(1,decisions);
        Assert.Equal(proceed && !concurrent,outcomes[0].Succeeded);
        Assert.Equal(!proceed,outcomes[0].OptionalBackupFailed);
        Assert.True(outcomes[1].Succeeded,outcomes[1].Detail);
        Assert.Single(Directory.GetDirectories(manager.Inspect(other).BackupFolder!));
        if (concurrent) Assert.Contains("stale",outcomes[0].Detail);
        else Assert.Equal(!proceed,Read(root,Runner)!.SequenceEqual(edit!));
    }

    [Fact]
    public async Task LocalEditRollbackSkipsAnExistingFormatFourRepair()
    {
        var root = Project();
        var old = ArchivedRelease("1.7.8");
        var token = TestContext.Current.CancellationToken;
        old.Apply(old.PlanSkills(root,old.Kit.Skills,[CodingTools.Codex]),token);
        manager.Apply(manager.PlanSkills(root,manager.Kit.Skills,[CodingTools.Codex]),token);
        EditInstalled(root,Runner);
        await ApplyEdit(manager,ReviewEdit(manager,new ProjectRow(manager,root),Operation.Update,Runner));
        var repair = JournalAt(JournalPath(root));
        Assert.Equal(6,repair.SchemaVersion);
        Assert.Contains(repair.Images,image => image.Path == Runner && image.PinnedBefore != null);
        // Format 4 captured the edit and supplied baseline without the new local flags.
        SaveJournal(JournalPath(root),repair with { SchemaVersion = 4,
            Images = repair.Images.Select(image => image with { LocalBefore = false }).ToArray() });
        var rollback = manager.PreviewRollback(root);
        Assert.Equal("1.7.8",rollback.Target);
        manager.Apply(rollback,token);
        Assert.Equal("1.7.8",manager.Inspect(root).Version);
    }

    [Fact]
    public void LocalEditIncompleteCopyIsNeverPublishedAsACompleteBackup()
    {
        var root = Project();
        manager.Apply(manager.PlanSkills(root,manager.Kit.Skills,[CodingTools.Codex]),TestContext.Current.CancellationToken);
        EditInstalled(root,Runner);
        var preview = ReviewEdit(manager,new ProjectRow(manager,root),Operation.Uninstall,Runner).Preview!;
        var file = preview.Images.Single(image => image.Path == Runner);
        // Exercise a failed second create after the first file has already been saved.
        var duplicate = JournalAt(JournalPath(root)) with { Images = [file,file] };
        var error = Assert.Throws<LocalCopyException>(() => LocalCopies.Save(preview,duplicate));
        var incomplete = Assert.Single(Directory.GetDirectories(manager.Inspect(root).BackupFolder!));
        Assert.StartsWith("Incomplete ",Path.GetFileName(incomplete));
        Assert.Contains(incomplete,error.Message);
        Assert.Equal(Read(root,Runner),Read(incomplete,Runner));
        Assert.False(manager.Inspect(root).Recovery);
    }

    [Fact]
    public async Task LocalEditUninstallRestoresGuidanceAndSavesBothClientsTogether()
    {
        var root = Project();
        Write(root,"AGENTS.md","Original instructions.");
        manager.Apply(manager.PlanSkills(root,manager.Kit.Skills,CodingTools.Supported,true),TestContext.Current.CancellationToken);
        EditInstalled(root,Runner);
        EditInstalled(root,ClaudeRunner);
        var before = Read(root,Runner);
        var claude = Read(root,ClaudeRunner);
        var remove = ReviewItem.Prepare(manager,new ProjectRow(manager,root),Operation.Uninstall);
        Assert.True(remove.Ready,remove.Detail);
        Assert.Equal(2,remove.EditedFiles.Length);
        await ApplyEdit(manager,remove);
        Assert.Equal("Original instructions.",File.ReadAllText(Resolve(root,"AGENTS.md")));
        var folder = Assert.Single(Directory.GetDirectories(manager.Inspect(root).BackupFolder!));
        Assert.Equal(before,Read(folder,Runner));
        Assert.Equal(claude,Read(folder,ClaudeRunner));
        Assert.Null(manager.Inspect(root).Issue);
    }

    [Theory]
    [InlineData(Operation.Uninstall)]
    [InlineData(Operation.Rollback)]
    [InlineData(Operation.Downgrade)]
    [InlineData(Operation.Move)]
    public void LocalEditInterruptionRestoresExactBytesWithoutOptionalCopy(Operation action)
    {
        var root = Project();
        var token = TestContext.Current.CancellationToken;
        var old = ArchivedRelease("1.7.8");
        old.Apply(old.PlanSkills(root,old.Kit.Skills,[CodingTools.Codex]),token);
        manager.Apply(manager.PlanSkills(root,manager.Kit.Skills,[CodingTools.Codex]),token);
        EditInstalled(root,Runner);
        var edit = Read(root,Runner);
        var chosen = action == Operation.Downgrade ? old : manager;
        var row = new ProjectRow(chosen,root);
        if (action == Operation.Move) row.SetTools([CodingTools.ClaudeCode]);
        var plan = ReviewEdit(chosen,row,action,Runner).Preview!.ReviewLocalEdits(false);
        Assert.Throws<InterruptedWrite>(() => chosen.Execute(plan,(phase,index) =>
        {
            if (phase == "parked" && plan.Changes[index].Path == Runner) throw new InterruptedWrite();
        },token));
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(root,true),token);
        Assert.Equal(edit,Read(root,Runner));
        Assert.Null(restarted.Inspect(root).BackupFolder);
    }
}
