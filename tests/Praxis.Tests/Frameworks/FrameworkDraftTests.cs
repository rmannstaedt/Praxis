using System.IO;
using System.Text.Json.Nodes;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Verifies editing and publication preserve source releases and honour the reviewed inventory.
public sealed partial class InstallerTests
{
    [Fact]
    public void EditedFrameworkDraftKeepsTheRegisteredReleaseAndRechecksTheReviewedBytes()
    {
        var library = Directory.CreateDirectory(Path.Combine(lab,"Edited framework library")).FullName;
        var original = FrameworkDraft.Create(Bundle.BuiltIn,library).Review(NextRelease).Save();
        var registration = Praxis.Desktop.KitRegistration.FromLocal(original);
        var folder = Path.GetDirectoryName(original.Source!)!;
        const string guidance = "guidance/modules/ui.md";
        const string skill = "skills/ui-review/SKILL.md";
        const string backup = skill + ".bak";
        Assert.Null(registration.InspectEdits());
        Write(folder,guidance,Utf8.GetString(original.Sources[guidance]) + "\nReview the current selection.\n");
        Write(folder,skill,Utf8.GetString(original.Sources[skill]) + "\nCheck the highlighted row.\n");
        File.WriteAllBytes(Path.Combine(folder,backup),original.Sources[skill]);
        var before = Snapshot(folder);
        Assert.Throws<InvalidDataException>(() => registration.Open());
        var edits = Assert.IsType<FrameworkDraft.ReleaseEdits>(registration.InspectEdits());
        Assert.Equal([guidance,skill],edits.Changes);
        Assert.Equal([backup],edits.Unlisted);
        Write(folder,skill,Utf8.GetString(original.Sources[skill]) + "\nThe source changed again.\n");
        Assert.Contains("changed again",Assert.Throws<InvalidDataException>(() =>
            edits.CreateDraft(library,() => throw new InvalidOperationException("The source changed. Do not retry."))).Message);
        Write(folder,skill,Utf8.GetString(original.Sources[skill]) + "\nCheck the highlighted row.\n");
        var blocked = Path.Combine(library,"Blocked library");
        File.WriteAllText(blocked,"An existing file occupies the destination.");
        var fallback = Directory.CreateDirectory(Path.Combine(lab,"Fallback library")).FullName;
        var draft = edits.CreateDraft(blocked,() => fallback);
        Assert.Equal(fallback,Path.GetDirectoryName(draft.Folder));
        Assert.Equal("An existing file occupies the destination.",File.ReadAllText(blocked));
        Assert.False(File.Exists(Path.Combine(draft.Folder,backup)));
        Assert.Throws<InvalidDataException>(() => draft.Review(original.Version));
        var saved = draft.Review(LaterRelease).Save();
        Assert.Equal(LaterRelease,Bundle.Open(saved.Source!).Version);
        Assert.Equal(File.ReadAllBytes(Path.Combine(folder,skill)),saved.Sources[skill]);
        Assert.Equal(File.ReadAllBytes(Path.Combine(folder,guidance)),saved.Sources[guidance]);
        Assert.Equal(before,Snapshot(folder));
        Assert.Throws<InvalidDataException>(() => registration.Open());
    }

    [Fact]
    public void EditedFrameworkDraftRequiresTheSavedManifestAndAllDeclaredFiles()
    {
        var library = Directory.CreateDirectory(Path.Combine(lab,"Incomplete framework library")).FullName;
        var original = FrameworkDraft.Create(Bundle.BuiltIn,library).Review(NextRelease).Save();
        var registration = Praxis.Desktop.KitRegistration.FromLocal(original);
        var folder = Path.GetDirectoryName(original.Source!)!;
        const string guidance = "guidance/modules/ui.md";
        Write(folder,guidance,"# Changed UI guide\n");
        File.AppendAllText(registration.Manifest,"\n");
        Assert.Null(registration.InspectEdits());
        File.WriteAllBytes(registration.Manifest,original.ManifestBytes);
        File.Delete(Path.Combine(folder,guidance));
        Assert.Contains(guidance,Assert.Throws<InvalidDataException>(() => registration.InspectEdits()).Message);
        File.WriteAllBytes(Path.Combine(folder,guidance),original.Sources[guidance]);
        Write(folder,"catalog.json","{}");
        Assert.Contains("catalogue",Assert.Throws<InvalidDataException>(() => registration.InspectEdits()).Message);
        Assert.False(Directory.Exists(Path.Combine(library,LaterRelease)));
    }

