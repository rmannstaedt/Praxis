using Praxis.Engine;
using System.IO;
using System.Xml.Linq;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Verifies source and packaging protections so development edits cannot change published kits.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData("changed")]
    [InlineData("missing")]
    [InlineData("additional")]
    public void KitHistoryRefusesAChangedArchivedSkillDirectory(string difference)
    {
        var source = Path.Combine(Repository.Root,"kits");
        var copy = Path.Combine(lab,"kits");
        foreach (var file in Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories))
        {
            var target = Path.Combine(copy,Path.GetRelativePath(source,file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file,target);
        }
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        var intact = Run(lab,"dotnet",builder,"history","code-review");
        Assert.Contains("2 files",intact);
        var skill = Path.Combine(copy,manager.Kit.Version,"skills","code-review");
        var checklist = Path.Combine(skill,"references","code-review-checks.md");
        var extra = Path.Combine(skill,"references","extra.md");
        var bytes = File.ReadAllBytes(checklist);
        if (difference == "changed") File.AppendAllText(checklist,"Fixture change.");
        else if (difference == "missing") File.Delete(checklist);
        else File.WriteAllText(extra,"Unindexed supporting file.");
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"history","code-review"));
        Assert.Contains(difference == "changed" ? "Different contents" : "Different file inventory",error.Message);
        File.Delete(extra);
        File.WriteAllBytes(checklist,bytes);
        Assert.Equal(intact,Run(lab,"dotnet",builder,"history","code-review"));
    }

    [Theory]
    [InlineData("framework/skills")]
    [InlineData("kits/1.6.2")]
    [InlineData("releases/1.7.3")]
    public void ReleaseFoldersAreProtectedAtScanAndApply(string relative)
    {
        var source = Project("Renamed");
        var target = Project("Renamed/" + relative);
        var neighbor = Project("Neighbor");
        var stale = manager.Plan(target);
        Write(source,"Praxis.slnx","<Solution/>");
        Write(source,"src/Praxis.Engine/Praxis.Engine.csproj","<Project/>");
        var before = Snapshot(lab);
        Assert.Equal([neighbor,source],Projects.Discover([lab], [source,target,neighbor], cancellation: TestContext.Current.CancellationToken).Projects);
        Assert.Throws<InvalidDataException>(() => manager.Plan(target));
        Assert.Throws<InvalidDataException>(() => manager.Apply(stale, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void InvalidLockGuideOrSkillChangesInvalidateTheDevelopmentPin()
    {
        var root = Repository.Root;
        var copy = Project();
        CopyDevelopmentSetup(copy);
        _ = DevelopmentPin.Verify(copy);
        foreach (var path in new[] {LockPath,ProfilePath,DomainEntry,"docs/Verification.md"})
        {
            var file = Path.Combine(copy,path);
            if (path == ProfilePath) Write(copy,path,Utf8.GetString(Read(root,path)!).Replace("explicit","disabled"));
            else if (path == "docs/Verification.md") File.Delete(file);
            else File.AppendAllText(file," ");
            Assert.Throws<InvalidDataException>(() => DevelopmentPin.Verify(copy));
            File.Copy(Path.Combine(root,path),file,true);
        }
        manager.Apply(manager.PlanSkills(copy,["code-review"],[CodingTools.Codex]),TestContext.Current.CancellationToken);
        Assert.Contains("Development settings",Assert.Throws<InvalidDataException>(() => DevelopmentPin.Verify(copy)).Message);
    }

    [Fact]
    public void ManagerUpgradesAndRollsBackItsOwnCheckoutUsingTheProjectReceipt()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var source = Project("Praxis source");
        Write(source,ProfilePath,File.ReadAllText(Path.Combine(Repository.Root,ProfilePath)));
        Write(source,"docs/Verification.md",File.ReadAllText(Path.Combine(Repository.Root,"docs/Verification.md")));
        Write(source,"Praxis.slnx","<Solution/>");
        Write(source,"src/Praxis.Engine/Praxis.Engine.csproj","<Project/>");
        string[] retained = ["framework/payload.md","kits/1.6.2/manifest.json","releases/Setup.txt"];
        foreach (var path in retained) Write(source,path,"Retained release material.");
        var pinned = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.2","manifest.json")));
        pinned.Apply(pinned.PlanSkills(source,pinned.Kit.Skills,[CodingTools.Codex]),cancellation);
        var before = Snapshot(source);
        var installed = Pin.Read(Read(source,LockPath))!;
        Assert.Equal([source],Projects.Discover([lab],cancellation:cancellation).Projects);
        Assert.Null(manager.Inspect(source).Conflict);
        Assert.False(pinned.Plan(source).CanApply);
        var upgrade = manager;
        var preview = upgrade.Plan(source);
        Assert.True(preview.CanApply,preview.Issue);
        upgrade.Apply(preview,cancellation);
        Assert.StartsWith($"Verified {upgrade.Kit.Version},",DevelopmentPin.Verify(source));
        Assert.All(retained,path => Assert.Equal("Retained release material.",Utf8.GetString(Read(source,path)!)));
        Assert.False(upgrade.Plan(source).CanApply);
        upgrade.Apply(upgrade.Undo(source),cancellation);
        Assert.StartsWith($"Verified {installed.FrameworkVersion},",DevelopmentPin.Verify(source));
        Assert.Equal(before,Snapshot(source));
    }

    [Fact]
    public void DevelopmentCheckoutMatchesFrameworkReceipt() =>
        Assert.StartsWith("Verified ",DevelopmentPin.Verify(Repository.Root));

    private static void CopyDevelopmentSetup(string destination)
    {
        var source = Repository.Root;
        var pin = Pin.Read(Read(source,LockPath))!;
        foreach (var path in pin.Files.Keys.Append(LockPath).Append(ProfilePath).Append("docs/Verification.md"))
        {
            var target = Path.Combine(destination,path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(Path.Combine(source,path),target);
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
        Run(root,"dotnet",builder,"kit",one);
        Run(root,"dotnet",builder,"kit",two);
        var authoringVersion = Bundle.Open(Path.Combine(two,"manifest.json")).Version;
        Run(root,"dotnet",builder,"verify",authoringVersion);
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(root,"dotnet",builder,"verify","0.0.1"));
        Assert.Equal(Snapshot(one),Snapshot(two));
        Assert.Equal(Snapshot(Path.Combine(root,"kits",authoringVersion)),Snapshot(two));
        Write(one,"guidance/policy.md","Different");
        var changed = Snapshot(one);
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(root,"dotnet",builder,"kit",one));
        Assert.Equal(changed,Snapshot(one));
        Assert.Throws<InvalidDataException>(() => Bundle.Open(Path.Combine(one,"manifest.json")));
    }

    [Fact]
    public void KitRebuildPreservesSchemaOneArchiveBytes()
    {
        var archived = Path.Combine(Repository.Root,"kits","1.7.3");
        foreach (var source in Directory.EnumerateFiles(archived,"*",SearchOption.AllDirectories))
        {
            var name = Path.GetRelativePath(archived,source);
            if (name == "manifest.json") continue;
            var target = Path.Combine(lab,"framework",name);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(source,target);
        }
        var output = Path.Combine(lab,"rebuilt");
        Run(lab,"dotnet",Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll"),"kit",output);
        Assert.Equal(Snapshot(archived),Snapshot(output));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PackagePublicationKeepsVerifiedReleaseAcrossRefusalAndExplicitReplacement(bool previousNames)
    {
        const string version = "1.7.3";
        const string setup = "PraxisManager-" + version + "-x64.exe";
        var target = Path.Combine(lab,"releases",version);
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        string[] names = [setup,"LICENSE","YamlDotNet-LICENSE.txt","Praxis User Manual.pdf","Praxis Administrator Guide.pdf"];
        string[] oldNames = [..names[..3],"Praxis-User-Manual.pdf","Praxis-Administrators-Guide.pdf"];
        string Stage(string folder,string content,string[] files)
        {
            var path = Directory.CreateDirectory(Path.Combine(lab,folder)).FullName;
            foreach (var name in files) Write(path,name,content);
            Write(path,"SHA256SUMS.txt",string.Join('\n',files.Select(name => $"{Hash(Read(path,name)!)}  {name}")));
            return path;
        }

        var original = Stage("original","First verified build.",previousNames ? oldNames : names);
        if (previousNames)
        {
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"publish-manager",original,target,setup,"false"));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            Directory.Move(original,target);
        }
        else Run(lab,"dotnet",builder,"publish-manager",original,target,setup,"false");
        var before = Snapshot(target);
        var next = Stage("next","Revised build.",names);
        var after = Snapshot(next);
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"publish-manager",next,target,setup,"false"));
        Assert.Equal(before,Snapshot(target));
        using (File.Open(Path.Combine(target,"SHA256SUMS.txt"),FileMode.Open,FileAccess.Read,FileShare.None))
            Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"publish-manager",next,target,setup,"true"));
        Assert.Equal(before,Snapshot(target));
        Run(lab,"dotnet",builder,"publish-manager",next,target,setup,"true");
        Assert.Equal(after,Snapshot(target));
        var retained = Directory.GetDirectories(Path.GetDirectoryName(target)!,version+".previous-*").Single();
        Assert.Equal(before,Snapshot(retained));
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"clean-manager-work",target,version));
        Assert.Equal(after,Snapshot(target));
    }

    [Fact]
    public void PassiveKitRejectsExecutableOrUnknownSourceAndCyclicModules()
    {
        var root = Repository.Root;
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        foreach (var name in Directory.GetFiles(Path.Combine(root,"framework"),"*",SearchOption.AllDirectories))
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
        Write(lab,"framework/skills/plan-runner/references/project-guidance.md","Project-owned content.");
        Refused();
        File.Delete(Path.Combine(lab,"framework/skills/plan-runner/references/project-guidance.md"));
        var entry = Path.Combine(lab,"framework/skills/plan-runner/SKILL.md");
        var text = File.ReadAllText(entry);
        File.AppendAllText(entry,"\n[Missing notes](references/notes.md)\n");
        Refused();
        File.WriteAllText(entry,text);
        var catalog = Decode<Catalog>(Read(lab,"framework/catalog.json")!);
        catalog.Modules["core"] = catalog.Modules["core"] with { Requires = ["wpf"] };
        File.WriteAllBytes(Path.Combine(lab,"framework/catalog.json"),Encode(catalog));
        Refused();
    }
}

