using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Checks shipped skills and release identity to catch drift between authoring and installation.
public sealed partial class InstallerTests
{
    [Theory]
    [InlineData("codex")]
    [InlineData("claude-code")]
    public void ArchitectureOnlyChangePreservesLocalCompanion(string client)
    {
        var path = Project();
        const string guidance = ".agents/skills/architecture-review/references/project-guidance.md";
        Write(path,guidance,"Project decision");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        if (client == "claude-code") manager.Apply(manager.Move(path,client), TestContext.Current.CancellationToken);
        var before = Snapshot(path);
        var next = new Manager(Bundle.Open(NextKit(architectureOnly:true)));
        next.Apply(next.Plan(path), TestContext.Current.CancellationToken);
        var entry = AdapterLayout.Destination(".agents/skills/architecture-review/SKILL.md",client);
        Assert.Contains("Trace one shared decision.",Utf8.GetString(Read(path,entry)!));
        Assert.Equal("Project decision",Utf8.GetString(Read(path,guidance)!));
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void ArchivedKitsMatchAuthoringAndBundleAndSupportUpdatesOnBothClients()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName,"Praxis.slnx"))) root = root.Parent;
        Assert.NotNull(root);
        var location = Path.Combine(lab,"rebuilt");
        var builder = Path.Combine(AppContext.BaseDirectory,"Praxis.Build.dll");
        Run(root.FullName,"dotnet",builder,"kit",location);
        Run(root.FullName,"dotnet",builder,"verify");
        var rebuilt = Bundle.Open(Path.Combine(location,"manifest.json"));
        Assert.Equal(Bundle.Open(Path.Combine(root.FullName,"kits",rebuilt.Version,"manifest.json")).Id,rebuilt.Id);
        Run(root.FullName,"dotnet",builder,"verify-indexed",manager.Kit.Version);
        var bundledArchive = Bundle.Open(Path.Combine(root.FullName,"kits",manager.Kit.Version,"manifest.json"));
        Assert.Equal(bundledArchive.Id,manager.Kit.Id);
        Assert.Equal(Repository.BundleVersion,manager.Kit.Version);
        var future = NextKit();
        var registration = KitRegistration.Verify(Bundle.Open(future),Hash(File.ReadAllBytes(future)));
        var next = new Manager(registration.Open());
        var control = Project("Untouched");
        manager.Apply(manager.Plan(control), TestContext.Current.CancellationToken);
        var held = Snapshot(control);
        var fresh = Project("Fresh");
        Write(fresh,ProfilePath,File.ReadAllText(Path.Combine(root.FullName,ProfilePath)));
        Assert.Throws<InvalidDataException>(() => manager.Plan(fresh));
        Write(fresh,TrialAdapter,File.ReadAllText(Path.Combine(root.FullName,TrialAdapter)));
        manager.Apply(manager.Plan(fresh), TestContext.Current.CancellationToken);
        Assert.False(manager.Plan(fresh).CanApply);
        VerifyCandidatePin(fresh);
        _ = DevelopmentPin.Verify(root.FullName);
        manager.Apply(manager.Uninstall(fresh), TestContext.Current.CancellationToken);
        foreach (var client in new[] { "codex","claude-code" })
        {
            var path = MixedTools(client);
            Write(path,DomainRecord,"Confirmed decision");
            Write(path,DomainCompanion,"Use the project glossary.");
            var original = Snapshot(path);
            manager.Apply(manager.Plan(path,["wpf","durable-files"]), TestContext.Current.CancellationToken);
            if (client == "claude-code") manager.Apply(manager.Move(path,client), TestContext.Current.CancellationToken);
            var before = Snapshot(path);
            var pin = InstalledPin(path);
            var preview = next.Plan(path);
            Assert.True(preview.CanApply,preview.Issue);
            var active = AdapterLayout.Destination(".agents/skills/code-review/SKILL.md",client);
            var bytes = Read(path,active)!;
            Write(path,active,"local change");
            Assert.True(next.Plan(path).Blocked);
            Assert.Throws<InvalidDataException>(() => next.Apply(preview, TestContext.Current.CancellationToken));
            File.WriteAllBytes(Path.Combine(path,active),bytes);
            InterruptAtLock(next.Plan(path),next);
            var restarted = new Manager(registration.Open());
            restarted.Apply(restarted.Undo(path,true), TestContext.Current.CancellationToken);
            Assert.Equal(before,Snapshot(path));
            restarted.Apply(restarted.Plan(path), TestContext.Current.CancellationToken);
            Assert.False(restarted.Plan(path).CanApply);
            var updated = InstalledPin(path);
            Assert.Equal(NextRelease,updated.FrameworkVersion);
            var domain = AdapterLayout.Destination(DomainEntry,client);
            Assert.Contains(domain,updated.Files.Keys);
            Assert.Contains("name: domain-analysis",Utf8.GetString(Read(path,domain)!));
            Assert.Equal("Use the project glossary.",Utf8.GetString(Read(path,DomainCompanion)!));
            Assert.Equal("Confirmed decision",Utf8.GetString(Read(path,DomainRecord)!));
            Assert.Equal(pin.ProjectId,updated.ProjectId);
            Assert.Equal(pin.Modules,updated.Modules);
            Assert.Equal("Local requirements.",Utf8.GetString(Read(path,Companion)!));
            Assert.Contains("If a checker is missing",Utf8.GetString(Read(path,active)!));
            var checklist = AdapterLayout.Destination(".agents/skills/code-review/references/code-review-checks.md",client);
            Assert.Contains("Duplicated knowledge",Utf8.GetString(Read(path,checklist)!));
            var upgraded = Snapshot(path);
            manager.Apply(manager.Downgrade(path), TestContext.Current.CancellationToken);
            Assert.Equal(before,Snapshot(path));
            Assert.Contains("name: domain-analysis",Utf8.GetString(Read(path,domain)!));
            Assert.Throws<InvalidDataException>(() => manager.Downgrade(path));
            Assert.Equal(pin.ManifestId,InstalledPin(path).ManifestId);
            manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
            Assert.Equal(upgraded,Snapshot(path));
            manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
            Assert.Equal(original,Snapshot(path));
        }
        Assert.Equal(held,Snapshot(control));
    }

    private const string DomainEntry = ".agents/skills/domain-analysis/SKILL.md";
    private const string DomainCompanion = ".agents/skills/domain-analysis/references/project-guidance.md";
    private const string DomainRecord = "docs/domain/Domain.md";

    [Theory]
    [InlineData(DomainEntry)]
    [InlineData(".agents/skills/domain-analysis.md")]
    [InlineData(".codex/skills/Domain-Analysis/SKILL.md")]
    public void FreshAdoptionRejectsLegacyAliasesUsingTheNewDomainName(string entry)
    {
        var path = Project();
        Write(path,entry,LegacyEntry("code-review"));
        var before = Snapshot(path);
        var error = Assert.Throws<InvalidDataException>(() => manager.Plan(path));
        Assert.Contains("Ambiguous workflow",error.Message);
        Assert.Equal(before,Snapshot(path));
    }

    [Theory]
    [InlineData("Codex","UI-Review")]
    [InlineData("Claude","UI-Review")]
    [InlineData("Exact","ui-review")]
    public void OptionalEntryCannotBreakRestorationOfAnArchivedAlias(string scenario,string folder)
    {
        var next = new Manager(Bundle.Open(NextKit()));
        var path = Project("Archived " + scenario);
        const string former = ".agents/skills/old-review/SKILL.md";
        var alias = $".agents/skills/{folder}/SKILL.md";
        var original = LegacyEntry("code-review");
        Write(path,former,original);
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        // Model a previously archived alias at an inactive destination
        // without relaxing the name checks on new adoptions.
        var journal = JournalAt(JournalPath(path));
        SaveJournal(JournalPath(path),journal with
        {
            LegacyPaths = [alias],
            Images = journal.Images.Select(i => i.Path == former ? i with { Path = alias } : i).ToArray()
        });
        if (scenario == "Claude") manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        if (scenario != "Codex") next.Apply(next.Plan(path,["ui"]), TestContext.Current.CancellationToken);
        if (scenario != "Exact")
        {
            var before = Snapshot(path);
            var error = Assert.Throws<InvalidDataException>(() =>
                scenario == "Claude" ? next.Move(path,"codex") : next.Plan(path,["ui"]));
            Assert.Contains("Ambiguous restoration",error.Message);
            Assert.Equal(before,Snapshot(path));
        }
        next.Apply(next.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal(original,Utf8.GetString(Read(path,alias)!));
    }

    [Fact]
    public void DefaultCoreProtectsDomainKnowledgeAndLocalSkills()
    {
        var local = Project("Local domain skill");
        Write(local,DomainEntry,LegacyEntry("domain-analysis"));
        var before = Snapshot(local);
        var conflict = manager.Plan(local);
        Assert.True(conflict.Blocked);
        Assert.Throws<InvalidDataException>(() => manager.Apply(conflict, TestContext.Current.CancellationToken));
        Assert.Equal(before,Snapshot(local));

        var path = Project("Domain knowledge");
        Write(path,".agents/project-profile.md","Domain-aware. See [domain](../docs/domain/Domain.md).");
        Write(path,DomainRecord,"First decision");
        manager.Apply(manager.Plan(path), TestContext.Current.CancellationToken);
        Assert.Contains(DomainEntry,InstalledPin(path).Files.Keys);
        Assert.DoesNotContain(".agents/skills/ui-review/SKILL.md",InstalledPin(path).Files.Keys);
        Write(path,DomainRecord,"Revised decision");
        manager.Apply(manager.Move(path,"claude-code"), TestContext.Current.CancellationToken);
        manager.Apply(manager.Plan(path,["ui"]), TestContext.Current.CancellationToken);
        manager.Apply(manager.Undo(path), TestContext.Current.CancellationToken);
        Assert.Equal("Revised decision",Utf8.GetString(Read(path,DomainRecord)!));
        manager.Apply(manager.Uninstall(path), TestContext.Current.CancellationToken);
        Assert.Equal("Revised decision",Utf8.GetString(Read(path,DomainRecord)!));
    }

    [Fact]
    public void EverySupportedReleaseAndLockRequiresDomainAnalysis()
    {
        var incomplete = NextKit();
        var data = Decode<Manifest>(File.ReadAllBytes(incomplete));
        File.WriteAllBytes(incomplete,Encode(data with { Files = data.Files.Where(f => f.Path != DomainEntry).ToArray() }));
        Assert.Throws<InvalidDataException>(() => Bundle.Open(incomplete));
        var package = Package.Select(Bundle.BuiltIn,[]);
        Assert.True(package.Files.Remove(DomainEntry));
        var missing = Pin.Create(package with
        {
            FrameworkVersion = NextRelease,
            Integrations = [AdapterLayout.Describe("codex",package.Files.Keys)]
        });
        Assert.Throws<InvalidDataException>(() => Pin.Read(Encode(missing)));
    }

    private const string TrialAdapter = "docs/Verification.md";

    private static void VerifyCandidatePin(string trial)
    {
        var pin = InstalledPin(trial);
        Assert.Equal(Bundle.BuiltIn.Id,pin.ManifestId);
        Assert.Equal(Encode(Package.Select(Bundle.BuiltIn,["durable-files","wpf"])),Encode(pin.Package));
        Assert.Equal(9,pin.Files.Keys.Count(p => p.EndsWith("/SKILL.md",StringComparison.Ordinal)));
        foreach (var (path,hash) in pin.Files) Assert.Equal(hash,Hash(Read(trial,path)!));
    }

    [Theory]
    [InlineData("codex")]
    [InlineData("claude-code")]
    public void MandatoryStandardsReachEverySkillEvenWithoutOptionalGuidance(string client)
    {
        var path = Project();
        manager.Apply(manager.Plan(path,[],[client]), TestContext.Current.CancellationToken);
        var standards = Utf8.GetString(Read(path,Repository.Shared + "/standards.md")!);
        Assert.Contains("Give each authored C# class, interface, enum, and record a short `//` header",standards);
        Assert.Contains("nested types, authored migrations, and test helpers",standards);
        Assert.Contains("Update or remove stale explanations in the same change",standards);
        if (manager.Kit.Data.SchemaVersion == 3)
            Assert.NotNull(Read(path,Repository.Shared + "/modules/dotnet.md"));
        else Assert.Null(Read(path,Repository.Shared + "/modules/dotnet.md"));
        string Guide(string name) => Utf8.GetString(Read(path,AdapterLayout.Destination(".agents/skills/"+name,client))!);
        Assert.Contains("missing or stale comments as violations",Guide("code-review/SKILL.md"));
        Assert.Contains("every authored declaration",Guide("code-review/references/code-review-checks.md"));
        var runner = Guide("plan-runner/SKILL.md");
        Assert.Contains("Verify the declaration inventory",runner);
        Assert.Contains("Post-completion user test: mandatory.",runner);
        Assert.Contains("No blocking user action",runner);
        Assert.Contains("Post-completion user test: mandatory.",Guide("implementation-plan/SKILL.md"));
        Assert.Contains("outgoing skill",Utf8.GetString(Read(path,Repository.Shared + "/start.md")!));
        manager.Apply(manager.Plan(path,manager.Kit.Options,[client]), TestContext.Current.CancellationToken);
        var skills = InstalledPin(path).Files.Keys.Where(file => file.EndsWith("/SKILL.md")).ToArray();
        Assert.Equal(9,skills.Length);
        Assert.All(skills,file => Assert.Contains("standards index",Utf8.GetString(Read(path,file)!)));
        string ModuleText(string module) => Utf8.GetString(Read(path,Repository.Shared + "/modules/"+module+".md")!);
        Assert.Contains("Comments and XML Documentation",ModuleText("dotnet"));
        if (manager.Kit.Data.SchemaVersion == 3)
        {
            string Topic(string name) => Utf8.GetString(Read(path,Repository.Shared + "/"+name+".md")!);
            Assert.Contains("must not consume the user's first intentional click",Topic("ui/interaction"));
            Assert.Contains("platform and project timing",Topic("wpf/refresh"));
            Assert.Contains("no lasting effects",Topic("jobs/work"));
            Assert.Contains("Artifact traceability",Topic("files/recovery"));
            return;
        }
        Assert.Contains("must not consume the user's first intentional click",ModuleText("ui"));
        Assert.Contains("max(500ms, Windows keyboard repeat delay)",ModuleText("wpf"));
        Assert.Contains("three total attempts",ModuleText("services"));
        Assert.Contains("Artifact traceability",ModuleText("durable-files"));
    }

    [Fact]
    public void EmbeddedKitIsExactlyTheReviewedInventory()
    {
        var kit = Bundle.BuiltIn;
        var selected = Environment.GetEnvironmentVariable("PRAXIS_PACKAGED_FRAMEWORK");
        if (selected == null)
            Assert.Equal(Repository.BundleId,kit.Id);
        var version = selected ?? kit.Version;
        var archive = Bundle.Open(Path.Combine(Repository.Root,"kits",version,"manifest.json"));
        Assert.Equal(version,kit.Version);
        Assert.Equal(archive.Id,kit.Id);
        var assembly = typeof(Bundle).Assembly;
        var expected = archive.Data.Files.ToDictionary(entry => entry.Source,entry => entry.Sha256);
        expected.Add("manifest.json",archive.Id);
        expected.Add("legacy-layout.json",Hash(File.ReadAllBytes(Path.Combine(Repository.Root,"kits","1.7.3","manifest.json"))));
        foreach (var name in assembly.GetManifestResourceNames())
        {
            using var stream = assembly.GetManifestResourceStream(name)!;
            var digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream));
            Assert.True(expected.Remove(name.Replace('\\','/'),out var identity),name);
            Assert.Equal(identity,digest);
        }
        Assert.Empty(expected);
        foreach (var client in CodingTools.Supported)
        foreach (var selection in new[] { Array.Empty<string>(),kit.Options })
            _ = AdapterLayout.For(kit,selection,client);
    }

    [Theory]
    [InlineData("1.6.2-rc.1",false)]
    [InlineData("1.6.2",false)]
    [InlineData("1.6.3",true)]
    [InlineData("1.7.0",true)]
    [InlineData("1.7.1",true)]
    [InlineData("1.7.2",true)]
    [InlineData(NextRelease,true)]
    [InlineData("2.0.0",false)]
    public void ReleaseAndLockShareTheCompatibilityFloor(string version,bool accepted) =>
        Assert.Equal(accepted,Bundle.SupportedVersion(version));

    [Theory]
    [InlineData("before")]
    [InlineData("during")]
    [InlineData("unchanged")]
    public void PreviewMustBeCurrentOnBothSidesOfReservation(string change)
    {
        string path = Project();
        var preview = manager.Plan(path);
        bool reached = false;
        // Changing a branch no longer invalidates the preview. Changing actual
        // project instructions still does, on either side of the reservation.
        void ChangeCheckout() => Write(path,"AGENTS.md","Personal instructions changed.\n");
        if (change == "before") ChangeCheckout();
        void Run() => manager.Execute(preview,beforeReservation:() =>
        {
            reached = true;
            if (change == "during") ChangeCheckout();
        });
        if (change == "unchanged")
        {
            Run();
            Assert.Equal(manager.Kit.Version,manager.Inspect(path).Version);
        }
        else
        {
            Assert.Throws<InvalidDataException>(Run);
            Assert.Null(Read(path,LockPath));
            Assert.False(Directory.Exists(preview.HistoryLocation));
        }
        Assert.Equal(change != "before",reached);
    }
}
