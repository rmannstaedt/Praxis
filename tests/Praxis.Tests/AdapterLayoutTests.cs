using Praxis.Engine;
using System.IO;
using System.Text.RegularExpressions;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Checks client-specific placement so routing changes cannot strand skills.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData(false,8)]
    [InlineData(true,9)]
    public void AdapterLayoutHasReversibleEntriesAndSharedControls(bool wpf,int expected)
    {
        var kit = manager.Kit;
        var original = Package.Select(kit,wpf ? ["wpf"] : []);
        var first = Pin.Create(original);
        var next = AdapterLayout.Prepare(kit,original,"claude-code");
        var target = Pin.Create(next.Package,first);
        var shared = original.Integrations.Single().Shared;
        Assert.Equal(shared,next.Package.Integrations.Single().Shared);
        foreach (var path in shared) Assert.Equal(kit.Files[path],next.Contents[path]);
        Assert.Equal(expected,next.Package.Integrations.Single().Entries.Count(p => p.EndsWith("/SKILL.md")));
        Assert.Equal(first.ProjectId,target.ProjectId);
        Assert.Equal(first.AdoptionId,target.AdoptionId);
        Assert.Equal(first.ManifestId,target.ManifestId);
        Assert.Equal(first.Modules,target.Modules);
        Assert.DoesNotContain(next.Contents.Keys,p => p.StartsWith(".agents/skills/"));
        var root = Project();
        foreach (var file in next.Contents)
        {
            Assert.Equal(next.Package.Files[file.Key],Hash(file.Value));
            Assert.Equal(next.Package.Files[file.Key],TextHash(file.Value));
            var path = Path.Combine(root,file.Key);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path,file.Value);
        }
        foreach (var path in next.Package.Integrations.Single().Entries)
        {
            var text = Utf8.GetString(next.Contents[path]);
            var folder = Path.GetDirectoryName(Path.GetFullPath(path,root))!;
            foreach (Match match in Regex.Matches(text,@"\]\(([^)#]+)\)"))
                Assert.True(File.Exists(Path.GetFullPath(match.Groups[1].Value,folder)),path + " " + match.Value);
            if (path.EndsWith("/SKILL.md"))
            {
                var name = Path.GetFileName(folder);
                var expectedPath = ".agents/skills/" + name + "/references/project-guidance.md";
                Write(root,expectedPath,"Apply local rules for " + name);
                var companion = Regex.Match(text,@"sibling companion named in the shared guidance resolves to `([^`]+)`");
                Assert.True(companion.Success);
                var resolved = Path.GetFullPath(companion.Groups[1].Value,folder);
                Assert.Equal(Path.GetFullPath(expectedPath,root),resolved);
                Assert.Equal("Apply local rules for " + name,File.ReadAllText(resolved));
                Assert.False(next.Contents.ContainsKey(expectedPath));
            }
        }
        var reverse = AdapterLayout.Prepare(kit,Decode<Package>(Encode(target.Package)),"codex");
        Assert.Equal(Encode(first),Encode(Pin.Create(reverse.Package,target)));
        foreach (var file in reverse.Contents) Assert.Equal(kit.Files[file.Key],file.Value);
    }

    [Fact]
    public void AdapterLayoutRefusesUnknownSourceOrDestinationOrReleaseSubstitution()
    {
        var kit = manager.Kit;
        var original = Package.Select(kit,["wpf"]);
        Assert.Throws<InvalidDataException>(() => AdapterLayout.Prepare(kit,original,"unknown"));
        Assert.Throws<InvalidDataException>(() => AdapterLayout.Prepare(kit,original,"codex"));
        Assert.Throws<InvalidDataException>(() => AdapterLayout.Prepare(Bundle.Open(NextKit()),original,"claude-code"));
        var changed = original with { Integrations = [original.Integrations.Single() with { Id = "unsupported" }] };
        Assert.Throws<InvalidDataException>(() => AdapterLayout.Prepare(kit,changed,"claude-code"));
        var claude = AdapterLayout.Prepare(kit,original,"claude-code");
        claude.Package.Files[claude.Package.Integrations.Single().Entries[0]] = Hash("different"u8.ToArray());
        Assert.Throws<InvalidDataException>(() => AdapterLayout.Prepare(kit,claude.Package,"codex"));
    }
}
