using Praxis.Engine;
using System.IO;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

public sealed partial class InstallerTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RenamedSourceAndItsChildrenAreProtectedAtScanAndApply(bool child)
    {
        var source = Project("Renamed");
        var target = child ? Project("Renamed/child") : source;
        var neighbor = Project("Neighbor");
        var stale = manager.Plan(target);
        Write(source,"Praxis.slnx","<Solution/>");
        Write(source,"src/Praxis.Engine/Praxis.Engine.csproj","<Project/>");
        var before = Snapshot(lab);
        Assert.Equal([neighbor],Projects.Discover([lab], [source,target,neighbor], cancellation: TestContext.Current.CancellationToken).Projects);
        Assert.Throws<InvalidDataException>(() => manager.Plan(target));
        Assert.Throws<InvalidDataException>(() => manager.Apply(stale, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void UnapprovedLockGuideOrSkillChangesInvalidateTheDevelopmentPin()
    {
        var root = Repository.Root;
        var lockFile = Read(root,LockPath)!;
        var pin = Decode<Pin>(lockFile);
        var copy = Project();
        foreach (var path in pin.Files.Keys.Append(LockPath).Append(ProfilePath).Append("docs/Verification.md"))
        {
            var target = Path.Combine(copy,path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(Path.Combine(root,path),target);
        }
        Assert.Contains("9 skills",Trials.DevelopmentPin.Verify(copy));
        foreach (var path in new[] {LockPath,ProfilePath,DomainEntry,"docs/Verification.md"})
        {
            var file = Path.Combine(copy,path);
            if (path == ProfilePath) Write(copy,path,Utf8.GetString(Read(root,path)!).Replace("explicit","disabled"));
            else if (path == "docs/Verification.md") File.Delete(file);
            else File.AppendAllText(file," ");
            Assert.Throws<InvalidDataException>(() => Trials.DevelopmentPin.Verify(copy));
            File.Copy(Path.Combine(root,path),file,true);
        }
    }

    [Fact]
    public void KitRebuildIsExactAndCannotOverwriteAChangedRelease()
    {
        var root = Repository.Root;
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        var one = Path.Combine(lab,"one");
        var two = Path.Combine(lab,"two");
        var history = Run(root,"dotnet",builder,"history","code-review");
        Assert.Contains("2 files",history);
        Assert.Contains(manager.Kit.Version,history);
        Run(root,"dotnet",builder,"verify",manager.Kit.Version);
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(root,"dotnet",builder,"verify",NextRelease));
        Run(root,"dotnet",builder,"kit",one);
        Run(root,"dotnet",builder,"kit",two);
        Assert.Equal(Snapshot(one),Snapshot(two));
        Assert.Equal(Snapshot(Path.Combine(root,"kits",manager.Kit.Version)),Snapshot(two));
        Write(one,"guidance/policy.md","Different");
        var changed = Snapshot(one);
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(root,"dotnet",builder,"kit",one));
        Assert.Equal(changed,Snapshot(one));
        Assert.Throws<InvalidDataException>(() => Bundle.Open(Path.Combine(one,"manifest.json")));
    }

    [Fact]
    public void PassiveKitRejectsExecutableOrUnknownSourceAndCyclicModules()
    {
        var root = Repository.Root;
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        foreach (var name in Directory.GetFiles(Path.Combine(root,"framework"),"*",SearchOption.AllDirectories)
            .Append(Path.Combine(root,"LICENSE")))
            Write(lab,Path.GetRelativePath(root,name),File.ReadAllText(name));
        var output = Path.Combine(lab,"kit");
        Run(lab,"dotnet",builder,"kit",output);
        var original = Snapshot(output);
        Write(lab,"framework/skills/plan-runner/run.exe","unregistered");
        void Refused()
        {
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"freeze"));
            Assert.False(Directory.Exists(Path.Combine(lab,"kits")));
            Assert.Equal(original,Snapshot(output));
        }
        Refused();
        File.Delete(Path.Combine(lab,"framework/skills/plan-runner/run.exe"));
        var catalog = Decode<Catalog>(Read(lab,"framework/catalog.json")!);
        catalog.Modules["core"] = catalog.Modules["core"] with { Requires = ["wpf"] };
        File.WriteAllBytes(Path.Combine(lab,"framework/catalog.json"),Encode(catalog));
        Refused();
    }
}

internal static class Repository
{
    public static string Root { get; } = FindRoot();
    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName,"Praxis.slnx"))) return dir.FullName;
        throw new DirectoryNotFoundException("Missing Praxis source.");
    }
}
