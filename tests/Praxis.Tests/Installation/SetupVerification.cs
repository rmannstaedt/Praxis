using System.Diagnostics;
using System.IO;
using System.Windows.Automation;
using Praxis.Engine;
using Praxis.Desktop;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Only setup binaries built with IsolatedTrial are allowed. They use {src},
// disable registration and create a private shortcut with --temporary-session.
internal sealed class SetupVerification(string root,string lab,bool launch)
{
    private const string PreviousVersion = "1.6.2";
    private const string ProductName = "Praxis by Mannstaedt";
    private const string UserManual = "Praxis User Manual.pdf";
    private const string AdministratorGuide = "Praxis Administrator Guide.pdf";
    private string App => Path.Combine(lab,"Trial profile","Programs","Praxis Manager");
    private string Shortcut => Path.Combine(lab,"Trial profile","Start Menu","Praxis Manager.lnk");
    private string DesktopShortcut => Path.Combine(lab,"Trial profile","Desktop","Praxis Manager.lnk");
    private string ShortcutIcon => Path.Combine(App,"Praxis-ElectricBlue.ico");
    private string Uninstaller => Path.Combine(App,"unins000.exe");
    private string FrameworkManifest => Path.Combine(App,"frameworks",Bundle.BuiltIn.Version,"manifest.json");
    private string Workspace => Path.Combine(lab,"Workspace");
    private string[] snapshot = [];

    internal static void Run(string root,bool launch) => RunFixture(root,launch,trial => trial.Exercise());

    internal static void RunLegacyUpgrade(string root) => RunFixture(root,false,trial => trial.ExerciseLegacyUpgrade());

    internal static void RunOwnerUpgrade(string root) => RunFixture(root,false,trial => trial.ExerciseOwnerUpgrade());

    internal static void RunTopicUpgrade(string root) => RunFixture(root,false,trial => trial.ExerciseTopicUpgrade());

    internal static void RunPrivateBundleReplacement(string root) =>
        RunFixture(root,false,trial => trial.ExercisePrivateBundleReplacement());

    internal static void RunBundledKitUpgrade(string root) => RunFixture(root,false,trial => trial.ExerciseBundledKitUpgrade());

    private void ExerciseBundledKitUpgrade()
    {
        const string previousKit = "1.8.0";
        const string previousInstaller = "CF62DC9086541D085431CD92EC3570F341F40AE5CCA04D021BCEA205E62E73D1";
        var current = typeof(Manager).Assembly.GetName().Version!.ToString(3);
        var trials = Path.Combine(root,"artifacts","trials");
        var prior = Directory.GetDirectories(trials,current + ".previous-*").FirstOrDefault(candidate =>
        {
            var setup = Path.Combine(candidate,$"Trial-PraxisManager-{current}-x64.exe");
            return File.Exists(setup) && Hash(File.ReadAllBytes(setup)) == previousInstaller;
        }) ?? throw new InvalidDataException("Restore the prior 1.10.0 trial for the same-version setup test.");
        Execute(CopyTrial(current,lab,prior,"earlier-1.10.0.exe"),"install-previous-bundle",desktop:false);
        var earlier = Path.Combine(App,"frameworks",previousKit);
        var originalKit = Bundle.Open(Path.Combine(earlier,"manifest.json"));
        var retained = FrameworkSnapshot(earlier);
        var project = Directory.CreateDirectory(Path.Combine(Workspace,"Manual guidance")).FullName;
        var active = Path.Combine(project,"AGENTS.md");
        File.WriteAllText(active,"Keep project instructions.");
        var manager = new Manager(originalKit);
        manager.Apply(manager.PlanSkills(project,["ui-review"],[CodingTools.Codex],replaceGuidance:true));
        var manual = File.ReadAllText(active).Replace("For engineering workflows","For my workflows");
        File.WriteAllText(active,manual);
        snapshot = Inventory();

        Execute(CopyTrial(current,lab),"install-new-bundle",desktop:false);
        Check(current,guides:true,desktop:false);
        Require(retained.SequenceEqual(FrameworkSnapshot(earlier)),"Setup changed the existing 1.8.0 kit.");
        var updated = new Manager(IncludedFramework.OpenFolder(Path.GetDirectoryName(FrameworkManifest)!));
        var preview = updated.PlanSkills(project,["ui-review"],[CodingTools.Codex]);
        Require(preview.CanApply && preview.PreservesGuidance,"The new bundle could not update a project with manual instructions.");
        updated.Apply(preview);
        Require(File.ReadAllText(active) == manual && updated.Inspect(project).Version == updated.Kit.Version,
            "The upgrade changed the manual instructions or did not record the new framework.");
        snapshot = Inventory();
        Remove("uninstall-new-bundle",preserveFramework:true);
        Require(retained.SequenceEqual(FrameworkSnapshot(earlier)) && !File.Exists(FrameworkManifest),
            "Removal changed the earlier kit or left the current one behind.");
    }

