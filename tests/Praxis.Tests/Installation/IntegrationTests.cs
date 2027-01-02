using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises client integration and migration paths to protect local guidance.
public sealed partial class InstallerTests
{
    const string ClaudeRunner = ".claude/skills/plan-runner/SKILL.md";
    const string ClaudeRule = ".claude/rules/praxis.md";

    string MixedTools(string name = "Both tools")
    {
        var path = MixedAdoption(name);
        Write(path,"CLAUDE.md","Preserve local standards.\r\n");
        Write(path,".claude/skills/creative/SKILL.md",LegacyEntry("creative"));
        Write(path,".claude/commands/translation.md","Personal command");
        Write(path,".claude/settings.json","{}");
        Write(path,".agents/project-profile.md","Local profile");
        return path;
    }

    [Fact]
    public void MoveIntegrationKeepsTheProjectAndReturnsToOriginalRoutes()
    {
        var path = MixedTools();
        Write(path,ProfilePath,ProfileText);
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var codex = Snapshot(path);
        var pin = InstalledPin(path);
        var move = manager.Move(path,"claude-code");
        Assert.Equal(codex,Snapshot(path));
        Assert.Equal(Operation.Move,move.Operation);
        Assert.Equal("codex",move.SourceIntegration);
        Assert.Equal("claude-code",move.TargetIntegration);
        manager.Apply(move, TestContext.Current.CancellationToken);
        var claude = Snapshot(path);
        var now = InstalledPin(path);
        Assert.Equal(pin.ProjectId,now.ProjectId);
        Assert.Equal(pin.AdoptionId,now.AdoptionId);
        Assert.Equal(pin.ManifestId,now.ManifestId);
        Assert.Equal(pin.Modules,now.Modules);
        Assert.Equal("claude-code",manager.Inspect(path).Integration);
        Assert.Null(manager.Inspect(path).Conflict);
        Assert.False(manager.Plan(path).CanApply);
        Assert.Null(Read(path,Runner));
        Assert.NotNull(Read(path,ClaudeRunner));
        Assert.NotNull(Read(path,ClaudeRule));
        Assert.Contains(".claude/skills/",Utf8.GetString(Read(path,"AGENTS.md")!));
        Assert.Equal("Preserve local standards.\r\n",Utf8.GetString(Read(path,"CLAUDE.md")!));
        Assert.Equal("Local requirements.",Utf8.GetString(Read(path,Companion)!));
        Assert.Equal("Independent control.",Utf8.GetString(Read(path,"docs/Verify.md")!));
        manager.Apply(manager.Move(path,"codex"), TestContext.Current.CancellationToken);
        Assert.Equal(codex,Snapshot(path));
        var fresh = new Manager(Bundle.BuiltIn);
        fresh.Apply(fresh.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(claude,Snapshot(path));
        fresh.Apply(fresh.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(codex,Snapshot(path));
        fresh.Apply(fresh.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveIntegrationDowngradeToBAndUninstallReinstatesEveryOriginal(bool legacy)
    {
        var path = legacy ? MixedTools() : Project();
        if (!legacy) Write(path,"AGENTS.md","Keep this.");
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path,["wpf"]), TestContext.Current.CancellationToken);
        var newest = new Manager(Bundle.Open(NextKit(version:LaterRelease)));
        newest.Apply(newest.Plan(path), TestContext.Current.CancellationToken);
        var middle = new Manager(Bundle.Open(NextKit()));
        middle.Apply(middle.Downgrade(path), TestContext.Current.CancellationToken);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"claude-code"));
        var move = middle.Move(path,"claude-code");
        middle.Apply(move, TestContext.Current.CancellationToken);
        Assert.Equal(NextRelease,manager.Inspect(path).Version);
        Assert.Equal("claude-code",manager.Inspect(path).Integration);
        Assert.Contains("Updated plan-runner",Utf8.GetString(Read(path,ClaudeRunner)!));
        var fresh = new Manager(Bundle.BuiltIn);
        fresh.Apply(fresh.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }

    [Fact]
    public void MoveIntegrationVersionChangesPreserveBindingAndLocalEdits()
    {
        var path = MixedTools();
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path,["wpf"]), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var baseline = Snapshot(path);
        var newer = new Manager(Bundle.Open(NextKit()));
        newer.Apply(newer.Plan(path), TestContext.Current.CancellationToken);
        Assert.Equal("claude-code",newer.Inspect(path).Integration);
        Assert.Null(Read(path,Runner));
        Assert.Contains("Updated plan-runner",Utf8.GetString(Read(path,ClaudeRunner)!));
        manager.Apply(manager.Downgrade(path), TestContext.Current.CancellationToken);
        Assert.Equal(baseline,Snapshot(path));
        manager.Apply(manager.Plan(path,["services"]), TestContext.Current.CancellationToken);
        Assert.Null(Read(path,".claude/skills/ui-review/SKILL.md"));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(baseline,Snapshot(path));
        File.AppendAllText(Path.Combine(path,"AGENTS.md"),"Later change.");
        File.AppendAllText(Path.Combine(path,"CLAUDE.md"),"Later rule.");
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.NotNull(Read(path,Runner));
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal("Keep verification controls.\r\nLater change.",Utf8.GetString(Read(path,"AGENTS.md")!));
        Assert.Equal("Preserve local standards.\r\nLater rule.",Utf8.GetString(Read(path,"CLAUDE.md")!));
        Assert.Equal(original.Length,Snapshot(path).Length);
    }

