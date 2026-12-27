using Praxis.Build;

if (args is not [("publish-manager" or "clean-manager-work" or "manager-framework-checks" or "verify-indexed" or "kit" or "freeze" or "verify" or "history"), ..])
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
    if (args is ["publish-manager",var stage,var destination,var exe,var replacement] &&
        bool.TryParse(replacement,out var replace))
    {
        ManagerPackage.Publish(stage,destination,exe,replace);
        return 0;
    }
    if (args is ["clean-manager-work",var work,var version])
    {
        ManagerPackage.CleanWork(work,version);
        return 0;
    }

    var root = Directory.GetCurrentDirectory();
    var archive = Path.Combine(root,"kits");
    if (args is ["manager-framework-checks",var framework, var folder,var script])
    {
        ManagerPackage.WriteFrameworkChecks(archive,framework,folder,script);
        return 0;
    }
    if (args is ["verify-indexed",var compatibilityVersion])
    {
        KitBuilder.VerifyIndexedManifest(archive,compatibilityVersion);
        return 0;
    }
    if (args[0] is "publish-manager" or "clean-manager-work" or "manager-framework-checks" or "verify-indexed" || args.Length > 2)
        throw new ArgumentException("Invalid build tool arguments.");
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