    private void ExercisePrivateBundleReplacement()
    {
        const string withdrawnManifest = "E92868F736302C0A05F98E551A5F30A90EB37621EE49B12A9B349B5058644267";
        var current = typeof(Manager).Assembly.GetName().Version!.ToString(3);
        var trials = Path.Combine(root,"artifacts","trials");
        var prior = Directory.GetDirectories(trials,"1.10.0.previous-*").FirstOrDefault(candidate =>
        {
            var manifest = Path.Combine(candidate,"app","frameworks","1.8.0","manifest.json");
            return File.Exists(manifest) && Hash(File.ReadAllBytes(manifest)) == withdrawnManifest;
        }) ?? throw new InvalidDataException("Restore the retained trial with the original private 1.8.0 kit.");
        var setup = CopyTrial(current,lab);
        var earlier = CopyTrial("1.10.0",lab,prior,"earlier-1.10.0.exe");
        Execute(earlier,"install-earlier-private-kit",desktop:false);
        var included = Path.GetDirectoryName(FrameworkManifest)!;
        Require(Hash(File.ReadAllBytes(FrameworkManifest)) == withdrawnManifest,"Expected the withdrawn bundle on disk.");
        Require(InvalidIncludedLayout(included),"Expected the withdrawn manifest to reproduce the startup error.");

        var guidance = Path.Combine(included,"guidance","start.md");
        File.AppendAllText(guidance,"\nLocal guidance in the earlier kit.\n");
        var retained = FrameworkSnapshot(included);
        var previousBackup = Directory.CreateDirectory(included + ".before-guidance-rename").FullName;
        var marker = Path.Combine(previousBackup,"keep.txt");
        File.WriteAllText(marker,"Existing backup");
        string interruptedLog;
        using (File.Open(Path.Combine(App,"Praxis.Manager.exe"),FileMode.Open,FileAccess.Read,FileShare.Read))
            interruptedLog = Execute(setup,"interrupted-replacement",refused:true,desktop:false);
        Require(File.ReadAllText(interruptedLog).Contains("Restored the original private 1.8.0 folder",StringComparison.Ordinal) &&
            retained.SequenceEqual(FrameworkSnapshot(included)) &&
            !Directory.Exists(included + ".before-guidance-rename-2"),
            "Setup stopped without restoring the earlier framework.");
        Execute(CopyTrial("1.9.11",lab),"return-to-1911",desktop:false);
        var older = new Manager(Bundle.Open(Path.Combine(App,"frameworks","1.7.9","manifest.json")));
        var project = Directory.CreateDirectory(Path.Combine(Workspace,"Example")).FullName;
        File.WriteAllText(Path.Combine(project,"Example.csproj"),"<Project/>");
        older.Apply(older.PlanSkills(project,["plan-runner"],[CodingTools.Codex]));
        var settings = Path.Combine(lab,"Trial profile","Settings");
        var store = new WorkspaceStore(settings);
        Require(store.Save(store.Load() with { Projects = [project] }) == null,"Saving the fixture failed.");
        snapshot = Inventory();

        Execute(setup,"replace-with-current-private-kit",desktop:false);
        Check(current,guides:true,desktop:false);
        var kit = IncludedFramework.OpenFolder(included);
        var saved = new WorkspaceStore(settings).Load().Projects.Single();
        Require(saved == project && new Manager(kit).PlanSkills(project,["plan-runner"],[CodingTools.Codex]).CanApply,
            "The installed release could not preview the saved 1.7.9 project.");
        var backup = included + ".before-guidance-rename-2";
        Require(retained.SequenceEqual(FrameworkSnapshot(backup)) &&
            File.ReadAllText(marker) == "Existing backup","Setup changed a preserved framework folder.");
        Execute(setup,"repeat-current-setup",desktop:false);
        Require(!Directory.Exists(included + ".before-guidance-rename-3"),"Setup archived the current framework.");
        Remove("uninstall-with-earlier-private-backup",preserveFramework:true);
        Require(!File.Exists(FrameworkManifest) && retained.SequenceEqual(FrameworkSnapshot(backup)),
            "Uninstall did not preserve the earlier backup.");
    }

