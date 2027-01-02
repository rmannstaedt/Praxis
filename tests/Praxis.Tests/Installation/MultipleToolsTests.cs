using System.IO;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Covers combined clients so shared guidance survives integration changes.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData("1.7.2")]
    [InlineData("1.7.6")]
    [InlineData("1.7.7")]
    public void AddClaudeWithoutOriginalHistoryAndRecoverOrRollBack(string installedVersion)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var source = Project();
        var installed = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits",installedVersion,"manifest.json")));
        installed.Apply(installed.PlanSkills(source,["plan-runner"],[CodingTools.Codex]),cancellation);
        byte[] guidance = [..LegacySkills.WithRouting("# Project instructions\r\n"u8.ToArray(),installed.Kit.Data.SchemaVersion,CodingTools.Codex),.."\r\nBuild before release.\r\n"u8];
        File.WriteAllBytes(Path.Combine(source,"AGENTS.md"),guidance);
        var project = Project("Project without history");
        foreach (var file in Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories))
        {
            var target = Path.Combine(project,Path.GetRelativePath(source,file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file,target,true);
        }
        var initial = Snapshot(project);
        Assert.False(manager.Inspect(project).HasOriginalInstallationHistory);

        var preview = manager.ChangeTools(project,CodingTools.Supported);
        Assert.True(preview.CanApply,preview.Issue);
        Assert.Equal(Operation.Move,preview.Operation);
        Assert.True(preview.RequiresIndividualReview);
        Assert.Equal(installedVersion,preview.Installed);
        Assert.Equal(manager.Kit.Version,preview.Target);
        Assert.Equal(["plan-runner"],preview.TargetSkills);
        Assert.Equal(initial,Snapshot(project));
        Assert.Throws<InterruptedWrite>(() => manager.Execute(preview,(phase,index) =>
        {
            if (phase == "published" && preview.Changes[index].Path == ClaudeRunner) throw new InterruptedWrite();
        },cancellation));
        var fresh = new Manager(manager.Kit);
        Assert.True(fresh.Inspect(project).Recovery);
        fresh.Apply(fresh.Undo(project,true),cancellation);
        Assert.Equal(initial,Snapshot(project));

        fresh.Apply(fresh.ChangeTools(project,CodingTools.Supported),cancellation);
        var info = fresh.Inspect(project);
        Assert.Equal(manager.Kit.Version,info.Version);
        Assert.Equal(CodingTools.Supported,info.InstalledTools);
        Assert.False(info.HasOriginalInstallationHistory);
        Assert.Null(info.Issue);
        Assert.Null(info.Conflict);
        Assert.Equal([..LegacySkills.WithRouting("# Project instructions\r\n"u8.ToArray(),Bundle.BuiltIn.Data.SchemaVersion,[..CodingTools.Supported]),
            .."\r\nBuild before release.\r\n"u8],File.ReadAllBytes(Path.Combine(project,"AGENTS.md")));
        fresh.Apply(fresh.Undo(project),cancellation);
        Assert.Equal(initial,Snapshot(project));
        Assert.False(fresh.Inspect(project).HasOriginalInstallationHistory);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MultipleToolsShareGuidanceAndKeepReversibleRoutes(bool adoptTogether)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var path = MixedTools();
        var original = Snapshot(path);
        var requested = new[] { CodingTools.ClaudeCode,CodingTools.Codex };
        manager.Apply(manager.Plan(path,tools:adoptTogether ? requested : [CodingTools.Codex]),cancellation);
        if (!adoptTogether)
            manager.Apply(manager.ChangeTools(path,requested),cancellation);
        var both = Snapshot(path);
        var pin = InstalledPin(path);
        var info = manager.Inspect(path);
        Assert.Equal([CodingTools.Codex,CodingTools.ClaudeCode],info.InstalledTools);
        Assert.Null(info.Conflict);
        Assert.False(manager.Plan(path).CanApply);
        Assert.NotNull(Read(path,Runner));
        Assert.NotNull(Read(path,ClaudeRunner));
        Assert.NotNull(Read(path,ClaudeRule));
        Assert.Equal(pin.Package.Integrations[0].Shared,pin.Package.Integrations[1].Shared);
        Assert.DoesNotContain(ClaudeRunner,pin.Package.Integrations[0].Shared);
        Assert.Contains(Repository.Shared + "/start.md",pin.Package.Integrations[0].Shared);
        Assert.Contains("Claude Code uses `.claude/skills/`",Utf8.GetString(Read(path,"AGENTS.md")!));

        var preview = manager.ChangeTools(path,[CodingTools.ClaudeCode]);
        Assert.Equal([CodingTools.Codex,CodingTools.ClaudeCode],preview.SourceTools);
        Assert.Equal([CodingTools.ClaudeCode],preview.TargetTools);
        manager.Apply(preview,cancellation);
        Assert.Null(Read(path,Runner));
        Assert.NotNull(Read(path,ClaudeRunner));
        Assert.Equal("Local requirements.",Utf8.GetString(Read(path,Companion)!));
        manager.Apply(manager.Undo(path),cancellation);
        Assert.Equal(both,Snapshot(path));
        manager.Apply(manager.Uninstall(path),cancellation);
        Assert.Equal(original,Snapshot(path));
    }

    [Fact]
    public void MultipleToolsRecoverInterruptedAdditionAndKeepOriginalClient()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var path = MixedTools();
        manager.Apply(manager.Plan(path,tools:[CodingTools.ClaudeCode]),cancellation);
        var active = Snapshot(path);
        var pending = manager.ChangeTools(path,[CodingTools.Codex,CodingTools.ClaudeCode]);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(pending,(phase,index) =>
        {
            if (phase == "published" && pending.Changes[index].Path == Runner) throw new InterruptedWrite();
        },cancellation));
        var fresh = new Manager(Bundle.BuiltIn);
        Assert.True(fresh.Inspect(path).Recovery);
        fresh.Apply(fresh.Undo(path,true),cancellation);
        Assert.Equal(active,Snapshot(path));
    }
}