// Locates the solution and version metadata to anchor assertions in the current checkout.
internal static class Repository
{
    public static string Root { get; } = FindRoot();
    public static Version ManagerVersion { get; } = ReadManagerVersion();

    public static string BundleVersion { get; } =
        XDocument.Load(Path.Combine(Root,"Directory.Build.props")).Descendants("FrameworkVersion").Single().Value;

    // The compatibility run also builds Manager with the original 1.7.9 default.
    internal static string GuideFolder => BundleVersion == "1.7.9" ? "framework" : "guidance";
    internal static string Shared => ".agents/" + GuideFolder;

    public static string BundleId => BundleVersion switch
    {
        "1.7.9" => "960E7705A64510198B53B18A9C66A8E08AD66D2EC4E893F76507A6D9A5431AFF",
        "1.8.0" => "5C7901CD4752A509A5AFA3533E4D3713B86F9BBD80947F3A96CF101FE715E11F",
        "1.8.1" => "BB799F697075CB96C5B843A6B318C142D9592C52CE6867D7C51C9999BA2EC2F9",
        _ => throw new InvalidDataException("Record the reviewed bundle identity before changing the default.")
    };

    private static Version ReadManagerVersion()
    {
        var properties = XDocument.Load(Path.Combine(Root,"Directory.Build.props"));
        var version = Version.Parse(properties.Descendants("Version").Single().Value);
        return new(version.Major,version.Minor,version.Build,0);
    }

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName,"Praxis.slnx"))) return dir.FullName;
        throw new DirectoryNotFoundException("Missing Praxis source.");
    }
}
