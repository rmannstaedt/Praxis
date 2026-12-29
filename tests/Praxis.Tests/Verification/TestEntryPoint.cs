using System.IO;
using Praxis.Engine;
using Xunit.Runner.InProc.SystemConsole;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Runs xUnit normally and gives isolated test fixtures a fresh process when needed.
internal static class TestEntryPoint
{
    internal const string RecoverArgument = "--recover-test-fixtures";

    private static int Main(string[] args)
    {
        switch (args)
        {
            case [TestProcess.LaunchArgument,var gate,var relay,var file,.. var arguments]:
                return TestProcess.LaunchAsync(gate,relay,file,arguments).GetAwaiter().GetResult();
            case [ClientIntegrationVerification.InterruptArgument,var client]:
                ClientIntegrationVerification.Interrupt(Directory.GetCurrentDirectory(),client);
                return 0;
            case [RecoverArgument]:
                RecoverProjects(Directory.GetCurrentDirectory());
                return 0;
            default:
                return ConsoleRunner.Run(args).GetAwaiter().GetResult();
        }
    }

    private static void RecoverProjects(string directory)
    {
        var root = Root(directory);
        Require(Path.GetFileName(root).StartsWith("Praxis Installer ",StringComparison.Ordinal) &&
            Directory.GetParent(root)?.FullName == Path.TrimEndingDirectorySeparator(Path.GetTempPath()),
            "Expected a disposable recovery test.");
        using var profile = HistoryLocation.Isolate(root);
        var manager = new Manager(Bundle.BuiltIn);
        foreach (var path in File.ReadAllLines(Resolve(root,"cases.txt")))
        {
            var project = Root(path);
            Require(Path.GetDirectoryName(project) == root,"Expected a direct fixture child.");
            manager.Apply(manager.Undo(project,true));
        }
    }
}
