using System.IO;
using Praxis.Desktop;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises discovery and history across changes to the subject inventory, without new modules.
public sealed partial class InstallerTests
{
    private static Bundle AuthoringKit(string directory)
    {
        Run(Repository.Root,"dotnet",Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll"),"kit",directory);
        return Bundle.Open(Path.Combine(directory,"manifest.json"));
    }

    [Fact]
    public void TopicPathsDistinguishAbsentMarkersFromLinks()
    {
        var root = Project();
        var missing = Path.Combine(root,"missing","nested","marker");
        Assert.Null(AttributesAt(missing));
        Assert.False(Checkout.Exists(missing));
        Assert.True(Checkout.Exists(root));
        var alias = Path.Combine(root,"alias");
        var target = Directory.CreateDirectory(Path.Combine(lab,"target")).FullName;
        Junction.Create(alias,target);
        try
        {
            Assert.Throws<InvalidDataException>(() => Checkout.Exists(alias));
            Assert.Throws<IOException>(() => Resolve(root,"alias/missing"));
        }
        finally { Directory.Delete(alias); }
    }

    [Fact]
    public void AuthoringTopicsServeEveryIndependentEntryAndClient()
    {
        var kit = AuthoringKit(Path.Combine(lab,"candidate"));
        Assert.Equal(3,kit.Data.SchemaVersion);
        Assert.Equal(9,kit.Skills.Length);
        Assert.Equal(Repository.BundleVersion == kit.Version,Bundle.BuiltIn.Id == kit.Id);
        var shared = kit.Data.Files.Where(e => e.Source.StartsWith("guidance/",StringComparison.Ordinal)).ToArray();
        Assert.All(shared,entry =>
        {
            Assert.Equal("core",entry.Module);
            Assert.Equal(".agents/" + entry.Source,entry.Path);
        });
        Assert.DoesNotContain(kit.Data.Files,item => item.Path?.StartsWith(".agents/framework/",StringComparison.Ordinal) == true);
        var index = Utf8.GetString(kit.Sources[TopicList]);
        var wpf = Assert.Single(index.Split('\n'),line => line.Contains("](modules/wpf.md)",StringComparison.Ordinal));
        Assert.Contains("](modules/dotnet.md)",wpf);
        Assert.Contains("](modules/ui.md)",wpf);
        Assert.Contains("](choice.md)",index);
        Assert.Contains("](index.md)",Utf8.GetString(kit.Sources["guidance/start.md"]));
        var choices = Utf8.GetString(kit.Sources["guidance/choice.md"]);
        foreach (var rule in Enumerable.Range(1,6)) Assert.Contains($"R{rule} ·",choices);
        foreach (var tools in new[] { new[] { CodingTools.Codex }, [CodingTools.ClaudeCode], CodingTools.Supported })
        foreach (var skills in kit.Skills.Select(skill => new[] { skill }).Append([]).Append(kit.Skills))
        {
            var layout = AdapterLayout.ForSkills(kit,skills,[..tools]);
            Assert.All(shared,item => Assert.Equal(kit.Sources[item.Source],layout.Contents[item.Path!]));
            Assert.Equal(skills,layout.Package.SkillNames());
            foreach (var tool in tools)
            foreach (var skill in skills)
            {
                var key = AdapterLayout.Destination($".agents/skills/{skill}/SKILL.md",tool);
                var text = Utf8.GetString(layout.Contents[key]);
                Assert.Contains("guidance/index.md)",text);
                Assert.Contains("guidance/start.md)",text);
                Assert.Contains("references/project-guidance.md",text);
                Assert.DoesNotContain("## Supporting modules",text);
            }
        }
    }

    [Theory]
    [InlineData("1.7.3")]
    [InlineData("1.7.9")]
    public void AuthoringTopicUpgradePreservesOriginalSelectionAndRecovers(string version)
    {
        var kit = AuthoringKit(Path.Combine(lab,"candidate"));
        var next = new Manager(kit);
        var prior = ArchivedRelease(version);
        var path = Project();
        Write(path,Companion,"Use the local verification guide.");
        Write(path,"AGENTS.md","Keep this.");
        Write(path,"unrelated.txt","Local file.");
        var initial = Snapshot(path);
        var token = TestContext.Current.CancellationToken;
        if (version == "1.7.3") prior.Apply(prior.Plan(path,["wpf"]),token);
        else prior.Apply(prior.PlanSkills(path,["code-review"],CodingTools.Supported),token);
        var before = Snapshot(path);
        var original = InstalledPin(path);
        Assert.Equal(version == "1.7.3",original.Package.Inventory == null);
        var upgrade = next.Plan(path);
        Assert.Equal(before,Snapshot(path));
        InterruptAtLock(upgrade,next);
        var restarted = new Manager(Bundle.Open(kit.Source!));
        restarted.Apply(restarted.Undo(path,true),token);
        Assert.Equal(before,Snapshot(path));
        restarted.Apply(restarted.Plan(path),token);
        Assert.False(restarted.Plan(path).CanApply);
        Assert.Equal(original.ToolIds,InstalledPin(path).ToolIds);
        Assert.Equal(original.Package.SkillNames(),InstalledPin(path).Package.SkillNames());
        Assert.NotNull(Read(path,".agents/guidance/ui/access.md"));
        prior.Apply(prior.Downgrade(path),token);
        Assert.Equal(before,Snapshot(path));
        prior.Apply(prior.Uninstall(path),token);
        Assert.Equal(initial,Snapshot(path));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TopicLayoutSwitchesBothClientsAndRestoresProjectInstructions(bool preserveNotes)
    {
        var path = Project();
        var token = TestContext.Current.CancellationToken;
        var prior = ArchivedRelease("1.7.9");
        var next = new Manager(AuthoringKit(Path.Combine(lab,"candidate")));
        Write(path,"AGENTS.md","Original project instructions.\r\n");
        const string personal = ".agents/framework/modules/notes.md";
        if (preserveNotes) Write(path,personal,"Keep these notes.");
        var initial = Snapshot(path);
        prior.Apply(prior.PlanSkills(path,["code-review"],CodingTools.Supported,true),token);
        var before = Snapshot(path);
        next.Apply(next.Plan(path),token);
        Assert.Equal(preserveNotes,Directory.Exists(Resolve(path,".agents/framework")));
        if (preserveNotes) Assert.Equal("Keep these notes.",Utf8.GetString(Read(path,personal)!));
        foreach (var document in new[] { "AGENTS.md", AdapterLayout.Rule, ".claude/skills/code-review/SKILL.md" })
        {
            var text = Utf8.GetString(Read(path,document)!);
            Assert.Contains(".agents/guidance/start.md",text);
            Assert.DoesNotContain(".agents/framework/",text);
        }
        Assert.Contains("../../guidance/start.md",Utf8.GetString(Read(path,".agents/skills/code-review/SKILL.md")!));
        const string note = "\r\nKeep this new project instruction.\r\n";
        var instructions = Resolve(path,"AGENTS.md");
        File.AppendAllText(instructions,note);
        Assert.Equal("1.7.9",next.Inspect(path).UndoVersion);
        next.Apply(next.Undo(path),token);
        var restored = File.ReadAllText(instructions);
        Assert.EndsWith(note,restored);
        Assert.Contains(".agents/framework/start.md",restored);
        File.WriteAllText(instructions,restored[..^note.Length]);
        Assert.Equal(before,Snapshot(path));
        Assert.False(Directory.Exists(Resolve(path,".agents/guidance")));
        next.Apply(next.Plan(path),token);
        prior.Apply(prior.DowngradeSkills(path),token);
        Assert.Equal(before,Snapshot(path));
        prior.Apply(prior.Uninstall(path),token);
        Assert.Equal(initial,Snapshot(path));
    }

    private const string TopicRoot = "guidance/";
    private const string TopicList = TopicRoot + "index.md";

    private static Bundle SyntheticTopics()
    {
        var old = Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.9","manifest.json"));
        var catalog = new Catalog("1.190.0",3,Bundle.Supported,old.Data.Modules);
        var payload = new Dictionary<string,byte[]>(old.Sources,StringComparer.Ordinal);
        payload["catalog.json"] = KitInventory.EncodeDocument(catalog);
        foreach (var key in payload.Keys.Where(k => k.StartsWith("skills/",StringComparison.Ordinal)).ToArray())
            payload[key] = Utf8.GetBytes(Utf8.GetString(payload[key]).Replace("../framework/","../guidance/"));
        var paths = payload.Keys.Where(path => path.StartsWith(TopicRoot,StringComparison.Ordinal) &&
            path.EndsWith(".md",StringComparison.Ordinal) && path != "guidance/start.md");
        payload[TopicList] = Utf8.GetBytes(string.Concat(paths.Select(path =>
            $"- Read [Guide]({path[TopicRoot.Length..]}) — matching work\n")));
        payload["guidance/start.md"] = [..payload["guidance/start.md"],..Utf8.GetBytes("\n[Topics](index.md)\n")];
        var manifest = KitInventory.Describe(catalog,payload.Select(item => KeyValuePair.Create(item.Key,Hash(item.Value))));
        return Bundle.Assemble(manifest,payload);
    }

    [Fact]
    public void TopicDraftAddsRenamesAndRetiresWithoutOwningNeighbourFiles()
    {
        var root = Project();
        var library = Directory.CreateDirectory(Path.Combine(lab,"library")).FullName;
        var token = TestContext.Current.CancellationToken;
        const string relative = "languages/python/";
        const string installed = ".agents/guidance/" + relative;
        Write(root,installed+"mine.md","My own notes.");
        var kit = SyntheticTopics();
        var baseline = new Manager(kit);
        baseline.Apply(baseline.PlanSkills(root,[],CodingTools.Supported),token);
        var routes = Utf8.GetString(kit.Sources[TopicList]);
        var old = "";
        foreach (var (version,name) in new[] { ("1.190.1","imports.md"),("1.190.2","packages.md"),("1.190.3","") })
        {
            var draft = FrameworkDraft.Create(kit,library);
            if (old.Length > 0) File.Delete(Path.Combine(draft.Folder,TopicRoot+relative+old));
            if (name.Length > 0) Write(draft.Folder,TopicRoot+relative+name,"# Python\n");
            Write(draft.Folder,TopicList,routes + (name.Length == 0 ? "" :
                $"- Read [Python]({relative}{name}) — importing modules | [Core](standards.md)\n"));
            var saved = FrameworkDraft.Open(draft.Folder).Review(version).Save();
            draft.PrepareDeletion().Delete();
            Assert.False(Directory.Exists(draft.Folder));
            var registration = KitRegistration.FromLocal(saved);
            kit = registration.Open();
            Assert.Equal(3,kit.Data.SchemaVersion);
            var writer = new Manager(kit);
            var before = Snapshot(root);
            var preview = writer.PlanSkills(root,[],CodingTools.Supported);
            if (old.Length > 0) Assert.Contains(preview.Changes,c => c.Path == installed+old && c.Kind == Change.Retire);
            if (name.Length > 0) Assert.Contains(preview.Changes,c => c.Path == installed+name && c.Kind == Change.Add);
            Assert.Equal(before,Snapshot(root));
            writer.Apply(preview,token);
            Assert.Equal(kit.Id,InstalledPin(root).ManifestId);
            if (name.Length > 0) Assert.Equal("# Python\n",Utf8.GetString(Read(root,installed+name)!));
            Assert.Equal("My own notes.",Utf8.GetString(Read(root,installed+"mine.md")!));
            new Manager(registration.Open()).Apply(writer.Undo(root),token);
            Assert.Equal(before,Snapshot(root));
            writer.Apply(writer.PlanSkills(root,[],CodingTools.Supported),token);
            old = name;
        }
    }

    [Fact]
    public void TopicDraftDeletionPreservesUnrelatedAndChangedFiles()
    {
        var kit = SyntheticTopics();
        var draft = FrameworkDraft.Create(kit,Directory.CreateDirectory(Path.Combine(lab,"library")).FullName);
        Write(draft.Folder,"guidance/notes.md","Mine");
        Assert.Throws<InvalidDataException>(() => draft.PrepareDeletion());
        Write(draft.Folder,TopicList,Utf8.GetString(kit.Sources[TopicList])+"- Read [Notes](notes.md) — task notes\n");
        var deletion = draft.PrepareDeletion();
        Write(draft.Folder,"guidance/notes.md","Changed");
        Assert.Throws<InvalidDataException>(() => deletion.Delete());
        Assert.Equal("Changed",Utf8.GetString(Read(draft.Folder,"guidance/notes.md")!));
    }

    [Theory]
    [InlineData("license",false)]
    [InlineData("licensing",true)]
    public void TopicDraftCannotUseTheInstalledLicenseAsAFolder(string directory,bool allowed)
    {
        var kit = SyntheticTopics();
        var draft = FrameworkDraft.Create(kit,Directory.CreateDirectory(Path.Combine(lab,"library")).FullName);
        Write(draft.Folder,TopicList,Utf8.GetString(kit.Sources[TopicList])+$"- Read [Terms]({directory}/terms.md) — terms\n");
        Write(draft.Folder,$"guidance/{directory}/terms.md","# Terms\n");
        if (allowed) Assert.NotNull(draft.Review(NextRelease));
        else Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease));
    }

