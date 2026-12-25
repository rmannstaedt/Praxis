using Praxis.Engine;
using Praxis.Installer;
using System.IO;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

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
        manager.Apply(manager.Plan(path));
        if (client == "claude-code") manager.Apply(manager.Move(path,client));
        var before = Snapshot(path);
        var next = new Manager(Bundle.Open(NextKit(architectureOnly:true)));
        next.Apply(next.Plan(path));
        var entry = AdapterLayout.Destination(".agents/skills/architecture-review/SKILL.md",client);
        Assert.Contains("Trace one shared decision.",Utf8.GetString(Read(path,entry)!));
        Assert.Equal("Project decision",Utf8.GetString(Read(path,guidance)!));
        manager.Apply(manager.Undo(path));
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void CandidateReachesBothClientsWithExactRecoveryAndDowngrade()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName,"Praxis.slnx"))) root = root.Parent;
        Assert.NotNull(root);
        var location = Run(root.FullName,"pwsh","-NoProfile","-Command",
            "$ErrorActionPreference='Stop'; $kit=& ./Build-Candidate.ps1 6>$null; $kit.directory");
        var file = Path.Combine(location,"manifest.json");
        var registration = KitRegistration.Verify(Bundle.Open(file),Hash(File.ReadAllBytes(file)));
        var next = new Manager(registration.Open());
        CheckDomainOwnership(next);
        CheckArchivedDomainAlias(next,"Codex","Domain-Analysis");
        CheckArchivedDomainAlias(next,"Claude","Domain-Analysis");
        CheckArchivedDomainAlias(next,"Exact","domain-analysis");
        var control = Project("Untouched");
        manager.Apply(manager.Plan(control));
        var held = Snapshot(control);
        var fresh = Project("Fresh");
        Write(fresh,ProfilePath,File.ReadAllText(Path.Combine(root.FullName,ProfilePath)));
        Assert.Throws<InvalidDataException>(() => next.Plan(fresh));
        Write(fresh,TrialAdapter,File.ReadAllText(Path.Combine(root.FullName,TrialAdapter)));
        next.Apply(next.Plan(fresh));
        Assert.False(next.Plan(fresh).CanApply);
        VerifyCandidatePin(root.FullName,fresh);
        next.Apply(next.Uninstall(fresh));
        foreach (var client in new[] { "codex","claude-code" })
        {
            var path = MixedTools(client);
            Write(path,DomainRecord,"Confirmed decision");
            Write(path,DomainCompanion,"Use the project glossary.");
            var original = Snapshot(path);
            manager.Apply(manager.Plan(path,["wpf","durable-files"]));
            if (client == "claude-code") manager.Apply(manager.Move(path,client));
            var before = Snapshot(path);
            var pin = InstalledPin(path);
            var preview = next.Plan(path);
            Assert.True(preview.CanApply,preview.Issue);
            var active = AdapterLayout.Destination(".agents/skills/code-review/SKILL.md",client);
            var bytes = Read(path,active)!;
            Write(path,active,"local change");
            Assert.True(next.Plan(path).Blocked);
            Assert.Throws<InvalidDataException>(() => next.Apply(preview));
            File.WriteAllBytes(Path.Combine(path,active),bytes);
            InterruptAtLock(next.Plan(path),next);
            var restarted = new Manager(registration.Open());
            restarted.Apply(restarted.Undo(path,true));
            Assert.Equal(before,Snapshot(path));
            restarted.Apply(restarted.Plan(path));
            Assert.False(restarted.Plan(path).CanApply);
            var updated = InstalledPin(path);
            Assert.Equal("1.6.1",updated.FrameworkVersion);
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
            manager.Apply(manager.Downgrade(path));
            Assert.Null(Read(path,domain));
            Assert.Equal(pin.ManifestId,InstalledPin(path).ManifestId);
            manager.Apply(manager.Undo(path));
            Assert.Equal(upgraded,Snapshot(path));
            manager.Apply(manager.Uninstall(path));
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

    private void CheckArchivedDomainAlias(Manager next,string scenario,string folder)
    {
        var path = Project("Archived " + scenario);
        const string former = ".agents/skills/old-review/SKILL.md";
        var alias = $".agents/skills/{folder}/SKILL.md";
        var original = LegacyEntry("code-review");
        Write(path,former,original);
        manager.Apply(manager.Plan(path));
        // The 1.5.0 reader permitted this alias. Model its archived spelling
        // without relaxing current adoption rules to create the fixture.
        var journal = JournalAt(JournalPath(path));
        SaveJournal(JournalPath(path),journal with
        {
            LegacyPaths = [alias],
            Images = journal.Images.Select(i => i.Path == former ? i with { Path = alias } : i).ToArray()
        });
        if (scenario == "Claude") manager.Apply(manager.Move(path,"claude-code"));
        if (scenario != "Codex") next.Apply(next.Plan(path));
        if (scenario != "Exact")
        {
            var before = Snapshot(path);
            var error = Assert.Throws<InvalidDataException>(() =>
                scenario == "Claude" ? next.Move(path,"codex") : next.Plan(path));
            Assert.Contains("Ambiguous restoration",error.Message);
            Assert.Equal(before,Snapshot(path));
        }
        next.Apply(next.Uninstall(path));
        Assert.Equal(original,Utf8.GetString(Read(path,alias)!));
    }

    private void CheckDomainOwnership(Manager next)
    {
        var local = Project("Local domain skill");
        Write(local,DomainEntry,LegacyEntry("domain-analysis"));
        var before = Snapshot(local);
        Assert.True(next.Plan(local).Blocked);
        manager.Apply(manager.Plan(local));
        Assert.True(next.Plan(local).Blocked);
        manager.Apply(manager.Uninstall(local));
        Assert.Equal(before,Snapshot(local));

        var path = Project("Domain knowledge");
        Write(path,".agents/project-profile.md","Domain-aware. See [domain](../docs/domain/Domain.md).");
        Write(path,DomainRecord,"First decision");
        next.Apply(next.Plan(path));
        Assert.Contains(DomainEntry,InstalledPin(path).Files.Keys);
        Write(path,DomainRecord,"Revised decision");
        next.Apply(next.Move(path,"claude-code"));
        next.Apply(next.Plan(path,["ui"]));
        next.Apply(next.Undo(path));
        Assert.Equal("Revised decision",Utf8.GetString(Read(path,DomainRecord)!));
        next.Apply(next.Uninstall(path));
        Assert.Equal("Revised decision",Utf8.GetString(Read(path,DomainRecord)!));
    }

    [Fact]
    public void DomainEntryIsRequiredOnlyFromItsFirstRelease()
    {
        Assert.Equal("1.6.0",Bundle.Open(NextKit(version:"1.6.0")).Version);
        var incomplete = NextKit(version:"1.6.1");
        Assert.Throws<InvalidDataException>(() => Bundle.Open(incomplete));
        var older = Package.Select(Bundle.BuiltIn,[]);
        var missing = Pin.Create(older with { FrameworkVersion = "1.6.1" });
        Assert.Throws<InvalidDataException>(() => Pin.Read(Encode(missing)));
    }

    private const string TrialAdapter = "tools/project/Verify-Praxis.ps1";

    private static void VerifyCandidatePin(string source,string trial)
    {
        var oldId = Hash(File.ReadAllBytes(Path.Combine(source,LockPath)));
        var candidateId = Hash(File.ReadAllBytes(Path.Combine(trial,LockPath)));
        var script = File.ReadAllText(Path.Combine(trial,TrialAdapter));
        Assert.Contains(oldId,script);
        Write(trial,TrialAdapter,script.Replace(oldId,candidateId));
        var result = Run(trial,"pwsh","-NoProfile","-File",TrialAdapter,"-Suite","Pin");
        Assert.Contains("Verified Praxis 1.6.1, 24 managed files and 9 pinned skills",result);
        Write(trial,TrialAdapter,script);
    }

    [Fact]
    public void EmbeddedKitIsExactlyTheReviewedInventory()
    {
        var kit = Bundle.BuiltIn;
        Assert.Equal("5476DAA0326B6F40709A23679C817D98D8FDD9F6A681EBF5BCD143016238EE4B",kit.Id);
        var assembly = typeof(Bundle).Assembly;
        var expected = kit.Data.Files.ToDictionary(entry => entry.Source,entry => entry.Sha256);
        expected.Add("manifest.json",kit.Id);
        foreach (var name in assembly.GetManifestResourceNames())
        {
            using var stream = assembly.GetManifestResourceStream(name)!;
            var digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream));
            Assert.True(expected.Remove(name.Replace('\\','/'),out var identity),name);
            Assert.Equal(identity,digest);
        }
        Assert.Empty(expected);
    }

    [Theory]
    [InlineData("1.4.9",false)]
    [InlineData("1.5.0",true)]
    [InlineData("1.6.0",true)]
    [InlineData("1.6.1",true)]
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
        void ChangeCheckout() => Write(path,".git/HEAD","ref: refs/heads/changed\n");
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
