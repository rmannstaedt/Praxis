using Praxis.Engine;
using Praxis.Desktop;
using Praxis.Trials;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Provides isolated project fixtures to verify installation, updates and rollback.
public sealed partial class InstallerTests : IDisposable
{
    readonly string lab = Directory.CreateTempSubdirectory("Praxis Installer ").FullName;
    readonly IDisposable profile;

    public InstallerTests() => profile = HistoryLocation.Isolate(lab);
    readonly Manager manager = new(Bundle.BuiltIn);
    internal const string NextRelease = "1.200.0";
    internal const string LaterRelease = "1.200.1";
    const string Companion = ".agents/skills/code-review/references/project-guidance.md";
    const string Policy = ".agents/framework/policy.md";
    const string Runner = ".agents/skills/plan-runner/SKILL.md";
    const string License = ".agents/framework/LICENSE";

    const string ProfileText = """
        {"schemaVersion":1,"modules":["wpf","sqlite"],"verificationGuide":"docs/Verify.md",
        "interactiveTests":"explicit","independentReview":"requiredForImplementation"}
        """;

    public void Dispose()
    {
        if (Directory.GetParent(lab)?.FullName != Path.TrimEndingDirectorySeparator(Path.GetTempPath()) ||
            !Path.GetFileName(lab).StartsWith("Praxis Installer ",StringComparison.Ordinal)) throw new InvalidOperationException();
        profile.Dispose();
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
        using var process = TrialProcess.Start(info);
        var (text,error) = process.Capture(TimeSpan.FromMinutes(1),$"{command} in {dir}");
        Assert.True(process.Host.ExitCode == 0,error);
        return text.Trim();
    }

