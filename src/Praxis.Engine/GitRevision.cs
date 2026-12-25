using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Read the local files backend only. Never invoke Git, run hooks or load project configuration.
internal static class GitRevision
{
    internal static string Observe(string marker,CancellationToken cancellation = default)
    {
        string metadata = marker;
        string common = marker;
        if (!Directory.Exists(marker))
        {
            string pointer = SingleLine(marker);
            Require(pointer.StartsWith("gitdir: ",StringComparison.Ordinal),"Unsupported Git marker.");
            var location = LocalPath(pointer[8..],Path.GetDirectoryName(marker)!);
            var worktrees = Directory.GetParent(location);
            Require(worktrees?.Name == "worktrees" && worktrees.Parent?.Name == ".git",
                "Expected a linked worktree registration.");
            metadata = Root(location);
            common = worktrees!.Parent!.FullName;
            string registered = LocalPath(SingleLine(Resolve(metadata,"gitdir")),metadata);
            Require(registered.Equals(marker,StringComparison.OrdinalIgnoreCase) &&
                LocalPath(SingleLine(Resolve(metadata,"commondir")),metadata).Equals(common,StringComparison.OrdinalIgnoreCase),
                "Linked worktree registration does not match this checkout.");
        }

        // Reftable uses a placeholder HEAD and keeps actual branches out of refs/heads.
        Require(!Directory.Exists(Resolve(common,"reftable")),"Unsupported Git reference storage.");
        string head = SingleLine(Resolve(metadata,"HEAD"));
        Require(head != "ref: refs/heads/.invalid","Unsupported Git reference storage.");
        string? tip = null;
        if (head.StartsWith("ref: refs/heads/",StringComparison.Ordinal))
        {
            string reference = head[5..];
            var loose = Resolve(common,reference);
            try { tip = SingleLine(loose); }
            catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
            {
                tip = PackedTip(Resolve(common,"packed-refs"),reference,cancellation);
            }
            // No loose or packed tip is normal for an unborn branch.
            if (tip != null) Require(IsObjectName(tip),"Unsupported Git branch tip.");
        }
        else Require(IsObjectName(head),"Unsupported Git HEAD or reference storage.");
        return Hash(Encode(new { metadata, head, tip }));
    }

    private static bool IsObjectName(string value) =>
        value.Length is 40 or 64 && value.All(char.IsAsciiHexDigit);

    private static string LocalPath(string value, string relativeTo)
    {
        string path = Path.GetFullPath(value,relativeTo);
        Require(Path.IsPathFullyQualified(path) && char.IsAsciiLetter(path[0]) && path[1] == ':',
            "A local Git registration is required.");
        return Path.TrimEndingDirectorySeparator(path);
    }

    private static string SingleLine(string file)
    {
        using var reader = File.OpenText(file);
        Require(reader.BaseStream.Length <= 32768,"Git metadata line is too long.");
        string? line = reader.ReadLine();
        Require(!string.IsNullOrWhiteSpace(line) && reader.ReadLine() == null,"Invalid Git metadata.");
        return line!;
    }

    private static string? PackedTip(string file,string reference,CancellationToken cancellation)
    {
        try
        {
            foreach (var line in File.ReadLines(file))
            {
                cancellation.ThrowIfCancellationRequested();
                int space = line.IndexOf(' ');
                if (space > 0 && line.AsSpan(space + 1).SequenceEqual(reference))
                    return line[..space];
            }
        }
        catch (FileNotFoundException) { }
        return null;
    }
}
