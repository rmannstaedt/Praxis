using System.IO;
using Praxis.Engine;
using Xunit;

namespace Praxis.Tests;

// Exercises client-specific ancestor and child visibility using ordinary on-disk skill fixtures.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData("codex",true,false,true)]
    [InlineData("codex",true,true,true)]
    [InlineData("codex",false,false,false)]
    [InlineData("codex",false,true,false)]
    [InlineData("claude-code",false,false,true)]
    [InlineData("claude-code",false,true,true)]
    [InlineData("codex",true,false,true,"src/skills/app")]
    [InlineData("codex",true,true,true,"src/skills/app")]
    [InlineData("codex",true,true,true,"skills/app")]
    [InlineData("claude-code",false,true,true,"src/skills/app")]
    public void RelatedSkillsFollowClientDiscovery(string tool,bool git,bool childFirst,bool conflict,string childPath = "app")
    {
        var root = Directory.CreateDirectory(Path.Combine(lab,"Route parent")).FullName;
        var child = Directory.CreateDirectory(Storage.Resolve(root,childPath)).FullName;
        if (git)
        {
            Directory.CreateDirectory(Path.Combine(root,".git","refs","heads"));
            Write(root,".git/HEAD","ref: refs/heads/main\n");
        }
        string folder = tool == "codex" ? ".agents/skills" : ".claude/skills";
        // The selected folder has no existing local install. Only the other root supplies the name.
        var selected = childFirst ? root : child;
        var other = childFirst ? child : root;
        string source = folder + "/foreign/SKILL.md";
        Write(other,source,LegacyEntry("plan-runner"));
        var before = Snapshot(lab);
        if (conflict)
        {
            var error = Assert.Throws<InvalidDataException>(() => manager.PlanSkills(selected,["plan-runner"],[tool]));
            Assert.Contains(other,error.Message,StringComparison.OrdinalIgnoreCase);
            Assert.Contains(selected,error.Message,StringComparison.OrdinalIgnoreCase);
            Assert.Contains("plan-runner",error.Message,StringComparison.Ordinal);
        }
        else Assert.True(manager.PlanSkills(selected,["plan-runner"],[tool]).CanApply);
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DifferentClientAndDisjointNamesDoNotConflict(bool distinctClient)
    {
        var root = Directory.CreateDirectory(Path.Combine(lab,"Route parent")).FullName;
        var child = Directory.CreateDirectory(Path.Combine(root,"app")).FullName;
        Directory.CreateDirectory(Path.Combine(root,".git","refs","heads"));
        Write(root,".git/HEAD","ref: refs/heads/main\n");
        Write(root,distinctClient ? ".claude/skills/foreign/SKILL.md" : ".agents/skills/foreign/SKILL.md",
            LegacyEntry(distinctClient ? "plan-runner" : "story-drafts"));
        var before = Snapshot(lab);
        var preview = manager.PlanSkills(child,["plan-runner"],[CodingTools.Codex]);
        Assert.True(preview.CanApply,preview.Issue);
        Assert.Equal(before,Snapshot(lab));
    }

    [Theory]
    [InlineData("codex")]
    [InlineData("claude-code")]
    public void NestedGitBoundaryExcludesOuterAndNestedSkill(string tool)
    {
        var root = Directory.CreateDirectory(Path.Combine(lab,"Route parent")).FullName;
        var child = Directory.CreateDirectory(Path.Combine(root,"inner")).FullName;
        foreach (var dir in new[] {root,child})
        {
            Directory.CreateDirectory(Path.Combine(dir,".git","refs","heads"));
            Write(dir,".git/HEAD","ref: refs/heads/main\n");
        }
        string folder = tool == "codex" ? ".agents/skills" : ".claude/skills";
        Write(root,folder + "/foreign/SKILL.md",LegacyEntry("plan-runner"));
        Assert.True(manager.PlanSkills(child,["plan-runner"],[tool]).CanApply);
        File.Delete(Path.Combine(root,folder,"foreign","SKILL.md"));
        Write(child,folder + "/foreign/SKILL.md",LegacyEntry("plan-runner"));
        Assert.True(manager.PlanSkills(root,["plan-runner"],[tool]).CanApply);
    }

    [Fact]
    public void ProtectedUnrelatedCodexSkillProducesAdvisoryVisibilityWarning()
    {
        var path = DiscoveryFixture("story-drafts",true);
        var preview = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex]);
        Assert.True(preview.CanApply,preview.Issue);
        Assert.Contains(preview.RouteWarnings,warning => NamesProtectedSkill(warning));
    }

    [Theory]
    [InlineData(".claude/skills/plan-runner/SKILL.md",true)]
    [InlineData(".claude/skills/group/plan-runner/SKILL.md",false)]
    [InlineData(".agents/skills/.hidden/plan-runner/SKILL.md",false)]
    public void NativeAliasesAndHiddenSkillsFollowObservedRules(string location,bool conflict)
    {
        var root = Directory.CreateDirectory(Path.Combine(lab,"alias")).FullName;
        string tool = location.StartsWith(".claude/",StringComparison.Ordinal) ? CodingTools.ClaudeCode : CodingTools.Codex;
        Write(root,location,LegacyEntry(tool == CodingTools.ClaudeCode ? "personal-name" : "plan-runner"));
        var child = Directory.CreateDirectory(Path.Combine(root,"app")).FullName;
        if (tool == CodingTools.Codex)
        {
            Directory.CreateDirectory(Path.Combine(root,".git","refs","heads"));
            Write(root,".git/HEAD","ref: refs/heads/main\n");
        }
        if (conflict)
            Assert.Throws<InvalidDataException>(() => manager.PlanSkills(child,["plan-runner"],[tool]));
        else Assert.True(manager.PlanSkills(child,["plan-runner"],[tool]).CanApply);
    }

    [Fact]
    public void EmptyOverrideDoesNotPreventFirstInstallWithoutManagedRouting()
    {
        var path = Project();
        Write(path,"AGENTS.override.md","");
        Assert.True(manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex]).CanApply);
    }

    [Fact]
    public void UnreadableUnownedInstructionsAreAdvisory()
    {
        var path = Project();
        File.WriteAllBytes(Path.Combine(path,"AGENTS.override.md"),[0xff,0xff]);
        var preview = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex]);
        Assert.True(preview.CanApply);
        Assert.Contains(preview.RouteWarnings,warning => warning.Contains("AGENTS.override.md",StringComparison.Ordinal));
    }
}
