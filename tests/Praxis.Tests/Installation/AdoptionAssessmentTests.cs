using System.IO;
using Praxis.Desktop;
using Praxis.Engine;
using Xunit;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Exercises the evidence, report and temporary skill through the installation boundary.
public sealed partial class InstallerTests
{
    private const string AdoptionSkill = ".agents/skills/code-review/SKILL.md";

    [Fact]
    public void AdoptionAssessmentResumesInFormerProfileAndStartsNewWorkInBrandedProfile()
    {
        var path = Project();
        Write(path,"AGENTS.md","Project verification instructions.");
        var profile = Path.Combine(lab,".test-profile");
        var former = new AssessmentStore(Path.Combine(profile,"Praxis","Manager","assessments"));
        var branded = AssessmentStore.For(WorkspaceStore.ForProfile(profile));
        var first = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex],replaceGuidance:true);
        var prepared = former.Prepare(manager,first,AdoptionEvidence.Capture(first),CodingTools.Codex);
        var currentHistory = Manager.History(path);
        var oldHistory = Directory.CreateDirectory(HistoryLocation.FormerIndex(path)!).FullName;
        Directory.Move(currentHistory,Path.Combine(oldHistory,Path.GetFileName(currentHistory)));
        var resumed = Assert.IsType<AssessmentSession>(branded.Resume(path));
        Assert.Equal(prepared.Id,resumed.Id);
        Assert.Equal(former.ReportPath(prepared),branded.ReportPath(resumed));
        Assert.Equal("Temporary skill removed.",branded.Cancel(resumed));
        Assert.Null(branded.Resume(path));

        var replacement = manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex],replaceGuidance:true);
        var active = branded.Prepare(manager,replacement,AdoptionEvidence.Capture(replacement),CodingTools.Codex);
        Assert.StartsWith(Path.Combine(profile,"Praxis by Mannstaedt","Manager","assessments"),branded.ReportPath(active));
        Assert.Equal("Temporary skill removed.",branded.Cancel(active));
    }

    [Theory]
    [InlineData(CodingTools.Codex)]
    [InlineData(CodingTools.ClaudeCode)]
    public void AdoptionAssessmentCanReviewCopiedPraxisSectionAndRollBackUpdate(string oldRouting)
    {
        var original = Project("Original");
        var standard = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.2","manifest.json")));
        standard.Apply(standard.Plan(original),TestContext.Current.CancellationToken);
        var copy = Project("Copied receipt");
        var pin = Read(original,LockPath)!;
        foreach (var file in Pin.Read(pin)!.Files.Keys.Append(LockPath))
        {
            var destination = Resolve(copy,file);
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.WriteAllBytes(destination,Read(original,file)!);
        }
        var prefix = "Keep Ledger project rules.\r\n";
        const string suffix = "## Verification\r\nKeep this requirement too.\r\n";
        var agents = Resolve(copy,"AGENTS.md");
        var review = LegacySkills.WithRouting(Utf8.GetBytes(prefix),standard.Kit.Data.SchemaVersion,oldRouting).Concat(Utf8.GetBytes(suffix)).ToArray();
        File.WriteAllBytes(agents,review);
        var baseline = Snapshot(copy);
        var row = ReviewItem.Prepare(manager,new ProjectRow(manager,copy),Operation.Update);
        Assert.True(row.CanCompareGuidance,row.Detail);
        Assert.True(row.Ready);
        var plan = row.Preview!;
        Assert.Contains(".agents/framework/start.md",plan.ProjectRouting!.Before);
        Assert.Contains(Repository.Shared + "/start.md",plan.ProjectRouting.After);
        Assert.Equal(oldRouting != CodingTools.Codex || Repository.GuideFolder == "guidance",
            plan.Changes.Any(change => change.Path == "AGENTS.md"));
        Assert.Equal(baseline,Snapshot(copy));
        File.AppendAllText(agents,"\r\nAnother note.");
        Assert.Throws<InvalidDataException>(() => manager.Apply(plan,TestContext.Current.CancellationToken));
        File.WriteAllBytes(agents,review);
        if (oldRouting != CodingTools.Codex)
        {
            var routingStep = Array.FindIndex(plan.Images,image => image.Path == "AGENTS.md");
            Assert.Throws<InterruptedWrite>(() => manager.Execute(plan,(phase,index) =>
            {
                if (phase == "published" && index == routingStep) throw new InterruptedWrite();
            },TestContext.Current.CancellationToken));
            manager.Apply(manager.Undo(copy,recover:true),TestContext.Current.CancellationToken);
            Assert.Equal(baseline,Snapshot(copy));
        }
        manager.Apply(plan,TestContext.Current.CancellationToken);
        Assert.Equal(manager.Kit.Version,manager.Inspect(copy).Version);
        Assert.False(manager.Inspect(copy).HasOriginalInstallationHistory);
        Assert.Equal(LegacySkills.WithRouting(Utf8.GetBytes(prefix),Bundle.BuiltIn.Data.SchemaVersion,CodingTools.Codex).Concat(Utf8.GetBytes(suffix)).ToArray(),
            File.ReadAllBytes(agents));
        manager.Apply(manager.Undo(copy),TestContext.Current.CancellationToken);
        Assert.Equal(baseline,Snapshot(copy));

        File.WriteAllBytes(agents,[..review,..LegacySkills.WithRouting(null,Bundle.BuiltIn.Data.SchemaVersion,CodingTools.Codex)]);
        Assert.Throws<InvalidDataException>(() => manager.PlanSkills(copy,plan.TargetSkills,[CodingTools.Codex]));
        File.WriteAllText(agents,Utf8.GetString(review).Replace("This takes precedence","This does not take precedence",StringComparison.Ordinal));
        Assert.Throws<InvalidDataException>(() => manager.PlanSkills(copy,plan.TargetSkills,[CodingTools.Codex]));
        File.WriteAllBytes(agents,review);
        Write(copy,"AGENTS.override.md","Project routing override.");
        Assert.Throws<InvalidDataException>(() => manager.PlanSkills(copy,plan.TargetSkills,[CodingTools.Codex]));
    }

    [Fact]
    public void AdoptionAssessmentDisplaysReplacementsAndPreservesCurrentGuidance()
    {
        var path = Project("Custom workflow");
        var other = Project("Ordinary install");
        Write(path,"AGENTS.md","# Project\nSee [release instructions](docs/Release.md).\n");
        Write(path,"docs/Release.md","Require an individual deployment review.");
        Write(path,AdoptionSkill,LegacyEntry("code-review") + "\nRun the migration checks.");
        Write(path,".agents/skills/personal/SKILL.md",LegacyEntry("personal"));
        var before = Snapshot(path);
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var evidence = AdoptionEvidence.Capture(plan);
        Assert.True(plan.ReplacesLocalWorkflows);
        Assert.False(plan.RequiresIndividualReview);
        Assert.DoesNotContain(evidence.Documents,document => document.Path.Contains("/personal/",StringComparison.Ordinal));
        Assert.Contains("Run the migration checks.",Utf8.GetString(evidence.Documents.Single(file => file.Path == AdoptionSkill).Before!));
        Assert.NotEmpty(evidence.Documents.Single(file => file.Path == AdoptionSkill).After!);
        var row = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Update);
        Assert.True(row.AffectsLocalWorkflows);
        Assert.True(row.Ready);
        var batch = ReviewItem.ForBatch([row,ReviewItem.Prepare(manager,new ProjectRow(manager,other),Operation.Update)]);
        Assert.True(batch[0].Ready);
        Assert.True(batch[0].OffersAssessment);
        Assert.True(batch[1].Ready);
        var unrelatedHold = new ReviewItem("Held",other,null,"Review pending choices.")
        {
            Pending = new("Previous choices","Current choices")
        };
        Assert.True(ReviewItem.ForBatch([row,unrelatedHold])[0].OffersAssessment);
        Assert.Equal(before,Snapshot(path));

        var confirmed = manager.ConfirmReady(plan.WithAssessment(evidence));
        Assert.Same(evidence,confirmed.Assessment);
        Write(path,"docs/Release.md","Require two independent reviewers.");
        Assert.Throws<InvalidDataException>(() => manager.Apply(confirmed,TestContext.Current.CancellationToken));
        Assert.Null(Read(path,LockPath));
        Assert.Throws<InvalidDataException>(() => evidence.Verify(manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex])));
        Write(path,"docs/Release.md","Require an individual deployment review.");
        manager.Apply(confirmed,TestContext.Current.CancellationToken);
        var uninstall = manager.Uninstall(path);
        var removal = AdoptionEvidence.Capture(uninstall);
        Assert.Contains("Run the migration checks.",Utf8.GetString(removal.Documents.Single(file => file.Path == AdoptionSkill).After!));
        manager.Apply(uninstall.WithAssessment(removal),TestContext.Current.CancellationToken);
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void AdoptionAssessmentAllowsBatchWithLocalWorkflowReplacements()
    {
        var first = Project("First custom workflow");
        var second = Project("Second custom workflow");
        Write(first,AdoptionSkill,LegacyEntry("code-review") + "\nFirst project rule.");
        Write(second,AdoptionSkill,LegacyEntry("code-review") + "\nSecond project rule.");
        var results = manager.ApplyBatch([manager.Plan(first),manager.Plan(second)]);
        Assert.All(results,result => Assert.True(result.Succeeded,result.Detail));
        Assert.Equal(Bundle.BuiltIn.Version,manager.Inspect(first).Version);
        Assert.Equal(Bundle.BuiltIn.Version,manager.Inspect(second).Version);
    }

    [Fact]
    public void AdoptionAssessmentAdmissionRechecksAnotherClientsPreparedSession()
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var codex = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var claude = manager.PlanSkills(path,["code-review"],[CodingTools.ClaudeCode]);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.Prepare(manager,claude,AdoptionEvidence.Capture(claude),CodingTools.ClaudeCode);

        Assert.Equal(codex.Id,manager.Refresh(codex).Id);
        Assert.Contains("prepared framework assessment",Assert.Throws<InvalidDataException>(() =>
            manager.Apply(codex,TestContext.Current.CancellationToken)).Message);
        var other = Project("Independent project");
        var results = manager.ApplyBatch([codex,manager.Plan(other)]);
        var result = results[0];
        Assert.False(result.Succeeded);
        Assert.True(results[1].Succeeded,results[1].Detail);
        Assert.Contains("prepared framework assessment",result.Detail);
        Assert.Null(Read(path,LockPath));
        Assert.Equal(session.Id,store.Resume(path)!.Id);

        store.Cancel(session);
        Assert.True(Assert.Single(manager.ApplyBatch([manager.Refresh(codex)])).Succeeded);
    }

    [Fact]
    public void AdoptionAssessmentPreparedAfterApplyRefusesAnOldPreview()
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var evidence = AdoptionEvidence.Capture(plan);
        manager.Apply(plan,TestContext.Current.CancellationToken);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        Assert.Contains("stale",Assert.Throws<InvalidDataException>(() => store.Prepare(manager,plan,evidence,CodingTools.Codex)).Message);
        Assert.Null(store.Resume(path));
    }

    [Fact]
    public void AdoptionAssessmentHoldDoesNotPreventIndependentJournalRecovery()
    {
        var path = Project();
        var plan = manager.Plan(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan,(phase,_) =>
        {
            if (phase == "parked") throw new InterruptedWrite();
        },TestContext.Current.CancellationToken));
        var checkout = Checkout.Inspect(path,TestContext.Current.CancellationToken);
        var session = Guid.NewGuid();
        const string name = "praxis-framework-adoption";
        const string notes = ".agents/skills/" + name + "/SKILL.md";
        AssessmentHold.Begin(checkout,session,CodingTools.Codex,name);
        Write(path,notes,"Keep these assessment bytes.");
        var recover = manager.Undo(path,true);
        Assert.True(recover.CanApply,recover.Issue);
        Assert.NotNull(AssessmentHold.RecoveryIssue(recover,Repository.Shared,notes));
        manager.Apply(recover,TestContext.Current.CancellationToken);
        Assert.NotNull(Read(path,notes));
        Assert.Contains("prepared framework assessment",Assert.Throws<InvalidDataException>(() =>
            manager.Apply(manager.Plan(path),TestContext.Current.CancellationToken)).Message);
        AssessmentHold.MarkCleaned(checkout,session);
        AssessmentHold.ForgetCleaned(checkout,session);
    }

    [Fact]
    public void AdoptionAssessmentCancellationRemovesAnEmptyHistoryBoundary()
    {
        var path = Project("Unmarked parent/Child");
        var parent = Path.GetDirectoryName(path)!;
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        Assert.StartsWith(Path.Combine(lab,".test-profile","Praxis by Mannstaedt","Manager","History"),plan.Checkout.History);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        Assert.True(Directory.Exists(plan.Checkout.History));
        store.Cancel(session);
        Assert.False(Directory.Exists(plan.Checkout.History));
        Assert.False(Directory.Exists(Path.Combine(parent,".praxis-history")));
        Assert.True(manager.Plan(parent).CanApply);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void AdoptionAssessmentCancellationCanResumeDuringHistoryCleanup(int interruptedAt)
    {
        var path = Project("Unmarked parent/Child");
        var parent = Path.GetDirectoryName(path)!;
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        var slot = new DirectoryInfo(plan.Checkout.History);
        // The active registration still exists at each interruption point.
        if (interruptedAt == 0) File.WriteAllText(Path.Combine(slot.FullName,$"assessment-{session.Id:N}.new"),"Partial stage");
        if (interruptedAt > 0) File.Delete(Path.Combine(slot.FullName,"assessment-hold.json"));
        if (interruptedAt > 1) slot.Delete(recursive:false);
        if (interruptedAt > 2) slot.Parent!.Delete(recursive:false);
        var resumed = store.Resume(path)!;
        Assert.Equal(session.Id,resumed.Id);
        store.Cancel(resumed);
        Assert.False(Directory.Exists(Path.Combine(parent,".praxis-history")));
        Assert.Null(store.Resume(path));
        Assert.True(manager.Plan(parent).CanApply);
    }

    [Fact]
    public void AdoptionAssessmentReconcilesAnOlderRegistrationWithoutAHistoryRecord()
    {
        var project = Project();
        var checkout = Checkout.Inspect(project,TestContext.Current.CancellationToken);
        var location = Path.Combine(lab,"Assessments");
        var folder = Path.Combine(location,checkout.Id);
        HistoryAccess.Prepare(folder);
        var old = new AssessmentSession(Guid.NewGuid(),project,checkout.Id,CodingTools.Codex,"praxis-framework-adoption","",[]);
        File.WriteAllBytes(Path.Combine(folder,"active.json"),Encode(old));
        Assert.Equal(old.Id,AssessmentHold.ReadLegacy(checkout,project,location)!.SessionId);
        Assert.False(Directory.Exists(checkout.History));
        var plan = manager.Plan(project);
        Assert.Throws<InvalidDataException>(() => AssessmentHold.Admit(plan,location));
        var store = new AssessmentStore(location);
        Assert.Equal(old.Id,store.Resume(project)!.Id);
        AssessmentHold.Begin(checkout,old.Id,old.Client,old.Name);
        Assert.Throws<InvalidDataException>(() => AssessmentHold.Admit(plan,location));
        AssessmentHold.MarkCleaned(checkout,old.Id);
        Assert.Throws<InvalidDataException>(() => AssessmentHold.Admit(plan,location));
        store.Cancel(old);
        Assert.Null(AssessmentHold.ReadLegacy(checkout,project,location));
        Assert.Null(store.Resume(project));
        AssessmentHold.Admit(plan,location);
    }

    [Fact]
    public void AdoptionAssessmentDoesNotBindAnUnmatchedRegistrationToAReplacementProject()
    {
        var project = Project();
        var checkout = Checkout.Inspect(project,TestContext.Current.CancellationToken);
        var location = Path.Combine(lab,"Assessments");
        var unknown = new string('A',64);
        Assert.DoesNotContain(unknown,checkout.KnownIds());
        var slot = Directory.CreateDirectory(Path.Combine(location,unknown)).FullName;
        var registration = Path.Combine(slot,"active.json");
        var old = new AssessmentSession(Guid.NewGuid(),Path.Combine(lab,"Unrelated"),unknown,CodingTools.Codex,
            "praxis-framework-adoption","",[]);
        File.WriteAllBytes(registration,Encode(old));
        var store = new AssessmentStore(location);
        Assert.Null(store.Resume(project));
        Assert.Null(AssessmentHold.ReadLegacy(checkout,project,location));

        // An unknown composite identity at this path cannot be treated as ours, or ignored.
        File.WriteAllBytes(registration,Encode(old with { Project = project }));
        var before = File.ReadAllBytes(registration);
        Assert.Contains("original checkout identity",Assert.Throws<InvalidDataException>(() => store.Resume(project)).Message);
        Assert.Contains("original checkout identity",Assert.Throws<InvalidDataException>(() =>
            AssessmentHold.ReadLegacy(checkout,project,location)).Message);
        Assert.Equal(before,File.ReadAllBytes(registration));
    }

    [Fact]
    public void AdoptionAssessmentTracksARenamedCheckoutAndDoesNotHoldItsReplacement()
    {
        var project = Project();
        Write(project,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(project,["code-review"],[CodingTools.Codex]);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        var renamed = Path.Combine(lab,"Renamed checkout");
        Directory.Move(project,renamed);
        var replacement = Project();
        var fresh = manager.Plan(renamed);
        Assert.Equal(session.CheckoutId,fresh.Checkout.Id);
        Assert.Contains("prepared framework assessment",Assert.Throws<InvalidDataException>(() =>
            manager.Apply(fresh,TestContext.Current.CancellationToken)).Message);
        Assert.Throws<InvalidDataException>(() => store.Cancel(session));
        Assert.NotNull(Read(renamed,session.SkillDirectory + "/SKILL.md"));
        manager.Apply(manager.Plan(replacement),TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData(CodingTools.Codex,".agents/skills","$")]
    [InlineData(CodingTools.ClaudeCode,".claude/skills","/")]
    public void AdoptionAssessmentRestartsAndPreservesEditedOrExistingFiles(string client,string root,string invocation)
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        Write(path,"AGENTS.md","Keep these project instructions.");
        RestrictForAnotherAccount(new FileInfo(Resolve(path,"AGENTS.md")));
        var originalAccess = ReadAccess(Resolve(path,"AGENTS.md"));
        const string name = "praxis-framework-adoption";
        Write(path,$"{root}/{name}/SKILL.md",LegacyEntry(name));
        var plan = manager.PlanSkills(path,["code-review"],[client]);
        var location = Path.Combine(lab,"Assessments");
        var store = new AssessmentStore(location);
        var evidence = AdoptionEvidence.Capture(plan);
        var prepared = store.Prepare(manager,plan,evidence,client);
        Assert.Equal(name + "-2",prepared.Name);
        Assert.Contains(invocation + prepared.Name,store.Prompt(prepared));
        Assert.Contains($"name: {prepared.Name}",Utf8.GetString(Read(path,prepared.SkillDirectory + "/SKILL.md")!));
        Assert.Equal(client == CodingTools.Codex,File.Exists(Resolve(path,prepared.SkillDirectory + "/agents/openai.yaml")));
        if (client == CodingTools.ClaudeCode)
            Assert.Contains("disable-model-invocation: true",Utf8.GetString(Read(path,prepared.SkillDirectory + "/SKILL.md")!));
        var restarted = new AssessmentStore(location);
        var resumed = restarted.Resume(manager.Refresh(plan))!;
        Assert.Equal(prepared.Id,resumed.Id);
        Assert.Equal(evidence.PreviewId,restarted.ReadEvidence(resumed).PreviewId);
        Write(path,prepared.SkillDirectory + "/user-note.md","Keep this.");
        var edit = "User edited this skill." + new string('x',160 * 1024);
        Write(path,prepared.SkillDirectory + "/SKILL.md",edit);
        Assert.Contains("Preserved",restarted.Cancel(resumed));
        Assert.Null(restarted.Resume(plan));
        Assert.Equal(edit,Utf8.GetString(Read(path,prepared.SkillDirectory + "/SKILL.md")!));
        Assert.NotNull(Read(path,prepared.SkillDirectory + "/user-note.md"));
        Assert.Equal(LegacyEntry(name),Utf8.GetString(Read(path,$"{root}/{name}/SKILL.md")!));
        Assert.Equal("Keep these project instructions.",File.ReadAllText(Resolve(path,"AGENTS.md")));
        Assert.Equal(originalAccess,ReadAccess(Resolve(path,"AGENTS.md")));
        Assert.Null(Read(path,LockPath));
    }

    [Fact]
    public void AdoptionAssessmentValidatesReportAndRechecksAfterCleaningItsSkill()
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var evidence = AdoptionEvidence.Capture(plan);
        var session = store.Prepare(manager,plan,evidence,CodingTools.Codex);
        var output = store.ReportPath(session);
        var report = new AssessmentReport(1,session.Id,"Reviewed code review.",[
            new("Run migration checks.","missing",[new(AdoptionSkill,"before","Line 6")],
                "The proposed workflow omits the check.","Keep the local workflow.")]);
        File.WriteAllBytes(output,Encode(report));
        var stored = store.ReadEvidence(session);
        Assert.Single(AssessmentReport.Open(output,session.Id,stored).Findings);
        Assert.Throws<InvalidDataException>(() => AssessmentReport.Open(output,Guid.NewGuid(),stored));
        File.WriteAllBytes(output,Encode(report with { Findings = [report.Findings[0] with { Sources = [new("unknown.md","after","Claim")] }]}));
        Assert.Throws<InvalidDataException>(() => AssessmentReport.Open(output,session.Id,stored));
        Assert.Equal("Temporary skill removed.",store.Cancel(session));
        Assert.False(Directory.Exists(Resolve(path,session.SkillDirectory)));
        Assert.True(File.Exists(output));
        stored.Verify(manager.Refresh(plan));
    }

    [Fact]
    public void AdoptionAssessmentCanCancelAfterItsCopiedEvidenceIsDamaged()
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var location = Path.Combine(lab,"Assessments");
        var store = new AssessmentStore(location);
        var session = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        File.Delete(Path.Combine(store.OutputDirectory(session),"assessment.json"));
        var restarted = new AssessmentStore(location);
        var review = restarted.OpenForReview(manager.Refresh(plan));
        Assert.Contains("missing",review.Problem);
        Assert.Equal(session.Id,review.Session!.Id);
        Assert.Equal("Temporary skill removed.",restarted.Cancel(review.Session));
        Assert.False(Directory.Exists(Resolve(path,session.SkillDirectory)));
    }

    [Fact]
    public void AdoptionAssessmentCanPrepareAndCancelWithNestedGitMarker()
    {
        var path = Project();
        manager.Apply(manager.PlanSkills(path,[],[CodingTools.Codex]),TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        var nested = Directory.CreateDirectory(Resolve(path,".agents/skills")).FullName;
        Run(nested,"git","init","-q");
        var upgrade = next.PlanSkills(path,[],[CodingTools.Codex]);
        Assert.True(upgrade.CanApply,upgrade.Issue);
        var before = Snapshot(path);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.Prepare(next,upgrade,AdoptionEvidence.Capture(upgrade),CodingTools.Codex);
        Assert.NotEmpty(AssessmentStore.ReadPreparedSkill(session));
        Assert.Equal("Temporary skill removed.",store.Cancel(session));
        Assert.Equal(before,Snapshot(path));
    }

    [Fact]
    public void AdoptionAssessmentCancelsOwnedFilesAfterGitMarkerAddedPreservingGitData()
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        var nested = Resolve(path,session.SkillDirectory + "/agents");
        Run(nested,"git","init","-q");
        var git = Resolve(nested,".git");
        var before = Snapshot(git);
        Assert.NotEmpty(AssessmentStore.ReadPreparedSkill(session));
        Assert.Contains("Preserved files or folders",store.Cancel(session));
        Assert.Equal(before,Snapshot(git));
        Assert.Null(Read(nested,"openai.yaml"));
        Assert.Null(Read(path,session.SkillDirectory + "/SKILL.md"));
    }

    [Fact]
    public void AdoptionAssessmentPreservesFilesWhenNestedProjectDeclaresOwnership()
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        var plan = manager.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var store = new AssessmentStore(Path.Combine(lab,"Assessments"));
        var session = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        var nested = Resolve(path,session.SkillDirectory + "/agents");
        Write(nested,ProfilePath,"{}");
        var before = Snapshot(nested);
        Assert.Contains("openai.yaml",store.Cancel(session));
        Assert.Equal(before,Snapshot(nested));
        Assert.Null(Read(path,session.SkillDirectory + "/SKILL.md"));
    }

    [Fact]
    public void AdoptionAssessmentUsesActualUpgradeAndRefusesAmbiguousRemoval()
    {
        var path = Project();
        Write(path,AdoptionSkill,LegacyEntry("code-review"));
        manager.Apply(manager.PlanSkills(path,["code-review"],[CodingTools.Codex]),TestContext.Current.CancellationToken);
        var next = new Manager(Bundle.Open(NextKit()));
        var upgrade = next.PlanSkills(path,["code-review"],[CodingTools.Codex]);
        var evidence = AdoptionEvidence.Capture(upgrade);
        Assert.Contains(evidence.Documents,document => document.Path == AdoptionSkill && document.Before != null && document.After != null);
        next.Apply(upgrade.WithAssessment(evidence),TestContext.Current.CancellationToken);
        var routing = File.ReadAllText(Resolve(path,"AGENTS.md"));
        Write(path,"AGENTS.md",routing + "\nA later project rule.");
        var removal = next.Uninstall(path);
        Assert.Equal("A later project rule.",Utf8.GetString(AdoptionEvidence.Capture(removal)
            .Documents.Single(document => document.Path == "AGENTS.md").After!).Trim());
        Write(path,"AGENTS.md",routing + routing);
        Assert.True(next.Uninstall(path).Blocked);
    }
}