    private TrialProcess StartProcessFixture(bool capture,params string[] args)
    {
        var info = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = lab,UseShellExecute = false,CreateNoWindow = true,
            RedirectStandardInput = args[0] == "input",RedirectStandardOutput = capture,RedirectStandardError = capture,
            ArgumentList = { typeof(TrialProcess).Assembly.Location,"process-fixture" }
        };
        foreach (var argument in args) info.ArgumentList.Add(argument);
        return TrialProcess.Start(info);
    }

    [Fact]
    public void TrialProcessDrainsBothPipesWhileTheChildRuns()
    {
        using var process = StartProcessFixture(true,"pipes");
        var (output,error) = process.Capture(TimeSpan.FromSeconds(15),"Pipe fixture");
        Assert.Equal(0,process.Host.ExitCode);
        Assert.Equal(131072,output.Length);
        Assert.Equal(131072,error.Length);
    }

    [Fact]
    public void TrialProcessForwardsInputAndPreservesStructuredArguments()
    {
        using var process = StartProcessFixture(true,"input","Tool inventory","");
        process.Host.StandardInput.Write("request");
        process.Host.StandardInput.Close();
        var (output,error) = process.Capture(TimeSpan.FromSeconds(15),"Input fixture");
        Assert.Equal(0,process.Host.ExitCode);
        Assert.Equal("Tool inventory request",output);
        Assert.Empty(error);
    }

    [Theory]
    [InlineData(false,false)]
    [InlineData(true,false)]
    [InlineData(false,true)]
    [InlineData(true,true)]
    public async Task TrialProcessDeadlineStopsAndReapsTheOwnedTree(bool capture,bool rootExitsFirst)
    {
        string gateName = $@"Local\PraxisFixtureRoot-{Guid.NewGuid():N}";
        using var release = new EventWaitHandle(false,EventResetMode.AutoReset,gateName);
        using var process = StartProcessFixture(capture,"tree",gateName);
        using var startup = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        startup.CancelAfter(TimeSpan.FromSeconds(15));
        var ready = Path.Combine(lab,"tree.ready");
        while (!File.Exists(ready)) await Task.Delay(TimeSpan.FromMilliseconds(20),startup.Token);
        var ids = (await File.ReadAllTextAsync(ready,startup.Token)).Split(' ');
        using var root = Process.GetProcessById(int.Parse(ids[0]));
        using var child = Process.GetProcessById(int.Parse(ids[1]));
        if (rootExitsFirst)
        {
            release.Set();
            Assert.True(root.WaitForExit(TimeSpan.FromSeconds(10)));
            if (!capture) Assert.True(process.Host.WaitForExit(TimeSpan.FromSeconds(10)));
        }
        Assert.False(child.HasExited);
        var deadline = TimeSpan.FromMilliseconds(100);
        var error = Assert.Throws<TimeoutException>(() =>
        {
            if (capture) process.Capture(deadline,"Tree fixture");
            else process.WaitForExit(deadline,"Tree fixture");
        });
        Assert.Contains("Tree fixture exceeded its deadline",error.Message);
        Assert.True(process.Host.HasExited);
        Assert.True(root.HasExited);
        Assert.True(child.HasExited,"The descendant is still running after the timeout returned.");
        using var released = File.Open(Path.Combine(lab,"child.lock"),FileMode.Open,FileAccess.Write,FileShare.None);
    }

    [Fact]
    public void SetupTrialReapsItsLaunchedProcessWhenNormalCloseIsUnavailable()
    {
        string gateName = $@"Local\PraxisFixtureChild-{Guid.NewGuid():N}";
        using var ready = new EventWaitHandle(false,EventResetMode.AutoReset,gateName);
        using var process = Process.Start(new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = lab,UseShellExecute = false,CreateNoWindow = true,
            ArgumentList = { typeof(TrialProcess).Assembly.Location,"process-fixture","wait",gateName }
        })!;
        try
        {
            Assert.True(ready.WaitOne(TimeSpan.FromSeconds(15)));
            Assert.Contains("Manager did not close normally",Assert.Throws<InvalidDataException>(() =>
                SetupTrial.CloseTrialManager(process)).Message);
            Assert.True(process.HasExited);
            using var released = File.Open(Path.Combine(lab,"child.lock"),FileMode.Open,FileAccess.Write,FileShare.None);
        }
        finally { if (!process.HasExited) SetupTrial.CloseTrialManager(process); }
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

    private void InterruptAtLock(Preview change, Manager? writer = null)
    {
        Assert.Throws<InterruptedWrite>(() => (writer ?? manager).Execute(change,(phase,index) =>
        {
            if (phase == "published" && change.Changes[index].Path == LockPath) throw new InterruptedWrite();
        }));
    }

    static string[] Snapshot(string folder) => Directory.GetFiles(folder,"*",SearchOption.AllDirectories)
        .Select(p => Path.GetRelativePath(folder,p) + "=" + Hash(File.ReadAllBytes(p))).Order().ToArray();

    // A test-only subsequent release, generated in this test's private directory.
    internal string NextKit(bool retire = false, string version = NextRelease, bool architectureOnly = false)
    {
        var folder = Directory.CreateDirectory(Path.Combine(lab,"New Kit")).FullName;
        var data = Decode<Manifest>(Bundle.Resource("manifest.json"));
        // Keep the legacy manifest contract even when the current release orders its skills differently.
        var modules = Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.2","manifest.json")).Data.Modules;
        if (retire) modules.Remove("services");
        var files = new List<Entry>();
        foreach (var item in data.Files.Where(f => !retire || f.Module != "services"))
        {
            var bytes = Bundle.Resource(item.Source);
            if (architectureOnly && item.Path == ".agents/skills/architecture-review/SKILL.md")
                bytes = [..bytes,..Utf8.GetBytes("\nTrace one shared decision.\n")];
            if (!architectureOnly && item.Path == Policy) bytes = [..bytes,..Utf8.GetBytes("\nUpdated policy\n")];
            if (!architectureOnly && item.Path == Runner) bytes = [..bytes,..Utf8.GetBytes("\nUpdated plan-runner workflow for this test.\n")];
            if (item.Source == "catalog.json")
                bytes = Encode(new Catalog(version,1,Bundle.Supported,modules));
            var path = Path.Combine(folder,item.Source);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path,bytes);
            files.Add(item with { Sha256 = Hash(bytes) });
        }
        var manifest = data with { SchemaVersion=1, FrameworkVersion=version, Files=files.ToArray(), Modules=modules,
            Retired=retire ? [".agents/framework/modules/services.md"] : [] };
        var file = Path.Combine(folder,"manifest.json");
        File.WriteAllBytes(file,Encode(manifest));
        return file;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AdoptionAndRollbackRestoreAllLegacyLocationsAndOnlyThoseFiles(bool legacyInference)
    {
        var writer = legacyInference
            ? new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.2","manifest.json")))
            : manager;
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
        Write(folder,"docs/Review.md","Project gate.");
        var original = Snapshot(folder);

        var preview = legacyInference ? writer.Plan(folder) : writer.PlanSkills(folder,writer.Kit.Skills,[CodingTools.Codex]);
        Assert.False(preview.Blocked,preview.Issue);
        Assert.Contains("ui",preview.Modules);
        Assert.Equal(6,preview.LegacyFileCount);
        Assert.Contains(preview.Changes,c => c.Path == Runner && c.Kind == Change.Archive);
        Assert.Equal(original,Snapshot(folder));
        writer.Apply(preview, TestContext.Current.CancellationToken);

        Assert.Equal(writer.Kit.Files[Runner],Read(folder,Runner));
        Assert.Null(Read(folder,alternate));
        Assert.Null(Read(folder,alternateAsset));
        Assert.Null(Read(folder,flat));
        Assert.Contains("Praxis engineering workflows",File.ReadAllText(Path.Combine(folder,"AGENTS.md")));
        Assert.Equal("Current application guidance.",File.ReadAllText(Path.Combine(folder,Companion)));
        Assert.Equal(LegacyEntry("story-drafts"),File.ReadAllText(Path.Combine(folder,unrelated)));
        Assert.Equal("Personal notes.",File.ReadAllText(Path.Combine(folder,unrelatedGuide)));
        Assert.False(writer.Plan(folder).CanApply);

        var restarted = new Manager(Bundle.BuiltIn);
        var undo = restarted.Undo(folder);
        Assert.Contains(undo.Changes,c => c.Path == alternate && c.Kind == Change.Restore);
        restarted.Apply(undo, TestContext.Current.CancellationToken);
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
        Write(folder,nestedPath + "/docs/Gate.md","Local gate.");
        var nested = Path.Combine(folder,nestedPath);
        Run(nested,"git","init","--template=","--quiet",nested);
        Write(folder,worktreePath + "/.git","gitdir: ../metadata/worktrees/nested");
        Write(folder,worktreePath + "/AGENTS.md","Independent project guidance.");
        var original = Snapshot(folder);
        var plan = manager.Plan(folder);
        Assert.False(plan.Blocked);
        Assert.DoesNotContain(plan.Changes,c => c.Path.StartsWith(nestedPath,StringComparison.Ordinal) ||
            c.Path.StartsWith(worktreePath,StringComparison.Ordinal));
        manager.Apply(plan, TestContext.Current.CancellationToken);
        Assert.Equal("Local gate.",File.ReadAllText(Path.Combine(nested,"docs/Gate.md")));
        Assert.Equal("Independent project guidance.",File.ReadAllText(Path.Combine(folder,worktreePath,"AGENTS.md")));
        manager.Apply(manager.Undo(folder), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void NewNestedBoundaryBlocksRestorationBeforeAnyWrites()
    {
        var folder = Project();
        const string alternative = ".ai/skills/old-review";
        Write(folder,alternative + "/SKILL.md",LegacyEntry("code-review"));
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        Write(folder,alternative + "/.git","gitdir: ../metadata/worktrees/new");
        var before = Snapshot(folder);
        var rollback = manager.Undo(folder);
        Assert.Contains(rollback.Changes,c => c.Path == alternative + "/SKILL.md" && c.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(rollback, TestContext.Current.CancellationToken));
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
        manager.Apply(plan, TestContext.Current.CancellationToken);
        Assert.Null(Read(folder,annotated));
        Assert.NotNull(Read(folder,unrelated));
        manager.Apply(manager.Undo(folder), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(folder));
    }

    [Theory]
    [InlineData("name:code-review")]
    [InlineData("name: code-review # old workflow\ndescription: [unfinished")]
    public void MalformedLegacySkillIsNeverClaimed(string header)
    {
        var folder = Project();
        Write(folder,".ai/skills/old/SKILL.md",$"---\n{header}\n---\nPreserve");
        var before = Snapshot(folder);
        var plan = manager.Plan(folder);
        Assert.Equal(0,plan.LegacyFileCount);
        manager.Apply(plan, TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(folder), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(folder));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExternalResetStartsANewAdoptionWithNoEarlierUndoPoint(bool legacy)
    {
        var folder = Project();
        Write(folder,Runner,LegacyEntry("plan-runner"));
        var original = Snapshot(folder);
        var oldAdoption = manager.Plan(folder);
        manager.Apply(oldAdoption, TestContext.Current.CancellationToken);
        if (legacy)
        {
            var history = UseLegacyHistory(folder,lab);
            File.Delete(Resolve(folder,LockPath));
            Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
            Assert.True(Directory.Exists(history));
        }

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
        manager.Apply(newAdoption, TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(folder), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(folder));
        Assert.Null(manager.Inspect(folder).UndoVersion);
        Assert.Throws<IOException>(() => manager.Undo(folder));
    }

    [Fact]
    public void StaleHistoryCannotBeLinkedOrOverwrittenByAnUpgrade()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var path = Path.Combine(Manager.History(folder),"previous.json");
        var stale = File.ReadAllBytes(path);
        var update = new Manager(Bundle.Open(NextKit()));
        update.Apply(update.Plan(folder), TestContext.Current.CancellationToken);
        // Simulate history left at a different installation after checkout changes.
        File.WriteAllBytes(path,stale);
        Assert.Equal(NextRelease,manager.Inspect(folder).Version);
        Assert.Null(manager.Inspect(folder).UndoVersion);
        var newer = new Manager(Bundle.Open(NextKit(version:LaterRelease)));
        var before = Snapshot(folder);
        Assert.Throws<InvalidDataException>(() => newer.Plan(folder));
        Assert.Equal(before,Snapshot(folder));
        Assert.Equal(stale,File.ReadAllBytes(path));
        Assert.Equal(NextRelease,newer.Inspect(folder).Version);
        Assert.Null(newer.Inspect(folder).UndoVersion);
    }

    [Fact]
    public void UpgradeRollbackPreservesTheOriginalAdoptionForAnotherRollback()
    {
        var folder = Project();
        Write(folder,Runner,LegacyEntry("plan-runner"));
        var original = Snapshot(folder);
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var firstInstallation = Snapshot(folder);
        var update = new Manager(Bundle.Open(NextKit()));
        update.Apply(update.Plan(folder), TestContext.Current.CancellationToken);
        Assert.Equal(NextRelease,update.Inspect(folder).Version);
        Assert.Equal(update.Kit.Files[Runner],Read(folder,Runner));
        Assert.NotEqual(manager.Kit.Files[Runner],Read(folder,Runner));

        var restarted = new Manager(Bundle.BuiltIn);
        var previous = restarted.Undo(folder);
        Assert.Equal(manager.Kit.Version,previous.Target);
        Assert.Equal(0,previous.LegacyFileCount);
        restarted.Apply(previous, TestContext.Current.CancellationToken);
        Assert.Equal(firstInstallation,Snapshot(folder));
        Assert.Equal(manager.Kit.Files[Runner],Read(folder,Runner));
        restarted.Apply(restarted.Undo(folder), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void LegacyEditOrReuseOfItsOriginalPathBlocksRollback()
    {
        var folder = Project();
        const string retired = ".ai/skills/guide/SKILL.md";
        Write(folder,retired,LegacyEntry("code-review"));
        Write(folder,Runner,LegacyEntry("plan-runner"));
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var undo = manager.Undo(folder);
        Write(folder,retired,LegacyEntry("unrelated-new-skill"));
        Write(folder,"AGENTS.md","A user edit made after the adoption.");
        var edited = Snapshot(folder);
        var blocked = manager.Undo(folder);
        Assert.Contains(blocked.Changes,c => c.Path == retired && c.Kind == Change.Conflict);
        Assert.Contains(blocked.Changes,c => c.Path == "AGENTS.md" && c.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => manager.Apply(undo, TestContext.Current.CancellationToken));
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
        if (rollback) manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var original = Snapshot(folder);
        var plan = rollback ? manager.Undo(folder) : manager.Plan(folder);
        int index = Array.FindIndex(plan.Changes.ToArray(),c => c.Path == retired);
        Assert.True(index >= 0);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan, (phase,i) =>
        {
            if (i == index && phase == "published") throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        var restarted = new Manager(Bundle.BuiltIn);
        Assert.True(restarted.Inspect(folder).Recovery);
        var presentation = ReviewItem.Prepare(restarted,new ProjectRow(restarted,folder),Operation.Recover);
        Assert.True(presentation.Ready,presentation.Detail);
        var recovery = presentation.Preview!;
        if (rollback)
        {
            Assert.Contains($"Restore the installed Praxis {manager.Kit.Version} skills and their AGENTS.md routing",presentation.Detail);
            Assert.DoesNotContain("Restore the original engineering skills",presentation.Detail);
            Assert.Contains(recovery.Changes,c => c.Path == retired && c.Kind == Change.Retire && c.After == null);
        }
        else
        {
            Assert.Contains("Restore the original engineering skills and project routing",presentation.Detail);
            Assert.Contains(recovery.Changes,c => c.Path == retired && c.Kind == Change.Restore && c.After != null);
        }
        restarted.Apply(recovery, TestContext.Current.CancellationToken);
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
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        Assert.Equal(Bundle.Resource("LICENSE"),Read(folder,License));
        Assert.Equal("Application license.",File.ReadAllText(Path.Combine(folder,"LICENSE")));
        manager.Apply(manager.Undo(folder), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(folder));

        Write(folder,License,"Existing local notice.");
        var before = Snapshot(folder);
        var blocked = manager.Plan(folder);
        Assert.Contains(blocked.Changes,c => c.Path == License && c.Kind == Change.Conflict);
        Assert.True(((IList<FileChange>)blocked.Changes).IsReadOnly);
        Assert.False(blocked.CanApply);
        Assert.Throws<InvalidDataException>(() => manager.Apply(blocked, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(folder));
    }

    [Theory]
    [InlineData("1.6.2-rc.1")]
    [InlineData("1.6.2")]
    [InlineData("2.0.0")]
    public void UnsupportedVersionsAreRejectedAtImport(string version)
    {
        string path = NextKit(version:version);
        Assert.Throws<InvalidDataException>(() => Bundle.Open(path));
        var pin = Pin.Create(Package.Select(manager.Kit,[]) with { FrameworkVersion = version });
        Assert.Throws<InvalidDataException>(() => Pin.Read(Encode(pin)));
        var saved = new KitRegistration(path,version,Hash(File.ReadAllBytes(path)));
        Assert.Throws<InvalidDataException>(saved.Validate);
        if (version == "1.6.2")
            Assert.Equal(saved,Assert.Single((WorkspaceSettings.Empty with { Kits = [saved] }).Validate().Kits));
        File.AppendAllText(path,"\n");
        Assert.Throws<InvalidDataException>(() => Bundle.Open(path));
    }

    [Fact]
    public void IncludedReleaseMatchesVerifiedKitAndPilotRules()
    {
        Assert.Equal("1.7.6",manager.Kit.Version);
        Assert.Equal(Repository.ManagerVersion,typeof(Bundle).Assembly.GetName().Version);
        Assert.Equal(Repository.ManagerVersion,typeof(MainWindow).Assembly.GetName().Version);
        Assert.Equal("3866F5AED5D1E16B52C4ED0F1CAAE732CB28D128ADDE1BC121D248E46762E987",manager.Kit.Id);
        Assert.Equal(24,manager.Kit.Files.Count);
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
    public void DiscoveryStopsAtProjectsAndSkipsDuplicateCheckouts()
    {
        var a = Project("Area/A");
        var b = Project("B");
        Write(a,"nested/x.csproj","");
        Write(lab,"Praxis/Praxis.slnx","");
        Write(lab,"Praxis/src/Praxis.Engine/Praxis.Engine.csproj","");
        Write(lab,"node_modules/left/package.json","");
        var before = Snapshot(lab);
        var scan = Projects.Discover([lab,lab,a], cancellation: TestContext.Current.CancellationToken);
        Assert.Equal([a,b,Path.Combine(lab,"Praxis")],scan.Projects);
        Assert.Equal(before,Snapshot(lab));
    }

    [Fact]
    public void AddingAnExplicitRootExtendsDiscoveryRegardlessOfScanOrder()
    {
        var target = Project("Area/Layers/Deep/Nested project");
        var added = Path.GetDirectoryName(target)!;
        Assert.Empty(Projects.Discover([lab], cancellation: TestContext.Current.CancellationToken).Projects);
        Assert.Equal([target],Projects.Discover([lab,added], cancellation: TestContext.Current.CancellationToken).Projects);
        Assert.Equal([target],Projects.Discover([added,lab], cancellation: TestContext.Current.CancellationToken).Projects);
    }

    [Fact]
    public void RollbackRequiresCompatibilityWithTheCurrentProjectDeclaration()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        Write(folder,ProfilePath,ProfileText);
        Write(folder,"docs/Verify.md","unused");
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var before = Snapshot(folder);
        var rollback = manager.Undo(folder);
        Assert.True(rollback.Blocked);
        Assert.Contains("framework.json",rollback.Issue);
        Assert.Throws<InvalidDataException>(() => manager.Apply(rollback, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(folder));
        Write(folder,ProfilePath,ProfileText.Replace("[\"wpf\",\"sqlite\"]","[]"));
        manager.Apply(manager.Undo(folder), TestContext.Current.CancellationToken);
        Assert.False(manager.Plan(folder).CanApply);
    }

    [Fact]
    public void MissingPublishedReplacementBlocksRecoveryBeforeAnyFilesChange()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        var update = next.Plan(folder);
        var entry = Array.FindIndex(update.Changes.ToArray(),change => change.Path == Policy);
        Assert.True(entry > 0);
        Assert.Throws<InterruptedWrite>(() => next.Execute(update, (phase,i) =>
        {
            if (i == entry && phase == "published") throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        File.Delete(Path.Combine(folder,Policy));
        var before = Snapshot(folder);
        var restarted = new Manager(Bundle.BuiltIn);
        var recovery = restarted.Undo(folder,true);
        Assert.Contains(recovery.Changes,change => change.Path == Policy && change.Kind == Change.Conflict);
        Assert.Throws<InvalidDataException>(() => restarted.Apply(recovery, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(folder));
        Assert.True(restarted.Inspect(folder).Recovery);
    }

    [Fact]
    public void PreviewInstallRepeatAndRollbackLeaveLocalFilesAlone()
    {
        var folder = Project();
        Write(folder,Companion,"private rule");
        Write(folder,"AGENTS.md","local instructions");
        Write(folder,"docs/Verify.md","should never run");
        Write(folder,ProfilePath,ProfileText);
        var original = Snapshot(folder);
        var plan = manager.Plan(folder,["services"]);
        Assert.Contains("dotnet",plan.Modules);
        Assert.Contains("ui",plan.Modules);
        Assert.Contains("database",plan.Modules);
        Assert.DoesNotContain("services",plan.Modules);
        Assert.Equal(original,Snapshot(folder));
        Assert.False(Directory.Exists(Manager.History(folder)));
        manager.Apply(plan, TestContext.Current.CancellationToken);
        Assert.Equal(manager.Kit.Version,manager.Inspect(folder).Version);
        Assert.False(manager.Plan(folder).CanApply);
        Assert.Throws<InvalidDataException>(() => manager.Apply(plan, TestContext.Current.CancellationToken));
        Assert.Equal("Not installed",manager.Inspect(folder).UndoVersion);
        manager.Apply(manager.Undo(folder), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void RollbackRestoresOriginalBytesAndPreviousVersionAcrossRestart()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder,["wpf","services"]), TestContext.Current.CancellationToken);
        var old = File.ReadAllText(Path.Combine(folder,Policy)).Replace("\n","\r\n");
        Write(folder,Policy,old);
        Assert.False(manager.Plan(folder).CanApply);
        var original = Snapshot(folder);
        var next = new Manager(Bundle.Open(NextKit(true)));
        var update = next.Plan(folder,["sqlite"]);
        Assert.Contains(update.Changes,c => c.Path.EndsWith("services.md") && c.Kind == Change.Retire);
        Assert.Contains(update.Changes,c => c.Path == Policy && c.Kind == Change.Update);
        next.Apply(update, TestContext.Current.CancellationToken);
        Assert.Equal(NextRelease, manager.Inspect(folder).Version);
        Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
        Assert.False(next.Plan(folder).CanApply);
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(folder), TestContext.Current.CancellationToken);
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
        Assert.Equal([manager.Kit.Version,manager.Kit.Version,NextRelease],projects.Select(p => next.Inspect(p).Version));
    }

    [Fact]
    public void ExistingUnownedFileAndManualDeletionBlockTheEntireProject()
    {
        var folder = Project();
        Write(folder,Runner,"---\nname: personal-notes\n---\nKeep this unrelated skill in place.\n");
        var blocked = manager.Plan(folder);
        Assert.True(blocked.Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Apply(blocked, TestContext.Current.CancellationToken));
        File.Delete(Path.Combine(folder,Runner));
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        File.Delete(Path.Combine(folder,Policy));
        Assert.True(manager.Plan(folder).Blocked);
        Assert.True(manager.Undo(folder).Blocked);
    }

    [Fact]
    public void RejectsStalePreviewEvenIfOnlyTheProfileChanged()
    {
        var folder = Project();
        Write(folder,ProfilePath,ProfileText);
        Write(folder,"docs/Verify.md","unused");
        var plan = manager.Plan(folder);
        Write(folder,ProfilePath,ProfileText.Replace("explicit","disabled"));
        Assert.Throws<InvalidDataException>(() => manager.Apply(plan, TestContext.Current.CancellationToken));
        Assert.Null(Read(folder,LockPath));
    }

    [Fact]
    public void RejectsTamperedReleaseBeforeWriting()
    {
        var folder = Project();
        var path = NextKit();
        var next = new Manager(Bundle.Open(path));
        var plan = next.Plan(folder);
        Write(Path.GetDirectoryName(path)!,"guidance/policy.md","changed");
        var before = Snapshot(folder);
        Assert.Throws<InvalidDataException>(() => next.Apply(plan, TestContext.Current.CancellationToken));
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
    [InlineData("before",Policy)]
    [InlineData("parked",Policy)]
    [InlineData("published",Policy)]
    [InlineData("published",LockPath)]
    public void RecoverInterruptedUpdateAfterRestart(string when,string path)
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var before = Snapshot(folder);
        var next = new Manager(Bundle.Open(NextKit()));
        var update = next.Plan(folder);
        Assert.Throws<InterruptedWrite>(() => next.Execute(update, (phase,i) =>
        {
            if (update.Changes[i].Path == path && phase == when) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Assert.True(manager.Inspect(folder).Recovery);
        Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(folder,true), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(folder));
        Assert.False(restarted.Inspect(folder).Recovery);
    }

    [Fact]
    public void NormalFailureUnwindsEarlierWrites()
    {
        var folder = Project();
        var original = Snapshot(folder);
        Assert.Throws<IOException>(() => manager.Execute(manager.Plan(folder), (phase,i) =>
        {
            if (i == 3 && phase == "before") throw new IOException("test failure");
        }, TestContext.Current.CancellationToken));
        Assert.Equal(original,Snapshot(folder));
        Assert.False(manager.Inspect(folder).Recovery);
    }

    [Fact]
    public void PreserveConcurrentEditToPublishedFileAndRequireRecovery()
    {
        var folder = Project();
        var plan = manager.Plan(folder);
        var file = plan.Changes[0].Path;
        Assert.Throws<IOException>(() => manager.Execute(plan, (phase,i) =>
        {
            if (i == 0 && phase == "published")
            {
                Write(folder,file,"local edit");
                throw new IOException("stop");
            }
        }, TestContext.Current.CancellationToken));
        Assert.Equal("local edit",File.ReadAllText(Path.Combine(folder,file)));
        Assert.True(manager.Inspect(folder).Recovery);
        Assert.True(manager.Undo(folder,true).Blocked);
        File.WriteAllBytes(Path.Combine(folder,file),manager.Kit.Files[file]);
        manager.Apply(manager.Undo(folder,true), TestContext.Current.CancellationToken);
        Assert.Null(Read(folder,file));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReviewedLocalReplacementPreservesBothTheEditAndThePinnedHistory(bool interrupt)
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder),TestContext.Current.CancellationToken);
        var original = Read(folder,Runner)!;
        var edited = Utf8.GetString(original) + "\nProject author edit.\n";
        Write(folder,Runner,edited);
        var next = new Manager(Bundle.Open(NextKit()));
        var preview = next.Plan(folder);
        Assert.True(preview.Blocked);
        Assert.True(preview.InspectConflict(Runner).CanReplace);

        var backup = Path.Combine(lab,"skill.local.md");
        preview.SaveConflictCopy(Runner,backup);
        Assert.Throws<IOException>(() => preview.SaveConflictCopy(Runner,backup));
        var resolution = preview.WithConflictBackup(Runner,backup);
        Assert.True(resolution.CanApply);
        Write(folder,Runner,edited + "A further edit.");
        Assert.Throws<InvalidDataException>(() => next.Apply(resolution,TestContext.Current.CancellationToken));
        Assert.Equal(edited + "A further edit.",File.ReadAllText(Path.Combine(folder,Runner)));
        Write(folder,Runner,edited);

        if (interrupt)
        {
            Assert.Throws<InterruptedWrite>(() => next.Execute(resolution,(phase,index) =>
            {
                if (phase == "published" && resolution.Changes[index].Path == Runner) throw new InterruptedWrite();
            },TestContext.Current.CancellationToken));
            manager.Apply(manager.Undo(folder,true),TestContext.Current.CancellationToken);
            Assert.Equal(edited,File.ReadAllText(Path.Combine(folder,Runner)));
        }
        else
        {
            var library = Directory.CreateDirectory(Path.Combine(lab,"Library")).FullName;
            var draft = FrameworkDraft.FromConflict(next.Kit,preview,Runner,library);
            Assert.Equal(edited,File.ReadAllText(Path.Combine(draft.Folder,"skills","plan-runner","SKILL.md")));
            Assert.Throws<InvalidDataException>(() => FrameworkDraft.FromConflict(next.Kit,preview,Runner,library));
            next.Apply(resolution,TestContext.Current.CancellationToken);
            var restarted = new Manager(Bundle.BuiltIn);
            restarted.Apply(restarted.Undo(folder),TestContext.Current.CancellationToken);
            Assert.Equal(original,Read(folder,Runner));
        }
        Assert.Equal(edited,File.ReadAllText(backup));
    }

    [Fact]
    public void SameVersionModuleChangeAndRetirementUseThePreviousSelection()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(folder,["services","wpf"]), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit(true)));
        var update = next.Plan(folder);
        Assert.Contains("wpf",update.Modules);
        Assert.DoesNotContain("services",update.Modules);
        Assert.Contains(update.Changes,c => c.Path.EndsWith("services.md") && c.Kind == Change.Retire);
        next.Apply(update, TestContext.Current.CancellationToken);
        next.Apply(next.Undo(folder), TestContext.Current.CancellationToken);
        Assert.True(File.Exists(Path.Combine(folder,".agents/framework/modules/services.md")));
    }

    [Fact]
    public void ExplicitProfileCannotBeSilentlyRelaxed()
    {
        var folder = Project();
        Write(folder,ProfilePath,ProfileText.Replace("wpf","services"));
        Assert.Throws<InvalidDataException>(() => manager.Plan(folder));
        Write(folder,"docs/Verify.md","unused");
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit(true)));
        var original = Snapshot(folder);
        Assert.Throws<InvalidDataException>(() => next.Plan(folder));
        Assert.Equal(original,Snapshot(folder));
    }

    [Fact]
    public void ConcurrentWriterBlocksApplyAndRollbackRechecksThePreview()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var undo = manager.Undo(folder);
        using (File.Open(Path.Combine(Manager.History(folder),"writer"),FileMode.Open,FileAccess.Write,FileShare.None))
            Assert.Throws<IOException>(() => manager.Apply(undo, TestContext.Current.CancellationToken));
        Write(folder,Runner,"keep these edits");
        Assert.Throws<InvalidDataException>(() => manager.Apply(undo, TestContext.Current.CancellationToken));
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
        manager.Apply(manager.Plan(folder), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        var update = next.Plan(folder);
        Assert.Throws<InterruptedWrite>(() => next.Execute(update, (phase,i) =>
        {
            if (update.Changes[i].Path == Policy && phase == "published") throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        File.Delete(Directory.GetFiles(Manager.History(folder),"*.old").Single());
        var recovery = next.Undo(folder,true);
        Assert.True(recovery.Blocked);
        Assert.Throws<InvalidDataException>(() => next.Apply(recovery, TestContext.Current.CancellationToken));
        Assert.True(next.Inspect(folder).Recovery);
    }

    [Fact]
    public void InterruptedRollbackRestoresTheUpdatedVersion()
    {
        var folder = Project();
        manager.Apply(manager.Plan(folder,["sqlite"]), TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        next.Apply(next.Plan(folder,["wpf"]), TestContext.Current.CancellationToken);
        var original = Snapshot(folder);
        var rollback = next.Undo(folder);
        Assert.Throws<InterruptedWrite>(() => next.Execute(rollback, (phase,i) =>
        {
            if (rollback.Changes[i].Path == Policy && phase == "parked") throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        manager.Apply(manager.Undo(folder,true), TestContext.Current.CancellationToken);
        Assert.Equal(original,Snapshot(folder));
        Assert.Equal(manager.Kit.Version,manager.Inspect(folder).UndoVersion);
    }

    [Fact]
    public void CleanConsumerHasSelfContainedPassiveGuidance()
    {
        var source = Project("Source");
        manager.Apply(manager.Plan(source,["wpf"]), TestContext.Current.CancellationToken);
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
        var installed = InstalledPin(clean);
        Assert.Equal(9,installed.Files.Keys.Count(p => p.EndsWith("/SKILL.md",StringComparison.Ordinal)));
        Assert.All(installed.Files,entry =>
        {
            Assert.True(entry.Key.EndsWith(".md",StringComparison.Ordinal) ||
                entry.Key.EndsWith(".schema.json",StringComparison.Ordinal) || entry.Key == License,entry.Key);
            Assert.Equal(entry.Value,Hash(Read(clean,entry.Key)!));
        });
        Assert.Contains("Choose automated tests independently",Utf8.GetString(Read(clean,Policy)!));
    }
}
