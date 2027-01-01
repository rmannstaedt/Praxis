using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Creates the ordinary history location and verifies its path, without managing Windows permissions.
internal static class HistoryAccess
{
    internal static void Prepare(string history)
    {
        var directory = new DirectoryInfo(history);
        HistoryLocation.CheckDirectories(history);
        Directory.CreateDirectory(history);
        Root(history);
        foreach (var file in directory.EnumerateFiles()) Resolve(history,file.Name);
    }
}
