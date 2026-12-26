using System.IO;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Covers combined clients so shared guidance survives integration changes.
public sealed partial class InstallerTests
{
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
        Assert.Contains(".agents/framework/start.md",pin.Package.Integrations[0].Shared);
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

    [Fact]
    public void ModuleDetectionFindsRelevantEvidenceWithoutUsingBuildOrNestedProjectFiles()
    {
        var path = Project();
        Write(path,"App.csproj","<Project><PropertyGroup><UseWPF>true</UseWPF></PropertyGroup><ItemGroup><PackageReference Include=\"Microsoft.Data.Sqlite\" /></ItemGroup></Project>");
        Write(path,"Earlier.cs","using Microsoft.Data.Sqlite;");
        Write(path,"Storage/Save.cs","File.Replace(staged, destination, backup);");
        Write(path,"obj/Generated.cs","WebApplication.CreateBuilder(args);");
        Write(path,"Other/.git","gitdir: C:\\separate-git");
        Write(path,"Other/Foreign.cs","using Microsoft.Data.SqlClient;");
        var original = Snapshot(path);
        var found = ModuleDetection.Inspect(path,TestContext.Current.CancellationToken);
        Assert.Equal(["dotnet","durable-files","sqlite","wpf"],found.Select(item => item.Module));
        Assert.Contains(found,item => item is { Module: "durable-files", Path: "Storage/Save.cs" });
        Assert.Contains(found,item => item is { Module: "sqlite", Path: "App.csproj" });
        var modules = Bundle.BuiltIn.ResolveModules(found.Select(item => item.Module));
        Assert.Contains("ui",modules);
        Assert.Contains("database",modules);
        Assert.Equal(original,Snapshot(path));
    }

    [Fact]
    public void ModuleDetectionReachesPersistenceAfterWideSourceTreesAndLargeFiles()
    {
        var path = Project();
        for (int i = 0; i < 220; i++)
            Write(path,$"src/Application/View{i}.cs","class View {}");
        const string persistence = "src/Infrastructure/Implementation/Runtime/State/Jobs/JsonJobStore.cs";
        Write(path,persistence,new string(' ',132000) + "File.WriteAllText(path, serializedJob);");
        var result = ModuleDetection.Inspect(path,TestContext.Current.CancellationToken);
        Assert.Contains(result,item => item is { Module: "durable-files", Path: persistence });
    }
}