    [Fact]
    public void TopicStartupMustReachTheIndexOutsideExamples()
    {
        var draft = FrameworkDraft.Create(SyntheticTopics(),Directory.CreateDirectory(Path.Combine(lab,"library")).FullName);
        Write(draft.Folder,"guidance/start.md","# Start\n\n```\n[Index](index.md)\n```\n");
        Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease));
    }

    [Theory]
    [InlineData("guidance/../escape.md")]
    [InlineData("guidance/references/project-guidance.md")]
    [InlineData("guidance/hidden/.guide.md")]
    [InlineData("guidance/x/CON.md")]
    [InlineData("guidance/alias.MD")]
    [InlineData("guidance/skill.md")]
    [InlineData("guidance\\alias.md")]
    [InlineData("guidance/.md")]
    [InlineData("guidance/topic.json")]
    public void TopicInventoryRejectsNoncanonicalOrReservedSources(string invalid)
    {
        var kit = SyntheticTopics();
        var catalog = new Catalog(kit.Version,3,Bundle.Supported,kit.Data.Modules);
        var digests = kit.Data.Files.Select(entry => KeyValuePair.Create(entry.Source,entry.Sha256));
        Assert.Throws<InvalidDataException>(() => KitInventory.Describe(catalog,digests.Append(KeyValuePair.Create(invalid,kit.Id))));
    }

    [Fact]
    public void TopicInventoryRejectsRedirectedDestinations()
    {
        var kit = SyntheticTopics();
        var extra = new Entry("guidance/copy.md","core",".agents/guidance/alias.md",kit.Id);
        Assert.Throws<InvalidDataException>(() => Bundle.ValidateManifest(kit.Data with { Files = [..kit.Data.Files,extra] }));
    }

    [Theory]
    [InlineData("SKILL.md")]
    [InlineData("Skill.md")]
    public void DraftDeletionDoesNotClaimNestedSkillEntries(string name)
    {
        var draft = FrameworkDraft.Create(SyntheticTopics(),Directory.CreateDirectory(Path.Combine(lab,"library")).FullName);
        var nested = "skills/plan-runner/other/" + name;
        Write(draft.Folder,nested,"My other skill");
        Assert.Throws<InvalidDataException>(() => draft.PrepareDeletion());
        Assert.Equal("My other skill",Utf8.GetString(Read(draft.Folder,nested)!));
    }

    [Fact]
    public void DraftDeletionRechecksSkillOwnershipAndApprovedFiles()
    {
        var draft = FrameworkDraft.Create(SyntheticTopics(),Directory.CreateDirectory(Path.Combine(lab,"library")).FullName);
        var approved = draft.PrepareDeletion();
        const string notes = "skills/notes/private.md";
        Write(draft.Folder,notes,"Keep these notes.");
        Assert.Throws<InvalidDataException>(() => approved.Delete());
        Assert.Throws<InvalidDataException>(() => draft.PrepareDeletion());
        Assert.Equal("Keep these notes.",Utf8.GetString(Read(draft.Folder,notes)!));
        File.Delete(Path.Combine(draft.Folder,notes));
        const string entry = "skills/summarize/SKILL.md";
        Write(draft.Folder,entry,"---\nname: summarize\ndescription: Summarize changes.\n---\n[Start](../../guidance/start.md)\n`references/project-guidance.md`\n");
        Write(draft.Folder,"skills/summarize/details/checks.md","Check claims.");
        draft.PrepareDeletion().Delete();
        Assert.False(Directory.Exists(draft.Folder));
    }

    [Theory]
    [InlineData("")]
    [InlineData("- Read [New](new.md) — a | [Absent](missing.md)")]
    [InlineData("- Read [New](new.md) — a | [Self](new.md)")]
    [InlineData("- Read [New](new.md) — a\n- Read [New](new.md) — b")]
    [InlineData("- Read [New](new.md) — a | [Other](other.md)\n- Read [Other](other.md) — b | [New](new.md)")]
    public void TopicDraftRejectsOrphansMissingPrerequisitesDuplicatesAndCycles(string extra)
    {
        var source = SyntheticTopics();
        var draft = FrameworkDraft.Create(source,Directory.CreateDirectory(Path.Combine(lab,"library")).FullName);
        Write(draft.Folder,TopicList,Utf8.GetString(source.Sources[TopicList])+extra+"\n");
        Write(draft.Folder,"guidance/new.md","[Go back](index.md)\n");
        if (extra.Contains("other.md",StringComparison.Ordinal)) Write(draft.Folder,"guidance/other.md","# Other\n");
        Assert.Throws<InvalidDataException>(() => draft.Review(NextRelease));
    }
}