    private static bool InvalidIncludedLayout(string folder)
    {
        try { _ = IncludedFramework.OpenFolder(folder); }
        catch (InvalidDataException error)
        {
            return error.Message.Contains("manifest lists project file paths",StringComparison.Ordinal);
        }
        return false;
    }

    private static string[] FrameworkSnapshot(string folder) =>
        Directory.GetFiles(folder,"*",SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(folder,file) + ":" + Hash(File.ReadAllBytes(file)))
            .Order(StringComparer.Ordinal).ToArray();

    private void ExerciseTopicUpgrade()
    {
        const string previous = "1.9.11";
        var current = typeof(Manager).Assembly.GetName().Version!.ToString(3);
        var setup = CopyTrial(current,lab);
        Execute(setup,"clean-topics",desktop:false);
        Check(current,guides:true,desktop:false);
        Remove("uninstall-clean-topics");
        Execute(CopyTrial(previous,lab),"install-1911",desktop:false);
        Check(previous,guides:true,desktop:false);
        var baseline = Bundle.Open(Path.Combine(App,"frameworks","1.7.9","manifest.json"));
        var project = Directory.CreateDirectory(Path.Combine(Workspace,"Example")).FullName;
        File.WriteAllText(Path.Combine(project,"Example.csproj"),"<Project/>");
        var old = new Manager(baseline);
        old.Apply(old.PlanSkills(project,["plan-runner"],[CodingTools.Codex]));
        var settings = Path.Combine(lab,"Trial profile","Settings");
        var store = new WorkspaceStore(settings);
        Require(store.Save(store.Load() with { Projects = [project] }) == null,"Saving the fixture failed.");
        snapshot = Inventory();
        Execute(setup,"upgrade-1911",desktop:false);
        Check(current,guides:true,desktop:false);
        var reopened = new WorkspaceStore(settings).Load().Projects.Single();
        var reader = new Manager(Bundle.Open(FrameworkManifest));
        Require(reopened == project && reader.PlanSkills(reopened,["plan-runner"],[CodingTools.Codex]).CanApply,
            "The saved workspace or project update was lost.");
        Remove("remove-topics",preserveFramework:true);
        Require(Bundle.Open(baseline.Source!).Id == baseline.Id && !File.Exists(FrameworkManifest),
            "Setup removed the previous framework or left the current one behind.");
    }

    private void ExerciseOwnerUpgrade()
    {
        const string previous = "1.9.10";
        var current = typeof(Manager).Assembly.GetName().Version!.ToString(3);
        Execute(CopyTrial(previous,lab),"install-1910",desktop:false);
        Check(previous,guides:true,desktop:false);
        var report = File.ReadAllText(Execute(CopyTrial(current,lab),"upgrade-1910",desktop:false));
        Require(!report.Contains("Legacy Praxis permissions:",StringComparison.Ordinal) &&
            !report.Contains("Legacy permissions repair returned",StringComparison.Ordinal) &&
            !report.Contains("Windows could not start the legacy permissions repair",StringComparison.Ordinal),
            "An upgrade from 1.9.10 repeated legacy repair.");
        Check(current,guides:true,desktop:false);
        Remove("uninstall-after-1910",preserveFramework:Bundle.BuiltIn.Version != TrialFramework(previous).Version);
    }

    private static void RunFixture(string root,bool launch,Action<SetupVerification> exercise)
    {
        var dir = Directory.CreateTempSubdirectory("Praxis setup ");
        using var profile = HistoryLocation.Isolate(dir.FullName);
        Console.WriteLine(dir.FullName);
        exercise(new SetupVerification(root,dir.FullName,launch));
        dir.Delete(true);
        Console.WriteLine("Isolated setup passed. Registration was disabled.");
    }