    [Fact]
    public void DraftDeletionRefusesAReplacementAtTheConfirmedPath()
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        var reviewed = draft.PrepareDeletion();
        var moved = Path.Combine(lab,"Previous draft");
        Directory.Move(draft.Folder,moved);
        var replacement = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        var before = Snapshot(lab);
        Assert.Throws<InvalidDataException>(reviewed.Delete);
        Assert.Equal(before,Snapshot(lab));
        replacement.PrepareDeletion().Delete();
        Assert.False(Directory.Exists(draft.Folder));
        Assert.True(Directory.Exists(moved));
    }

    [Fact]
    public void DraftDeletionRefusesUnrelatedFilesAndLinkedFolders()
    {
        var library = Directory.CreateDirectory(Path.Combine(lab,"Library")).FullName;
        var untouched = Directory.CreateDirectory(Path.Combine(lab,"Outside draft")).FullName;
        Write(untouched,"notes.md","Keep this");
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,library);
        Write(draft.Folder,"outside-draft.txt","Keep this too");
        Assert.Throws<InvalidDataException>(() => draft.PrepareDeletion());
        Assert.Equal("Keep this too",File.ReadAllText(Path.Combine(draft.Folder,"outside-draft.txt")));
        File.Delete(Path.Combine(draft.Folder,"outside-draft.txt"));
        var confirmed = draft.PrepareDeletion();
        var junction = Path.Combine(draft.Folder,"skills","linked");
        Junction.Create(junction,untouched);
        try
        {
            Assert.Throws<InvalidDataException>(confirmed.Delete);
            Assert.Equal("Keep this",File.ReadAllText(Path.Combine(untouched,"notes.md")));
            Assert.True(Directory.Exists(draft.Folder));
        }
        finally { Directory.Delete(junction); }
    }

    [Fact]
    public void DraftMarkerDoesNotPermitDeletingProtectedAuthoringFiles()
    {
        var source = Project("Praxis source");
        Write(source,"Praxis.slnx","<Solution/>");
        Write(source,"src/Praxis.Engine/Praxis.Engine.csproj","<Project/>");
        var previous = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        var authoring = Path.Combine(source,"framework");
        Directory.Move(previous.Folder,authoring);
        var before = Snapshot(source);
        var draft = FrameworkDraft.Open(authoring);
        Assert.Contains("protected",Assert.Throws<InvalidDataException>(() => draft.PrepareDeletion()).Message);
        Assert.Equal(before,Snapshot(source));
    }

    [Fact]
    public void DamagedRegistrationsRemainVisibleAndUnavailable()
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        var marker = Path.Combine(draft.Folder,FrameworkInventory.DraftMarker);
        File.WriteAllBytes(marker,[0xff]);
        var invalidText = Praxis.Desktop.SavedDraft.Inspect(draft.Folder);
        Assert.Null(invalidText.Draft);
        Assert.Equal("Draft unavailable",invalidText.Heading);

        var damaged = Bundle.BuiltIn.Data with { Files = [null!] };
        File.WriteAllBytes(marker,Encode(new { SchemaVersion = 1, BaseManifest = Encode(damaged) }));
        var invalidManifest = Praxis.Desktop.SavedDraft.Inspect(draft.Folder);
        Assert.Null(invalidManifest.Draft);
        Assert.Equal("Draft unavailable",invalidManifest.Heading);
        Assert.True(File.Exists(marker));
    }

    [Theory]
    [InlineData("codex")]
    [InlineData("claude-code")]
    [InlineData("codex+claude-code")]
    public void FrameworkDraftAddsAndRetiresSkillsAndRollbackWorksWithoutTheKit(string selected)
    {
        var tools = selected.Split('+');
        var project = Project("Project");
        const string retired = ".agents/skills/code-review/SKILL.md";
        const string skillName = "release-sanity-2";
        const string added = ".agents/skills/" + skillName + "/SKILL.md";
        const string support = ".agents/skills/" + skillName + "/references/details/notes.md";
        const string local = ".agents/skills/code-review/references/project-guidance.md";
        Write(project,local,"Project-owned companion.");
        manager.Apply(manager.Plan(project,["ui"],tools),TestContext.Current.CancellationToken);
        var original = Snapshot(project);
        var sourceId = Bundle.BuiltIn.Id;
        var library = Directory.CreateDirectory(Path.Combine(lab,"Framework library")).FullName;
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,library);
        var skill = Path.Combine(draft.Folder,"skills","code-review");
        Directory.Delete(skill,true);
        WriteDraftSkill(draft.Folder,skillName);
        File.AppendAllText(Path.Combine(draft.Folder,"skills",skillName,"SKILL.md"),
            "\n[Review notes](references/details/notes.md#review-notes)\n");
        Write(draft.Folder,support[".agents/".Length..],"# Review notes\n");
        File.AppendAllText(Path.Combine(draft.Folder,"skills","plan-runner","SKILL.md"),"\nConfirm the staged versions.\n");
        draft.SetSkillModule(skillName,"ui");
        var review = draft.Review(NextRelease);
        Assert.Contains(new DraftChange("skills/code-review/SKILL.md",Change.Retire),review.Changes);
        Assert.Contains(new DraftChange(added[".agents/".Length..],Change.Add),review.Changes);
        Assert.Contains(new DraftChange("skills/plan-runner/SKILL.md",Change.Update),review.Changes);
        var release = review.Save();
        Assert.Equal(Path.Combine(library,NextRelease,"manifest.json"),release.Source);
        Assert.Equal(release.Id,review.Save().Id);
        Assert.Equal(sourceId,Bundle.BuiltIn.Id);
        Assert.Equal("ui",KitInventory.SkillModules(release.Data.Modules)[skillName]);
        Assert.Throws<InvalidDataException>(() => manager.Plan(draft.Folder));
        Assert.Throws<InvalidDataException>(() => manager.Plan(Path.GetDirectoryName(release.Source)!));

        var source = Path.GetDirectoryName(release.Source!)!;
        foreach (var (path,bytes) in release.Sources)
        {
            var file = Path.Combine(lab,"framework",path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file,bytes);
        }
        var output = Path.Combine(lab,"cli-kit");
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        Run(lab,"dotnet",builder,"kit",output);
        Assert.Equal(Snapshot(source),Snapshot(output));
        var next = new Manager(Bundle.Open(Path.Combine(output,"manifest.json")));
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
            Assert.NotNull(Read(project,AdapterLayout.Destination(support,tool)));
            Assert.Null(Read(project,AdapterLayout.Destination(retired,tool)));
        }
        Assert.Equal("Project-owned companion.",Utf8.GetString(Read(project,local)!));

        // The freshly opened Manager needs only the receipt and local history to roll back.
        Directory.Move(source,Path.Combine(library,"Archived elsewhere"));
        Directory.Move(output,Path.Combine(library,"CLI output elsewhere"));
        Assert.Equal(NextRelease,manager.Inspect(project).Version);
        Assert.Equal(manager.Kit.Version,manager.Inspect(project).UndoVersion);
        var undo = manager.Undo(project);
        Assert.True(undo.CanApply,undo.Issue);
        manager.Apply(undo,TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(project));
    }

    [Theory]
    [InlineData("[guide]: ../../../guidance/start.md")]
    [InlineData("[Another skill's notes](../../code-review/references/code-review-checks.md)")]
    public void KitAuthoringRefusesLinksThatFailAnIndividualClientLayout(string text)
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        const string notes = "skills/architecture-review/references/notes.md";
        Write(draft.Folder,notes,text);
        Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease));

        foreach (var (path,bytes) in Bundle.BuiltIn.Sources)
        {
            var file = Path.Combine(lab,"framework",path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file,bytes);
        }
        Write(lab,"framework/" + notes,text);
        var catalog = Decode<Catalog>(Read(lab,"framework/catalog.json")!);
        File.WriteAllBytes(Path.Combine(lab,"framework/catalog.json"),KitInventory.EncodeDocument(catalog with { FrameworkVersion = NextRelease }));
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"freeze"));
        Assert.Contains(text.StartsWith("[guide]",StringComparison.Ordinal) ? "reviewed Claude Code link mapping" :
            "lacks a local link target",error.Message);
        Assert.False(Directory.Exists(Path.Combine(lab,"kits")));
    }

    [Theory]
    [InlineData("guidance/project.schema.json")]
    [InlineData("guidance/review.schema.json")]
    public void KitAuthoringEnforcesTheSameSchemaContractBeforePublication(string schema)
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        var json = JsonNode.Parse(File.ReadAllText(Path.Combine(draft.Folder,schema)))!.AsObject();
        var reformatted = json.ToJsonString() + "\n";
        json["description"] = "Example text that differs from the approved schema.";
        Write(draft.Folder,schema,json.ToJsonString());
        var builder = PrepareBuilderInput(draft);

        Assert.Contains("Unsupported schema contract",Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease)).Message);
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"freeze"));
        Assert.Contains($"Unsupported schema contract in {schema}",error.Message);
        Assert.False(Directory.Exists(Path.Combine(lab,"kits")));

        Write(draft.Folder,schema,reformatted);
        Write(lab,"framework/" + schema,reformatted);
        var reviewed = draft.Review(NextRelease);
        _ = Run(lab,"dotnet",builder,"freeze");
        var release = Bundle.Open(Path.Combine(lab,"kits",NextRelease,"manifest.json"));
        Assert.Equal(reviewed.Identity,release.Id);
    }

    [Fact]
    public void KitAuthoringPreservesLiteralLinkExamplesInBothClientLayouts()
    {
        const string skill = "architecture-review";
        const string source = "skills/" + skill + "/SKILL.md";
        const string examples = "\n\n~~~markdown\n[Example](references/example.md)\n[example]: references/example.md\n~~~\n\n"
            + "Use \u0060[Text](references/inline.md)\u0060 as an inline example.\n\n"
            + "    [Indented](references/indented.md)\n\n<!--\n~~~\n[Comment](references/comment.md)\n-->\n\n"
            + "> ~~~markdown\n> [Quoted](references/quoted.md)\n> ~~~\n\n";
        var realLink = $"1. A list item\n\n    [Real guide](../../{Repository.GuideFolder}/start.md)\n";
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        File.AppendAllText(Path.Combine(draft.Folder,source),examples + realLink);
        var builder = PrepareBuilderInput(draft);
        var reviewed = draft.Review(NextRelease);
        _ = Run(lab,"dotnet",builder,"freeze");
        var release = Bundle.Open(Path.Combine(lab,"kits",NextRelease,"manifest.json"));
        Assert.Equal(reviewed.Identity,release.Id);
        var layout = AdapterLayout.ForSkills(release,[skill],[..CodingTools.Supported]);
        var codex = Utf8.GetString(layout.Contents[".agents/" + source]);
        var claude = Utf8.GetString(layout.Contents[".claude/" + source]);
        Assert.Contains(examples + realLink,codex);
        Assert.Contains(examples + $"1. A list item\n\n    [Real guide](../../../.agents/{Repository.GuideFolder}/start.md)\n",claude);

        const string broken = "[Missing live document](references/live-missing.md)\n";
        File.AppendAllText(Path.Combine(draft.Folder,source),broken);
        File.AppendAllText(Path.Combine(lab,"framework",source),broken);
        Assert.Contains("references/live-missing.md",Assert.Throws<InvalidDataException>(() => draft.Review(LaterRelease)).Message);
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"kit","candidate"));
        Assert.Contains("references/live-missing.md",error.Message);
        Assert.False(Directory.Exists(Path.Combine(lab,"candidate")));
    }

    [Theory]
    [InlineData("1. A list item\n\n    [Missing](references/live-missing.md)\n")]
    [InlineData("Use \u0060<!--\u0060 in your example.\n\n[Missing](references/live-missing.md)\n\n<!-- A real comment. -->\n")]
    [InlineData("An unfinished \u0060 span.\n\n[Missing](references/live-missing.md)\n\nAn unmatched \u0060 delimiter.\n")]
    [InlineData("## Heading \u0060\n[Missing](references/live-missing.md)\nEnd \u0060\n")]
    [InlineData("A paragraph with inline <!-- no closer\n\n[Missing](references/live-missing.md)\n\n<!-- Later real comment -->\n")]
    [InlineData("An unmatched \u0060 span\n***\n[Missing](references/live-missing.md)\nEnd \u0060\n")]
    [InlineData("> <!-- Quoted comment opens\n\n[Missing](references/live-missing.md)\n\n<!-- Later root comment -->\n")]
    [InlineData("- <!-- List comment opens\n\n[Missing](references/live-missing.md)\n\n<!-- Later root comment -->\n")]
    public void KitAuthoringStillRejectsLiveLinksNearCodeExamples(string example)
    {
        const string source = "skills/architecture-review/SKILL.md";
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        File.AppendAllText(Path.Combine(draft.Folder,source),"\n\n" + example);
        var builder = PrepareBuilderInput(draft);

        Assert.Contains("references/live-missing.md",Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease)).Message);
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"freeze"));
        Assert.Contains("references/live-missing.md",error.Message);
        Assert.False(Directory.Exists(Path.Combine(lab,"kits")));
    }

    private string PrepareBuilderInput(FrameworkDraft draft)
    {
        foreach (var source in FrameworkInventory.FilesAt(draft.Folder).Where(path => path != FrameworkInventory.DraftMarker))
            Write(lab,"framework/" + source,File.ReadAllText(Path.Combine(draft.Folder,source)));
        var catalog = Decode<Catalog>(Read(lab,"framework/catalog.json")!);
        File.WriteAllBytes(Path.Combine(lab,"framework/catalog.json"),KitInventory.EncodeDocument(catalog with { FrameworkVersion = NextRelease }));
        return Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
    }

    [Fact]
    public void KitAuthoringRefusesANonScalarDescriptionInANewSkill()
    {
        const string name = "release-sanity-2";
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        WriteDraftSkill(draft.Folder,name);
        var path = $"skills/{name}/SKILL.md";
        var text = System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(draft.Folder,path)),
            @"(?m)^description: .*\r?$","description: [notes]");
        Write(draft.Folder,path,text);
        Assert.Contains("Expected a skill description",Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease)).Message);

        var catalog = Decode<Catalog>(Read(draft.Folder,"catalog.json")!);
        foreach (var (source,bytes) in Bundle.BuiltIn.Sources)
        {
            var file = Path.Combine(lab,"framework",source);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file,bytes);
        }
        catalog.Modules["core"] = catalog.Modules["core"] with { Skills = [..catalog.Modules["core"].Skills,name] };
        File.WriteAllBytes(Path.Combine(lab,"framework/catalog.json"),KitInventory.EncodeDocument(catalog with { FrameworkVersion = NextRelease }));
        Write(lab,"framework/" + path,text);
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        var error = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Run(lab,"dotnet",builder,"freeze"));
        Assert.Contains("Expected a skill description",error.Message);
        Assert.False(Directory.Exists(Path.Combine(lab,"kits")));
    }

    [Fact]
    public void FrameworkDraftResumesBesideAnExistingReleaseAndRefusesStaleReviewOrVersionReplacement()
    {
        var library = Directory.CreateDirectory(Path.Combine(lab,"Framework library")).FullName;
        var initial = FrameworkDraft.Create(Bundle.BuiltIn,library);
        var baseline = initial.Review(NextRelease).Save();
        Assert.Equal(library,FrameworkDraft.SiblingParent(baseline));
        var sourceFiles = Snapshot(Path.GetDirectoryName(baseline.Source!)!);
        var draft = FrameworkDraft.Create(baseline,library);
        Assert.Equal(Path.Combine(library,$"{NextRelease}-draft"),draft.Folder);
        WriteDraftSkill(draft.Folder,"release-sanity");
        draft.SetSkillModule("release-sanity","ui");
        var reopened = FrameworkDraft.Create(baseline,library);
        Assert.Equal(draft.Folder,reopened.Folder);
        Assert.Contains(reopened.ReadSkills(),skill => skill.Name == "release-sanity");
        Assert.Contains(new DraftSkill("release-sanity","ui"),reopened.ReadSkills());
        var selectionReview = reopened.Review(LaterRelease);
        draft.SetSkillModule("release-sanity","core");
        Assert.Contains("draft changed",Assert.Throws<InvalidDataException>(() => selectionReview.Save()).Message,StringComparison.OrdinalIgnoreCase);
        var review = reopened.Review(LaterRelease);
        Write(reopened.Folder,"skills/release-sanity/references/checklist.md","Edited after review.");
        Assert.Contains("draft changed",Assert.Throws<InvalidDataException>(() => review.Save()).Message,StringComparison.OrdinalIgnoreCase);
        Assert.False(Directory.Exists(review.ReleaseFolder));
        var confirmed = reopened.Review(LaterRelease).Save();
        Write(reopened.Folder,"skills/release-sanity/references/checklist.md","Different published content.");
        var change = reopened.Review(LaterRelease);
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
        Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease));
        WriteDraftSkill(draft.Folder,"release-sanity");
        Write(draft.Folder,"skills/release-sanity/check.ps1","Write-Output 'Unmanaged fixture'");
        Assert.Contains("supporting Markdown",Assert.Throws<InvalidDataException>(() =>
            draft.Review(NextRelease)).Message);
        Assert.False(Directory.Exists(Path.Combine(lab,NextRelease)));
    }

    [Fact]
    public void ListingChecksLocalLinksWithoutRelaxingReleaseSelection()
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        WriteDraftSkill(draft.Folder,"release-sanity");
        var release = draft.Review(NextRelease).Save();
        var skill = Path.Combine(lab,NextRelease,"skills","release-sanity","SKILL.md");
        var original = File.ReadAllText(skill);
        File.AppendAllText(skill,"\nA small wording change.\n");
        Assert.Equal((release.Version,release.Id),Bundle.InspectLocal(release.Source!));
        Assert.Contains("differs from the manifest",Assert.Throws<InvalidDataException>(() => Bundle.Open(release.Source!)).Message);

        File.WriteAllText(skill,original + "\n[Missing checklist](references/missing.md)\n");
        Assert.Equal(release.Version,Bundle.ReadLocalVersion(release.Source!));
        Assert.Contains("local link target",Assert.Throws<InvalidDataException>(() => Bundle.InspectLocal(release.Source!)).Message);
    }

    [Theory]
    [InlineData("#missing-heading")]
    [InlineData("references/checklist.md#missing-heading")]
    public void LocalLinkChecksRequireHeadingTargetsInDraftsAndExistingReleases(string target)
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        WriteDraftSkill(draft.Folder,"release-sanity");
        const string relative = "skills/release-sanity/SKILL.md";
        File.AppendAllText(Path.Combine(draft.Folder,relative),"\n## Check details\n\n[Details](#check-details)\n");
        File.AppendAllText(Path.Combine(draft.Folder,"skills/release-sanity/references/checklist.md"),"\nReview points\n-------------\n");
        File.AppendAllText(Path.Combine(draft.Folder,relative),"[Checklist](references/checklist.md#review-points)\n");
        File.AppendAllText(Path.Combine(draft.Folder,relative),"\n~~~markdown\n[Example](#sample-heading)\n~~~\n\n"
            + "Use \u0060[Text](#example)\u0060 for a same-page reference.\n\n    [Indented](#sample-indent)\n");
        var release = draft.Review(NextRelease).Save();
        Assert.Equal(release.Version,Bundle.InspectLocal(release.Source!).Version);
        var broken = $"\n[Broken]({target})\n";
        File.AppendAllText(Path.Combine(draft.Folder,relative),broken);
        Assert.Contains("No heading or anchor #missing-heading",Assert.Throws<InvalidDataException>(() => draft.Review(LaterRelease)).Message);
        File.AppendAllText(Path.Combine(lab,release.Version,relative),broken);
        Assert.Contains("No heading or anchor #missing-heading",Assert.Throws<InvalidDataException>(() => Bundle.InspectLocal(release.Source!)).Message);
    }

    [Theory]
    [InlineData("files")]
    [InlineData("modules")]
    public void LocalInspectionReportsNullManifestEntriesAsInvalidData(string collection)
    {
        var release = FrameworkDraft.Create(Bundle.BuiltIn,lab).Review(NextRelease).Save();
        var manifest = JsonNode.Parse(File.ReadAllText(release.Source!))!.AsObject();
        if (collection == "files") manifest["files"]!.AsArray()[0] = null;
        else manifest["modules"]!["core"] = null;
        File.WriteAllText(release.Source!,manifest.ToJsonString());

        Assert.Contains("empty entry",Assert.Throws<InvalidDataException>(() => Bundle.InspectLocal(release.Source!)).Message);
    }

    [Fact]
    public void LocalInspectionReportsAnInvalidUtf8File()
    {
        var release = FrameworkDraft.Create(Bundle.BuiltIn,lab).Review(NextRelease).Save();
        var path = Path.Combine(lab,release.Version,"guidance","start.md");
        File.WriteAllBytes(path,[0xff]);

        Assert.Contains("Invalid UTF-8 in guidance/start.md",Assert.Throws<InvalidDataException>(() => Bundle.InspectLocal(release.Source!)).Message);
    }

    [Fact]
    public void DraftSkillDoesNotTakeOverAnExistingLocalSkillWithTheSameDeclaredName()
    {
        var draft = FrameworkDraft.Create(Bundle.BuiltIn,lab);
        WriteDraftSkill(draft.Folder,"release-sanity");
        var next = new Manager(draft.Review(NextRelease).Save());
        var project = Project("Project with local skill");
        Write(project,".codex/skills/local-runner/SKILL.md","---\nname: release-sanity\ndescription: Local project skill.\n---\nKeep this local workflow.");
        var before = Snapshot(project);
        var refusal = Assert.Throws<InvalidDataException>(() => next.Plan(project));
        Assert.Contains("Competing Codex skill 'release-sanity'",refusal.Message);
        Assert.Contains(".codex/skills/local-runner/SKILL.md",refusal.Message.Replace('\\','/'));
        Assert.Contains(".agents/skills/release-sanity/SKILL.md",refusal.Message.Replace('\\','/'));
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
        var next = new Manager(draft.Review(NextRelease).Save());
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

            Follow the [shared guidance](../../{Repository.GuideFolder}/start.md).
            Consult `references/project-guidance.md` if present.
            Review the [checklist](references/checklist.md).
            """);
        Write(root,$"skills/{name}/references/checklist.md","Require a successful build.");
    }
}
