using System.Diagnostics;
using System.IO;
using Praxis.Engine;
using Praxis.Trials;
using static Praxis.Engine.Storage;

var root = Directory.GetCurrentDirectory();
switch (args)
{
    case ["review",var exchange,var proposal,.. var suites] when suites.Length > 0:
        ReviewChecks.Validate(File.ReadAllBytes(exchange),proposal,suites);
        Console.WriteLine("Exchange consistent. Reviewer independence, complete history and test execution need separate evidence.");
        break;

    case ["clients",var codex,var claude]:
        ClientTrial.Run(codex,claude);
        break;

    case ["interrupt",var client]:
        ClientTrial.Interrupt(root,client);
        break;

    case ["setup"] or ["setup","--files-only"]:
        SetupTrial.Run(root,launch: args.Length == 1);
        break;

    case ["recover"]:
    {
        if (!Path.GetFileName(root).StartsWith("Praxis Installer ",StringComparison.Ordinal) ||
            Directory.GetParent(root)?.FullName != Path.TrimEndingDirectorySeparator(Path.GetTempPath()))
            throw new InvalidOperationException("Expected a disposable recovery test.");
        using var recoveryProfile = HistoryLocation.Isolate(root);
        var manager = new Manager(Bundle.BuiltIn);
        foreach (var path in File.ReadAllLines(Path.Combine(root,"cases.txt")))
        {
            if (Path.GetDirectoryName(Path.GetFullPath(path)) != root)
                throw new InvalidDataException("Expected a direct trial child.");
            manager.Apply(manager.Undo(path,true));
        }
        break;

    }
    case ["rehearse"]:
    {
        var trial = Directory.CreateTempSubdirectory("Praxis rehearsal ");
        using var profile = HistoryLocation.Isolate(trial.FullName);
        try
        {
            var project = trial.CreateSubdirectory("Consumer").FullName;
            File.WriteAllText(Path.Combine(project,"Sample.csproj"),"<Project/>");
            var engine = new Manager(Bundle.BuiltIn);
            var requests = new[] { "durable-files","wpf" };
            engine.Apply(engine.Plan(project,requests));
            var pinned = Pin.Read(Read(project,LockPath))!;
            Require(!engine.Plan(project,requests).CanApply,"Repeat is not empty.");
            foreach (var (path,hash) in pinned.Files)
                Require(Digest(Read(project,path)) == hash,$"Unexpected bytes in {path}.");
            engine.Apply(engine.Undo(project));
            Require(Directory.GetFiles(project,"*",SearchOption.AllDirectories).Single() ==
                Path.Combine(project,"Sample.csproj"),"Incomplete rollback.");
            Console.WriteLine(Utf8.GetString(Encode(pinned)));
        }
        finally { trial.Delete(true); }
        break;

    }
    case ["package",var selectedVersion]:
        VerifyPackage(root,selectedVersion);
        break;

    case ["example"]:
        var selected = Package.Select(Bundle.BuiltIn,["durable-files","wpf"]);
        var example = new Pin(2,Guid.Parse("11111111-1111-4111-8111-111111111111"),
            Guid.Parse("22222222-2222-4222-8222-222222222222"),selected);
        Console.WriteLine(Utf8.GetString(Encode(example)));
        break;

    case ["pin"]:
        Console.WriteLine(DevelopmentPin.Verify(root));
        break;

    case ["launch-trial-process",var gate,var relay,var file,.. var arguments]:
        return TrialProcess.LaunchAsync(gate,relay,file,arguments).GetAwaiter().GetResult();

    case ["process-fixture","pipes"]:
        Console.Error.Write(new string('e',131072));
        Console.Write(new string('o',131072));
        break;

    case ["process-fixture","input",var label,""]:
        Console.Write(label + " " + Console.In.ReadToEnd());
        break;

    case ["process-fixture","tree",var releaseGate]:
        string childGateName = $@"Local\PraxisFixtureChild-{Guid.NewGuid():N}";
        using (var childGate = new EventWaitHandle(false,EventResetMode.AutoReset,childGateName))
        using (var release = EventWaitHandle.OpenExisting(releaseGate))
        using (var child = Process.Start(new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,CreateNoWindow = true,
            RedirectStandardOutput = true,RedirectStandardError = true,
            ArgumentList = { typeof(TrialProcess).Assembly.Location,"process-fixture","wait",childGateName }
        })!)
        {
            if (!childGate.WaitOne(TimeSpan.FromSeconds(15))) throw new TimeoutException("The fixture child did not reach its wait.");
            File.WriteAllText("tree.tmp",$"{Environment.ProcessId} {child.Id}");
            File.Move("tree.tmp","tree.ready");
            if (!release.WaitOne(TimeSpan.FromSeconds(30))) throw new TimeoutException("The fixture root was not released.");
        }
        break;

    case ["process-fixture","wait",var readyGate]:
        using (var held = File.Open("child.lock",FileMode.CreateNew,FileAccess.Write,FileShare.None))
        {
            using (var ready = EventWaitHandle.OpenExisting(readyGate)) ready.Set();
            Thread.Sleep(Timeout.Infinite);
        }
        break;

    default:
        Console.Error.WriteLine("Select pin, rehearse, setup, clients, review, example or recover.");
        return 2;
}
return 0;

static void VerifyPackage(string root,string selectedVersion)
{
    var included = Bundle.BuiltIn;
    var archive = Bundle.Open(Path.Combine(root,"kits",selectedVersion,"manifest.json"));
    Require(included.Version == selectedVersion && included.Id == archive.Id,"Embedded release differs from the archive.");
    var assembly = typeof(Bundle).Assembly;
    var names = assembly.GetManifestResourceNames().ToDictionary(name => name.Replace('\\','/'),StringComparer.Ordinal);
    var expected = archive.Sources.Keys.Append("manifest.json").ToHashSet(StringComparer.Ordinal);
    Require(expected.SetEquals(names.Keys),"The executable must embed only the selected kit.");
    foreach (var name in expected)
    {
        using var resource = assembly.GetManifestResourceStream(names[name])!;
        using var bytes = new MemoryStream();
        resource.CopyTo(bytes);
        var approved = name == "manifest.json" ? archive.ManifestBytes : archive.Sources[name];
        Require(bytes.ToArray().AsSpan().SequenceEqual(approved),$"Embedded file differs at {name}.");
    }
    foreach (var id in new[] {"codex","claude-code"})
    foreach (var choices in new[] { Array.Empty<string>(),included.Options })
        _ = AdapterLayout.For(included,choices,id);
    Console.WriteLine($"Verified only the {included.Version} kit is embedded and both client layouts work.");
}