    // Verify the exact 1.9.9 version gate, invocation and ordinary reinstall.
    // Actual legacy ACL repair is covered by the separate repair fixtures.
    private void ExerciseLegacyUpgrade()
    {
        const string previous = "1.9.9";
        var current = typeof(Manager).Assembly.GetName().Version!.ToString(3);
        const string summary = "Legacy Praxis permissions: 0 repaired, 0 outstanding.";
        Execute(CopyTrial(previous,lab),"install-199",desktop:false);
        Require(FileVersionInfo.GetVersionInfo(Path.Combine(App,"Praxis.Manager.exe")).FileVersion?.Trim() == previous+".0",
            "Expected genuine 1.9.9 before upgrade.");
        var oldKit = Path.Combine(App,"frameworks","1.7.6");
        string[] OldKitBytes() => Directory.EnumerateFiles(oldKit,"*",SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal).Select(p => p + ":" + Hash(File.ReadAllBytes(p))).ToArray();
        var originalKit = OldKitBytes();
        Require(originalKit.Length != 0,"Missing original 1.7.6 framework.");
        var upgrade = CopyTrial(current,lab);
        var report = File.ReadAllText(Execute(upgrade,"upgrade-199",desktop:false));
        Require(report.Contains(summary,StringComparison.Ordinal),"Expected synchronous legacy repair report in setup log.");
        Check(current,guides:true,desktop:false);
        var reinstall = File.ReadAllText(Execute(upgrade,"reinstall-current",desktop:false));
        Require(!reinstall.Contains("Legacy Praxis permissions:",StringComparison.Ordinal) &&
            !reinstall.Contains("Legacy permissions repair returned",StringComparison.Ordinal) &&
            !reinstall.Contains("Windows could not start the legacy permissions repair",StringComparison.Ordinal),
            "An ordinary reinstall repeated legacy repair.");
        Check(current,guides:true,desktop:false);
        // Setup retires its own current verified kit, not a prior library release.
        Remove("uninstall-current",preserveFramework:true);
        Require(OldKitBytes().SequenceEqual(originalKit),"The prior framework library changed.");
    }

    private string CopyTrial(string version,string target,string? sourceFolder = null,string? targetName = null)
    {
        var name = $"Trial-PraxisManager-{version}-x64.exe";
        var source = Path.Combine(sourceFolder ?? Path.Combine(root,"artifacts","trials",version),name);
        Require(FileVersionInfo.GetVersionInfo(source).FileVersion?.Trim() == version+".0","Wrong setup version.");
        Require(FileVersionInfo.GetVersionInfo(source).FileDescription?.Trim() == "Praxis Manager isolated trial",
            "Refusing to run a production installer in the test harness.");
        Directory.CreateDirectory(target);
        var copy = Path.Combine(target,targetName ?? name);
        File.Copy(source,copy);
        return copy;
    }

    private string[] Inventory() => new[] { Workspace,HistoryLocation.Index(Workspace) }
        .Where(Directory.Exists).SelectMany(root => Directory.EnumerateFiles(root,"*",SearchOption.AllDirectories))
        .Order(StringComparer.Ordinal).Select(p => p + ":" + Hash(File.ReadAllBytes(p))).ToArray();

    private string Execute(string file,string step,bool refused = false,bool? desktop = null)
    {
        var log = Path.Combine(lab,step+".log");
        var info = new ProcessStartInfo(file)
        {
            WorkingDirectory = lab, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden,
            ArgumentList = {"/VERYSILENT","/SUPPRESSMSGBOXES","/NORESTART","/SP-","/LOG="+log}
        };
        if (desktop is bool selected) info.ArgumentList.Add(selected ? "/MERGETASKS=desktopicon" : "/MERGETASKS=!desktopicon");
        using var process = TestProcess.Start(info);
        process.WaitForExit(TimeSpan.FromMinutes(1),$"Setup step {step}. Inspect {log}.");
        Require((process.Host.ExitCode == 0) != refused,$"Unexpected setup result. Inspect {log}.");
        Require(snapshot.SequenceEqual(Inventory()),"Setup changed a project or history.");
        Console.WriteLine("PASS " + step);
        return log;
    }

