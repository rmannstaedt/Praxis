using System.Text.Json;

namespace Praxis.ClientInventory;

// Owns the command-line contract and the lifetime of a single disposable inventory.
internal static class Program
{
    private static readonly JsonSerializerOptions Output = new() { WriteIndented = true };

    private static async Task<int> Main(string[] args)
    {
        string? tempRoot = null;
        if (args.Length >= 2 && args[^2] == "--temp-root")
        {
            tempRoot = args[^1];
            args = args[..^2];
        }
        if (args is ["--help"] or [])
        {
            Help();
            return 0;
        }
        if (args is ["--self-test"])
            return await InFixtureAsync(async root =>
            {
                await InventoryChecks.RunAsync(root);
                Console.WriteLine("PASS: offline inventory controls");
            },tempRoot,checkAncestors:false);
        if (args.Length is < 2 or > 3 || args[0] is not ("codex" or "claude") ||
            !Fixture.Cases.Contains(args[1],StringComparer.Ordinal) || (args[0] == "codex" && args[1] == "extra-dir"))
        {
            Help();
            return 2;
        }

        string client = args[0], layout = args[1];
        string? executable = ClientProcess.FindExecutable(client,args.Length == 3 ? args[2] : null);
        if (executable == null)
        {
            Console.Error.WriteLine($"Unavailable: {client} executable. Supply its absolute .exe path.");
            return 3;
        }

        return await InFixtureAsync(async root =>
        {
            var fixture = await Fixture.CreateAsync(root,client,layout);
            var before = fixture.Snapshot();
            string version = (await ClientProcess.TextAsync(executable,fixture.Cwd,fixture.Home("version"),["--version"])).Trim();
            if (version.Length == 0) throw new InvalidDataException("The client returned no version.");
            var inventory = await Inventories.ReadAsync(client,executable,fixture);
            if (!before.SequenceEqual(fixture.Snapshot())) throw new InvalidDataException("The synthetic project tree changed.");
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                client, version, layout, runUtc = DateTimeOffset.UtcNow,
                workingDirectory = Path.GetRelativePath(fixture.Projects,fixture.Cwd),
                nonGitFixtureUnchanged = true, gitMarkersUnchanged = true, inventory.Entries, inventory.OtherCount
            },Output));
        },tempRoot,checkAncestors:true);
    }

    private static async Task<int> InFixtureAsync(Func<string,Task> run,string? tempRoot,bool checkAncestors)
    {
        DirectoryInfo? directory = null;
        int exit = 0;
        try
        {
            directory = DisposableDirectory.Create(tempRoot,checkAncestors);
            Console.Error.WriteLine($"Disposable fixture: {directory.FullName}");
            await run(directory.FullName);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Inventory failed: {ex.Message}");
            exit = 1;
        }
        finally
        {
            if (directory != null)
            {
                try
                {
                    DisposableDirectory.Remove(directory);
                    Console.Error.WriteLine("Disposable fixture removed.");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    Console.Error.WriteLine($"Cleanup failed; remove manually: {directory.FullName}: {ex.Message}");
                    exit = 1;
                }
            }
        }
        return exit;
    }

    private static void Help()
    {
        Console.WriteLine("Praxis.ClientInventory <codex|claude> <layout> [absolute executable path] [--temp-root <absolute directory>]");
        Console.WriteLine("Layouts: " + string.Join(", ",Fixture.Cases));
        Console.WriteLine("extra-dir is Claude-only. Each invocation observes one layout in a temporary tree.");
        Console.WriteLine("Choose --temp-root outside real Git/skill/guidance ancestors if the normal temp folder is unsuitable.");
        Console.WriteLine("--self-test runs offline controls. Success means a complete inventory, not a discovery verdict.");
    }
}