    [Theory]
    [InlineData(ClaudeRule)]
    [InlineData(ClaudeRunner)]
    public void MoveIntegrationRefusesOccupiedDestination(string entry)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Write(path,entry,"User-owned");
        var before = Snapshot(lab);
        var move = manager.Move(path,"claude-code");
        Assert.True(move.Blocked);
        Assert.Contains(move.Changes,x => x.Path == entry && x.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(move, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData(".claude/commands/plan-runner.md")]
    [InlineData(".claude/skills/another/SKILL.md")]
    [InlineData(".claude/skills/plan-runner/references/project-guidance.md")]
    [InlineData("AGENTS.md")]
    [InlineData("CLAUDE.md")]
    public void MoveIntegrationRefusesAmbiguousRouting(string conflicting)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Write(path,conflicting,conflicting=="CLAUDE.md" ? "Use @.agents/skills/plan-runner/SKILL.md" : LegacyEntry("plan-runner"));
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"claude-code"));
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData(".codex/skills/another/SKILL.md")]
    [InlineData(".agents/skills/another/SKILL.md")]
    [InlineData("AGENTS.override.md")]
    public void MoveIntegrationCanRetireAnExistingConflictAndRecoverExactOriginal(string conflicting)
    {
        var path = MixedTools();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(path),cancellation);
        var content = LegacyEntry("plan-runner");
        Write(path,conflicting,content);
        var before = Snapshot(path);
        var move = manager.Move(path,"claude-code");
        Assert.True(move.CanApply);
        InterruptAtLock(move);
        Write(path,conflicting,content + "\nChanged after approval.");
        Assert.False(manager.Undo(path,true).CanApply);
        Write(path,conflicting,content);
        manager.Apply(manager.Undo(path,true),cancellation);
        Assert.Equal(before,Snapshot(path));
        manager.Apply(manager.Move(path,"claude-code"),cancellation);
        Assert.Equal(content,File.ReadAllText(Resolve(path,conflicting)));
    }

    [Fact]
    public void MoveIntegrationRechecksControlsAndCanPlanWithoutHistory()
    {
        var path = MixedTools();
        Write(path,ProfilePath,ProfileText);
        var other = MixedTools("Another");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(other), TestContext.Current.CancellationToken);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"unsupported"));
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex"));
        var first = manager.Move(path,"claude-code");
        Assert.Throws<InvalidDataException>(() => manager.ApplyBatch([first,manager.Move(other,"claude-code")]));
        foreach (var file in new[] {"CLAUDE.md","AGENTS.md",Companion,"docs/Verify.md",".agents/project-profile.md"})
        {
            var bytes = Read(path,file)!;
            File.AppendAllText(Path.Combine(path,file),"Edited.");
            var before = Snapshot(lab);
            Assert.Throws<InvalidDataException>(() => manager.Apply(first, TestContext.Current.CancellationToken));
            Assert.Equal(before,Snapshot(lab));
            File.WriteAllBytes(Path.Combine(path,file),bytes);
        }
        Directory.Move(Manager.History(path),Path.Combine(lab,"Held"));
        var afterHistoryRemoved = Snapshot(lab);
        var fromReceipt = manager.Move(path,"claude-code");
        Assert.True(fromReceipt.CanApply,fromReceipt.Issue);
        Assert.Equal(first.Changes,fromReceipt.Changes);
        Assert.Equal(afterHistoryRemoved,Snapshot(lab));
    }

    [Fact]
    public void MoveIntegrationChecksDestinationBeforeRetiringSourceAndPreservesConcurrentEdit()
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var move = manager.Move(path,"claude-code");
        bool observed = false;
        Assert.Throws<IOException>(() => manager.Execute(move, (phase,index) =>
        {
            if (phase != "published" || move.Changes[index].Path != ClaudeRunner) return;
            Assert.NotNull(Read(path,Runner));
            observed = true;
            Write(path,ClaudeRunner,"External edit");
        }, TestContext.Current.CancellationToken));
        Assert.True(observed);
        Assert.NotNull(Read(path,Runner));
        Assert.Equal("External edit",Utf8.GetString(Read(path,ClaudeRunner)!));
        Assert.True(manager.Inspect(path).Recovery);
        Assert.True(manager.Undo(path,true).Blocked);
        File.WriteAllBytes(Path.Combine(path,ClaudeRunner),move.Images.Single(i=>i.Path == ClaudeRunner).After!);
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void MoveIntegrationRechecksCompetingCommandsOnRollback()
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var rollback = manager.Undo(path);
        Write(path,".codex/skills/renamed/SKILL.md",LegacyEntry("plan-runner"));
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Apply(rollback, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex"));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void MoveIntegrationReturnedCheckoutHasNoGhostClaudeSkillMarker()
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        Assert.Equal("Claude Code",new ProjectRow(manager,path).Detected);
        manager.Apply(manager.Move(path,"codex"), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
        Assert.Equal("Codex",new ProjectRow(manager,path).Detected);
        Assert.Null(Read(path,"AGENTS.md"));
        Assert.Null(Read(path,"CLAUDE.md"));
    }

    [Fact]
    public void MoveIntegrationRollbackRejectsAnEditedOwnedSection()
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        Write(path,"AGENTS.md",Utf8.GetString(Read(path,"AGENTS.md")!).Replace("\r\n","\n"));
        Assert.True(manager.Undo(path).Blocked);
        Assert.True(manager.Uninstall(path).Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex"));
        Assert.Null(manager.Inspect(path).UndoVersion);
    }

    [Fact]
    public void MoveIntegrationRefusesMislabeledSkillInOtherwiseConsistentKit()
    {
        var manifest = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(manifest));
        var entry = data.Files.Single(e => e.Path == Runner);
        var skill = Path.Combine(Path.GetDirectoryName(manifest)!,entry.Source);
        File.WriteAllText(skill,LegacyEntry("creative").Replace("\r\n","\n"));
        data.Files[Array.IndexOf(data.Files,entry)] = entry with { Sha256 = Hash(File.ReadAllBytes(skill)) };
        File.WriteAllBytes(manifest,Encode(data));
        Assert.Contains("declared skill name",Assert.Throws<InvalidDataException>(() => Bundle.Open(manifest)).Message);
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void MoveIntegrationRoutingUsesTheProjectLineEndingAcrossBuilds(string newline)
    {
        var original = Utf8.GetBytes("Local" + newline);
        foreach (var id in new[] {"codex","claude-code"})
        {
            var routing = Utf8.GetString(LegacySkills.WithRouting(original,Bundle.BuiltIn.Data.SchemaVersion,id));
            Assert.Equal(routing.ReplaceLineEndings(newline),routing);
        }
        Assert.DoesNotContain((byte)'\r',AdapterLayout.RuleBytes);
    }

    [Theory]
    [InlineData(false,".codex/skills/another/SKILL.md")]
    [InlineData(false,"AGENTS.override.md")]
    [InlineData(true,".claude/commands/plan-runner.md")]
    [InlineData(true,"docs/Verify.md")]
    public void MoveIntegrationRecoveryRechecksControlsAndRetries(bool reverse,string change)
    {
        var path = MixedTools();
        Write(path,ProfilePath,ProfileText);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (reverse) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var move = manager.Move(path,reverse ? "codex" : "claude-code");
        Assert.Throws<InterruptedWrite>(() => manager.Execute(move, (phase,index) =>
        {
            if (phase == "published" && move.Changes[index].Kind == Change.Retire) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var fresh = new Manager(Bundle.BuiltIn);
        var stale = fresh.Undo(path,true);
        var original = Read(path,change);
        Write(path,change,LegacyEntry("plan-runner"));
        var rejected = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(stale, TestContext.Current.CancellationToken));
        Assert.Equal(rejected,Snapshot(lab));
        Assert.True(fresh.Inspect(path).Recovery);
        if (original == null)
        {
            Assert.True(fresh.Undo(path,true).Blocked);
            File.Delete(Path.Combine(path,change));
        }
        else File.WriteAllBytes(Path.Combine(path,change),original);
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(false,false)]
    [InlineData(true,false)]
    [InlineData(true,true)]
    public void MoveIntegrationCannotPublishAfterALateEdit(bool reverse,bool rollback)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (reverse) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var move = rollback ? manager.Undo(path) : manager.Move(path,reverse ? "codex" : "claude-code");
        var affected = rollback ? ClaudeRunner : reverse ? Runner : ClaudeRunner;
        var error = Record.Exception(() => manager.Execute(move, (phase,index) =>
        {
            if (move.Changes[index].Path != LockPath) return;
            if (phase == "parked") Write(path,affected,"Late edit");
            if (phase == "published") throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Assert.IsType<IOException>(error);
        Assert.Null(Read(path,LockPath));
        Assert.True(manager.Inspect(path).Recovery);
        Assert.Equal("Late edit",Utf8.GetString(Read(path,affected)!));
    }

    [Fact]
    public void MoveIntegrationNestedRootHonoursAncestorDiscoveryAndStopsAtGit()
    {
        var root = Project();
        var child = Directory.CreateDirectory(Path.Combine(root,"src","nested")).FullName;
        manager.Apply(manager.Plan(child), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(child,"claude-code"), TestContext.Current.CancellationToken);
        var preview = manager.Move(child,"codex");
        Write(root,".agents/skills/renamed/SKILL.md",LegacyEntry("plan-runner"));
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Apply(preview, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Undo(child));
        Assert.Equal(before,Snapshot(lab));
        var independent = Project("Test project/independent");
        manager.Apply(manager.Plan(independent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(independent,"claude-code"), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(independent,"codex"), TestContext.Current.CancellationToken);
    }

    [Fact]
    public void MoveIntegrationRecoveryDoesNotActivateAnOverrideAddedDuringRestore()
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var move = manager.Move(path,"claude-code");
        InterruptAtLock(move);
        var recovery = manager.Undo(path,true);
        Assert.Throws<InvalidDataException>(() => manager.Execute(recovery, (phase,_) =>
        {
            if (phase == "recovery-start") Write(path,"AGENTS.override.md","Local instructions");
        }, TestContext.Current.CancellationToken));
        Assert.True(manager.Inspect(path).Recovery);
        Assert.Null(Read(path,LockPath));
        Assert.True(manager.Undo(path,true).Blocked);
        File.Delete(Path.Combine(path,"AGENTS.override.md"));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveIntegrationRoutingDriftAllowsFreshChangesAndInvalidatesAnOldPreview(bool claude)
    {
        var path = MixedTools();
        var original = Read(path,"AGENTS.md")!;
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (claude) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        File.AppendAllText(Path.Combine(path,"AGENTS.md"),"Extra local line");
        var next = new Manager(Bundle.Open(NextKit()));
        var preview = next.Plan(path);
        Assert.True(preview.CanApply);
        var other = Project("Other checkout");
        manager.Apply(manager.Plan(other), TestContext.Current.CancellationToken);
        if (claude) manager.Apply(manager.Move(other,"claude-code"), TestContext.Current.CancellationToken);
        File.WriteAllBytes(Path.Combine(path,"AGENTS.md"),original);
        var before = Snapshot(lab);
        Assert.Null(manager.Inspect(path).Conflict);
        Assert.True(new ProjectRow(next,path).IsUpdate);
        Assert.Throws<InvalidDataException>(() => next.Apply(preview, TestContext.Current.CancellationToken));
        Assert.True(next.Plan(path).PreservesGuidance);
        Assert.True(manager.Plan(path,["sqlite"]).CanApply);
        Assert.True(new ProjectRow(next,other).IsUpdate);
        Assert.Equal(before,Snapshot(lab));
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        next.Apply(next.Plan(other), TestContext.Current.CancellationToken);
        Assert.Equal(original,Read(path,"AGENTS.md"));
        Assert.Null(Read(other,"AGENTS.md"));
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void MoveIntegrationDeclinesDuplicateGeneratedRule(string newline)
    {
        var path = MixedTools();
        Write(path,".claude/rules/personal.md","# Local coding conventions");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var forward = manager.Move(path,"claude-code");
        string duplicate = ".claude/rules/old.md";
        Write(path,duplicate,Utf8.GetString(AdapterLayout.RuleBytes).ReplaceLineEndings(newline));
        Assert.Throws<InvalidDataException>(() => manager.Apply(forward, TestContext.Current.CancellationToken));
        File.Delete(Path.Combine(path,duplicate));
        manager.Apply(forward, TestContext.Current.CancellationToken);
        Write(path,duplicate,Utf8.GetString(Read(path,ClaudeRule)!).ReplaceLineEndings(newline));
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex"));
        Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MoveIntegrationChecksAutomaticRecoveryAndNestedBoundaries(bool nested)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var move = manager.Move(path,"claude-code");
        var external = nested ? Repository.Shared + "/.git" : ".codex/skills/another/SKILL.md";
        bool changed = false;
        var error = Record.Exception(() => manager.Execute(move, (phase,index) =>
        {
            if (changed || phase != "published" || move.Changes[index].Kind != Change.Retire) return;
            changed = true;
            Write(path,external,LegacyEntry("plan-runner"));
        }, TestContext.Current.CancellationToken));
        Assert.True(changed);
        if (nested)
        {
            // A Git marker alone is not a competing skill or changed managed file.
            Assert.Null(error);
            Assert.False(manager.Inspect(path).Recovery);
            Assert.Equal(LegacyEntry("plan-runner"),Utf8.GetString(Read(path,external)!));
            manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
            Assert.Equal(LegacyEntry("plan-runner"),Utf8.GetString(Read(path,external)!));
            File.Delete(Path.Combine(path,external));
            Assert.Equal(before,Snapshot(path));
            return;
        }
        Assert.IsType<IOException>(error);
        Assert.Null(Read(path,LockPath));
        Assert.True(manager.Inspect(path).Recovery);
        Assert.True(manager.Undo(path,true).Blocked);
        Assert.Equal(LegacyEntry("plan-runner"),Utf8.GetString(Read(path,external)!));
        File.Delete(Path.Combine(path,external));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveIntegrationRollbackExplainsHistoryEvenWhenAnotherKitIsSelected(bool modulesOnly)
    {
        var path = Project();
        manager.Apply(manager.Plan(path,["sqlite"]), TestContext.Current.CancellationToken);
        if (!modulesOnly)
        {
            var c = new Manager(Bundle.Open(NextKit(version:LaterRelease)));
            c.Apply(c.Plan(path), TestContext.Current.CancellationToken);
        }
        var previous = InstalledPin(path);
        var before = Snapshot(path);
        if (modulesOnly) manager.Apply(manager.Plan(path,["wpf"]), TestContext.Current.CancellationToken);
        else
        {
            var b = new Manager(Bundle.Open(NextKit()));
            b.Apply(b.Downgrade(path), TestContext.Current.CancellationToken);
        }
        var rollback = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Rollback);
        Assert.True(rollback.Ready,rollback.Detail);
        Assert.Contains("previous Codex installation of Praxis " + previous.FrameworkVersion,rollback.Detail);
        Assert.Contains("Praxis skills   Architecture Review",rollback.Detail);
        Assert.Equal(previous.Package.SkillNames(),rollback.Preview!.TargetSkills);
        Assert.Contains(rollback.Preview.Changes,change =>
            change.Path == previous.StartPath.Replace("start.md","modules/sqlite.md") && change.After != null);
        Assert.DoesNotContain("selected release",rollback.Detail);
        manager.Apply(rollback.Preview!, TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MoveIntegrationChecksImportedLayoutBeforeOfferingClaudeUpdates(bool unsupported)
    {
        var claude = Project("Claude");
        var codex = Project("Codex");
        manager.Apply(manager.Plan(claude), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(claude,"claude-code"), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(codex), TestContext.Current.CancellationToken);
        var manifest = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(manifest));
        var entry = data.Files.Single(e => e.Path == Runner);
        var skill = Path.Combine(Path.GetDirectoryName(manifest)!,entry.Source);
        var source = File.ReadAllText(skill);
        var modified = unsupported ? source.Replace("`references/project-guidance.md`","references/project-guidance.md") :
            source.Replace("../../framework/policy.md","./../../framework/policy.md");
        Assert.NotEqual(source,modified);
        File.WriteAllText(skill,modified);
        data.Files[Array.IndexOf(data.Files,entry)] = entry with { Sha256 = Hash(File.ReadAllBytes(skill)) };
        File.WriteAllBytes(manifest,Encode(data));
        var next = new Manager(Bundle.Open(manifest));
        var before = Snapshot(lab);
        Assert.True(new ProjectRow(next,codex).IsUpdate);
        Assert.Equal(!unsupported,new ProjectRow(next,claude).IsUpdate);
        Assert.Equal(before,Snapshot(lab));
        next.Apply(next.Plan(codex), TestContext.Current.CancellationToken);
        if (unsupported)
        {
            Assert.Throws<InvalidDataException>(() => next.Plan(claude));
            Assert.Throws<InvalidDataException>(() => next.Move(codex,"claude-code"));
            Assert.Equal("codex",manager.Inspect(codex).Integration);
            return;
        }
        next.Apply(next.Plan(claude), TestContext.Current.CancellationToken);
        next.Apply(next.Move(codex,"claude-code"), TestContext.Current.CancellationToken);
        foreach (var root in new[]{ claude,codex })
        {
            var runner = Utf8.GetString(Read(root,ClaudeRunner)!);
            Assert.Contains("](../../../.agents/framework/policy.md)",runner);
            Assert.DoesNotContain("./../../framework/policy.md",runner);
            Assert.Null(next.Inspect(root).Conflict);
        }
    }
    [Fact]
    public void MoveIntegrationNestedAdoptionAndUpdateRespectInheritedCodexEntries()
    {
        var root = Project();
        var child = Directory.CreateDirectory(Path.Combine(root,"src","nested")).FullName;
        const string inherited = ".codex/skills/ancestor/SKILL.md";
        var first = manager.Plan(child);
        Write(root,inherited,LegacyEntry("plan-runner"));
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Apply(first, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Plan(child));
        Assert.Equal(before,Snapshot(lab));
        File.Delete(Path.Combine(root,inherited));
        manager.Apply(manager.Plan(child), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(child,["sqlite"]), TestContext.Current.CancellationToken);
        var back = manager.Undo(child);
        Write(root,inherited,LegacyEntry("plan-runner"));
        Assert.NotNull(manager.Inspect(child).Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(back, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Plan(child,["wpf"]));
    }

    [Theory]
    [InlineData(true,false,true)]
    [InlineData(true,false,false)]
    [InlineData(true,true,false)]
    [InlineData(false,false,true)]
    [InlineData(false,false,false)]
    [InlineData(false,true,false)]
    public void MoveIntegrationManagedRecoveryRejectsLateConflict(bool claude,bool uninstall,bool guidance)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (claude) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var operation = uninstall ? manager.Uninstall(path) : manager.Plan(path,["sqlite"]);
        InterruptAtLock(operation);
        var fresh = new Manager(Bundle.BuiltIn);
        var recovery = fresh.Undo(path,true);
        Assert.True(recovery.CanApply,recovery.Issue);
        var conflict = guidance ? "AGENTS.md" : claude ? ".claude/commands/plan-runner.md" : ".codex/skills/new/SKILL.md";
        var saved = Read(path,conflict);
        Write(path,conflict,LegacyEntry("plan-runner"));
        var changed = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(recovery, TestContext.Current.CancellationToken));
        var revised = fresh.Undo(path,true);
        Assert.Equal(guidance,revised.CanApply);
        Assert.Equal(guidance,revised.PreservesGuidance);
        Assert.Equal(changed,Snapshot(lab));
        if (saved == null) File.Delete(Path.Combine(path,conflict));
        else File.WriteAllBytes(Path.Combine(path,conflict),saved);
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(".agents/framework/start.md","Use [Plan Runner](../skills/plan-runner/SKILL.md).")]
    [InlineData(Runner,"[review]: ../../framework/policy.md")]
    [InlineData(Runner,"> [Review][p]\n>\n> [p]: ../../framework/policy.md")]
    [InlineData(".agents/framework/start.md","- [p]: ../skills/plan-runner/SKILL.md")]
    public void MoveIntegrationRefusesUnmappedSharedOrReferenceStyleLinks(string file,string link)
    {
        var path = Project();
        var manifest = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(manifest));
        var entry = data.Files.Single(e => e.Path == file);
        var source = Path.Combine(Path.GetDirectoryName(manifest)!,entry.Source);
        File.AppendAllText(source,"\n"+link+"\n");
        data.Files[Array.IndexOf(data.Files,entry)] = entry with { Sha256 = Hash(File.ReadAllBytes(source)) };
        File.WriteAllBytes(manifest,Encode(data));
        var next = new Manager(Bundle.Open(manifest));
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        Assert.False(new ProjectRow(next,path).IsUpdate);
        Assert.Throws<InvalidDataException>(() => next.Plan(path));
        Assert.Equal(before,Snapshot(path));
        manager.Apply(manager.Move(path,"codex"), TestContext.Current.CancellationToken);
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        Assert.Throws<InvalidDataException>(() => next.Move(path,"claude-code"));
    }
    [Fact]
    public void MoveIntegrationDetectsCopiedClaudeRuleOutsideManagedSection()
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        File.AppendAllText(Path.Combine(path,"AGENTS.md"),Utf8.GetString(Read(path,ClaudeRule)!));
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex"));
        Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Equal(before,Snapshot(lab));
    }
    [Fact]
    public void MoveIntegrationNeverTreatsAnUnownedRoutingSectionAsItsOwn()
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        File.WriteAllBytes(Path.Combine(path,"AGENTS.md"),LegacySkills.WithRouting(null,Bundle.BuiltIn.Data.SchemaVersion));
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"claude-code"));
        Assert.NotNull(manager.Inspect(path).Conflict);
        Assert.Equal(before,Snapshot(lab));
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveIntegrationCannotOverlapManagedRootsInOneGitTree(bool childFirst)
    {
        var parent = Project();
        var child = Directory.CreateDirectory(Path.Combine(parent,"src","nested")).FullName;
        var first = childFirst ? child : parent;
        var other = childFirst ? parent : child;
        var stale = manager.Plan(other);
        manager.Apply(manager.Plan(first), TestContext.Current.CancellationToken);
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Plan(other));
        Assert.Throws<InvalidDataException>(() => manager.Apply(stale, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        manager.Apply(manager.Undo(first), TestContext.Current.CancellationToken);
        var independent = Project("Test project/independent");
        manager.Apply(manager.Plan(independent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        Assert.Null(manager.Inspect(independent).Conflict);
        manager.Apply(manager.Move(parent,"claude-code"), TestContext.Current.CancellationToken);
    }
    [Fact]
    public void MoveIntegrationIndependentNestedCodexCanCoexistWithManagedClaudeParent()
    {
        var parent = Project();
        var child = Directory.CreateDirectory(Path.Combine(parent,"src","nested")).FullName;
        manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(parent,"claude-code"), TestContext.Current.CancellationToken);
        Assert.Null(Read(parent,"AGENTS.md"));
        var before = ParentFiles();
        var fresh = manager.Plan(child);
        Assert.True(fresh.CanApply,fresh.Issue);
        manager.Apply(fresh, TestContext.Current.CancellationToken);
        Assert.Null(manager.Inspect(child).Conflict);
        Assert.Equal(before,ParentFiles());
        manager.Apply(manager.Uninstall(child), TestContext.Current.CancellationToken);
        Assert.Equal(before,ParentFiles());
        var independent = Project("Test project/separate");
        manager.Apply(manager.Plan(independent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(parent), TestContext.Current.CancellationToken);
        Assert.Null(manager.Inspect(independent).Conflict);

        string[] ParentFiles() => Snapshot(parent).Where(entry => !entry.StartsWith(
            Path.GetRelativePath(parent,child) + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    [Theory]
    [InlineData(true,false)]
    [InlineData(true,true)]
    [InlineData(false,false)]
    [InlineData(false,true)]
    public void MoveIntegrationBindsExternalAdapterDuringOrdinaryRecovery(bool claude,bool afterStart)
    {
        var path = MixedTools();
        Write(path,ProfilePath,ProfileText);
        const string adapter = "docs/Verify.md";
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (claude) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var removal = manager.Uninstall(path);
        InterruptAtLock(removal);
        var fresh = new Manager(Bundle.BuiltIn);
        var stale = fresh.Undo(path,true);
        var original = Read(path,adapter)!;
        if (!afterStart) File.Delete(Path.Combine(path,adapter));
        Assert.Throws<InvalidDataException>(() => fresh.Execute(stale, (phase,_) =>
        {
            if (afterStart && phase == "recovery-start") File.Delete(Path.Combine(path,adapter));
        }, TestContext.Current.CancellationToken));
        Assert.Null(Read(path,adapter));
        Assert.True(fresh.Inspect(path).Recovery);
        var missing = fresh.Undo(path,true);
        Assert.True(missing.CanApply,missing.Issue);
        File.WriteAllBytes(Path.Combine(path,adapter),original);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(missing, TestContext.Current.CancellationToken));
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveIntegrationRemovalMustBeRecoverableBeforeStarting(bool rollback)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var active = Read(path,"AGENTS.md")!;
        File.AppendAllText(Path.Combine(path,"AGENTS.md"),"Use .agents/skills/plan-runner/SKILL.md");
        var before = Snapshot(lab);
        Preview Removal() => rollback ? manager.Undo(path) : manager.Uninstall(path);
        var refused = Removal();
        Assert.True(refused.Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Apply(refused, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        File.WriteAllBytes(Path.Combine(path,"AGENTS.md"),active);
        var ready = Snapshot(path);
        var removal = Removal();
        InterruptAtLock(removal);
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(ready,Snapshot(path));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(true,"src/skills/component")]
    [InlineData(false,"src/skills/component")]
    public void MoveIntegrationPendingRemovalReservesBothOrders(bool childFirst,string childPath = "src/component")
    {
        var parent = Project();
        var child = Directory.CreateDirectory(Resolve(parent,childPath)).FullName;
        var active = childFirst ? child : parent;
        var other = childFirst ? parent : child;
        manager.Apply(manager.Plan(active), TestContext.Current.CancellationToken);
        var before = Snapshot(active);
        var uninstall = manager.Uninstall(active);
        InterruptAtLock(uninstall);
        Assert.Null(Read(active,LockPath));
        Assert.Null(Read(active,Policy));
        Assert.Throws<InvalidDataException>(() => manager.Plan(other));
        var independent = Project("Test project/separate");
        manager.Apply(manager.Plan(independent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(independent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(active,true), TestContext.Current.CancellationToken);
        if (childFirst) Assert.Equal(before,Snapshot(active));
        Assert.Null(manager.Inspect(active).Conflict);
        manager.Apply(manager.Uninstall(active), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(other), TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveIntegrationRecoveryIgnoresUnrelatedLegacyAlias(bool automatic)
    {
        var path = Project();
        Write(path,".agents/skills/old-plan/SKILL.md",LegacyEntry("plan-runner"));
        Write(path,".claude/skills/old-plan/SKILL.md",LegacyEntry("old-plan"));
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var removal = manager.Uninstall(path);
        var error = Record.Exception(() => manager.Execute(removal, (phase,index) =>
        {
            if (phase == "published" && removal.Changes[index].Path == LockPath)
            {
                if (automatic) throw new InvalidDataException("Simulated late failure");
                throw new InterruptedWrite();
            }
        }, TestContext.Current.CancellationToken));
        if (automatic) Assert.IsType<InvalidDataException>(error);
        else
        {
            Assert.IsType<InterruptedWrite>(error);
            manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        }
        Assert.Equal(before,Snapshot(path));
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }

    [Theory]
    [InlineData(false,".agents/project-profile.md","skills/code-review/references/code-review-checks.md")]
    [InlineData(false,Companion,"../../code-review/references/code-review-checks.md")]
    [InlineData(true,".agents/project-profile.md","../.claude/skills/code-review/references/code-review-checks.md")]
    [InlineData(true,Companion,"../../../../.claude/skills/code-review/references/code-review-checks.md")]
    public void MoveIntegrationRefusesRetirementLinkedFromLocalGuidance(bool reverse,string file,string link)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (reverse) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var target = reverse ? "codex" : "claude-code";
        var reference = file == Companion ? $"Read [checks]({link} \"Details\")" : $"Read [checks](<{link}#details>)";
        Write(path,file,reference);
        var before = Snapshot(lab);
        Assert.Contains(file,Assert.Throws<InvalidDataException>(() => manager.Move(path,target)).Message);
        if (reverse) Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Equal(before,Snapshot(lab));
        Write(path,file,"Read [design](design.md)");
        manager.Apply(manager.Move(path,target), TestContext.Current.CancellationToken);
        Assert.Equal("Read [design](design.md)",Utf8.GetString(Read(path,file)!));
    }
    [Theory]
    [InlineData(Companion)]
    [InlineData(".agents/project-profile.md")]
    public void MoveIntegrationDetectsCopiedRulesInRequiredReaders(string reader)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        File.AppendAllText(Path.Combine(path,reader),"\n" + Utf8.GetString(AdapterLayout.RuleBytes));
        var before = Snapshot(lab);
        Assert.Contains(reader,Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex")).Message);
        Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.True(manager.Uninstall(path).Blocked);
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void MoveIntegrationHiddenIntermediateFolderCannotHideManagedChild()
    {
        var parent = Project();
        var child = Directory.CreateDirectory(Path.Combine(parent,"src","App")).FullName;
        new DirectoryInfo(Path.Combine(parent,"src")).Attributes |= FileAttributes.Hidden;
        Assert.Single(Projects.Discover([], [child], cancellation: TestContext.Current.CancellationToken).Projects);
        var results = manager.ApplyBatch([manager.Plan(child),manager.Plan(parent)]);
        Assert.True(results[0].Succeeded);
        Assert.False(results[1].Succeeded);
        Assert.Null(manager.Inspect(child).Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Plan(parent));
        manager.Apply(manager.Undo(child), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(parent), TestContext.Current.CancellationToken);
        Assert.Throws<InvalidDataException>(() => manager.Plan(child));
    }
    [Theory]
    [InlineData(false,true)]
    [InlineData(false,false)]
    [InlineData(true,true)]
    [InlineData(true,false)]
    public void MoveIntegrationRequiresReversibleLinksBeforeConfirmation(bool reverse,bool frozen)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (reverse) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var file = frozen ? "AGENTS.md" : ".agents/project-profile.md";
        var destination = reverse ? "codex" : "claude-code";
        var route = reverse ? ".agents/skills/./code-review/references/code-review-checks.md" :
            ".claude/rules/./praxis.md";
        var initial = Read(path,file)!;
        var link = frozen ? route : "../" + route;
        File.AppendAllText(Path.Combine(path,file),$"\n[Planned route]({link})");
        var before = Snapshot(lab);
        Assert.Contains(file,Assert.Throws<InvalidDataException>(() => manager.Move(path,destination)).Message);
        if (reverse) Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Equal(before,Snapshot(lab));
        File.WriteAllBytes(Path.Combine(path,file),initial);
        var ready = Snapshot(path);
        var move = manager.Move(path,destination);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(move, (phase,index) =>
        {
            if (frozen ? phase == "published" && move.Changes[index].Path == LockPath :
                phase == "before" && index == 0) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(ready,Snapshot(path));
    }
    [Theory]
    [InlineData(true,false)]
    [InlineData(false,true)]
    [InlineData(true,true)]
    public void MoveIntegrationOrphanedClaudeProjectionRefusesAdoption(bool skills,bool rule)
    {
        var source = Project();
        manager.Apply(manager.Plan(source), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(source,"claude-code"), TestContext.Current.CancellationToken);
        var copy = Project("Partial checkout");
        foreach (var file in InstalledPin(source).Files.Keys)
        {
            if (skills && file.StartsWith(".claude/skills/") || rule && file == ClaudeRule)
                Write(copy,file,Utf8.GetString(Read(source,file)!).ReplaceLineEndings("\r\n"));
        }
        var snapshot = Snapshot(lab);
        Assert.Contains("lock",manager.Inspect(copy).Issue);
        var plan = manager.Plan(copy);
        Assert.True(plan.Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Apply(plan, TestContext.Current.CancellationToken));
        Assert.False(ReviewItem.Prepare(manager,new ProjectRow(manager,copy),Operation.Update).Ready);
        Assert.Equal(snapshot,Snapshot(lab));
    }

    [Theory]
    [InlineData("project.schema.json","{")]
    [InlineData("review.schema.json","{")]
    [InlineData("project.schema.json","{}")]
    [InlineData("review.schema.json","[]")]
    public void MoveIntegrationContractRejectsInvalidSchemasDespiteMatchingDigest(string name,string replacement)
    {
        var manifest = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(manifest));
        var entry = data.Files.Single(e => e.Path == ".agents/framework/" + name);
        var file = Path.Combine(Path.GetDirectoryName(manifest)!,entry.Source);
        var original = File.ReadAllBytes(file);
        var clean = File.ReadAllBytes(manifest);
        File.WriteAllText(file,replacement);
        data.Files[Array.IndexOf(data.Files,entry)] = entry with { Sha256 = Hash(File.ReadAllBytes(file)) };
        File.WriteAllBytes(manifest,Encode(data));
        Assert.Contains(name,Assert.Throws<InvalidDataException>(() => Bundle.Open(manifest)).Message);
        File.WriteAllBytes(file,original);
        File.WriteAllBytes(manifest,clean);
        Assert.Equal(NextRelease,Bundle.Open(manifest).Version);
    }

    const string ClaudeUi = ".claude/skills/ui-review/SKILL.md";
    const string CodexUi = ".agents/skills/ui-review/SKILL.md";

    string GeneratedUi(bool claude)
    {
        var source = Project("Source with UI");
        manager.Apply(manager.Plan(source,["wpf"]));
        if (claude) manager.Apply(manager.Move(source,"claude-code"));
        return Utf8.GetString(Read(source,claude ? ClaudeUi : CodexUi)!);
    }

    [Theory]
    [InlineData(true,ClaudeUi)]
    [InlineData(false,CodexUi)]
    [InlineData(true,".claude/skills/another/SKILL.md")]
    [InlineData(false,".agents/skills/another/SKILL.md")]
    public void MoveIntegrationOrphanedOptionalSkillStopsReturnAndUndo(bool claude,string copy)
    {
        var text = GeneratedUi(claude);
        var path = Project();
        manager.Apply(manager.Plan(path,[]), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var move = manager.Move(path,"codex");
        var undo = manager.Undo(path);
        Write(path,copy,text);
        var snapshot = Snapshot(lab);
        // Inspect the installed Claude integration rather than reserving inactive Codex names.
        // Returning to Codex still has to reconcile that generated entry, and removal must
        // account for real references from both clients to shared material.
        if (claude) Assert.NotNull(manager.Inspect(path).Conflict);
        else Assert.Null(manager.Inspect(path).Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex"));
        Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Throws<InvalidDataException>(() => manager.Apply(move, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Apply(undo, TestContext.Current.CancellationToken));
        Assert.True(manager.Uninstall(path).Blocked);
        Assert.Equal(snapshot,Snapshot(lab));

        // An independent workflow for an unselected module is still project-owned.
        Write(path,copy,LegacyEntry("ui-review"));
        manager.Apply(manager.Move(path,"codex"), TestContext.Current.CancellationToken);
        Assert.Null(manager.Inspect(path).Conflict);
        Assert.Equal(LegacyEntry("ui-review"),Utf8.GetString(Read(path,copy)!));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RecoveryRestoresSharedGuidanceNeededByNewIndependentSkill(bool uninstall)
    {
        var path = Project();
        manager.Apply(manager.PlanSkills(path,[],[CodingTools.ClaudeCode]),TestContext.Current.CancellationToken);
        var guidance = Repository.Shared + "/start.md";
        var expected = Read(path,guidance);
        Assert.NotNull(expected);
        var removal = uninstall ? manager.Uninstall(path) : manager.Undo(path);
        InterruptAtLock(removal);
        Assert.Null(Read(path,guidance));
        Assert.Null(Read(path,LockPath));
        const string local = ".agents/skills/personal/SKILL.md";
        var entry = LegacyEntry("personal") + $"\n[Guide](../../{Repository.GuideFolder}/start.md)\n";
        Write(path,local,entry);
        var restarted = new Manager(Bundle.BuiltIn);
        var recovery = restarted.Undo(path,true);
        Assert.True(recovery.CanApply,recovery.Issue);
        restarted.Apply(recovery,TestContext.Current.CancellationToken);
        Assert.Equal(expected,Read(path,guidance));
        Assert.Equal(entry,Utf8.GetString(Read(path,local)!));
        Assert.False(restarted.Inspect(path).Recovery);
        // Removing the now-restored target would break the local reference.
        Assert.True(restarted.Uninstall(path).Blocked);
    }

    [Theory]
    [InlineData("preview")]
    [InlineData("confirmed")]
    [InlineData("between-removals")]
    [InlineData("automatic")]
    public void FirstAdoptionRecoveryPreservesNewlyReferencedGuidance(string timing)
    {
        var path = Project();
        var guidance = Repository.Shared + "/start.md";
        const string local = ".agents/skills/personal/SKILL.md";
        var originalEntry = LegacyEntry("personal");
        var linkedEntry = originalEntry + $"\n[Guide](../../{Repository.GuideFolder}/start.md)\n";
        var install = manager.Plan(path,[]);
        byte[]? published;
        if (timing == "automatic")
        {
            byte[]? observed = null;
            var failure = Assert.Throws<IOException>(() => manager.Execute(install,(phase,index) =>
            {
                if (phase != "published" || install.Changes[index].Path != LockPath) return;
                observed = Read(path,guidance);
                Write(path,local,linkedEntry);
                throw new IOException("Simulated publication failure.");
            },TestContext.Current.CancellationToken));
            Assert.Contains("Recovery pending",failure.Message);
            Assert.Contains(guidance,failure.Message);
            Assert.Null(Read(path,LockPath));
            published = observed;
        }
        else
        {
            InterruptAtLock(install);
            published = Read(path,guidance);
            if (timing == "preview") Write(path,local,linkedEntry);
            else
            {
                var confirmed = manager.Undo(path,true);
                Assert.True(confirmed.CanApply,confirmed.Issue);
                var checkpoint = timing == "confirmed" ? "recovery-start" : "restored";
                var referenceAdded = false;
                var failure = Record.Exception(() => manager.Execute(confirmed,(phase,_) =>
                {
                    if (phase != checkpoint || referenceAdded || Read(path,guidance) == null) return;
                    Write(path,local,linkedEntry);
                    referenceAdded = true;
                },TestContext.Current.CancellationToken));
                Assert.True(referenceAdded);
                Assert.NotNull(failure);
                Assert.Contains(guidance,failure.Message);
                Assert.Null(Read(path,LockPath));
            }
        }

        Assert.NotNull(published);
        var restarted = new Manager(Bundle.BuiltIn);
        Assert.True(restarted.Inspect(path).Recovery);
        var snapshot = Snapshot(lab);
        var blocked = restarted.Undo(path,true);
        Assert.False(blocked.CanApply);
        Assert.Contains(local,blocked.Issue);
        Assert.Contains(guidance,blocked.Issue);
        Assert.Equal(published,Read(path,guidance));
        Assert.Equal(linkedEntry,Utf8.GetString(Read(path,local)!));
        Assert.Equal(snapshot,Snapshot(lab));

        Write(path,local,originalEntry);
        restarted.Apply(restarted.Undo(path,true),TestContext.Current.CancellationToken);
        Assert.Null(Read(path,guidance));
        Assert.Null(Read(path,LockPath));
        Assert.Equal(originalEntry,Utf8.GetString(Read(path,local)!));
        Assert.False(restarted.Inspect(path).Recovery);
    }

    [Fact]
    public void FirstAdoptionRecoveryChecksEnclosingClaudeImportAcrossGitBoundary()
    {
        var root = Project();
        var child = Project("Test project/separate");
        var guidance = Repository.Shared + "/start.md";
        InterruptAtLock(manager.Plan(child,[]));
        var published = Read(child,guidance);
        Assert.NotNull(published);
        Write(root,"CLAUDE.md","@separate/" + guidance);

        var blocked = manager.Undo(child,true);
        Assert.False(blocked.CanApply);
        Assert.Contains("../CLAUDE.md",blocked.Issue);
        Assert.Contains(guidance,blocked.Issue);
        Assert.Equal(published,Read(child,guidance));

        Write(root,"CLAUDE.md","@other/" + guidance);
        manager.Apply(manager.Undo(child,true),TestContext.Current.CancellationToken);
        Assert.Null(Read(child,guidance));
        Assert.False(manager.Inspect(child).Recovery);
        Assert.Equal("@other/" + guidance,Utf8.GetString(Read(root,"CLAUDE.md")!));
    }

    [Fact]
    public void FirstAdoptionRecoveryWarnsAboutUnresolvedLocalVisibility()
    {
        var path = Project();
        const string local = ".agents/skills/personal/SKILL.md";
        const string unreadable = "AGENTS.override.md";
        var guidance = Repository.Shared + "/start.md";
        var original = LegacyEntry("personal") + "\n[Notes](notes&CounterClockwiseContourIntegral;.md)\n";
        Write(path,local,original);
        InterruptAtLock(manager.Plan(path,[]));
        byte[] unknownBytes = [0xff,0xff];
        File.WriteAllBytes(Path.Combine(path,unreadable),unknownBytes);
        Write(path,local,original + $"\n[Guide](../../{Repository.GuideFolder}/start.md)\n");
        Assert.Contains(guidance,manager.Undo(path,true).Issue);

        Write(path,local,original);
        var recovery = manager.Undo(path,true);
        Assert.True(recovery.CanApply,recovery.Issue);
        Assert.Contains(recovery.RouteWarnings,warning => warning.Contains(unreadable,StringComparison.Ordinal));
        Assert.Contains(recovery.RouteWarnings,warning => warning.Contains("&CounterClockwiseContourIntegral;",StringComparison.Ordinal));
        manager.Apply(recovery,TestContext.Current.CancellationToken);
        Assert.Null(Read(path,guidance));
        Assert.Equal(original,Utf8.GetString(Read(path,local)!));
        Assert.Equal(unknownBytes,File.ReadAllBytes(Path.Combine(path,unreadable)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MoveIntegrationOrphanedOptionalSkillBlocksPublicationAndRecovery(bool automatic)
    {
        var text = GeneratedUi(true);
        var path = Project();
        manager.Apply(manager.Plan(path,[]), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var move = manager.Move(path,"claude-code");
        var error = Record.Exception(() => manager.Execute(move, (phase,index) =>
        {
            if (phase != "published" || move.Changes[index].Path != LockPath) return;
            if (automatic) Write(path,ClaudeUi,text);
            else throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var fresh = new Manager(Bundle.BuiltIn);
        if (automatic)
        {
            Assert.IsType<IOException>(error);
            Assert.Null(Read(path,LockPath));
        }
        else
        {
            Assert.IsType<InterruptedWrite>(error);
            var stale = fresh.Undo(path,true);
            Write(path,ClaudeUi,text);
            Assert.Throws<InvalidDataException>(() => fresh.Apply(stale, TestContext.Current.CancellationToken));
        }
        Assert.True(fresh.Inspect(path).Recovery);
        Assert.True(fresh.Undo(path,true).Blocked);
        Assert.Equal(text,Utf8.GetString(Read(path,ClaudeUi)!));
        File.Delete(Path.Combine(path,ClaudeUi));
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Null(fresh.Inspect(path).Conflict);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(".agents/framework/modules/wpf.md","")]
    [InlineData(".agents/framework/policy.md","\n  \t")]
    [InlineData(".agents/framework/start.md","")]
    [InlineData(".agents/framework/standards.md","bad\0text")]
    [InlineData(".agents/framework/LICENSE","bad\rtext")]
    [InlineData(Runner,"---\nname: plan-runner\n---\n")]
    [InlineData(Runner,"---\nname: plan-runner\ndescription:     \n---\n[Guide](../../framework/start.md) references/project-guidance.md\n")]
    [InlineData(Runner,"---\nname: plan-runner\ndescription: Test\n---\nNo instructions\n")]
    [InlineData(Runner,"---\nname: plan-runner\ndescription: Test\n---\n[Guide](../../framework/start.md)\n")]
    public void MoveIntegrationRequiresUsableKitText(string path,string content)
    {
        var manifest = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(manifest));
        var entry = data.Files.Single(e => e.Path == path);
        var file = Path.Combine(Path.GetDirectoryName(manifest)!,entry.Source);
        File.WriteAllText(file,content);
        data.Files[Array.IndexOf(data.Files,entry)] = entry with { Sha256 = Hash(File.ReadAllBytes(file)) };
        File.WriteAllBytes(manifest,Encode(data));
        Assert.Throws<InvalidDataException>(() => Bundle.Open(manifest));
        Assert.Equal(NextRelease,Bundle.Open(NextKit()).Version);
    }

    [Theory]
    [InlineData(true,false)]
    [InlineData(false,false)]
    [InlineData(false,true)]
    public void MoveIntegrationMustBeRestorableBeforeRemoval(bool rollback,bool claude)
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (claude) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        Preview Remove() => rollback ? manager.Undo(path) : manager.Uninstall(path);
        var stale = Remove();
        Write(path,"lib/.praxis-history/saved","Keep intact.");
        var before = Snapshot(lab);
        Assert.Contains("private history",Assert.Throws<IOException>(() => Remove()).Message);
        Assert.Throws<IOException>(() => manager.Apply(stale, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData(".claude/rules/old.md")]
    [InlineData(".claude/rules/nested/original.md")]
    [InlineData(".claude/commands/old.md")]
    [InlineData("CLAUDE.local.md")]
    public void MoveIntegrationOrphanedRuleNamesTheRemainingClaudeControl(string alias)
    {
        var path = Project();
        Write(path,alias,Utf8.GetString(AdapterLayout.RuleBytes));
        var row = new ProjectRow(manager,path);
        Assert.Equal("Claude Code",row.Detected);
        Assert.Contains(alias,row.Info.Issue);
        Assert.True(manager.Plan(path).Blocked);
        Write(path,alias,"Ordinary project instructions.");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        Write(path,alias,Utf8.GetString(AdapterLayout.RuleBytes));
        Assert.Contains(alias,manager.Inspect(path).Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Plan(path,["ui"]));
        Write(path,alias,"Ordinary project instructions.");
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(ClaudeUi)]
    [InlineData(".claude/commands/old.md")]
    [InlineData(".claude/rules/copy.md")]
    [InlineData("CLAUDE.local.md")]
    public void MoveIntegrationCodexCopyCannotEscapeThroughClaudeFiles(string alias)
    {
        var path = Project();
        var copy = GeneratedUi(false);
        Write(path,alias,copy);
        Assert.Contains(alias,manager.Inspect(path).Issue);
        Assert.True(manager.Plan(path,[]).Blocked);
        Write(path,alias,LegacyEntry("ui-review"));
        manager.Apply(manager.Plan(path,[]), TestContext.Current.CancellationToken);
        var remove = manager.Uninstall(path);
        var undo = manager.Undo(path);
        Write(path,alias,copy);
        var before = Snapshot(lab);
        Assert.Contains(alias,manager.Inspect(path).Conflict);
        Assert.True(manager.Undo(path).Blocked);
        Assert.True(manager.Uninstall(path).Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Apply(undo, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Apply(remove, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"claude-code"));
        Assert.Equal(before,Snapshot(lab));
        Write(path,alias,LegacyEntry("ui-review"));
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(LegacyEntry("ui-review"),Utf8.GetString(Read(path,alias)!));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoveIntegrationCodexCopyBlocksPendingReactivation(bool remove)
    {
        var path = Project();
        var copy = GeneratedUi(false);
        manager.Apply(manager.Plan(path,[]), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var change = remove ? manager.Uninstall(path) : manager.Plan(path,["sqlite"]);
        InterruptAtLock(change);
        var fresh = new Manager(Bundle.BuiltIn);
        var preview = fresh.Undo(path,true);
        Write(path,ClaudeUi,copy);
        var original = Snapshot(lab);
        Assert.True(fresh.Undo(path,true).Blocked);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(preview, TestContext.Current.CancellationToken));
        Assert.True(fresh.Inspect(path).Recovery);
        Assert.Equal(original,Snapshot(lab));
        File.Delete(Path.Combine(path,ClaudeUi));
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData("codex",".claude/rules/old.md")]
    [InlineData("claude-code",".claude/rules/old.md")]
    [InlineData("codex","CLAUDE.md")]
    [InlineData("claude-code",".claude/skills/another/SKILL.md")]
    [InlineData("codex",".claude/commands/previous.md")]
    public void MoveIntegrationCopiedRoutingIsNotOwnedGuidance(string binding,string path)
    {
        var root = MixedTools();
        var copy = Utf8.GetString(LegacySkills.WithRouting(null,Bundle.BuiltIn.Data.SchemaVersion,binding)).ReplaceLineEndings("\r\n");
        Write(root,path,"Independent instructions.");
        var original = Snapshot(root);
        manager.Apply(manager.Plan(root), TestContext.Current.CancellationToken);
        var active = Snapshot(root);
        var update = manager.Plan(root,["sqlite"]);
        var remove = manager.Uninstall(root);
        Write(root,path,"Keep this." + copy);
        var before = Snapshot(lab);
        Assert.Contains(path,manager.Inspect(root).Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(update, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Apply(remove, TestContext.Current.CancellationToken));
        Assert.True(manager.Uninstall(root).Blocked);
        Assert.True(manager.Undo(root).Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Move(root,"claude-code"));
        Assert.Equal(before,Snapshot(lab));
        Write(root,path,"Independent instructions.");
        InterruptAtLock(remove);
        var fresh = new Manager(Bundle.BuiltIn);
        var recovery = fresh.Undo(root,true);
        Write(root,path,copy);
        var pending = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(recovery, TestContext.Current.CancellationToken));
        Assert.Equal(pending,Snapshot(lab));
        Assert.True(fresh.Undo(root,true).Blocked);
        Assert.True(fresh.Inspect(root).Recovery);
        Write(root,path,"Independent instructions.");
        fresh.Apply(fresh.Undo(root,true), TestContext.Current.CancellationToken);
        Assert.Equal(active,Snapshot(root));
        fresh.Apply(fresh.Move(root,"claude-code"), TestContext.Current.CancellationToken);
        fresh.Apply(fresh.Undo(root), TestContext.Current.CancellationToken);
        fresh.Apply(fresh.Uninstall(root), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(root));
        Write(root,path,copy);
        Assert.Contains(path,fresh.Inspect(root).Issue);
        Assert.True(fresh.Plan(root).Blocked);
    }

    [Theory]
    [InlineData(false,"CLAUDE.md","@.agents/skills/./plan-runner/SKILL.md")]
    [InlineData(true,"CLAUDE.md","@.claude/rules/./praxis.md")]
    [InlineData(false,".claude/CLAUDE.md","@../.agents/skills/./code-review/references/code-review-checks.md")]
    [InlineData(false,"CLAUDE.local.md","@.claude/rules/../rules/praxis.md",false)]
    [InlineData(true,".claude/rules/personal.md","@../skills/./code-review/references/code-review-checks.md")]
    [InlineData(false,"CLAUDE.md","\uFEFF@.agents/skills/./plan-runner/SKILL.md")]
    [InlineData(true,"CLAUDE.md","\uFEFF@.claude/rules/./praxis.md")]
    [InlineData(false,".claude/commands/translation.md","[Checklist](../../.agents/skills/code-review/references/code-review-checks.md)")]
    [InlineData(true,".claude/commands/translation.md","[Checklist](../skills/code-review/references/code-review-checks.md)")]
    [InlineData(false,".claude/skills/creative/SKILL.md","[Runner](../../../.agents/skills/plan-runner/SKILL.md)")]
    [InlineData(true,".claude/skills/creative/SKILL.md","@../plan-runner/SKILL.md")]
    [InlineData(false,".agents/skills/creative/SKILL.md","[Runner](../plan-runner/SKILL.md)")]
    [InlineData(true,".codex/skills/writing/SKILL.md","[Runner](../../../.claude/skills/plan-runner/SKILL.md)")]
    [InlineData(false,".agents/skills/ui-review/references/project-guidance.md","[Checklist](../../code-review/references/code-review-checks.md)")]
    [InlineData(true,".agents/skills/ui-review/references/project-guidance.md","[Checklist](../../../../.claude/skills/code-review/references/code-review-checks.md)")]
    [InlineData(false,".agents/project-profile.md","[Runner](skills/plan-runner/SKILL.md&#35;usage)")]
    [InlineData(true,".agents/project-profile.md","[Runner](../.claude/skills/plan-runner/SKILL.md&num;usage)")]
    [InlineData(false,".agents/project-profile.md",@"[Runner](skills/plan-runner/SKILL.md\#usage)")]
    [InlineData(false,".agents/project-profile.md","[Runner](skills/plan-runner/SKILL.md&#x23;usage)")]
    [InlineData(false,".agents/project-profile.md","[Runner](skills/plan-runner/SKILL.md&num;usage?x)")]
    [InlineData(true,".agents/project-profile.md","[Runner](../.claude/skills/plan-runner/SKILL.md&quest;query)")]
    [InlineData(false,"CLAUDE.md","Read [details]:\n@.agents/skills/./plan-runner/SKILL.md")]
    [InlineData(true,"CLAUDE.md","Read [details]:\n@.claude/rules/./praxis.md")]
    [InlineData(false,"CLAUDE.md","Read [details](@.agents/skills/./plan-runner/SKILL.md)")]
    [InlineData(true,"CLAUDE.md","Read [details](\r\n   @.claude/rules/./praxis.md)")]
    [InlineData(false,".claude/commands/translation.md","Read [details]:\r\n@../../.agents/skills/plan-runner/SKILL.md")]
    [InlineData(true,".claude/commands/translation.md","Read [details]:\r\n@../rules/praxis.md")]
    [InlineData(false,".agents/project-profile.md","Read [these rules]:\n\n@skills/plan-runner/SKILL.md")]
    [InlineData(true,".agents/project-profile.md","Read [these rules]:\n\n@../.claude/skills/plan-runner/SKILL.md")]
    [InlineData(false,".agents/skills/creative/SKILL.md","Read [details]:\n@../plan-runner/SKILL.md")]
    [InlineData(true,".claude/skills/creative/SKILL.md","Read [details]:\n@../plan-runner/SKILL.md")]
    [InlineData(false,".agents/skills/team/creative/references/project-guidance.md","[Local](../../../plan-runner/SKILL.md)")]
    [InlineData(false,".agents/skills/plan-runner/skills/story-drafts/references/project-guidance.md","[Local](../../../SKILL.md)")]
    [InlineData(true,".claude/skills/team/creative/references/project-guidance.md","[Local](../../../plan-runner/SKILL.md)")]
    [InlineData(true,".codex/skills/team/creative/references/project-guidance.md","[Local](../../../../../.claude/rules/praxis.md)")]
    public void MoveIntegrationRequiresReversibleLocalImports(bool reverse,string file,string import,bool restoresTarget = true)
    {
        var path = MixedTools();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (reverse) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var client = reverse ? "codex" : "claude-code";
        var move = manager.Move(path,client);
        Write(path,file,import + "\nKeep unrelated guidance.\n");
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,client));
        if (reverse) Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Throws<InvalidDataException>(() => manager.Apply(move, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        const string personal = "Read [these rules]:\n\n@personal.md\nPreserve hello@example.org\n";
        CheckRecoveryReference(path,client,path,file,personal,import,restoresTarget);
        manager.Apply(manager.Move(path,client), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(personal,Utf8.GetString(Read(path,file)!));
    }

    // Both local and inherited instructions can change after the recovery preview.
    private void CheckRecoveryReference(string project,string client,string owner,string file,string safe,string conflicting,bool restoresTarget = true)
    {
        Write(owner,file,safe);
        var original = Snapshot(project);
        InterruptAtLock(manager.Move(project,client));
        var fresh = new Manager(Bundle.BuiltIn);
        var recovery = fresh.Undo(project,true);
        Write(owner,file,conflicting);
        var pending = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(recovery));
        Assert.True(fresh.Inspect(project).Recovery);
        Assert.Equal(pending,Snapshot(lab));
        if (!restoresTarget)
        {
            // This reference points to the new destination rather than the old
            // source. Recovery would retire its target and must wait for repair.
            Assert.True(fresh.Undo(project,true).Blocked);
            Assert.Equal(pending,Snapshot(lab));
            Write(owner,file,safe);
            fresh.Apply(fresh.Undo(project,true));
            Assert.Equal(original,Snapshot(project));
            return;
        }
        // The stale preview is unsafe, but a fresh recovery restores the linked
        // source rather than retiring it. Preserve the newly added reference.
        var reviewed = fresh.Undo(project,true);
        Assert.True(reviewed.CanApply,reviewed.Issue);
        fresh.Apply(reviewed);
        Assert.False(fresh.Inspect(project).Recovery);
        Assert.Equal(conflicting,Utf8.GetString(Read(owner,file)!));
        Assert.Throws<InvalidDataException>(() => fresh.Move(project,client));
        Write(owner,file,safe);
        Assert.Equal(original,Snapshot(project));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("# TODO")]
    [InlineData("\"\"")]
    [InlineData("'  '")]
    [InlineData(null)]
    public void MoveIntegrationRejectsUnusableSkillDescriptions(string? description)
    {
        var manifest = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(manifest));
        var entry = data.Files.Single(e => e.Path == Runner);
        var file = Path.Combine(Path.GetDirectoryName(manifest)!,entry.Source);
        var text = File.ReadAllText(file);
        void SetDescription(string value)
        {
            var line = text.Split('\n')[2];
            File.WriteAllText(file,text.Replace(line,"description: " + value,StringComparison.Ordinal));
            data.Files[Array.FindIndex(data.Files,e => e.Path == Runner)] = entry with { Sha256 = Hash(File.ReadAllBytes(file)) };
            File.WriteAllBytes(manifest,Encode(data));
        }
        // Codex counts Unicode scalar values, including supplementary characters.
        var limit = string.Concat(Enumerable.Repeat("🚀",1024));
        SetDescription(description ?? limit + "x");
        Assert.Throws<InvalidDataException>(() => Bundle.Open(manifest));
        SetDescription(description == null ? limit : "'Run the authorised plan.'");
        Assert.Equal(NextRelease,Bundle.Open(manifest).Version);
    }

    [Theory]
    [InlineData("../../framework/start.md","../../framework/start.md-old")]
    [InlineData("references/project-guidance.md","references/project-guidance.md-absent")]
    [InlineData("../../framework/policy.md","../../framework/not-a-file.md")]
    public void MoveIntegrationRequiresCompleteCodexLayout(string token,string substitute)
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var manifest = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(manifest));
        var entry = data.Files.Single(e => e.Path == Runner);
        var file = Path.Combine(Path.GetDirectoryName(manifest)!,entry.Source);
        var text = File.ReadAllText(file);
        var before = Snapshot(path);
        Assert.Contains(token,text);
        File.WriteAllText(file,text.Replace(token,substitute,StringComparison.Ordinal));
        data.Files[Array.IndexOf(data.Files,entry)] = entry with { Sha256 = Hash(File.ReadAllBytes(file)) };
        File.WriteAllBytes(manifest,Encode(data));
        if (token == "../../framework/policy.md")
        {
            var next = new Manager(Bundle.Open(manifest));
            Assert.False(new ProjectRow(next,path).IsUpdate);
            Assert.Throws<InvalidDataException>(() => next.Plan(path));
        }
        else Assert.Throws<InvalidDataException>(() => Bundle.Open(manifest));
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData(false,"CLAUDE.md","@src/nested/.agents/skills/./plan-runner/SKILL.md")]
    [InlineData(true,"CLAUDE.md","@src/nested/.claude/rules/./praxis.md")]
    [InlineData(false,".agents/project-profile.md","[Plan Runner](../src/nested/.agents/skills/plan-runner/SKILL.md)")]
    [InlineData(true,Companion,"[Checks](../../../../src/nested/.claude/skills/./code-review/references/code-review-checks.md)")]
    [InlineData(false,"CLAUDE.md","\uFEFF@src/nested/.agents/skills/./plan-runner/SKILL.md")]
    [InlineData(true,"CLAUDE.md","\uFEFF@src/nested/.claude/rules/./praxis.md")]
    [InlineData(false,".agents/project-profile.md","[Plan](../src/nested(v2)/.agents/skills/plan-runner/SKILL.md)","nested(v2)")]
    [InlineData(true,".agents/project-profile.md","[Checks](../src/App(1)/.claude/skills/code-review/references/code-review-checks.md)","App(1)")]
    [InlineData(false,"CLAUDE.md","@src/root(2)/.agents/skills/./plan-runner/SKILL.md","root(2)")]
    [InlineData(true,"CLAUDE.md","@src/root(2)/.claude/rules/./praxis.md","root(2)")]
    [InlineData(false,".agents/project-profile.md","[Plan](../src/App&lpar;1&rpar;/.agents/skills/plan-runner/SKILL.md)","App(1)")]
    [InlineData(true,".claude/commands/translation.md","[Plan](../../src/App&lpar;1&rpar;/.claude/skills/plan-runner/SKILL.md)","App(1)")]
    [InlineData(false,"CLAUDE.md","@#App/.agents/skills/./plan-runner/SKILL.md","#App")]
    [InlineData(true,"CLAUDE.md","@#App/.claude/rules/./praxis.md","#App")]
    [InlineData(true,"CLAUDE.md","@<#App (2)/.claude/rules/./praxis.md>","#App (2)")]
    public void MoveIntegrationRequiresReversibleInheritedTargets(bool reverse,string path,string pointing,string folder = "nested")
    {
        var root = Project();
        var local = folder.StartsWith('#') ? folder + "/" : $"src/{folder}/";
        var child = Path.TrimEndingDirectorySeparator(Directory.CreateDirectory(Path.Combine(root,local)).FullName);
        manager.Apply(manager.Plan(child), TestContext.Current.CancellationToken);
        if (reverse) manager.Apply(manager.Move(child,"claude-code"), TestContext.Current.CancellationToken);
        var client = reverse ? "codex" : "claude-code";
        var move = manager.Move(child,client);
        Write(root,path,pointing);
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(child,client));
        if (reverse) Assert.Throws<InvalidDataException>(() => manager.Undo(child));
        Assert.Throws<InvalidDataException>(() => manager.Apply(move, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        var encoded = local.Replace("(","&lpar;").Replace(")","&rpar;");
        var unrelated = pointing.Replace(local,"other/").Replace(encoded,"other/").Replace("/./","/");
        CheckRecoveryReference(child,client,root,path,unrelated,pointing);
        var original = Snapshot(child);
        var fresh = new Manager(Bundle.BuiltIn);
        fresh.Apply(fresh.Move(child,client), TestContext.Current.CancellationToken);
        fresh.Apply(fresh.Undo(child), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(child));
        Assert.Equal(unrelated,Utf8.GetString(Read(root,path)!));

        var independent = Project("Test project/separate");
        // Claude's enclosing instruction files can remain visible across a Git
        // boundary. A genuine import into the retiring checkout is not an
        // independence control; test unrelated references in that case.
        Write(root,path,path is "CLAUDE.md" or "CLAUDE.local.md" ? unrelated :
            pointing.Replace(local,"separate/").Replace(encoded,"separate/"));
        manager.Apply(manager.Plan(independent), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(independent,"claude-code"), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(independent,"codex"), TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MoveIntegrationNestedGitClaudeImportBlocksRetirement(bool reverse)
    {
        var root = Project();
        var independent = Project("Test project/separate");
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.Plan(independent),cancellation);
        if (reverse) manager.Apply(manager.Move(independent,"claude-code"),cancellation);
        var source = reverse ? ".claude/skills/plan-runner/SKILL.md" : ".agents/skills/plan-runner/SKILL.md";
        var target = reverse ? "codex" : "claude-code";
        Write(root,"CLAUDE.md","@separate/" + source);
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(independent,target));
        Assert.Equal(before,Snapshot(lab));
        Write(root,"CLAUDE.md","@other/" + source);
        manager.Apply(manager.Move(independent,target),cancellation);
        manager.Apply(manager.Undo(independent),cancellation);
    }

    [Theory]
    [InlineData(@"[Runner](../src/Beta\(1\)/.agents/skills/plan-runner/SKILL.md)","Beta(1)")]
    [InlineData("[Runner](../src/Beta&#40;1&#41;/.agents/skills/plan-runner/SKILL.md)","Beta(1)")]
    [InlineData("[Runner](../src/Beta%281%29/.agents/skills/plan-runner/SKILL.md)","Beta(1)")]
    [InlineData("[Runner](<../src/Beta (1)/.agents/skills/plan-runner/SKILL.md#title>)","Beta (1)")]
    [InlineData("[Runner](../src/Beta((1))/.agents/skills/plan-runner/SKILL.md \"Title\")","Beta((1))")]
    [InlineData("[p]: ../src/Beta(1)/.agents/skills/plan-runner/SKILL.md\n\n[Runner][p]","Beta(1)")]
    [InlineData("[One](../Other/SKILL.md)[Two](../src/Beta(1)/.agents/skills/plan-runner/SKILL.md)","Beta(1)")]
    [InlineData("[Runner](../src/C%23/.agents/skills/plan-runner/SKILL.md)","C#")]
    [InlineData("[Runner](../src/Beta%20%281%29/.agents/skills/plan-runner/SKILL.md)","Beta (1)")]
    [InlineData(@"[Runner](../src/Beta/.agents/skills/plan\-runner/SKILL.md)","Beta")]
    [InlineData("[Runner](../src/Beta/.agents/skills/plan&#45;runner/SKILL.md)","Beta")]
    [InlineData("[Runner](../src/Beta&lpar;1&rpar;/.agents/skills/plan-runner/SKILL.md)","Beta(1)")]
    [InlineData("[Runner](../src/App/&period;agents&sol;skills/plan-runner/SKILL.md)","App")]
    [InlineData("[Runner](../src/Beta&hopf;/.agents/skills/plan-runner/SKILL.md)","Beta𝕙")]
    [InlineData("[Runner](../src/Beta&lpar;%31&rpar;/.agents/skills/plan-runner/SKILL.md#title)","Beta(1)")]
    [InlineData("[Runner](../src/Beta&num;1/.agents/skills/plan-runner/SKILL.md#title)","Beta#1")]
    [InlineData(@"[Runner](../src/Beta\&lpar;1&rpar;/.agents/skills/plan-runner/SKILL.md)","Beta&lpar;1)")]
    public void MoveIntegrationResolvesDirectTargetsInNamedChildren(string reference,string folder)
    {
        var root = Project();
        var child = Directory.CreateDirectory(Path.Combine(root,"src",folder)).FullName;
        manager.Apply(manager.Plan(child), TestContext.Current.CancellationToken);
        Write(root,".agents/project-profile.md",reference);
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Move(child,"claude-code"));
        Assert.Equal(before,Snapshot(lab));
    }
    [Fact]
    public void MoveIntegrationRetainedCompanionSurvivesModuleRemovalAndReturn()
    {
        const string companion = ".agents/skills/ui-review/references/project-guidance.md";
        var shared = $"[Standards](../../../{Repository.GuideFolder}/standards.md)";
        var root = MixedTools();
        manager.Apply(manager.Plan(root,["wpf"]), TestContext.Current.CancellationToken);
        Write(root,companion,"[Checklist](../../code-review/references/code-review-checks.md)");
        manager.Apply(manager.Plan(root,[]), TestContext.Current.CancellationToken);
        Assert.Null(Read(root,CodexUi));
        var before = Snapshot(lab);
        Assert.Contains(companion,Assert.Throws<InvalidDataException>(() => manager.Move(root,"claude-code")).Message);
        Assert.Equal(before,Snapshot(lab));
        Write(root,companion,shared);
        var reconciled = Snapshot(root);
        manager.Apply(manager.Move(root,"claude-code"), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(root,["wpf"]), TestContext.Current.CancellationToken);
        Assert.NotNull(Read(root,ClaudeUi));
        Assert.NotNull(Read(root,Repository.Shared + "/standards.md"));
        Assert.Equal(shared,Utf8.GetString(Read(root,companion)!));
        manager.Apply(manager.Undo(root), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(root), TestContext.Current.CancellationToken);
        Assert.Equal(reconciled,Snapshot(root));
    }

    [Fact]
    public void MoveIntegrationUnknownLocalEntityRequiresAnUnambiguousDestination()
    {
        const string file = ".claude/commands/translation.md";
        var root = MixedTools();
        manager.Apply(manager.Plan(root), TestContext.Current.CancellationToken);
        Write(root,file,"[Local](../../Beta&hopf;/instructions.md)");
        var before = Snapshot(lab);
        var error = Assert.Throws<InvalidDataException>(() => manager.Move(root,"claude-code"));
        Assert.Contains(file,error.Message);
        Assert.Contains("&hopf;",error.Message);
        Assert.Equal(before,Snapshot(lab));
        Write(root,file,"[Local](../../Beta%F0%9D%95%99/instructions.md) [Other](https://example.org/&hopf;)");
        var reconciled = Snapshot(root);
        manager.Apply(manager.Move(root,"claude-code"), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(root), TestContext.Current.CancellationToken);
        Assert.Equal(reconciled,Snapshot(root));
    }
    [Theory]
    [InlineData(false, "Local instructions.", "@.agents/skills/./plan-runner/SKILL.md")]
    [InlineData(true, "Local instructions.", "@.claude/rules/./praxis.md")]
    [InlineData(false, "First line.\r\nSecond line.", "@.agents/skills/./plan-runner/SKILL.md")]
    [InlineData(true, "First line.\r\nSecond line.", "@.claude/rules/./praxis.md")]
    public void MoveIntegrationKeepsTheBoundaryAfterOwnedInstructions(bool reverse,string original,string reference)
    {
        var path = MixedTools();
        Write(path,"AGENTS.md",original);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (reverse) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var client = reverse ? "codex" : "claude-code";
        var move = manager.Move(path,client);
        var file = Path.Combine(path,"AGENTS.md");
        var active = File.ReadAllText(file);
        Assert.EndsWith("\n",active);
        File.AppendAllText(file,reference + "\n");
        var before = Snapshot(lab);
        Assert.Contains("AGENTS.md",Assert.Throws<InvalidDataException>(() => manager.Move(path,client)).Message);
        if (reverse) Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Throws<InvalidDataException>(() => manager.Apply(move, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        Write(path,"AGENTS.md",active + "@local.md\n");
        var safe = Snapshot(path);
        manager.Apply(manager.Move(path,client), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(safe,Snapshot(path));
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(original + (original.Contains('\r') ? "\r\n" : "\n") + "@local.md\n",File.ReadAllText(file));
    }
    [Theory]
    [InlineData(".claude/commands/translation.md","../../")]
    [InlineData(".claude/skills/creative/SKILL.md","../../../")]
    [InlineData(".claude/rules/personal.md","../../")]
    [InlineData("CLAUDE.md","")]
    [InlineData(".agents/skills/creative/references/project-guidance.md","../../../../")]
    [InlineData(".claude/skills/creative/references/project-guidance.md","../../../../")]
    [InlineData(".codex/skills/creative/references/project-guidance.md","../../../../")]
    [InlineData(".agents/skills/team/creative/references/project-guidance.md","../../../../../")]
    [InlineData(".claude/skills/team/creative/references/project-guidance.md","../../../../../")]
    [InlineData(".codex/skills/team/creative/references/project-guidance.md","../../../../../")]
    public void MoveIntegrationRetainedReaderCanBlockCodexModuleRecovery(string reader,string relative)
    {
        var path = Project();
        const string safe = "[Local](personal.md)";
        Write(path,reader,safe);
        manager.Apply(manager.Plan(path,[]), TestContext.Current.CancellationToken);
        var original = Snapshot(path);
        var change = manager.Plan(path,["wpf"]);
        InterruptAtLock(change);
        Assert.NotNull(Read(path,CodexUi));
        var fresh = new Manager(Bundle.BuiltIn);
        var preview = fresh.Undo(path,true);
        string usesUi = $"[Review]({relative}{CodexUi})";
        Write(path,reader,usesUi);
        var pending = Snapshot(lab);
        var refused = fresh.Undo(path,true);
        Assert.True(refused.Blocked);
        Assert.Contains(reader,refused.Issue);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(preview, TestContext.Current.CancellationToken));
        Assert.Equal(pending,Snapshot(lab));
        Write(path,reader,safe);
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
        fresh.Apply(fresh.Plan(path,["wpf"]), TestContext.Current.CancellationToken);
        Write(path,reader,usesUi);
        Assert.Throws<InvalidDataException>(() => fresh.Plan(path,[]));
        Assert.Throws<InvalidDataException>(() => fresh.Undo(path));
        Write(path,reader,safe);
        fresh.Apply(fresh.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }
    [Theory]
    [InlineData(".agents/skills/team/plan-runner")]
    [InlineData(".codex/skills/plan-runner")]
    [InlineData(".ai/skills/legacy/plan-runner")]
    [InlineData(".github/skills/plan-runner")]
    [InlineData("skills/team/plan-runner")]
    public void MoveIntegrationLegacyCompanionsRemainProjectOwned(string legacy)
    {
        var path = Project();
        var entry = $"{legacy}/SKILL.md";
        var companion = $"{legacy}/references/project-guidance.md";
        Write(path,entry,LegacyEntry("plan-runner"));
        Write(path,$"{legacy}/references/ordinary.md","Old skill instructions.");
        Write(path,companion,"Local policy.");
        Write(path,".agents/project-profile.md",$"[Local rules](../{companion})");
        var original = Snapshot(path);
        var install = manager.Plan(path);
        Assert.DoesNotContain(install.Changes,c => c.Path == companion);
        Assert.Equal(2,install.LegacyFileCount);
        manager.Apply(install, TestContext.Current.CancellationToken);
        Assert.Null(Read(path,entry));
        Assert.Null(Read(path,$"{legacy}/references/ordinary.md"));
        Assert.Equal("Local policy.",Utf8.GetString(Read(path,companion)!));
        var active = Snapshot(path);
        string relative = Path.GetRelativePath(Path.GetDirectoryName(Path.Combine(path,companion))!,Path.Combine(path,Runner)).Replace('\\','/');
        Write(path,companion,$"[Runner]({relative})");
        Assert.Contains(companion,Assert.Throws<InvalidDataException>(() => manager.Move(path,"claude-code")).Message);
        Write(path,companion,"Local policy.");
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        Assert.Equal("Local policy.",Utf8.GetString(Read(path,companion)!));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(active,Snapshot(path));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        Write(path,companion,"Updated local policy.");
        new Manager(Bundle.BuiltIn).Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal("Updated local policy.",Utf8.GetString(Read(path,companion)!));
        Write(path,companion,"Local policy.");
        Assert.Equal(original,Snapshot(path));
    }
    [Theory]
    [InlineData(".claude/skills/team/creative/references/project-guidance.md")]
    [InlineData(".claude/skills/creative/references/project-guidance.md")]
    [InlineData(".agents/skills/team/creative/references/project-guidance.md")]
    [InlineData(".codex/skills/team/creative/references/project-guidance.md")]
    [InlineData(".ai/skills/team/creative/references/project-guidance.md")]
    [InlineData(".github/skills/team/creative/references/project-guidance.md")]
    [InlineData("skills/team/creative/references/project-guidance.md")]
    public void MoveIntegrationCopiedRuleInPersonalCompanionBlocksReturnAndRecovery(string file)
    {
        var path = Project();
        Write(path,file,"Personal notes.");
        Write(path,file.Replace("references/project-guidance.md","SKILL.md"),LegacyEntry("creative"));
        Write(path,"CLAUDE.md","@" + file);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var active = Snapshot(path);
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var rule = Utf8.GetString(Read(path,ClaudeRule)!);
        var prior = manager.Undo(path);
        var back = manager.Move(path,"codex");
        Write(path,file,rule);
        var conflict = Snapshot(lab);
        Assert.Contains(file,manager.Inspect(path).Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Move(path,"codex"));
        Assert.Throws<InvalidDataException>(() => manager.Undo(path));
        Assert.Throws<InvalidDataException>(() => manager.Apply(back, TestContext.Current.CancellationToken));
        Assert.Throws<InvalidDataException>(() => manager.Apply(prior, TestContext.Current.CancellationToken));
        Assert.True(manager.Uninstall(path).Blocked);
        Assert.Equal(conflict,Snapshot(lab));
        Write(path,file,"Personal notes.");
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(active,Snapshot(path));
        var move = manager.Move(path,"claude-code");
        InterruptAtLock(move);
        var fresh = new Manager(Bundle.BuiltIn);
        var preview = fresh.Undo(path,true);
        Write(path,file,rule);
        var pending = Snapshot(lab);
        Assert.True(fresh.Undo(path,true).Blocked);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(preview, TestContext.Current.CancellationToken));
        Assert.Equal(pending,Snapshot(lab));
        Write(path,file,"Personal notes.");
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Null(fresh.Inspect(path).Conflict);
        Assert.Equal(active,Snapshot(path));
    }
    [Theory]
    [InlineData(".agents/skills/plan-runner",false,false)]
    [InlineData(".agents/skills/team/plan-runner",false,true)]
    [InlineData(".ai/skills/team/plan-runner",true,false)]
    [InlineData(".codex/skills/old-plan",true,true)]
    [InlineData(".github/skills/old-plan",false,false)]
    [InlineData("skills/team/plan-runner",false,true)]
    public void AdoptionRequiresRetainedReferencesToSurviveTheArchive(string legacy,bool profile,bool uninstall)
    {
        var path = Project();
        var entry = $"{legacy}/SKILL.md";
        var companion = $"{legacy}/references/project-guidance.md";
        var support = $"{legacy}/references/ordinary.md";
        const string control = ".agents/project-profile.md";
        Write(path,entry,LegacyEntry("plan-runner"));
        Write(path,support,"Original engineering checklist");
        Write(path,companion,"Project standards");
        Write(path,control,$"[Rules](../{companion})");
        var reader = profile ? control : companion;
        var safe = Utf8.GetString(Read(path,reader)!);
        var reference = profile ? $"[Required](../{support})" : "[Required](ordinary.md)";
        var preview = manager.Plan(path);
        Write(path,reader,reference);
        var before = Snapshot(lab);
        var problem = Assert.Throws<InvalidDataException>(() => manager.Plan(path));
        Assert.Contains(reader,problem.Message);
        Assert.Contains(support,problem.Message);
        Assert.Throws<InvalidDataException>(() => manager.Apply(preview, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
        Write(path,reader,safe);
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Assert.Null(Read(path,support));
        var active = Snapshot(path);
        var removal = uninstall ? manager.Uninstall(path) : manager.Undo(path);
        InterruptAtLock(removal);
        var fresh = new Manager(Bundle.BuiltIn);
        var recover = fresh.Undo(path,true);
        Write(path,reader,reference);
        var pending = Snapshot(lab);
        Assert.True(fresh.Undo(path,true).Blocked);
        Assert.Throws<InvalidDataException>(() => fresh.Apply(recover, TestContext.Current.CancellationToken));
        Assert.Equal(pending,Snapshot(lab));
        Write(path,reader,safe);
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(active,Snapshot(path));
        fresh.Apply(uninstall ? fresh.Uninstall(path) : fresh.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }

    [Fact]
    public void AdoptionAllowsAReplacedReferenceAndArchivesOnlyUnreferencedSupport()
    {
        var path = Project();
        Write(path,Runner,LegacyEntry("plan-runner"));
        Write(path,".agents/skills/plan-runner/references/ordinary.md","Old checklist");
        Write(path,".agents/skills/plan-runner/references/project-guidance.md","[Runner](../SKILL.md)");
        var original = Snapshot(path);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Assert.NotNull(Read(path,Runner));
        Assert.Null(Read(path,".agents/skills/plan-runner/references/ordinary.md"));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }
    [Theory]
    [InlineData("CLAUDE.md")]
    [InlineData(".claude/commands/personal.md")]
    [InlineData(".claude/skills/team/creative/SKILL.md")]
    [InlineData(".agents/skills/creative/SKILL.md")]
    [InlineData(".codex/skills/team/creative/references/project-guidance.md")]
    [InlineData(".github/skills/creative/SKILL.md")]
    [InlineData("skills/writing.md")]
    public void AdoptionChecksBothClientsForRetainedReadersOfTheArchive(string reader)
    {
        var path = Project();
        const string entry = ".codex/skills/team/old-plan/SKILL.md";
        const string support = ".codex/skills/team/old-plan/old.md";
        Write(path,entry,LegacyEntry("plan-runner") + "\n[Old instructions](old.md)");
        Write(path,support,"Private legacy package");
        var directory = Path.GetDirectoryName(Path.Combine(path,reader))!;
        var target = Path.GetRelativePath(directory,Path.Combine(path,support)).Replace('\\','/');
        Write(path,reader,"[Practice](" + target + ")");
        var before = Snapshot(lab);
        Assert.Contains(reader,Assert.Throws<InvalidDataException>(() => manager.Plan(path)).Message);
        Assert.Equal(before,Snapshot(lab));
        Write(path,reader,"Personal instructions");
        var original = Snapshot(path);
        const string profile = ".agents/project-profile.md";
        Write(path,profile,$"[New kit]({Repository.GuideFolder}/start.md)");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Assert.Null(Read(path,support));
        // Adoption can make an absent target available. Removal may not break
        // that now-live reference; the user must first reconcile it.
        Assert.True(manager.Undo(path).Blocked);
        File.Delete(Path.Combine(path,profile));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }
}
