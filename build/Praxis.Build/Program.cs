using Praxis.Build;

if (args is not [("kit" or "freeze" or "verify" or "history"), ..] || args.Length > 2)
{
    Console.Error.WriteLine("Use kit [new-directory], freeze, history <skill> or verify [selected-version] from the Praxis root.");
    return 2;
}

try
{
    return Run(args);
}
catch (Exception error) when (error is InvalidDataException or IOException or UnauthorizedAccessException
    or ArgumentException or System.Text.Json.JsonException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

static int Run(string[] args)
{
    var root = Directory.GetCurrentDirectory();
    var archive = Path.Combine(root,"kits");
    if (args[0] == "history")
    {
        if (args.Length != 2) throw new ArgumentException("Supply a skill name.");
        KitBuilder.History(archive,args[1]);
        return 0;
    }
    var source = KitBuilder.Read(root);
    if (args[0] == "kit")
    {
        var output = Path.GetFullPath(args.Length == 2 ? args[1] : "artifacts/build/kit");
        source.Save(output);
    }
    else
    {
        if (args.Length == 2 && (args[0] != "verify" || args[1] != source.Version))
            throw new InvalidDataException($"Selected framework {args[1]} differs from the catalogue {source.Version}.");
        source.Archive(archive, publish:args[0] == "freeze");
    }
    Console.WriteLine($"Verified framework {source.Version}  {source.Id}");
    return 0;
}
