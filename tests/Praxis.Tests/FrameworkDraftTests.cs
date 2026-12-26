using System.IO;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Verifies editing and publication preserve source releases and honour the reviewed inventory.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData("codex")]
    [InlineData("claude-code")]
    [InlineData("codex+claude-code")]
    public void FrameworkDraftAddsAndRetiresSkillsAndRollbackWorksWithoutTheKit(string selected)
    {
        var tools = selected.Split('+');
        var project = Project("Project");
        const string retired = ".agents/skills/code-review/SKILL.md";
        const string added = ".agents/skills/release-sanity/SKILL.md";
        const string local = ".agents/skills/code-review/references/project-guidance.md";
        Write(project,local,"Project-owned companion.");
        manager.Apply(manager.Plan(project,["ui"],tools),TestContext.Current.CancellationToken);
        var original = Snapshot(project);
        var sourceId = Bundle.BuiltIn.Id;
        var library = Directory.CreateDirectory(Path.Combine(lab,"Framework library")).FullName;
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,library);
        var skill = Path.Combine(draft.Folder,"skills","code-review");
        Directory.Delete(skill,true);
        WriteDraftSkill(draft.Folder,"release-sanity");
        File.AppendAllText(Path.Combine(draft.Folder,"skills","plan-runner","SKILL.md"),"\nConfirm the staged versions.\n");
        draft.SetSkillModule("release-sanity","ui");
        var review = draft.Review("1.7.2");
        Assert.Contains(new DraftChange("skills/code-review/SKILL.md",Change.Retire),review.Changes);
        Assert.Contains(new DraftChange("skills/release-sanity/SKILL.md",Change.Add),review.Changes);
        Assert.Contains(new DraftChange("skills/plan-runner/SKILL.md",Change.Update),review.Changes);
        var release = review.Save();
        Assert.Equal(Path.Combine(library,"1.7.2","manifest.json"),release.Source);
        Assert.Equal(release.Id,review.Save().Id);
        Assert.Equal(sourceId,Bundle.BuiltIn.Id);
        Assert.Equal("ui",FrameworkInventory.SkillModules(release.Data.Modules)["release-sanity"]);
        Assert.Throws<InvalidDataException>(() => manager.Plan(draft.Folder));
        Assert.Throws<InvalidDataException>(() => manager.Plan(Path.GetDirectoryName(release.Source)!));

        var next = new Manager(Bundle.Open(release.Source!));
        string retiredPath = AdapterLayout.Destination(retired,tools[0]);
        var previousBytes = Read(project,retiredPath)!;
        Write(project,retiredPath,"Local edit to a managed skill.");
        var conflict = next.Plan(project,["ui"],tools);
        Assert.True(conflict.Blocked);
        Assert.Contains(conflict.Changes,change => change.Path == retiredPath && change.Kind == Change.Conflict);
        File.WriteAllBytes(Resolve(project,retiredPath),previousBytes);
        var preview = next.Plan(project,["ui"],tools);
        Assert.True(preview.CanApply,preview.Issue);
        next.Apply(preview,TestContext.Current.CancellationToken);
        Assert.False(next.Plan(project,["ui"],tools).CanApply);
        foreach (var tool in tools)
        {
            Assert.NotNull(Read(project,AdapterLayout.Destination(added,tool)));
            Assert.Null(Read(project,AdapterLayout.Destination(retired,tool)));
        }
        Assert.Equal("Project-owned companion.",Utf8.GetString(Read(project,local)!));

        // The freshly opened Manager needs only the receipt and local history to roll back.
        Directory.Move(Path.GetDirectoryName(release.Source!)!,Path.Combine(library,"Archived elsewhere"));
        Assert.Equal("1.7.2",manager.Inspect(project).Version);
        Assert.Equal("1.7.1",manager.Inspect(project).UndoVersion);
        var undo = manager.Undo(project);
        Assert.True(undo.CanApply,undo.Issue);
        manager.Apply(undo,TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(project));
    }

    [Fact]
    public void FrameworkDraftResumesBesideAnExistingReleaseAndRefusesStaleReviewOrVersionReplacement()
    {
        var library = Directory.CreateDirectory(Path.Combine(lab,"Framework library")).FullName;
        var initial = FrameworkDraft.Create(Bundle.BuiltIn,library);
        var baseline = initial.Review("1.7.2").Save();
        Assert.Equal(library,FrameworkDraft.SiblingParent(baseline));
        var sourceFiles = Snapshot(Path.GetDirectoryName(baseline.Source!)!);
        var draft = FrameworkDraft.Create(baseline,library);
        Assert.Equal(Path.Combine(library,"1.7.2-draft"),draft.Folder);
        WriteDraftSkill(draft.Folder,"release-sanity");
        draft.SetSkillModule("release-sanity","ui");
        var reopened = FrameworkDraft.Create(baseline,library);
        Assert.Equal(draft.Folder,reopened.Folder);
        Assert.Contains(reopened.ReadSkills(),skill => skill.Name == "release-sanity");
        Assert.Contains(new DraftSkill("release-sanity","ui"),reopened.ReadSkills());
        var selectionReview = reopened.Review("1.7.3");
        draft.SetSkillModule("release-sanity","core");
        Assert.Contains("draft changed",Assert.Throws<InvalidDataException>(() => selectionReview.Save()).Message,StringComparison.OrdinalIgnoreCase);
        var review = reopened.Review("1.7.3");
        Write(reopened.Folder,"skills/release-sanity/references/checklist.md","Edited after review.");
        Assert.Contains("draft changed",Assert.Throws<InvalidDataException>(() => review.Save()).Message,StringComparison.OrdinalIgnoreCase);
        Assert.False(Directory.Exists(review.ReleaseFolder));
        var confirmed = reopened.Review("1.7.3").Save();
        Write(reopened.Folder,"skills/release-sanity/references/checklist.md","Different published content.");
        var change = reopened.Review("1.7.3");
        Assert.Contains("already has different contents",Assert.Throws<InvalidDataException>(() => change.Save()).Message);
        Assert.Equal(confirmed.Id,Bundle.Open(confirmed.Source!).Id);
        Assert.Equal(sourceFiles,Snapshot(Path.GetDirectoryName(baseline.Source!)!));
    }

    [Fact]
    public void FrameworkDraftRefusesDanglingLinksAndUnsupportedFiles()
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        WriteDraftSkill(draft.Folder,"release-sanity");
        File.Delete(Path.Combine(draft.Folder,"skills","release-sanity","references","checklist.md"));
        Assert.Throws<InvalidDataException>(() => draft.Review("1.7.2"));
        WriteDraftSkill(draft.Folder,"release-sanity");
        Write(draft.Folder,"skills/release-sanity/check.ps1","Write-Output 'Unmanaged fixture'");
        Assert.Contains("supporting Markdown",Assert.Throws<InvalidDataException>(() =>
            draft.Review("1.7.2")).Message);
        Assert.False(Directory.Exists(Path.Combine(lab,"1.7.2")));
    }

    [Fact]
    public void DraftSkillDoesNotTakeOverAnExistingLocalSkillWithTheSameDeclaredName()
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        WriteDraftSkill(draft.Folder,"release-sanity");
        var next = new Manager(draft.Review("1.7.2").Save());
        var project = Project("Project with local skill");
        Write(project,".codex/skills/local-runner/SKILL.md","---\nname: release-sanity\ndescription: Local project skill.\n---\nKeep this local workflow.");
        var before = Snapshot(project);
        var refusal = Assert.Throws<InvalidDataException>(() => next.Plan(project));
        Assert.Contains("competing skill",refusal.Message);
        Assert.Equal(before,Snapshot(project));
    }

    [Theory]
    [InlineData(false,false)]
    [InlineData(true,false)]
    [InlineData(true,true)]
    public void DraftAdoptionArchivesLegacySkillsOnlyWhenTheirReplacementIsSelected(bool declared,bool selected)
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        draft.SetSkillModule("code-review","services");
        var next = new Manager(draft.Review("1.7.2").Save());
        var project = Project("Project with legacy skill");
        const string path = ".ai/skills/code-review/SKILL.md";
        const string active = ".agents/skills/code-review/SKILL.md";
        var original = LegacyEntry("code-review");
        Write(project,path,original);
        if (declared)
        {
            Write(project,ProfilePath,ProfileText.Replace("[\"wpf\",\"sqlite\"]",selected ? "[\"services\"]" : "[]"));
            Write(project,"docs/Verify.md","Run the project checks.");
        }
        var preview = next.Plan(project);
        Assert.True(preview.CanApply,preview.Issue);
        Assert.Equal(selected ? 1 : 0,preview.LegacyFileCount);
        next.Apply(preview,TestContext.Current.CancellationToken);
        if (selected)
        {
            Assert.Null(Read(project,path));
            Assert.NotNull(Read(project,active));
        }
        else
        {
            Assert.Equal(original,Utf8.GetString(Read(project,path)!));
            Assert.Null(Read(project,active));
        }
    }

    internal static void WriteDraftSkill(string root,string name)
    {
        Write(root,$"skills/{name}/SKILL.md",$"""
            ---
            name: {name}
            description: Verify the release checklist.
            ---

            Follow the [shared guidance](../../framework/start.md).
            Consult `references/project-guidance.md` if present.
            Review the [checklist](references/checklist.md).
            """);
        Write(root,$"skills/{name}/references/checklist.md","Require a successful build.");
    }
}
