using System.IO;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises explicit skill selections through the writer, receipt reader and history.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData(CodingTools.Codex)]
    [InlineData(CodingTools.ClaudeCode)]
    [InlineData("codex+claude-code")]
    public void SkillSelectionKeepsLocalSkillsAndInstallsAllStandards(string clients)
    {
        var path = Project();
        string[] tools = clients.Split('+');
        const string local = ".agents/skills/ui-review/SKILL.md";
        const string companion = ".agents/skills/code-review/references/project-guidance.md";
        Write(path,local,"---\nname: ui-review\ndescription: Customer workflow\n---\nLocal workflow.");
        Write(path,companion,"Local requirements.");
        var original = Snapshot(path);
        var preview = manager.PlanSkills(path,["code-review"],tools);
        Assert.Equal(original,Snapshot(path));
        Assert.Equal(["code-review"],preview.TargetSkills);
        Assert.DoesNotContain(preview.Changes,change => change.Path == local || change.Path == companion);
        manager.Apply(preview,TestContext.Current.CancellationToken);

        var fresh = new Manager(Bundle.BuiltIn);
        Assert.True(fresh.Inspect(path).UsesSkillSelection);
        Assert.Equal(["code-review"],fresh.Inspect(path).InstalledSkills);
        var installed = InstalledPin(path);
        var standards = Bundle.BuiltIn.Data.Files.Where(entry =>
            entry.Path?.StartsWith(Repository.Shared + "/",StringComparison.Ordinal) == true);
        Assert.NotEmpty(standards);
        Assert.All(standards,entry => Assert.Equal(entry.Sha256,TextHash(Read(path,entry.Path!))));
        Assert.All(tools,tool => Assert.NotNull(Read(path,AdapterLayout.Destination(
            ".agents/skills/code-review/references/code-review-checks.md",tool))));
        Assert.DoesNotContain(local,installed.Files.Keys);
        Assert.False(fresh.PlanSkills(path,["code-review"],tools).CanApply);
        var prior = Snapshot(path);

        fresh.Apply(fresh.PlanSkills(path,[],tools),TestContext.Current.CancellationToken);
        Assert.Empty(fresh.Inspect(path).InstalledSkills);
        Assert.All(standards,entry => Assert.Equal(entry.Sha256,TextHash(Read(path,entry.Path!))));
        Assert.NotNull(Read(path,local));
        Assert.NotNull(Read(path,companion));
        fresh.Apply(fresh.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(prior,Snapshot(path));
        fresh.Apply(fresh.Uninstall(path),TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(path));
    }

    [Fact]
    public void LegacyProjectChoicesTransitionWithoutOverridingProjectVerificationOrUndo()
    {
        var path = Project();
        Write(path,ProfilePath,ProfileText);
        Write(path,"docs/Verify.md","Project-specific verification.");
        manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken);
        var old = Snapshot(path);
        Assert.False(manager.Inspect(path).UsesSkillSelection);
        var preview = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        Assert.Equal(["code-review"],preview.TargetSkills);
        manager.Apply(preview,TestContext.Current.CancellationToken);
        Assert.Equal(ProfileText,Utf8.GetString(Read(path,ProfilePath)!));
        Assert.Equal(["code-review"],manager.Inspect(path).InstalledSkills);
        Assert.NotNull(Read(path,Repository.Shared + "/modules/sqlserver.md"));
        manager.Apply(manager.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(old,Snapshot(path));
    }

    [Fact]
    public void DowngradeKeepsTheAvailableSelectionsAndRestoresThePreviousReceipt()
    {
        var path = Project();
        var cancellation = TestContext.Current.CancellationToken;
        manager.Apply(manager.PlanSkills(path,["refactor-planning"],[CodingTools.ClaudeCode]),cancellation);
        Assert.Null(Read(path,".claude/skills/implementation-plan/SKILL.md"));
        var current = Snapshot(path);

        var previous = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.2","manifest.json")));
        var downgrade = previous.DowngradeSkills(path);
        Assert.Equal(["refactor-planning"],downgrade.TargetSkills);
        previous.Apply(downgrade,cancellation);
        Assert.NotNull(Read(path,".agents/framework/modules/sqlserver.md"));
        Assert.Equal(["refactor-planning"],previous.Inspect(path).InstalledSkills);
        Assert.Null(previous.Inspect(path).Conflict);
        previous.Apply(previous.Undo(path),cancellation);
        Assert.Equal(current,Snapshot(path));
    }
}
