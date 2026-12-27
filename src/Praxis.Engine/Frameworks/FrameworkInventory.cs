using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Enumerates drafts and release folders without traversing linked filesystem entries.
internal static class FrameworkInventory
{
    internal const string DraftMarker = ".praxis-draft.json";

    internal static IEnumerable<string> FilesAt(string root)
    {
        foreach (var file in Walk(Root(root))) yield return file;

        IEnumerable<string> Walk(string directory)
        {
            foreach (var entry in new DirectoryInfo(directory).EnumerateFileSystemInfos())
            {
                var path = Path.GetRelativePath(root,entry.FullName).Replace('\\','/');
                Require(!entry.Attributes.HasFlag(FileAttributes.ReparsePoint),$"Linked framework entry {path}.");
                if (entry is DirectoryInfo child)
                {
                    foreach (var file in Walk(child.FullName)) yield return file;
                }
                else yield return path;
            }
        }
    }
}
