using Praxis.Engine;
using Praxis.Installer;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

public sealed class InstallerTests : IDisposable
{
    readonly string lab = Directory.CreateTempSubdirectory("Praxis Installer ").FullName;
    readonly Manager manager = new(Bundle.BuiltIn);
    const string Companion = ".agents/skills/code-review/references/project-guidance.md";
    const string Policy = ".agents/framework/policy.md";
    const string Runner = ".agents/skills/plan-runner/SKILL.md";
    const string License = ".agents/framework/LICENSE";
    const string CatalogPath = ".agents/framework/catalog.json";
    const string ProfileText = """
        {"schemaVersion":1,"modules":["wpf","sqlite"],"verificationAdapter":"tools/project/Verify.ps1",
        "interactiveTests":"explicit","independentReview":"requiredForImplementation"}
        """;

    public void Dispose()
    {
        if (Directory.GetParent(lab)?.FullName != Path.TrimEndingDirectorySeparator(Path.GetTempPath()) ||
            !Path.GetFileName(lab).StartsWith("Praxis Installer ",StringComparison.Ordinal)) throw new InvalidOperationException();
        Directory.Delete(lab,true);
    }

    static string Run(string dir,string command,params string[] args)
    {
        var info = new ProcessStartInfo(command)
        {
            WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true
        };
        foreach (var name in new[] {"GIT_DIR","GIT_COMMON_DIR","GIT_INDEX_FILE","GIT_WORK_TREE","GIT_OBJECT_DIRECTORY"})
            info.Environment.Remove(name);
        foreach (var arg in args) info.ArgumentList.Add(arg);
        using var process = Process.Start(info)!;
        var text = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0,error);
        return text.Trim();
    }

    string Project(string name = "Test project")
    {
        var folder = Directory.CreateDirectory(Path.Combine(lab,name)).FullName;
        Run(folder,"git","init","--template=","--quiet");
        return folder;
    }

    static void Write(string root,string relative,string body)
    {
        string path = Path.Combine(root,relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path,body);
    }

    static string[] Snapshot(string folder) => Directory.GetFiles(folder,"*",SearchOption.AllDirectories)
        .Select(p => Path.GetRelativePath(folder,p) + "=" + Hash(File.ReadAllBytes(p))).Order().ToArray();

    // A test-only subsequent release, generated in this test's private directory.
    string NextKit(bool retire = false, string version = "1.0.0-rc.2")
    {
        var folder = Directory.CreateDirectory(Path.Combine(lab,"New Kit")).FullName;
        var template = version.StartsWith("0.",StringComparison.Ordinal) ? "0.1.0-alpha.1.manifest.json" : "manifest.json";
        var data = Decode<Manifest>(Bundle.Resource(template));
        var modules = data.Modules;
        if (retire) modules.Remove("services");
        var files = new List<Entry>();
        foreach (var item in data.Files.Where(f => !retire || f.Module != "services"))
        {
            var bytes = Bundle.Resource(item.Source);
            if (item.Path == Policy) bytes = [..bytes,..Utf8.GetBytes("\nUpdated policy\n")];
            if (item.Path == Runner) bytes = [..bytes,..Utf8.GetBytes("\nUpdated plan-runner workflow for this test.\n")];
            if (item.Path == CatalogPath)
                bytes = Encode(new Catalog(version,1,Bundle.Supported,"7.4",modules));
            var path = Path.Combine(folder,item.Source);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path,bytes);
            files.Add(item with { Sha256 = Hash(bytes) });
        }
        var manifest = data with { FrameworkVersion=version, Files=files.ToArray(), Modules=modules,
            Retired=retire ? [".agents/framework/modules/services.md"] : [] };
        var file = Path.Combine(folder,"manifest.json");
        File.WriteAllBytes(file,Encode(manifest));
        return file;
    }

    [Fact]
    public void AdoptionAndRollbackRestoreAllLegacyLocationsAndOnlyThoseFiles()
    {
        var folder = Project();
        const string alternate = ".ai/skills/Legacy workflows/Editor check/SKILL.md";
        const string alternateAsset = ".ai/skills/Legacy workflows/Editor check/references/old guide.md";
        const string unrelated = ".agents/skills/plan-runner/skills/story-drafts/SKILL.md";
        const string unrelatedGuide = ".agents/skills/plan-runner/skills/story-drafts/references/guide.md";
        const string flat = ".codex/skills/architecture-review.md";
        const string checklist = ".agents/skills/code-review/references/code-review-checks.md";
        Write(folder,Runner,LegacyEntry("plan-runner"));
        Write(folder,checklist,"Old checklist.");
        Write(folder,".agents/skills/code-review/SKILL.md",LegacyEntry("code-review"));
        Write(folder,alternate,LegacyEntry("ui-review"));
        Write(folder,alternateAsset,"Old UI guidance.");
        Write(folder,flat,LegacyEntry("architecture-review"));
        Write(folder,Companion,"Current application guidance.");
        Write(folder,unrelated,LegacyEntry("story-drafts"));
        Write(folder,unrelatedGuide,"Personal notes.");
        Write(folder,"AGENTS.md","Local routing to the legacy skills.\r\n");
        Write(folder,"tools/architecture/Invoke-Gate.ps1","Project gate.");
        var original = Snapshot(folder);

        var preview = manager.Plan(folder);
        Assert.False(preview.Blocked,preview.Issue);
        Assert.Contains("ui",preview.Modules);
        Assert.Equal(6,preview.LegacyFileCount);
        Assert.Contains(preview.Changes,c => c.Path == Runner && c.Kind == Change.Archive);
        Assert.Equal(original,Snapshot(folder));
        manager.Apply(preview);

        Assert.Equal(manager.Kit.Files[Runner],Read(folder,Runner));
        Assert.Null(Read(folder,alternate));
        Assert.Null(Read(folder,alternateAsset));
        Assert.Null(Read(folder,flat));
        Assert.Contains("Praxis engineering workflows",File.ReadAllText(Path.Combine(folder,"AGENTS.md")));
        Assert.Equal("Current application guidance.",File.ReadAllText(Path.Combine(folder,Companion)));
        Assert.Equal(LegacyEntry("story-drafts"),File.ReadAllText(Path.Combine(folder,unrelated)));
        Assert.Equal("Personal notes.",File.ReadAllText(Path.Combine(folder,unrelatedGuide)));
        Assert.False(manager.Plan(folder).CanApply);

        var restarted = new Manager(Bundle.BuiltIn);
        var undo = restarted.Undo(folder);
        Assert.Contains(undo.Changes,c => c.Path == alternate && c.Kind == Change.Restore);
        restarted.Apply(undo);
        Assert.Equal(original,Snapshot(folder));
        Assert.Null(restarted.Inspect(folder).UndoVersion);
    }

    [Fact]
    public void AdoptionLeavesNestedRepositoriesAndTheirGuidanceAlone()
    {
        var folder = Project();
        const string nestedPath = ".agents/skills/plan-runner/references/nested project";
        const string worktreePath = ".agents/skills/plan-runner/references/nested worktree";
        Write(folder,Runner,LegacyEntry("plan-runner"));
        Write(folder,nestedPath + "/tools/gate.ps1","Local gate.");
        var nested = Path.Combine(folder,nestedPath);
        Run(nested,"git","init","--template=","--quiet",nested);
        Write(folder,worktreePath + "/.git","gitdir: ../metadata/worktrees/nested");
        Write(folder,worktreePath + "/AGENTS.md","Independent project guidance.");
        var original = Snapshot(folder);
        var plan = manager.Plan(folder);
        Assert.False(plan.Blocked);
        Assert.DoesNotContain(plan.Changes,c => c.Path.StartsWith(nestedPath,StringComparison.Ordinal) ||
            c.Path.StartsWith(worktreePath,StringComparison.Ordinal));
        manager.Apply(plan);
        Assert.Equal("Local gate.",File.ReadAllText(Path.Combine(nested,"tools/gate.ps1")));
        Assert.Equal("Independent project guidance.",File.ReadAllText(Path.Combine(folder,worktreePath,"AGENTS.md")));
        manager.Apply(manager.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void NewNestedBoundaryBlocksRestorationBeforeAnyWrites()
    {
        var folder = Project();
        const string alternative = ".ai/skills/old-review";
        Write(folder,alternative + "/SKILL.md",LegacyEntry("code-review"));
        manager.Apply(manager.Plan(folder));
        Write(folder,alternative + "/.git","gitdir: ../metadata/worktrees/new");
        var before = Snapshot(folder);
        var rollback = manager.Undo(folder);
        Assert.Contains(rollback.Changes,c => c.Path == alternative + "/SKILL.md" && c.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(rollback));
        Assert.Equal(before,Snapshot(folder));
    }

    [Theory]
    [InlineData("name: code-review # old workflow")]
    [InlineData("name: 'code-review' # old workflow")]
    [InlineData("\"name\" : \"code-review\" # old workflow")]
    [InlineData("  name: code-review # old workflow\r\n  description: Local workflow")]
    [InlineData("{name: code-review, description: Local workflow}")]
    public void AdoptionRecognisesYamlEngineeringNamesButPreservesOtherSkills(string header)
    {
        var folder = Project();
        const string annotated = ".ai/skills/Old review/SKILL.md";
        const string unrelated = ".ai/skills/Notes/SKILL.md";
        Write(folder,annotated,$"---\r\n{header}\r\n---\r\nOld review.\r\n");
        Write(folder,unrelated,"---\r\nname: notes\r\nmetadata:\r\n  name: code-review\r\n---\r\nNotes.\r\n");
        var original = Snapshot(folder);
        var plan = manager.Plan(folder);
        Assert.Contains(plan.Changes,c => c.Path == annotated && c.Kind == Change.Archive);
        Assert.DoesNotContain(plan.Changes,c => c.Path == unrelated);
        manager.Apply(plan);
        Assert.Null(Read(folder,annotated));
        Assert.NotNull(Read(folder,unrelated));
        manager.Apply(manager.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
    }

    [Theory]
    [InlineData("name:code-review\r\ndescription: Local workflow", false, false, false)]
    [InlineData("name:code-review\r\ndescription: Local workflow", false, true, false)]
    [InlineData("name:code-review\r\ndescription: Local workflow", true, false, false)]
    [InlineData("name: code-review # old workflow\r\ndescription: [unfinished", false, false, false)]
    [InlineData("name: code-review # old workflow\r\ndescription: [unfinished", true, true, false)]
    [InlineData("\"name\" : 'code-review' # old workflow\r\ndescription: [unfinished", false, true, true)]
    [InlineData("\"name\" : 'code-review' # old workflow\r\ndescription: [unfinished", true, false, false)]
    public void OlderArchiveDeclarationsCanBeRestoredVerbatim(string header, bool interrupted, bool flat, bool upgraded)
    {
        var folder = Project();
        var path = flat ? ".codex/skills/code-review.md" : ".ai/skills/Old review/SKILL.md";
        var oldEntry = $"---\r\n{header}\r\n---\r\nOld workflow.\r\n";
        Write(folder,path,oldEntry);
        var original = Snapshot(folder);
        Assert.DoesNotContain(manager.Plan(folder).Changes,c => c.Path == path);

        // Build a real transaction and substitute the exact original bytes
        // that the previous discovery grammar would have archived.
        Write(folder,path,LegacyEntry("code-review"));
        var plan = manager.Plan(folder);
        var index = Array.FindIndex(plan.Images,i => i.Path == path);
        Assert.True(index >= 0);
        if (interrupted)
        {
            Assert.Throws<InterruptedWrite>(() => manager.Execute(plan,(phase,i) =>
            {
                if (i == index && phase == "published") throw new InterruptedWrite();
            }));
        }
        else manager.Apply(plan);
        var history = Manager.History(folder);
        var record = Path.Combine(history,interrupted ? "pending.json" : "previous.json");
        var journal = Decode<Envelope>(File.ReadAllBytes(record)).Transaction;
        var bytes = Utf8.GetBytes(oldEntry);
        journal.Images[index] = journal.Images[index] with { Before = bytes };
        if (interrupted)
            File.WriteAllBytes(Path.Combine(history,$"{journal.Id}-{Hash(Utf8.GetBytes(path))}.old"),bytes);
        File.WriteAllBytes(record,Encode(new Envelope(Hash(Encode(journal)),journal)));

        var restarted = new Manager(Bundle.BuiltIn);
        if (upgraded)
        {
            var update = new Manager(Bundle.Open(NextKit()));
            update.Apply(update.Plan(folder));
            restarted.Apply(restarted.Undo(folder));
            Assert.Equal("Not installed",restarted.Inspect(folder).UndoVersion);
        }
        restarted.Apply(restarted.Undo(folder,interrupted));
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void ExternalResetStartsANewAdoptionWithNoEarlierUndoPoint()
    {
        var folder = Project();
        Write(folder,Runner,LegacyEntry("plan-runner"));
        var original = Snapshot(folder);
        var oldAdoption = manager.Plan(folder);
        manager.Apply(oldAdoption);

        // A checkout reset can restore the working files while leaving the
        // local history directory outside the checkout intact.
        foreach (var image in oldAdoption.Images)
        {
            var path = Path.Combine(folder,image.Path);
            if (image.Before == null) File.Delete(path);
            else File.WriteAllBytes(path,image.Before);
        }
        Assert.Equal(original,Snapshot(folder));
        Assert.Null(manager.Inspect(folder).UndoVersion);
        var newAdoption = manager.Plan(folder);
        manager.Apply(newAdoption);
        manager.Apply(manager.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
        Assert.Null(manager.Inspect(folder).UndoVersion);
        Assert.Throws<IOException>(() => manager.Undo(folder));
    }

    [Fact]
    public void OldRollbackJournalDoesNotBecomeAnEarlierInstallation()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        var update = new Manager(Bundle.Open(NextKit()));
        update.Apply(update.Plan(folder));
        update.Apply(update.Undo(folder));
        var path = Path.Combine(Manager.History(folder),"previous.json");
        // Stage 4 journals used the same before/after images with no direction flag.
        var old = Decode<Envelope>(File.ReadAllBytes(path)).Transaction with { History = null };
        File.WriteAllBytes(path,Encode(new Envelope(Hash(Encode(old)),old)));
        Assert.Equal("1.0.0-rc.1",manager.Inspect(folder).Version);
        Assert.Null(manager.Inspect(folder).UndoVersion);
        Assert.Throws<IOException>(() => manager.Undo(folder));

        update.Apply(update.Plan(folder));
        update.Apply(update.Undo(folder));
        Assert.Equal("1.0.0-rc.1",manager.Inspect(folder).Version);
        Assert.Null(manager.Inspect(folder).UndoVersion);
    }

    [Fact]
    public void OlderFirstAdoptionWithStaleParentStillRestoresOriginalProject()
    {
        var folder = Project();
        Write(folder,Runner,LegacyEntry("plan-runner"));
        Write(folder,"AGENTS.md","Original application guidance.\r\n");
        var original = Snapshot(folder);
        manager.Apply(manager.Plan(folder));
        var path = Path.Combine(Manager.History(folder),"previous.json");
        var journal = Decode<Envelope>(File.ReadAllBytes(path)).Transaction
            with { History = new HistoryLink(Guid.NewGuid().ToString("N"),false) };
        File.WriteAllBytes(path,Encode(new Envelope(Hash(Encode(journal)),journal)));

        manager.Apply(manager.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
        Assert.Null(manager.Inspect(folder).UndoVersion);
        Assert.Throws<IOException>(() => manager.Undo(folder));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OlderArchivedDowngradeNeverBecomesAnEarlierInstallation(bool alreadyRolledBack)
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        var previous = Snapshot(folder);
        var update = new Manager(Bundle.Open(NextKit()));
        update.Apply(update.Plan(folder));
        update.Apply(update.Undo(folder));
        var history = Manager.History(folder);
        var path = Path.Combine(history,"previous.json");
        var rollback = Decode<Envelope>(File.ReadAllBytes(path)).Transaction;
        var oldDowngrade = rollback with { Id = Guid.NewGuid().ToString("N"), History = null };
        File.WriteAllBytes(Path.Combine(history,$"archive-{oldDowngrade.Id}.json"),
            Encode(new Envelope(Hash(Encode(oldDowngrade)),oldDowngrade)));

        if (!alreadyRolledBack) update.Apply(update.Plan(folder));
        var current = Decode<Envelope>(File.ReadAllBytes(path)).Transaction
            with { History = new HistoryLink(oldDowngrade.Id,alreadyRolledBack) };
        File.WriteAllBytes(path,Encode(new Envelope(Hash(Encode(current)),current)));
        if (!alreadyRolledBack) update.Apply(update.Undo(folder));

        Assert.Equal(previous,Snapshot(folder));
        Assert.Equal("1.0.0-rc.1",manager.Inspect(folder).Version);
        Assert.Null(manager.Inspect(folder).UndoVersion);
        Assert.Throws<IOException>(() => manager.Undo(folder));
    }

    [Fact]
    public void OnlyHistoryForTheCurrentLockCanBeLinkedToAnUpgrade()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        var path = Path.Combine(Manager.History(folder),"previous.json");
        var stale = File.ReadAllBytes(path);
        var update = new Manager(Bundle.Open(NextKit()));
        update.Apply(update.Plan(folder));
        // Simulate history left at a different installation after checkout changes.
        File.WriteAllBytes(path,stale);
        Assert.Equal("1.0.0-rc.2",manager.Inspect(folder).Version);
        Assert.Null(manager.Inspect(folder).UndoVersion);
        var newer = new Manager(Bundle.Open(NextKit(version:"1.0.0-rc.3")));
        newer.Apply(newer.Plan(folder));
        newer.Apply(newer.Undo(folder));
        Assert.Equal("1.0.0-rc.2",newer.Inspect(folder).Version);
        Assert.Null(newer.Inspect(folder).UndoVersion);
    }

    [Fact]
    public void UpgradeRollbackPreservesTheOriginalAdoptionForAnotherRollback()
    {
        var folder = Project();
        Write(folder,Runner,LegacyEntry("plan-runner"));
        var original = Snapshot(folder);
        manager.Apply(manager.Plan(folder));
        var firstInstallation = Snapshot(folder);
        var update = new Manager(Bundle.Open(NextKit()));
        update.Apply(update.Plan(folder));
        Assert.Equal("1.0.0-rc.2",update.Inspect(folder).Version);
        Assert.Equal(update.Kit.Files[Runner],Read(folder,Runner));
        Assert.NotEqual(manager.Kit.Files[Runner],Read(folder,Runner));

        var restarted = new Manager(Bundle.BuiltIn);
        var previous = restarted.Undo(folder);
        Assert.Equal("1.0.0-rc.1",previous.Target);
        Assert.Equal(0,previous.LegacyFileCount);
        restarted.Apply(previous);
        Assert.Equal(firstInstallation,Snapshot(folder));
        Assert.Equal(manager.Kit.Files[Runner],Read(folder,Runner));
        restarted.Apply(restarted.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void LegacyEditOrReuseOfItsOriginalPathBlocksRollback()
    {
        var folder = Project();
        const string retired = ".ai/skills/guide/SKILL.md";
        Write(folder,retired,LegacyEntry("code-review"));
        Write(folder,Runner,LegacyEntry("plan-runner"));
        manager.Apply(manager.Plan(folder));
        var undo = manager.Undo(folder);
        Write(folder,retired,LegacyEntry("unrelated-new-skill"));
        Write(folder,"AGENTS.md","A user edit made after the adoption.");
        var edited = Snapshot(folder);
        var blocked = manager.Undo(folder);
        Assert.Contains(blocked.Changes,c => c.Path == retired && c.Kind == Change.Conflict);
        Assert.Contains(blocked.Changes,c => c.Path == "AGENTS.md" && c.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(undo));
        Assert.Equal(edited,Snapshot(folder));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InterruptedAdoptionOrAdoptionRollbackRestoresThePreOperationState(bool rollback)
    {
        var folder = Project();
        const string retired = ".ai/skills/custom-directory/SKILL.md";
        Write(folder,retired,LegacyEntry("plan-runner"));
        Write(folder,Runner,LegacyEntry("plan-runner"));
        if (rollback) manager.Apply(manager.Plan(folder));
        var original = Snapshot(folder);
        var plan = rollback ? manager.Undo(folder) : manager.Plan(folder);
        int index = Array.FindIndex(plan.Changes,c => c.Path == retired);
        Assert.True(index >= 0);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan,(phase,i) =>
        {
            if (i == index && phase == "published") throw new InterruptedWrite();
        }));
        var restarted = new Manager(Bundle.BuiltIn);
        Assert.True(restarted.Inspect(folder).Recovery);
        var presentation = ReviewItem.Prepare(restarted,new ProjectRow(restarted,folder),Operation.Recover);
        Assert.True(presentation.Ready,presentation.Detail);
        var recovery = presentation.Preview!;
        if (rollback)
        {
            Assert.Contains("Restore the installed Praxis 1.0.0-rc.1 skills and their AGENTS.md routing",presentation.Detail);
            Assert.DoesNotContain("Restore the original engineering skills",presentation.Detail);
            Assert.Contains(recovery.Changes,c => c.Path == retired && c.Kind == Change.Retire && c.After == null);
        }
        else
        {
            Assert.Contains("Restore the original engineering skills and project routing",presentation.Detail);
            Assert.Contains(recovery.Changes,c => c.Path == retired && c.Kind == Change.Restore && c.After != null);
        }
        restarted.Apply(recovery);
        Assert.Equal(original,Snapshot(folder));
    }

    private static string LegacyEntry(string name) =>
        $"---\r\nname: {name}\r\ndescription: Local workflow\r\n---\r\n\r\nOld {name} logic.\r\n";

    [Fact]
    public void CoreInstallsAndRollsBackItsOwnLicenseWithoutTakingOverProjectNotices()
    {
        var folder = Project();
        Write(folder,"LICENSE","Application license.");
        var original = Snapshot(folder);
        manager.Apply(manager.Plan(folder));
        Assert.Equal(Bundle.Resource("LICENSE"),Read(folder,License));
        Assert.Equal("Application license.",File.ReadAllText(Path.Combine(folder,"LICENSE")));
        manager.Apply(manager.Undo(folder));
        Assert.Equal(original,Snapshot(folder));

        Write(folder,License,"Existing local notice.");
        var before = Snapshot(folder);
        var blocked = manager.Plan(folder);
        Assert.Contains(blocked.Changes,c => c.Path == License && c.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(blocked));
        Assert.Equal(before,Snapshot(folder));
    }

    [Fact]
    public void ReviewedAlphaCanUpgradeToRc1AndRollBackToTheExactAlphaPin()
    {
        var folder = Project();
        Write(folder,Companion,"Application guidance.");
        manager.Apply(manager.Plan(folder,["wpf"]));
        var pin = Decode<Pin>(Read(folder,LockPath)!);
        var alphaCatalog = Utf8.GetString(Read(folder,CatalogPath)!)
            .Replace("1.0.0-rc.1","0.1.0-alpha.1",StringComparison.Ordinal);
        Write(folder,CatalogPath,alphaCatalog);
        pin.Files.Remove(License);
        File.Delete(Path.Combine(folder,License));
        foreach (var path in pin.Files.Keys.ToArray())
        {
            pin.Files[path] = Bundle.AlphaOwners[path].Sha256;
            Assert.Equal(pin.Files[path],TextHash(Read(folder,path)));
        }
        var alpha = pin with { FrameworkVersion = "0.1.0-alpha.1", ManifestId = Bundle.AlphaManifestId };
        File.WriteAllBytes(Path.Combine(folder,LockPath),Encode(alpha));
        var original = Snapshot(folder);

        var row = new ProjectRow(manager,folder);
        Assert.True(row.IsUpdate,row.Message);
        var update = row.Plan!;
        Assert.Equal("1.0.0-rc.1",update.Target);
        Assert.Contains(update.Changes,c => c.Path == License && c.Kind == Change.Add);
        manager.Apply(update);
        Assert.Equal(Bundle.Resource("LICENSE"),Read(folder,License));
        Assert.Equal("1.0.0-rc.1",manager.Inspect(folder).Version);
        manager.Apply(manager.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
        Assert.Null(manager.Inspect(folder).UndoVersion);

        var differentPin = alpha with { ManifestId = manager.Kit.Id };
        File.WriteAllBytes(Path.Combine(folder,LockPath),Encode(differentPin));
        Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
    }

    [Fact]
    public void Rc1DoesNotEnableAnUnknownMajorUpgrade()
    {
        var folder = Project();
        var previewBundle = new Manager(Bundle.Open(NextKit(version:"0.1.0-alpha.2")));
        previewBundle.Apply(previewBundle.Plan(folder));
        var original = Snapshot(folder);
        Assert.Contains("A major upgrade needs a migration",Assert.Throws<InvalidDataException>(() => manager.Plan(folder)).Message);
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void IncludedReleaseMatchesVerifiedKitAndPilotRules()
    {
        Assert.Equal("4BE7BD8316F76A783A72F501C030D10AB79124CD036C321B140E6CD2208F6831",manager.Kit.Id);
        Assert.Equal(27,manager.Kit.Files.Count);
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Cases.json")));
        var cases = json.RootElement.GetProperty("fileCases");
        Assert.Equal(14,cases.GetArrayLength());
        foreach (var c in cases.EnumerateArray())
        {
            string? Field(string name) => c.TryGetProperty(name,out var field) ? field.GetString() : null;
            Assert.Equal(Field("expected"),Manager.Decide(c.GetProperty("reservedLocal").GetBoolean(),Field("base"),
                Field("current"),Field("target")).ToString());
        }
    }

    [Fact]
    public void DiscoveryStopsAtProjectsAndSkipsFrameworkAndDuplicates()
    {
        var a = Project("Area/A");
        var b = Project("B");
        Write(a,"nested/x.csproj","");
        Write(lab,"Praxis/Praxis.slnx","");
        Write(lab,"Praxis/Build-Candidate.ps1","");
        Write(lab,"node_modules/left/package.json","");
        var before = Snapshot(lab);
        var scan = Projects.Discover([lab,lab,a]);
        Assert.Equal([a,b],scan.Projects);
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void AddingAnExplicitRootExtendsDiscoveryRegardlessOfScanOrder()
    {
        var target = Project("Area/Layers/Deep/Nested project");
        var added = Path.GetDirectoryName(target)!;
        Assert.Empty(Projects.Discover([lab]).Projects);
        Assert.Equal([target],Projects.Discover([lab,added]).Projects);
        Assert.Equal([target],Projects.Discover([added,lab]).Projects);
    }

    [Fact]
    public void RollbackRequiresCompatibilityWithTheCurrentProjectDeclaration()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        Write(folder,ProfilePath,ProfileText);
        Write(folder,"tools/project/Verify.ps1","unused");
        manager.Apply(manager.Plan(folder));
        var before = Snapshot(folder);
        var rollback = manager.Undo(folder);
        Assert.True(rollback.Blocked);
        Assert.Contains("framework.json",rollback.Issue);
        Assert.Throws<InvalidDataException>(() => manager.Apply(rollback));
        Assert.Equal(before,Snapshot(folder));
        Write(folder,ProfilePath,ProfileText.Replace("[\"wpf\",\"sqlite\"]","[]"));
        manager.Apply(manager.Undo(folder));
        Assert.False(manager.Plan(folder).CanApply);
    }

    [Fact]
    public void MissingPublishedReplacementBlocksRecoveryBeforeAnyFilesChange()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        var next = new Manager(Bundle.Open(NextKit()));
        var update = next.Plan(folder);
        var entry = Array.FindIndex(update.Changes,change => change.Path == Policy);
        Assert.True(entry > 0);
        Assert.Throws<InterruptedWrite>(() => next.Execute(update,(phase,i) =>
        {
            if (i == entry && phase == "published") throw new InterruptedWrite();
        }));
        File.Delete(Path.Combine(folder,Policy));
        var before = Snapshot(folder);
        var restarted = new Manager(Bundle.BuiltIn);
        var recovery = restarted.Undo(folder,true);
        Assert.Contains(recovery.Changes,change => change.Path == Policy && change.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => restarted.Apply(recovery));
        Assert.Equal(before,Snapshot(folder));
        Assert.True(restarted.Inspect(folder).Recovery);
    }

    [Fact]
    public void PreviewInstallRepeatAndRollbackLeaveLocalFilesAlone()
    {
        var folder = Project();
        Write(folder,Companion,"private rule");
        Write(folder,"AGENTS.md","local instructions");
        Write(folder,"tools/project/Verify.ps1","should never run");
        Write(folder,ProfilePath,ProfileText);
        var original = Snapshot(folder);
        var plan = manager.Plan(folder,["services"]);
        Assert.Contains("dotnet",plan.Modules);
        Assert.Contains("ui",plan.Modules);
        Assert.Contains("database",plan.Modules);
        Assert.DoesNotContain("services",plan.Modules);
        Assert.Equal(original,Snapshot(folder));
        Assert.False(Directory.Exists(Manager.History(folder)));
        manager.Apply(plan);
        Assert.Equal("1.0.0-rc.1", manager.Inspect(folder).Version);
        Assert.False(manager.Plan(folder).CanApply);
        Assert.Throws<InvalidDataException>(() => manager.Apply(plan));
        Assert.Equal("Not installed",manager.Inspect(folder).UndoVersion);
        manager.Apply(manager.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void RollbackRestoresOriginalBytesAndPreviousVersionAcrossRestart()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder,["wpf","services"]));
        var old = File.ReadAllText(Path.Combine(folder,Policy)).Replace("\n","\r\n");
        Write(folder,Policy,old);
        Assert.False(manager.Plan(folder).CanApply);
        var original = Snapshot(folder);
        var next = new Manager(Bundle.Open(NextKit(true)));
        var update = next.Plan(folder,["sqlite"]);
        Assert.Contains(update.Changes,c => c.Path.EndsWith("services.md") && c.Kind == Change.Retire);
        Assert.Contains(update.Changes,c => c.Path == Policy && c.Kind == Change.Update);
        next.Apply(update);
        Assert.Equal("1.0.0-rc.2", manager.Inspect(folder).Version);
        Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
        Assert.False(next.Plan(folder).CanApply);
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(folder));
        Assert.Equal(original,Snapshot(folder));
        Assert.False(manager.Plan(folder).CanApply);
    }

    [Fact]
    public void MixedBatchIsIndependentAndNeverIncludesOtherProjects()
    {
        var a = Project("A");
        var b = Project("B");
        var c = Project("C");
        var original = Snapshot(c);
        var plans = new[]{manager.Plan(a),manager.Plan(b)};
        Write(b,Runner,"concurrent edit");
        var result = manager.ApplyBatch(plans);
        Assert.True(result[0].Succeeded);
        Assert.False(result[1].Succeeded);
        Assert.Equal("concurrent edit",File.ReadAllText(Path.Combine(b,Runner)));
        Assert.Null(manager.Inspect(b).Version);
        Assert.Equal(original,Snapshot(c));
        Assert.Throws<InvalidDataException>(() => manager.ApplyBatch([plans[0],plans[0]]));
    }

    [Fact]
    public void MultipleProjectsUpgradeAndRollbackAsAGroup()
    {
        var projects = new[] {Project("A"),Project("B"),Project("C")};
        var install = projects.Select(p => manager.Plan(p)).ToArray();
        Assert.All(manager.ApplyBatch(install),r => Assert.True(r.Succeeded,r.Detail));
        var next = new Manager(Bundle.Open(NextKit()));
        Assert.All(next.ApplyBatch(projects.Select(p => next.Plan(p)).ToArray()),r => Assert.True(r.Succeeded,r.Detail));
        var batch = projects.Take(2).Select(p => next.Undo(p)).ToArray();
        Assert.All(next.ApplyBatch(batch),r => Assert.True(r.Succeeded,r.Detail));
        Assert.Equal(["1.0.0-rc.1","1.0.0-rc.1","1.0.0-rc.2"],projects.Select(p => next.Inspect(p).Version));
    }

    [Fact]
    public void ExistingUnownedFileAndManualDeletionBlockTheEntireProject()
    {
        var folder = Project();
        Write(folder,Runner,"---\nname: personal-notes\n---\nKeep this unrelated skill in place.\n");
        var blocked = manager.Plan(folder);
        Assert.True(blocked.Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Apply(blocked));
        File.Delete(Path.Combine(folder,Runner));
        manager.Apply(manager.Plan(folder));
        File.Delete(Path.Combine(folder,Policy));
        Assert.True(manager.Plan(folder).Blocked);
        Assert.True(manager.Undo(folder).Blocked);
    }

    [Fact]
    public void RejectsStalePreviewEvenIfOnlyTheProfileChanged()
    {
        var folder = Project();
        Write(folder,ProfilePath,ProfileText);
        Write(folder,"tools/project/Verify.ps1","unused");
        var plan = manager.Plan(folder);
        Write(folder,ProfilePath,ProfileText.Replace("explicit","disabled"));
        Assert.Throws<InvalidDataException>(() => manager.Apply(plan));
        Assert.Null(Read(folder,LockPath));
    }

    [Fact]
    public void RejectsTamperedReleaseBeforeWriting()
    {
        var folder = Project();
        var path = NextKit();
        var next = new Manager(Bundle.Open(path));
        var plan = next.Plan(folder);
        Write(Path.GetDirectoryName(path)!,"framework/payload/framework/policy.md","changed");
        var before = Snapshot(folder);
        Assert.Throws<InvalidDataException>(() => next.Apply(plan));
        Assert.Equal(before,Snapshot(folder));
    }

    [Fact]
    public void RejectsCrossOwnedPathsAndUnknownLocks()
    {
        var path = NextKit();
        var json = File.ReadAllText(path).Replace(Policy,Companion);
        File.WriteAllText(path,json);
        Assert.Throws<InvalidDataException>(() => Bundle.Open(path));
        var folder = Project();
        Write(folder,LockPath,"{\"schemaVersion\":999}");
        Assert.Throws<JsonException>(() => manager.Plan(folder));
        Assert.NotNull(manager.Inspect(folder).Issue);
    }

    [Theory]
    [InlineData("before",CatalogPath)]
    [InlineData("parked",CatalogPath)]
    [InlineData("published",CatalogPath)]
    [InlineData("published",LockPath)]
    public void RecoverInterruptedUpdateAfterRestart(string when,string path)
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        var before = Snapshot(folder);
        var next = new Manager(Bundle.Open(NextKit()));
        var update = next.Plan(folder);
        Assert.Throws<InterruptedWrite>(() => next.Execute(update,(phase,i) =>
        {
            if (update.Changes[i].Path == path && phase == when) throw new InterruptedWrite();
        }));
        Assert.True(manager.Inspect(folder).Recovery);
        Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(folder,true));
        Assert.Equal(before,Snapshot(folder));
        Assert.False(restarted.Inspect(folder).Recovery);
    }

    [Fact]
    public void NormalFailureUnwindsEarlierWrites()
    {
        var folder = Project();
        var original = Snapshot(folder);
        Assert.Throws<IOException>(() => manager.Execute(manager.Plan(folder),(phase,i) =>
        {
            if (i == 3 && phase == "before") throw new IOException("test failure");
        }));
        Assert.Equal(original,Snapshot(folder));
        Assert.False(manager.Inspect(folder).Recovery);
    }

    [Fact]
    public void PreserveConcurrentEditToPublishedFileAndRequireRecovery()
    {
        var folder = Project();
        var plan = manager.Plan(folder);
        var file = plan.Changes[0].Path;
        Assert.Throws<IOException>(() => manager.Execute(plan,(phase,i) =>
        {
            if (i == 0 && phase == "published")
            {
                Write(folder,file,"local edit");
                throw new IOException("stop");
            }
        }));
        Assert.Equal("local edit",File.ReadAllText(Path.Combine(folder,file)));
        Assert.True(manager.Inspect(folder).Recovery);
        Assert.True(manager.Undo(folder,true).Blocked);
        File.WriteAllBytes(Path.Combine(folder,file),manager.Kit.Files[file]);
        manager.Apply(manager.Undo(folder,true));
        Assert.Null(Read(folder,file));
    }

    [Fact]
    public void SameVersionModuleChangeAndRetirementUseThePreviousSelection()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        manager.Apply(manager.Plan(folder,["services","wpf"]));
        var next = new Manager(Bundle.Open(NextKit(true)));
        var update = next.Plan(folder);
        Assert.Contains("wpf",update.Modules);
        Assert.DoesNotContain("services",update.Modules);
        Assert.Contains(update.Changes,c => c.Path.EndsWith("services.md") && c.Kind == Change.Retire);
        next.Apply(update);
        next.Apply(next.Undo(folder));
        Assert.True(File.Exists(Path.Combine(folder,".agents/framework/modules/services.md")));
    }

    [Fact]
    public void ExplicitProfileCannotBeSilentlyRelaxed()
    {
        var folder = Project();
        Write(folder,ProfilePath,ProfileText.Replace("wpf","services"));
        Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
        Write(folder,"tools/project/Verify.ps1","unused");
        manager.Apply(manager.Plan(folder));
        var next = new Manager(Bundle.Open(NextKit(true)));
        var original = Snapshot(folder);
        Assert.Throws<InvalidDataException>(() => next.Plan(folder));
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void ConcurrentWriterBlocksApplyAndRollbackRechecksThePreview()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        var undo = manager.Undo(folder);
        using (File.Open(Path.Combine(Manager.History(folder),"writer"),FileMode.Open,FileAccess.Write,FileShare.None))
            Assert.Throws<IOException>(() => manager.Apply(undo));
        Write(folder,Runner,"keep these edits");
        Assert.Throws<InvalidDataException>(() => manager.Apply(undo));
        Assert.Equal("keep these edits",File.ReadAllText(Path.Combine(folder,Runner)));
    }

    [Fact]
    public void RejectsInconsistentNewlinesEvenWhenReleaseHashMatches()
    {
        var path = NextKit();
        var manifest = Decode<Manifest>(File.ReadAllBytes(path));
        int index = Array.FindIndex(manifest.Files,f => f.Path == Policy);
        var entry = manifest.Files[index];
        var bytes = Utf8.GetBytes("Windows\r\n");
        File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(path)!,entry.Source),bytes);
        manifest.Files[index] = entry with { Sha256 = Hash(bytes) };
        File.WriteAllBytes(path,Encode(manifest));
        Assert.Throws<InvalidDataException>(() => Bundle.Open(path));
    }

    [Fact]
    public void MissingBackupLeavesRecoveryPending()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder));
        var next = new Manager(Bundle.Open(NextKit()));
        var update = next.Plan(folder);
        Assert.Throws<InterruptedWrite>(() => next.Execute(update,(phase,i) =>
        {
            if (update.Changes[i].Path == CatalogPath && phase == "published") throw new InterruptedWrite();
        }));
        File.Delete(Directory.GetFiles(Manager.History(folder),"*.old").Single());
        var recovery = next.Undo(folder,true);
        Assert.True(recovery.Blocked);
        Assert.Throws<InvalidDataException>(() => next.Apply(recovery));
        Assert.True(next.Inspect(folder).Recovery);
    }

    [Fact]
    public void InterruptedRollbackRestoresTheUpdatedVersion()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder,["sqlite"]));
        var next = new Manager(Bundle.Open(NextKit()));
        next.Apply(next.Plan(folder,["wpf"]));
        var original = Snapshot(folder);
        var rollback = next.Undo(folder);
        Assert.Throws<InterruptedWrite>(() => next.Execute(rollback,(phase,i) =>
        {
            if (rollback.Changes[i].Path == CatalogPath && phase == "parked") throw new InterruptedWrite();
        }));
        manager.Apply(manager.Undo(folder,true));
        Assert.Equal(original,Snapshot(folder));
        Assert.Equal("1.0.0-rc.1",manager.Inspect(folder).UndoVersion);
    }

    [Fact]
    public void CleanConsumerRunsPinnedToolsAlone()
    {
        var source = Project("Source");
        manager.Apply(manager.Plan(source,["wpf"]));
        var clean = Project("Clean");
        foreach (var file in Directory.GetFiles(source,"*",SearchOption.AllDirectories))
        {
            var path = Path.GetRelativePath(source,file);
            if (path.StartsWith(".git")) continue;
            var target = Path.Combine(clean,path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file,target);
        }
        Assert.False(manager.Plan(clean).CanApply);
        Assert.Null(manager.Inspect(clean).UndoVersion);
        var output = Run(clean,"pwsh","-NoProfile","-NonInteractive","-Command",
            "$ErrorActionPreference='Stop'; . ./tools/engineering/ReviewContract.ps1; " +
            "$project=Read-PraxisProject (Resolve-Path .agents/framework).Path '" + ProfileText + "'; " +
            "(Get-PraxisAssignment $project Correction @{allTestsNeeded=$true}) | ForEach-Object { $_.reviewScope; $_.testScope }");
        Assert.Equal(["Focused","Full"],output.Split(['\r','\n'],StringSplitOptions.RemoveEmptyEntries));
    }
}
