using System.Text;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Gives the reviewer both sides of a guidance file and records any gap in coverage.
internal sealed record AdoptionDocument(string Path,byte[]? Before,byte[]? After,string? Issue);

// Captures the same proposed transition on both sides of the assistant handoff.
internal sealed record AdoptionEvidence(string PreviewId,AdoptionDocument[] Documents)
{
    const int FileLimit = 256 * 1024;
    const int TotalLimit = 4 * 1024 * 1024;
    const int DocumentLimit = 256;

    internal static AdoptionEvidence Capture(Preview preview)
    {
        Require(preview.SupportsAssessment,"This operation has no framework assessment.");
        var root = Root(preview.Project);
        var images = preview.Images.ToDictionary(image => image.Path,StringComparer.OrdinalIgnoreCase);
        var paths = StartPaths(preview,root);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var documents = new List<AdoptionDocument>();
        int remaining = TotalLimit;
        while (paths.TryDequeue(out var path))
        {
            if (!seen.Add(path)) continue;
            if (documents.Count == DocumentLimit)
            {
                documents.Add(new("(remaining files)",null,null,"Assessment reached its document limit."));
                break;
            }
            try
            {
                images.TryGetValue(path,out var image);
                var document = Collect(root,path,image,paths,ref remaining);
                documents.Add(document);
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or DecoderFallbackException)
            {
                documents.Add(new(path,null,null,error.Message));
            }
        }
        return new(preview.Id,[..documents]);
    }

    private static Queue<string> StartPaths(Preview preview,string root)
    {
        var paths = new Queue<string>(preview.Images.Select(image => image.Path).Where(IsDocument));
        foreach (var path in new[] { "AGENTS.md", "AGENTS.override.md", "CLAUDE.md", "CLAUDE.local.md",
            ".claude/CLAUDE.md", ".agents/project-profile.md", ".agents/README.md", ".ai/project-profile.md",
            "docs/Verification.md" }) paths.Enqueue(path);
        AddStandards(root,".agents/standards",paths);
        AddStandards(root,".ai/standards",paths);
        if (preview.Configured && Manager.ReadProfile(ReadBounded(Resolve(root,ProfilePath),FileLimit)) is { } profile)
            paths.Enqueue(profile.VerificationGuide);
        foreach (var skill in preview.TargetSkills.Concat(Pin.Read(preview.Images[^1].Before)?.Package.SkillNames() ?? [])
            .Distinct(StringComparer.Ordinal))
            foreach (var prefix in LegacySkills.Locations.Append(".claude/skills"))
                paths.Enqueue($"{prefix}/{skill}/references/project-guidance.md");
        foreach (var image in preview.Images.Where(image => image.Before != null && image.Path.EndsWith("/SKILL.md",StringComparison.OrdinalIgnoreCase)))
            paths.Enqueue(image.Path[..^"SKILL.md".Length] + "references/project-guidance.md");
        return paths;
    }

    private static AdoptionDocument Collect(string root,string path,Image? image,Queue<string> paths,ref int remaining)
    {
        var before = image == null ? ReadProjectDocument(root,path) : image.Before;
        var after = image == null ? before : image.After;
        int size = (before?.Length ?? 0) + (after?.Length ?? 0);
        if (size > remaining || (before?.Length ?? 0) > FileLimit || (after?.Length ?? 0) > FileLimit)
            throw new InvalidDataException("Assessment reached its content limit.");
        FollowLinks(root,path,before,paths);
        if (!ReferenceEquals(before,after)) FollowLinks(root,path,after,paths);
        remaining -= size;
        return new(path,before,after,before == null && after == null ? "File is absent." : null);
    }

    private static void AddStandards(string root,string relative,Queue<string> paths)
    {
        try
        {
            var folder = Resolve(root,relative);
            foreach (var entry in Directory.EnumerateFiles(folder,"*.md").Order(StringComparer.Ordinal).Take(DocumentLimit))
            {
                var path = $"{relative}/{Path.GetFileName(entry)}";
                if (IsDocument(path)) paths.Enqueue(path);
            }
        }
        catch (DirectoryNotFoundException) { }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            paths.Enqueue(relative);
        }
    }

    private static byte[]? ReadProjectDocument(string root,string path)
    {
        var file = Resolve(root,path);
        Require(!Projects.InsideNestedRepository(root,Path.GetDirectoryName(file)!),"File is in a nested checkout.");
        return ReadBounded(file,FileLimit);
    }

    private static void FollowLinks(string root,string path,byte[]? data,Queue<string> paths)
    {
        if (data == null) return;
        var directory = Path.GetDirectoryName(Resolve(root,path))!;
        foreach (var link in IntegrationRoutes.AssessmentLinks(Utf8.GetString(data),path))
        {
            if (Path.IsPathRooted(link) || !IsDocument(link)) continue;
            var relative = Path.GetRelativePath(root,Path.GetFullPath(link,directory)).Replace('\\','/');
            if (relative.Split('/').All(IsFileComponent)) paths.Enqueue(relative);
        }
    }

    internal void Verify(Preview preview)
    {
        Require(preview.Id == PreviewId,"The framework assessment is stale. Review the current proposal.");
        var current = Capture(preview).Documents;
        Require(current.Length == Documents.Length,"The project guidance changed. Prepare a fresh assessment.");
        foreach (var (old,now) in Documents.Zip(current))
            Require(old.Path == now.Path && old.Issue == now.Issue && Same(old.Before,now.Before) && Same(old.After,now.After),
                $"Assessment input changed. Review {old.Path} again.");

        static bool Same(byte[]? a,byte[]? b) => a == null ? b == null : b != null && a.AsSpan().SequenceEqual(b);
    }

    internal static byte[]? ReadBounded(string path,int limit)
    {
        try
        {
            using var stream = File.OpenRead(path);
            Require(stream.Length <= limit,$"File is too large for this assessment. {path}");
            var bytes = new byte[stream.Length];
            stream.ReadExactly(bytes);
            Require(stream.ReadByte() == -1,$"File changed while it was read. {path}");
            return bytes;
        }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    private static bool IsDocument(string path) =>
        (path.EndsWith(".md",StringComparison.OrdinalIgnoreCase) || path.EndsWith(".txt",StringComparison.OrdinalIgnoreCase)) &&
        !path.Split('/','\\').Any(part => part.Equals(".git",StringComparison.OrdinalIgnoreCase) ||
            part.Contains("secret",StringComparison.OrdinalIgnoreCase) || part.Contains("credential",StringComparison.OrdinalIgnoreCase));
}
