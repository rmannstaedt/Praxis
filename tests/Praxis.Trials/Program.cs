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
        if (!Path.GetFileName(root).StartsWith("Praxis Installer ",StringComparison.Ordinal) ||
            Directory.GetParent(root)?.FullName != Path.TrimEndingDirectorySeparator(Path.GetTempPath()))
            throw new InvalidOperationException("Expected a disposable recovery test.");
        var manager = new Manager(Bundle.BuiltIn);
        foreach (var path in File.ReadAllLines(Path.Combine(root,"cases.txt")))
        {
            if (Path.GetDirectoryName(Path.GetFullPath(path)) != root)
                throw new InvalidDataException("Expected a direct trial child.");
            manager.Apply(manager.Undo(path,true));
        }
        break;

    case ["rehearse"]:
        var trial = Directory.CreateTempSubdirectory("Praxis rehearsal ");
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

    case ["package",var selectedVersion]:
        var included = Bundle.BuiltIn;
        var archive = Bundle.Open(Path.Combine(root,"kits",selectedVersion,"manifest.json"));
        Require(included.Version == selectedVersion && included.Id == archive.Id,"Embedded release differs from the archive.");
        var compatibility = Bundle.Embedded(Bundle.Baseline.FrameworkVersion)!;
        var olderArchive = Bundle.Open(Path.Combine(root,"kits",compatibility.Version,"manifest.json"));
        Require(compatibility.Id == olderArchive.Id,"Embedded compatibility kit differs from the archive.");
        foreach (var id in new[] {"codex","claude-code"})
        foreach (var choices in new[] { Array.Empty<string>(),included.Options })
            _ = AdapterLayout.For(included,choices,id);
        Console.WriteLine($"Verified packaged {included.Version} for both clients.");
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

    default:
        Console.Error.WriteLine("Select pin, rehearse, setup, clients, review, example or recover.");
        return 2;
}
return 0;
