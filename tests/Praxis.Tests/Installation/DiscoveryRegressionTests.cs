using System.IO;
using Praxis.Engine;
using Xunit;

namespace Praxis.Tests;

// Reproduces Codex's observed discovery of a skill inside a protected directory without running a client.
public sealed partial class InstallerTests
{
    const string OtherSkillDirectory = ".agents/skills/other";
    const string OtherSkillEntry = OtherSkillDirectory + "/SKILL.md";

    [Fact]
    public void CodexOrdinarySkillOffersExplicitAdoptionWithoutChangingFilesOrHistory()
    {
        var path = DiscoveryFixture("plan-runner",false);
        var before = Snapshot(lab);
        var preview = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex]);

        Assert.True(preview.CanApply,preview.Issue);
        Assert.Contains(preview.Changes,change => change.Path == OtherSkillEntry && change.Kind == Change.Archive);
        Assert.Contains(preview.Changes,change => change.Path == Runner && change.After != null);
        AssertDiscoveryUnchanged(path,before);

        Assert.ThrowsAny<OperationCanceledException>(() => manager.Apply(preview,new CancellationToken(true)));
        AssertDiscoveryUnchanged(path,before);
    }

    [Fact]
    public void CodexProtectedSkillPreventsCompetingActivationWithoutClaimingItsFiles()
    {
        var path = DiscoveryFixture("plan-runner",true);
        var before = Snapshot(lab);
        try
        {
            var preview = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex]);
            Assert.False(preview.CanApply,"A second plan-runner would be visible to Codex.");
            Assert.True(NamesProtectedSkill(preview.Issue) || preview.Changes.Any(change =>
                change.Kind == Change.Conflict && NamesProtectedSkill(change.Path)),
                "The conflict must identify the competing source or its protected location.");
            Assert.DoesNotContain(preview.Changes,change => NamesProtectedSkill(change.Path) &&
                change.Kind != Change.Conflict && change.Kind != Change.Unchanged);
            // Cancel the refused proposal without sending any approval to the writer.
        }
        catch (InvalidDataException refusal)
        {
            Assert.True(NamesProtectedSkill(refusal.Message),refusal.Message);
        }
        finally
        {
            AssertDiscoveryUnchanged(path,before);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CodexUnrelatedSkillIsNotClaimedOrMistakenForCompetingActivation(bool marked)
    {
        var path = DiscoveryFixture("story-drafts",marked);
        var before = Snapshot(lab);
        var preview = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex]);

        Assert.True(preview.CanApply,preview.Issue);
        Assert.Contains(preview.Changes,change => change.Path == Runner && change.After != null);
        Assert.DoesNotContain(preview.Changes,change => NamesProtectedSkill(change.Path));
        AssertDiscoveryUnchanged(path,before);
    }

    [Fact]
    public void CodexPreparedPreviewCannotApplyAfterProtectedCompetingSkillAppears()
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Discovery project")).FullName;
        Write(path,".agents/skills/notes/SKILL.md",LegacyEntry("notes"));
        var preview = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex]);
        Assert.True(preview.CanApply,preview.Issue);

        Write(path,OtherSkillEntry,LegacyEntry("plan-runner"));
        MarkOtherSkill(path);
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(() => manager.Apply(preview,TestContext.Current.CancellationToken));
        AssertDiscoveryUnchanged(path,before);
    }

    string DiscoveryFixture(string name,bool marked)
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Discovery project")).FullName;
        Write(path,OtherSkillEntry,LegacyEntry(name));
        if (marked) MarkOtherSkill(path);
        return path;
    }

    static void MarkOtherSkill(string root)
    {
        // The marker is inside the skill directory, not the selected project root.
        // Use the ordinary on-disk boundary marker to keep these checks independent of Git and client executables.
        var git = Path.Combine(root,OtherSkillDirectory,".git");
        Directory.CreateDirectory(Path.Combine(git,"objects"));
        Directory.CreateDirectory(Path.Combine(git,"refs","heads"));
        Write(root,OtherSkillDirectory + "/.git/HEAD","ref: refs/heads/main\n");
    }

    static bool NamesProtectedSkill(string? text) =>
        text?.Replace('\\','/').Contains(OtherSkillDirectory,StringComparison.OrdinalIgnoreCase) == true;

    void AssertDiscoveryUnchanged(string path,string[] before)
    {
        Assert.Equal(before,Snapshot(lab));
        Assert.False(Directory.Exists(Manager.History(path)));
        Assert.False(Directory.Exists(Path.Combine(path,".praxis-history")));
    }
}
