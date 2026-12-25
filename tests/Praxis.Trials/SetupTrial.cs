using System.Diagnostics;
using System.IO;
using System.Windows.Automation;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Trials;

// Only setup binaries built with IsolatedTrial are allowed. They use {src},
// disable registration and create a private shortcut with --temporary-session.
internal sealed class SetupTrial(string root,string lab)
{
    private string App => Path.Combine(lab,"Trial profile","Programs","Praxis Manager");
    private string Shortcut => Path.Combine(lab,"Trial profile","Start Menu","Praxis Manager.lnk");
    private string Uninstaller => Path.Combine(App,"unins000.exe");
    private string Workspace => Path.Combine(lab,"Workspace");
    private string[] snapshot = [];

    public static void Run(string root)
    {
        var dir = Directory.CreateTempSubdirectory("Praxis setup ");
        Console.WriteLine(dir.FullName);
        new SetupTrial(root,dir.FullName).Exercise();
        dir.Delete(true);
        Console.WriteLine("Isolated setup passed. Registration was disabled.");
    }

    private string CopyTrial(string version,string target)
    {
        var name = $"Trial-PraxisManager-{version}-x64.exe";
        var source = Path.Combine(root,"artifacts","trials",version,name);
        Require(FileVersionInfo.GetVersionInfo(source).FileVersion?.Trim() == version+".0","Wrong setup version.");
        Require(FileVersionInfo.GetVersionInfo(source).FileDescription?.Trim() == "Praxis Manager isolated trial",
            "Refusing to run a production installer in the test harness.");
        Directory.CreateDirectory(target);
        var copy = Path.Combine(target,name);
        File.Copy(source,copy);
        return copy;
    }

    private string[] Inventory() => !Directory.Exists(Workspace) ? [] :
        Directory.EnumerateFiles(Workspace,"*",SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal).Select(p => p + ":" + Hash(File.ReadAllBytes(p))).ToArray();

    private string Execute(string file,string step,bool refused = false)
    {
        var log = Path.Combine(lab,step+".log");
        var info = new ProcessStartInfo(file)
        {
            WorkingDirectory = lab, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden,
            ArgumentList = {"/VERYSILENT","/SUPPRESSMSGBOXES","/NORESTART","/SP-","/LOG="+log}
        };
        using var process = Process.Start(info)!;
        Require(process.WaitForExit(60000) && (process.ExitCode == 0) != refused,$"Unexpected setup result. Inspect {log}.");
        Require(snapshot.SequenceEqual(Inventory()),"Setup changed a project or history.");
        Console.WriteLine("PASS " + step);
        return log;
    }

    private static dynamic Link(string shortcut)
    {
        var shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true)!)!;
        return ((dynamic)shell).CreateShortcut(shortcut);
    }

    private void Check(string version)
    {
        var exe = Path.Combine(App,"Praxis.Manager.exe");
        foreach (var name in new[] {"Praxis.Manager.exe","LICENSE","YamlDotNet-LICENSE.txt"})
        {
            var payload = Path.Combine(root,"artifacts","build",version,"app",name);
            Require(Hash(File.ReadAllBytes(payload)) == Hash(File.ReadAllBytes(Path.Combine(App,name))),name);
        }
        Require(FileVersionInfo.GetVersionInfo(exe).FileVersion?.Trim() == version+".0","Application version mismatch.");
        var shortcut = Link(Shortcut);
        Require(StringComparer.OrdinalIgnoreCase.Equals((string)shortcut.TargetPath,exe) &&
            (string)shortcut.Arguments == "--temporary-session","Unexpected shortcut.");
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
                if (app.MainWindowTitle != "Praxis Manager" || !app.Responding) return false;
                var window = AutomationElement.FromHandle(app.MainWindowHandle);
                AutomationElement? Find(string id) => window.FindFirst(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.AutomationIdProperty,id));
                return Find("Search")?.Current.IsEnabled == true && Find("Selection")?.Current.Name == "0 of 0 selected";
            }
            Require(SpinWait.SpinUntil(Loaded,TimeSpan.FromSeconds(18)),"Manager did not reach an empty workspace.");
        }
        finally
        {
            if (!app.HasExited) Require(app.CloseMainWindow() && app.WaitForExit(15000),"Manager did not close.");
        }
        Require(app.ExitCode == 0 && snapshot.SequenceEqual(Inventory()),"Unexpected application exit or changed projects.");
        Console.WriteLine($"PASS {version} installed bytes, notices, shortcut, launch, empty workspace and exit");
    }

    private void RefuseCollisions(string version)
    {
        foreach (var test in new[] {"directory","shortcut"})
        {
            var target = Path.Combine(lab,test);
            var setup = CopyTrial(version,target);
            var file = Path.Combine(target,Path.GetRelativePath(lab,test == "directory" ? Path.Combine(App,"LICENSE") : Shortcut));
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file,"unrelated");
            Execute(setup,"conflict-"+test,true);
            Require(File.ReadAllText(file) == "unrelated" &&
                !File.Exists(Path.Combine(target,Path.GetRelativePath(lab,App),"Praxis.Manager.exe")),"Collision overwritten.");
        }
    }

    private void CheckRemovalRefusals()
    {
        var original = Hash(File.ReadAllBytes(Shortcut));
        int i = 0;
        foreach (var path in new[] {Shortcut,Path.Combine(App,"Praxis.Manager.exe"),Path.Combine(App,"Manager.install"),
                                     Path.Combine(App,"LICENSE"),Path.Combine(App,"YamlDotNet-LICENSE.txt")})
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

    private void Remove(string step,string? keep = null)
    {
        var path = Execute(Uninstaller,step);
        // Inno finishes cleanup in a second process after the original host exits.
        string log = "";
        Require(SpinWait.SpinUntil(() =>
        {
            if (Directory.Exists(App)) return false;
            try { log = File.ReadAllText(path); return true; }
            catch (IOException) { return false; }
        },10000),"Uninstaller did not release its log.");
        Require(log.Contains("Trial verified both late shortcut readers were denied.",StringComparison.Ordinal),"Uninstall incomplete.");
        if (keep == null)
            Require(!File.Exists(Shortcut) && log.Contains("owned shortcut was gone at release.",StringComparison.Ordinal),
                "Shortcut remains.");
        else Require(Hash(File.ReadAllBytes(Shortcut)) == keep,"Replacement shortcut changed.");
    }

    private void Exercise()
    {
        var version = typeof(Manager).Assembly.GetName().Version!;
        var current = version.ToString(3);
        var next = new Version(version.Major,version.Minor,version.Build+1).ToString();
        RefuseCollisions(current);
        Execute(CopyTrial(current,lab),"install");
        Check(current);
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
        var upgrade = CopyTrial(next,lab);
        Execute(upgrade,"upgrade");
        Check(next);
        File.WriteAllText(Path.Combine(App,"LICENSE"),"damaged");
        Execute(upgrade,"repair");
        CheckRemovalRefusals();
        Check(next);
        Remove("uninstall");
        Execute(upgrade,"reinstall");
        Check(next);
        var link = Link(Shortcut);
        link.TargetPath = Path.Combine(lab,"Different.exe");
        link.Save();
        Remove("preserve-replacement",Hash(File.ReadAllBytes(Shortcut)));
    }
}
