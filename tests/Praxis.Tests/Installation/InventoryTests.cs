using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Checks checkout discovery and cancellation during inventory reads.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData("pom.xml")]
    [InlineData("build.gradle")]
    [InlineData("build.gradle.kts")]
    [InlineData("settings.gradle")]
    [InlineData("settings.gradle.kts")]
    public void JavaIndicatorsSuggestMarkerlessRoots(string indicator)
    {
        var root = Path.Combine(lab,"java");
        Write(root,indicator,"");
        Write(root,"nested/pom.xml","");
        var cancellation = TestContext.Current.CancellationToken;
        Assert.Equal([root],Projects.Discover([lab],cancellation:cancellation).Projects);
        Assert.Contains(indicator,EnvironmentDetection.Inspect(root,cancellation:cancellation).ProjectFiles);
        Assert.Contains(Path.Combine(root,"nested"),Projects.Discover([lab],[Path.Combine(root,"nested")],cancellation:cancellation).Projects);
    }

    [Theory]
    [InlineData(".agents/skills","Codex")]
    [InlineData(".codex/skills","Codex")]
    [InlineData(".claude/skills","Claude Code")]
    public void MeaningfulNativeSkillsSuggestMarkerlessRoots(string folder,string client)
    {
        var root = Path.Combine(lab,"native");
        var empty = Path.Combine(lab,"empty");
        Directory.CreateDirectory(Path.Combine(empty,folder,"unused"));
        Write(root,folder+"/local/SKILL.md","---\nname: local\ndescription: Local work\n---\nLocal instructions.\n");
        var cancellation = TestContext.Current.CancellationToken;
        Assert.Equal([root],Projects.Discover([lab],cancellation:cancellation).Projects);
        Assert.Contains(EnvironmentDetection.Inspect(root,cancellation:cancellation).Environments,e => e.Integration == client && e.Evidence.Contains(folder));
        Assert.Empty(EnvironmentDetection.Inspect(empty,cancellation:cancellation).Environments);
    }

    [Fact]
    public void RouteAndEnvironmentInventoryCanStopAfterInspectionStarts()
    {
        var path = Project();
        Write(path,".claude/commands/one.md","First local command.");
        Write(path,".claude/commands/group/two.md","Second local command.");
        Write(path,".example/tool.txt","Local tool marker.");
        var before = Snapshot(lab);
        using var routes = new CancellationTokenSource();
        using var entries = IntegrationRoutes.Entries(path,".claude/commands",true,routes.Token).GetEnumerator();
        Assert.True(entries.MoveNext());
        routes.Cancel();
        Assert.Equal(routes.Token,Assert.Throws<OperationCanceledException>(() => entries.MoveNext()).CancellationToken);

        using var environment = new CancellationTokenSource();
        IEnumerable<EnvironmentMarker> Markers()
        {
            yield return new("Example","Test",[".example/tool.txt"]);
            environment.Cancel();
            yield return new("Second","Test",[".example/second.txt"]);
        }
        Assert.Equal(environment.Token,Assert.Throws<OperationCanceledException>(() =>
            EnvironmentDetection.Inspect(path,Markers(),environment.Token)).CancellationToken);
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void InventorySupportsManualRootsOverlapsExclusionsAndCancellation()
    {
        var top = Project("Area/Common");
        var nested = Directory.CreateDirectory(Path.Combine(top,"sub","Common")).FullName;
        var unknown = Directory.CreateDirectory(Path.Combine(lab,"Custom project")).FullName;
        Write(unknown,"AGENTS.md","Shared");
        var skipped = Path.Combine(lab,"missing");
        Write(lab,"Praxis-Lab/ignored/Test.sln","");
        Write(lab,"node_modules/generator/package.json","{}");
        Write(lab,"Tools/pyproject.toml","");
        Write(lab,"System/Cargo.toml","");
        Write(lab,"Web/package.json","{}");
        var before = Snapshot(lab);
        var scan = Projects.Discover([lab,top,skipped,lab], [top,nested,unknown,unknown,Path.Combine(lab,"Praxis-Lab","ignored")], cancellation: TestContext.Current.CancellationToken);
        Assert.Equal(6,scan.Projects.Length);
        Assert.Equal(2,scan.Projects.Count(p => Path.GetFileName(p) == "Common"));
        Assert.Contains(nested,scan.Projects);
        Assert.Contains(unknown,scan.Projects);
        Assert.Contains(scan.Skipped,p => p.Contains(skipped));
        Assert.Contains(scan.Skipped,p => p.Contains("Praxis-Lab"));
        Assert.DoesNotContain(top,Projects.Discover([lab], [nested], [top], TestContext.Current.CancellationToken).Projects);
        Assert.Throws<OperationCanceledException>(() => Projects.Discover([lab],cancellation:new CancellationToken(true)));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void SharedInstructionsAreInconclusiveAndMixedEvidenceDoesNotActivateAnAdapter()
    {
        var path = Project();
        Write(path,"AGENTS.md","Shared");
        Directory.CreateDirectory(Path.Combine(path,".claude/CLAUDE.md"));
        Write(path,".codex/agents","Not a directory");
        var row = new ProjectRow(manager,path);
        Assert.Equal("Shared only",row.Detected);
        Assert.Null(row.Info.Integration);
        Write(path,".codex/config.toml","do not parse this file");
        Write(path,".claude/settings.json","not a JSON file");
        Write(path,"CLAUDE.md","local rules");
        Write(path,".extra/tool.txt","unrecognised");
        var before = Snapshot(lab);
        var evidence = EnvironmentDetection.Inspect(path,[new("Example","Test",[".extra/tool.txt"])],TestContext.Current.CancellationToken);
        Assert.Equal(["Codex","Claude Code","Example"],evidence.Environments.Select(m => m.Integration));
        Assert.Equal(2,evidence.Environments[1].Evidence.Length);
        Assert.Throws<InvalidDataException>(() => EnvironmentDetection.Inspect(path,[new("Tool","Test",["../other"])],
            TestContext.Current.CancellationToken));
        var mixed = new ProjectRow(manager,path);
        Assert.Null(mixed.Info.Integration);
        Assert.Contains("OpenAI",mixed.EvidenceText);
        Assert.Contains("Anthropic",mixed.EvidenceText);
        Assert.Contains("Model unknown",mixed.EvidenceText);
        Assert.Equal(before,Snapshot(lab));
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var installed = new ProjectRow(manager,path);
        Assert.Equal("codex",installed.Info.Integration);
        Assert.Equal("Codex + Claude Code",installed.Detected);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(lab).Where(f => !f.StartsWith(".test-profile")));
    }

    [Fact]
    public void ANewerPinIsInspectedWithoutPlanningADowngrade()
    {
        var path = Project();
        var next = new Manager(Bundle.Open(NextKit()));
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var row = new ProjectRow(next,path);
        Assert.True(row.IsUpdate);
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        var before = Snapshot(lab);
        var current = new ProjectRow(manager,path);
        Assert.Equal(next.Kit.Version,current.Installed);
        Assert.Equal("Newer installed",current.Status);
        Assert.False(current.IsUpdate);
        Assert.False(ReviewItem.Prepare(next,row,Operation.Update).Ready);
        Assert.True(ReviewItem.Prepare(manager,current,Operation.Rollback).Ready);
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void MissingDriveAndAnUnreadablePinDoNotHideHealthyProjects()
    {
        var path = Project("Readable");
        var blocked = Project("Busy");
        manager.Apply(manager.Plan(blocked), TestContext.Current.CancellationToken);
        var absent = Enumerable.Range('D',23).Select(c => $"{(char)c}:\\").Except(
            DriveInfo.GetDrives().Select(d => d.Name),StringComparer.OrdinalIgnoreCase).FirstOrDefault();
        var missing = absent == null ? Path.Combine(lab,"absent") : Path.Combine(absent,Guid.NewGuid().ToString("N"));
        var before = Snapshot(lab);
        using (File.Open(Path.Combine(blocked,LockPath),FileMode.Open,FileAccess.Read,FileShare.None))
        {
            var scan = Projects.Discover([missing,lab], cancellation: TestContext.Current.CancellationToken);
            Assert.Contains(scan.Skipped,item => item.Contains(missing));
            Assert.Contains(path,scan.Projects);
            Assert.Contains(blocked,scan.Projects);
            var row = new ProjectRow(manager,blocked);
            Assert.Equal("Check project",row.Status);
            Assert.Equal("Unknown",row.Installed);
            Assert.False(row.CanEdit);
        }
        Assert.Equal("Standards update",new ProjectRow(manager,blocked).Status);
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void InventoryRediscoverPendingRemovalWithoutAProjectMarker(bool uninstall)
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Plain")).FullName;
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (uninstall) manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var removal = uninstall ? manager.Uninstall(path) : manager.Undo(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(removal, (phase,index) =>
        {
            if (phase == "parked" && removal.Changes[index].Path == LockPath) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Assert.Null(Read(path,LockPath));
        Assert.Null(Read(path,Policy));
        var pending = Snapshot(lab);
        var fresh = new Manager(Bundle.BuiltIn);
        foreach (var scan in new[]{ path,lab })
        {
            var root = Assert.Single(Projects.Discover([scan], cancellation: TestContext.Current.CancellationToken).Projects);
            var row = new ProjectRow(fresh,root);
            Assert.Equal("Interrupted",row.Status);
            Assert.True(ReviewItem.Prepare(fresh,row,Operation.Recover).Ready);
            Assert.Equal(pending,Snapshot(lab));
        }
        fresh.Apply(fresh.Undo(path,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
        fresh.Apply(fresh.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Empty(Projects.Discover([lab], cancellation: TestContext.Current.CancellationToken).Projects);
    }

    [Fact]
    public void InventoryUsesExplicitRootAndReportsPendingRecoveryBeforeInstall()
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Unrecognised")).FullName;
        Assert.Throws<InterruptedWrite>(() => manager.Execute(manager.Plan(path), (phase,index) =>
        {
            if (phase == "published" && index == 2) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var before = Snapshot(lab);
        Assert.Single(Projects.Discover([lab], [path], cancellation: TestContext.Current.CancellationToken).Projects);
        var row = new ProjectRow(manager,path);
        Assert.Equal("Interrupted",row.Status);
        Assert.True(ReviewItem.Prepare(manager,row,Operation.Recover).Ready);
        Assert.False(ReviewItem.Prepare(manager,row,Operation.Update).Ready);
        Assert.Equal(before,Snapshot(lab));
        manager.Apply(manager.Undo(path,true), TestContext.Current.CancellationToken);
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,
        ExactSpelling=true,SetLastError=true)]
    private static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFileW(string path,int access,int share,
        IntPtr security,int mode,int flags,IntPtr template);

    [Fact]
    public void AFolderThatCannotBeListedIsReportedAndCanBeRetried()
    {
        var path = Project("Healthy");
        var busy = Directory.CreateDirectory(Path.Combine(lab,"Busy")).FullName;
        Write(busy,"Busy.sln","");
        var before = Snapshot(lab);
        using (var held = CreateFileW(busy,1,0,IntPtr.Zero,3,0x02000000,IntPtr.Zero))
        {
            Assert.False(held.IsInvalid);
            var partial = Projects.Discover([lab], cancellation: TestContext.Current.CancellationToken);
            Assert.Equal([path],partial.Projects);
            Assert.Contains(partial.Skipped,item => item.Contains(busy));
        }
        var fresh = Projects.Discover([lab], cancellation: TestContext.Current.CancellationToken);
        Assert.Empty(fresh.Skipped);
        Assert.Equal([busy,path],fresh.Projects);
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void ModelHintsAreBoundedToKnownTopLevelSettings()
    {
        var path = Project();
        Write(path,".codex/config.toml","# comment\nmodel = 'example-coder' # local\n[profile]\nmodel='nested'");
        Write(path,".claude/settings.json","""{"model":"example-chat","env":{"model":"hidden"}}""");
        Write(path,".claude/settings.local.json","""{"model":"a\nnested"}""");
        var before = Snapshot(lab);
        var row = new ProjectRow(manager,path);
        Assert.Equal(["example-coder","example-chat"],row.Evidence.Models.Select(m => m.Name));
        Assert.Contains("example-coder · .codex/config.toml",row.EvidenceText);
        Assert.DoesNotContain("hidden",row.EvidenceText);
        Assert.DoesNotContain("nested",row.EvidenceText);
        Assert.Contains("unknown",row.EvidenceText);
        Assert.Equal(before,Snapshot(lab));
        Write(path,".codex/config.toml","model='one'\nmodel='two'");
        Write(path,".claude/settings.json","""{"model":"one","model":"two"}""");
        Assert.Empty(EnvironmentDetection.Inspect(path,cancellation:TestContext.Current.CancellationToken).Models);
        Write(path,".codex/config.toml","model='one'\n#" + new string('a',66000));
        Assert.Empty(EnvironmentDetection.Inspect(path,cancellation:TestContext.Current.CancellationToken).Models);
    }

    [Fact]
    public void InventoryKeepsDistinctWorktreesAndExplicitExternalRootsReadOnly()
    {
        var main = Project("Area/Common");
        var area = Path.GetDirectoryName(main)!;
        var linked = Path.Combine(area,"Work trees","Common");
        Run(main,"git","-c","core.hooksPath=NUL","worktree","add","--orphan","-b","other",linked);
        var outside = Directory.CreateDirectory(Path.Combine(lab,"Separate","Custom")).FullName;
        manager.Apply(manager.Plan(main), TestContext.Current.CancellationToken);
        Write(linked,".claude/CLAUDE.md","local rules");
        Write(outside,"AGENTS.md","shared");
        var before = Snapshot(lab);
        var result = Projects.Discover([area,main,linked], [outside,linked], cancellation: TestContext.Current.CancellationToken);
        Assert.Empty(result.Skipped);
        Assert.Equal(3,result.Projects.Length);
        var rows = result.Projects.Select(root => new ProjectRow(manager,root)).ToDictionary(row => row.Root);
        Assert.Equal("Shared only",rows[outside].Detected);
        Assert.Equal("Claude Code",rows[linked].Detected);
        Assert.Null(rows[linked].Info.Version);
        Assert.Equal(manager.Kit.Version,rows[main].Installed);
        Assert.NotEqual(rows[main].Info.CheckoutToken,rows[linked].Info.CheckoutToken);
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void MissingPinWithResidualFilesCannotAppearClean()
    {
        var path = Project();
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        var pin = Read(path,LockPath)!;
        File.Delete(Path.Combine(path,LockPath));
        var before = Snapshot(lab);
        var row = new ProjectRow(manager,path);
        Assert.Equal("Unknown",row.Installed);
        Assert.Equal("Check project",row.Status);
        Assert.Contains("lock",row.Message);
        Assert.False(ReviewItem.Prepare(manager,row,Operation.Update).Ready);
        Assert.Equal(before,Snapshot(lab));
        File.WriteAllBytes(Path.Combine(path,LockPath),pin);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal("Not installed",new ProjectRow(manager,path).Installed);
        Write(path,Runner,LegacyEntry("plan-runner"));
        var adoption = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Update);
        Assert.True(adoption.Preview!.CanApply);
        Assert.True(adoption.AffectsLocalWorkflows);
        Assert.True(adoption.Ready);
    }

    [Fact]
    public void OptionalLinkedMarkerCannotHideInterruptedProject()
    {
        var path = Project();
        var other = Project("Separate");
        Write(path,".codex/config.toml","model='local'");
        Write(other,"settings.json","{}");
        Assert.Throws<InterruptedWrite>(() => manager.Execute(manager.Plan(path), (phase,index) =>
        {
            if (phase == "published" && index == 1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Junction.Create(Path.Combine(path,".claude"),other);
        try
        {
            var before = Snapshot(other);
            var row = new ProjectRow(manager,path);
            Assert.Equal("Interrupted",row.Status);
            Assert.Equal("Codex",row.Detected);
            Assert.Contains(".claude",row.EvidenceText);
            var recovery = ReviewItem.Prepare(manager,row,Operation.Recover);
            Assert.True(recovery.Ready,recovery.Detail);
            manager.Apply(recovery.Preview!, TestContext.Current.CancellationToken);
            Assert.Equal(before,Snapshot(other));
            Assert.False(manager.Inspect(path).Recovery);
        }
        finally { Directory.Delete(Path.Combine(path,".claude")); }
    }

    [Fact]
    public void InventoryCanUpgradeFromLegacySelectionsWhenAStandardsDocumentIsRetired()
    {
        var path = Project("Requires services");
        var other = Project("Compatible");
        Write(path,ProfilePath,ProfileText.Replace("wpf","services"));
        Write(other,ProfilePath,ProfileText.Replace("wpf","core"));
        foreach (var project in new[] {path,other})
        {
            Write(project,"docs/Verify.md","unused");
            manager.Apply(manager.Plan(project), TestContext.Current.CancellationToken);
        }
        var next = new Manager(Bundle.Open(NextKit(true)));
        var rows = new[] {new ProjectRow(next,path),new ProjectRow(next,other)};
        Assert.All(rows,row => Assert.Equal("Update available",row.Status));
        Assert.Equal([path,other],rows.Where(row => row.IsUpdate).Select(row => row.Root));
        var before = Snapshot(path);
        var review = ReviewItem.Prepare(next,rows[0],Operation.Update);
        Assert.True(review.Ready,review.Detail);
        Assert.Equal(rows[0].Info.InstalledSkills,review.Preview!.TargetSkills);
        Assert.Contains(review.Preview.Changes,change =>
            change.Path == Repository.Shared + "/modules/services.md" && change.Kind == Change.Retire);
        Assert.Equal(before,Snapshot(path));
        next.Apply(review.Preview,TestContext.Current.CancellationToken);
        Assert.Null(Read(path,".agents/framework/modules/services.md"));
        Assert.NotNull(Read(path,".agents/framework/modules/sqlserver.md"));
        Assert.Equal(ProfileText.Replace("wpf","services"),Utf8.GetString(Read(path,ProfilePath)!));
        next.Apply(next.Undo(path),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
        Assert.True(ReviewItem.Prepare(next,rows[1],Operation.Update).Ready);
        Assert.Equal("Standards update",new ProjectRow(manager,other).Status);
        Assert.False(manager.Plan(other).CanApply);
    }
}