    private static dynamic Link(string shortcut)
    {
        var shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true)!)!;
        return ((dynamic)shell).CreateShortcut(shortcut);
    }

    // Historical 1.9.10 trials shipped at different times with different 1.7.x kits.
    // Compare the installed release with the one in that exact trial's payload.
    private Bundle TrialFramework(string version)
    {
        var frameworks = Path.Combine(root,"artifacts","trials",version,"app","frameworks");
        var folder = Directory.GetDirectories(frameworks).Single();
        var expected = Bundle.Open(Path.Combine(folder,"manifest.json"));
        Require(Path.GetFileName(folder) == expected.Version,"The trial framework folder has the wrong version.");
        return expected;
    }

    private void Check(string version,bool guides,bool desktop)
    {
        var exe = Path.Combine(App,"Praxis.Manager.exe");
        string[] payloadFiles = ["Praxis.Manager.exe","LICENSE","YamlDotNet-LICENSE.txt"];
        if (guides) payloadFiles = [..payloadFiles,UserManual,AdministratorGuide];
        foreach (var name in payloadFiles)
        {
            var payload = Path.Combine(root,"artifacts",guides ? "trials" : "build",version,"app",name);
            Require(Hash(File.ReadAllBytes(payload)) == Hash(File.ReadAllBytes(Path.Combine(App,name))),name);
        }
        if (guides)
        {
            var expected = TrialFramework(version);
            Require(Bundle.Open(Path.Combine(App,"frameworks",expected.Version,"manifest.json")).Id == expected.Id &&
                (version != typeof(Manager).Assembly.GetName().Version!.ToString(3) || expected.Id == Bundle.BuiltIn.Id),
                "Installed framework differs from the included release.");
        }
        var executable = FileVersionInfo.GetVersionInfo(exe);
        Require(executable.FileVersion?.Trim() == version+".0","Application version mismatch.");
        if (version != PreviousVersion)
            Require(executable.ProductName == ProductName,"Application product name mismatch.");
        Require(Directory.GetFiles(App,"unins*.exe").SequenceEqual([Uninstaller]) &&
            Directory.GetFiles(App,"unins*.dat").SequenceEqual([Path.ChangeExtension(Uninstaller,".dat")]),
            "The upgrade must reuse the existing installation's uninstaller.");
        if (version != PreviousVersion)
        {
            var source = Path.Combine(root,"src","Praxis.Manager","Assets","Praxis.ico");
            Require(File.ReadAllBytes(source).SequenceEqual(File.ReadAllBytes(ShortcutIcon)),"Installed icon differs from the app icon.");
        }
        Require(File.Exists(DesktopShortcut) == desktop,"Desktop shortcut selection was not respected.");
        foreach (var path in desktop ? new[] {Shortcut,DesktopShortcut} : new[] {Shortcut})
        {
            var link = Link(path);
            Require(StringComparer.OrdinalIgnoreCase.Equals((string)link.TargetPath,exe) &&
                (string)link.Arguments == "--temporary-session","Unexpected shortcut: "+path);
            if (version != PreviousVersion)
                Require(StringComparer.OrdinalIgnoreCase.Equals((string)link.IconLocation,ShortcutIcon+",0"),
                    "Unexpected shortcut icon: "+(string)link.IconLocation);
        }
        Console.WriteLine($"PASS {version} installed bytes, notices and shortcuts");
        if (guides) Console.WriteLine($"PASS {version} guides and included framework");
        if (version != PreviousVersion) Console.WriteLine($"PASS {version} installed icon and shortcut icon paths");
        if (launch) CheckLaunch(exe,version == PreviousVersion ? "Praxis Manager" : ProductName);
    }

    private void CheckLaunch(string exe,string title)
    {
        using var app = Process.Start(new ProcessStartInfo(exe,"--temporary-session")
        {
            WorkingDirectory = lab, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden
        })!;
        try
        {
            bool Loaded()
            {
                app.Refresh();
                Require(!app.HasExited,"Manager exited during launch.");
                if (app.MainWindowTitle != title || !app.Responding) return false;
                var window = AutomationElement.FromHandle(app.MainWindowHandle);
                AutomationElement? Find(string id) => window.FindFirst(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.AutomationIdProperty,id));
                return Find("Search")?.Current.IsEnabled == true && Find("Selection")?.Current.Name == "0 of 0 selected";
            }
            Require(SpinWait.SpinUntil(Loaded,TimeSpan.FromSeconds(18)),"Manager did not reach an empty workspace.");
        }
        finally { CloseTrialManager(app); }
        Require(app.ExitCode == 0 && snapshot.SequenceEqual(Inventory()),"Unexpected application exit or changed projects.");
        Console.WriteLine("PASS launch, empty workspace and exit");
    }

    private static void CloseTrialManager(Process app)
    {
        try
        {
            Require(app.HasExited || app.CloseMainWindow() && app.WaitForExit(TimeSpan.FromSeconds(15)),"Manager did not close normally.");
        }
        finally
        {
            // This process owns the temporary Manager window. Reap it even when the close check fails.
            if (!app.HasExited)
            {
                try { app.Kill(); }
                catch (InvalidOperationException) when (app.HasExited) { }
                if (!app.WaitForExit(TimeSpan.FromSeconds(10))) throw new TimeoutException("The trial Manager did not exit after termination.");
            }
        }
    }

    private void RefuseCollisions(string version)
    {
        foreach (var test in new[] {"directory","shortcut","desktop"})
        {
            var target = Path.Combine(lab,test);
            var setup = CopyTrial(version,target);
            var relative = test switch
            {
                "directory" => Path.Combine(App,"LICENSE"),
                "shortcut" => Shortcut,
                _ => DesktopShortcut
            };
            var file = Path.Combine(target,Path.GetRelativePath(lab,relative));
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file,"unrelated");
            Execute(setup,"conflict-"+test,true,test == "desktop" ? true : null);
            Require(File.ReadAllText(file) == "unrelated" &&
                !File.Exists(Path.Combine(target,Path.GetRelativePath(lab,App),"Praxis.Manager.exe")),"Collision overwritten.");
        }
    }

    private void CheckRemovalRefusals()
    {
        var original = Hash(File.ReadAllBytes(Shortcut));
        int i = 0;
        foreach (var path in new[] {Shortcut,DesktopShortcut,Path.Combine(App,"Praxis.Manager.exe"),Path.Combine(App,"Manager.install"),
                                     Path.Combine(App,"LICENSE"),Path.Combine(App,"YamlDotNet-LICENSE.txt"),
                                     Path.Combine(App,UserManual),Path.Combine(App,AdministratorGuide),
                                     Path.Combine(App,"DesktopShortcut.install"),ShortcutIcon})
        foreach (var sharing in new[] { FileShare.Read,FileShare.Delete })
        {
            using var hold = File.Open(path,FileMode.Open,FileAccess.Read,sharing);
            Execute(Uninstaller,"locked-"+i++,true);
        }
        var denied = Path.Combine(App,"deny-snapshot.test");
        File.WriteAllText(denied,"test");
        Execute(Uninstaller,"inaccessible-shortcut",true);
        File.Delete(denied);
        Require(Hash(File.ReadAllBytes(Shortcut)) == original,"Shortcut changed on refusal.");
    }

    private void Remove(string step,string? keepStart = null,bool preserveDesktop = false,bool preserveFramework = false)
    {
        var path = Execute(Uninstaller,step);
        // Inno finishes cleanup in a second process after the original host exits.
        string log = "";
        Require(SpinWait.SpinUntil(() =>
        {
            if (preserveFramework ? File.Exists(Uninstaller) || File.Exists(Path.Combine(App,"Praxis.Manager.exe")) : Directory.Exists(App))
                return false;
            try { log = File.ReadAllText(path); return true; }
            catch (IOException) { return false; }
        },10000),"Uninstaller did not complete expected cleanup or release its log.");
        Require(log.Contains("Trial verified both late shortcut readers were denied.",StringComparison.Ordinal),"Uninstall incomplete.");
        if (keepStart == null)
            Require(!File.Exists(Shortcut) && log.Contains("owned shortcut was gone at release.",StringComparison.Ordinal),
                "Shortcut remains.");
        else Require(Hash(File.ReadAllBytes(Shortcut)) == keepStart,"Replacement Start shortcut changed.");
        Require(File.Exists(DesktopShortcut) == preserveDesktop,"Unexpected desktop shortcut state after removal.");
    }

    private void Exercise()
    {
        var version = typeof(Manager).Assembly.GetName().Version!;
        var current = version.ToString(3);
        RefuseCollisions(current);
        Execute(CopyTrial(PreviousVersion,lab),"install-previous");
        Check(PreviousVersion,guides: false,desktop: false);
        var manager = new Manager(Bundle.BuiltIn);
        foreach (var client in new[] {"codex","claude-code"})
        {
            var project = Directory.CreateDirectory(Path.Combine(Workspace,client)).FullName;
            File.WriteAllText(Path.Combine(project,"Sample.csproj"),"<Project/>");
            manager.Apply(manager.Plan(project,["wpf"]));
            if (client == "claude-code") manager.Apply(manager.Move(project,client));
        }
        snapshot = Inventory();
        Require(snapshot.Count(p => p.Contains("previous.json:",StringComparison.Ordinal)) == 2,"Missing histories.");
        var upgrade = CopyTrial(current,lab);
        Directory.CreateDirectory(Path.GetDirectoryName(DesktopShortcut)!);
        var existing = Link(DesktopShortcut);
        existing.TargetPath = Path.Combine(App,"Praxis.Manager.exe");
        existing.WorkingDirectory = App;
        existing.Arguments = "--temporary-session";
        existing.Description = "Praxis Manager desktop shortcut installed by Setup";
        existing.Save();
        var unrecorded = Hash(File.ReadAllBytes(DesktopShortcut));
        Execute(upgrade,"reject-unrecorded-same-target-desktop",refused: true,desktop: true);
        Require(Hash(File.ReadAllBytes(DesktopShortcut)) == unrecorded,"Unrecorded desktop shortcut was changed.");
        File.Delete(DesktopShortcut);
        Execute(upgrade,"upgrade-without-desktop");
        Check(current,guides: true,desktop: false);
        var originalManifest = File.ReadAllBytes(FrameworkManifest);
        File.Delete(FrameworkManifest);
        File.WriteAllText(Path.Combine(App,UserManual),"damaged");
        File.Delete(ShortcutIcon);
        Execute(upgrade,"repair-with-desktop",desktop: true);
        Require(originalManifest.SequenceEqual(File.ReadAllBytes(FrameworkManifest)),"Repair did not restore the missing framework file.");
        CheckRemovalRefusals();
        Check(current,guides: true,desktop: true);
        Remove("uninstall");
        Execute(upgrade,"reinstall-with-desktop",desktop: true);
        Check(current,guides: true,desktop: true);
        var startReplacement = Link(Shortcut);
        startReplacement.TargetPath = Path.Combine(lab,"Different.exe");
        startReplacement.Save();
        var desktopLink = Link(DesktopShortcut);
        desktopLink.Arguments = "--temporary-session --custom";
        desktopLink.Save();
        var desktopReplacement = Hash(File.ReadAllBytes(DesktopShortcut));
        Remove("preserve-replacements",Hash(File.ReadAllBytes(Shortcut)),preserveDesktop: true);
        Require(Hash(File.ReadAllBytes(DesktopShortcut)) == desktopReplacement,"Replacement desktop shortcut changed.");
        File.Delete(Shortcut);
        Execute(upgrade,"install-with-unrelated-desktop",desktop: false);
        var unrelatedHash = Hash(File.ReadAllBytes(DesktopShortcut));
        using (File.Open(DesktopShortcut,FileMode.Open,FileAccess.Read,FileShare.None))
            Remove("uninstall-with-unrelated-locked-desktop",preserveDesktop: true);
        Require(Hash(File.ReadAllBytes(DesktopShortcut)) == unrelatedHash,"Unrelated desktop shortcut changed.");
        Execute(upgrade,"install-before-framework-edit");
        var guidance = Path.Combine(Path.GetDirectoryName(FrameworkManifest)!,"guidance","start.md");
        File.AppendAllText(guidance,"\nLocal guidance.\n");
        var changed = File.ReadAllBytes(guidance);
        Execute(upgrade,"repair-with-edited-framework");
        Require(changed.SequenceEqual(File.ReadAllBytes(guidance)),"Setup changed the edited framework file.");
        Remove("uninstall-with-edited-framework",preserveDesktop: true,preserveFramework: true);
        Require(changed.SequenceEqual(File.ReadAllBytes(guidance)) && File.Exists(FrameworkManifest),"Removal changed the edited framework.");
        Execute(upgrade,"reinstall-with-retained-framework");
        Require(changed.SequenceEqual(File.ReadAllBytes(guidance)),"Reinstall changed the edited framework file.");
    }
}
