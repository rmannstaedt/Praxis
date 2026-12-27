using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Praxis.Engine;

// Reads explicit anchors and conventional Markdown heading IDs for the framework link check.
internal static class MarkdownAnchors
{
    internal const string CodexPrefix = ".agents/skills/";
    internal const string ClaudePrefix = ".claude/skills/";
    internal const string Companion = "`references/project-guidance.md`";

    // Rehearse the links visible with just the owning skill selected. Shared guidance
    // must also work with zero skills. Engine uses the same projection for live layouts.
    internal static void CheckClientLayouts(IReadOnlyDictionary<string,byte[]> files)
    {
        foreach (var (path,bytes) in files)
        {
            if (!path.EndsWith(".md",StringComparison.OrdinalIgnoreCase)) continue;
            var owner = SkillFolder(path);
            var mapped = ClaudePath(path);
            var text = Encoding.UTF8.GetString(bytes);
            bool Selected(string key) => files.ContainsKey(key) && (SkillFolder(key) is not { } skill || skill == owner);
            if (path.EndsWith(".md",StringComparison.Ordinal))
                _ = ProjectLinks(text,path,path,Selected,files.ContainsKey,projectToClaude:false);
            var projected = ProjectLinks(text,path,mapped,Selected,files.ContainsKey);
            if (path.EndsWith("/SKILL.md",StringComparison.Ordinal)) CheckSkillMapping(projected);
        }
    }

    private static string? SkillFolder(string path) => path.StartsWith(CodexPrefix,StringComparison.Ordinal)
        ? path[CodexPrefix.Length..].Split('/')[0] : null;

    internal static string ClaudePath(string path) => path.StartsWith(CodexPrefix,StringComparison.Ordinal)
        ? ClaudePrefix + path[CodexPrefix.Length..] : path;

    internal static void CheckSkillMapping(string text)
    {
        if (!text.Contains("](../../../.agents/framework/start.md)",StringComparison.Ordinal) ||
            !text.Contains(Companion,StringComparison.Ordinal))
            throw new InvalidDataException("The skill needs a reviewed Claude Code mapping.");
    }

    // Project local inline links using only inventory paths. Layout callers supply the actual selection.
    internal static string ProjectLinks(string text,string path,string dest,Func<string,bool> selected,
        Func<string,bool> inKit,bool projectToClaude = true,bool allowOptionalWorkflow = true)
    {
        string unsupported = projectToClaude ? "The skill needs a reviewed Claude Code link mapping."
            : $"The selected kit lacks a local link target from {path}.";
        if (projectToClaude && text.Contains("]:",StringComparison.Ordinal)) throw new InvalidDataException(unsupported);
        return Regex.Replace(text,@"\]\(([^)]*)\)",match =>
        {
            var link = match.Groups[1].Value;
            if (link.StartsWith("https://",StringComparison.OrdinalIgnoreCase) || link.StartsWith('#')) return match.Value;
            var (resolved,anchor) = ResolveLink(path,link);
            var key = resolved ?? throw new InvalidDataException(unsupported);
            bool optional = allowOptionalWorkflow && SkillFolder(path) != null && SkillFolder(key) != null &&
                key.EndsWith("/SKILL.md",StringComparison.Ordinal) && key.Split('/').Length == 4 && inKit(key);
            if (!selected(key) && !optional)
                throw new InvalidDataException(projectToClaude ? unsupported : $"{unsupported} Link: {link}");
            if (!projectToClaude) return match.Value;
            var mapped = ClaudePath(key);
            if (path == dest)
            {
                if (mapped != key)
                    throw new InvalidDataException("A shared document links to a skill that would be retired. Choose a compatible kit.");
                return match.Value;
            }
            var target = mapped.Split('/');
            var folder = dest.Split('/')[..^1];
            int common = 0;
            while (common < folder.Length && common < target.Length && folder[common] == target[common]) common++;
            return "](" + string.Concat(Enumerable.Repeat("../",folder.Length-common)) +
                string.Join('/',target[common..]) + anchor + ")";
        },RegexOptions.NonBacktracking);
    }

    // Validate all installed Markdown targets without consulting a checkout or client.
    internal static void CheckTargets(IReadOnlyDictionary<string,byte[]> files)
    {
        var documents = files.Where(pair => pair.Key.EndsWith(".md",StringComparison.OrdinalIgnoreCase))
            .ToDictionary(pair => pair.Key,pair => WithoutCodeBlocks(Encoding.UTF8.GetString(pair.Value)),StringComparer.Ordinal);
        var anchors = documents.ToDictionary(pair => pair.Key,pair => Read(pair.Value),StringComparer.Ordinal);
        foreach (var (path,text) in documents)
        foreach (Match match in Regex.Matches(WithoutCodeSpans(text),@"\]\(([^)]*)\)",RegexOptions.NonBacktracking))
        {
            var link = match.Groups[1].Value;
            if (link.StartsWith("https://",StringComparison.OrdinalIgnoreCase)) continue;
            var (target,fragment) = ResolveLink(path,link);
            if (target == null || !files.ContainsKey(target))
                throw new InvalidDataException($"The selected kit lacks a local link target from {path}. Link: {link}");
            if (fragment.Length > 1 && anchors.TryGetValue(target,out var headings) &&
                !headings.Contains(Uri.UnescapeDataString(fragment[1..])))
                throw new InvalidDataException($"Broken local link in {path}. No heading or anchor {fragment} in {target}.");
        }
    }

    internal static (string? Target,string Fragment) ResolveLink(string path,string link)
    {
        int hash = link.IndexOf('#');
        if (hash == 0) return (path,link);
        var fragment = hash < 0 ? "" : link[hash..];
        var segments = path.Split('/')[..^1].ToList();
        foreach (var segment in (hash < 0 ? link : link[..hash]).Split('/'))
        {
            if (segment == ".") continue;
            if (segment != "..") segments.Add(segment);
            else if (segments.Count == 0) return (null,fragment);
            else segments.RemoveAt(segments.Count - 1);
        }
        return (string.Join('/',segments),fragment);
    }

    internal static HashSet<string> Read(string document)
    {
        var anchors = new HashSet<string>(StringComparer.Ordinal);
        var headingIds = new HashSet<string>(StringComparer.Ordinal);
        string? preceding = null;
        foreach (var line in document.Split('\n'))
        {
            var content = line.Trim();
            foreach (Match match in Regex.Matches(content,@"<[\w-]+\b[^>]*\s(?:id|name)\s*=\s*[""']([^""']+)[""'][^>]*>",
                RegexOptions.IgnoreCase | RegexOptions.NonBacktracking))
                anchors.Add(WebUtility.HtmlDecode(match.Groups[1].Value));

            var atx = Regex.Match(content,@"^#{1,6}\s+(.+)$",RegexOptions.NonBacktracking);
            var setext = preceding != null && Regex.IsMatch(content,@"^(?:=+|-+)$",RegexOptions.NonBacktracking);
            if (atx.Success || setext)
            {
                var heading = atx.Success ? Regex.Replace(atx.Groups[1].Value,@"\s+#+$","",RegexOptions.NonBacktracking) : preceding!;
                AddHeading(heading,headingIds,anchors);
                preceding = null;
            }
            else
                preceding = content.Length == 0 ? null : content;
        }
        return anchors;
    }

    internal static string WithoutCodeBlocks(string document)
    {
        var lines = document.Split('\n');
        char fence = '\0';
        int fenceLength = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var content = line.Trim();
            if (line.StartsWith("    ",StringComparison.Ordinal) || line.StartsWith('\t'))
                lines[i] = "";
            else if (TryFence(content,out var marker,out var count))
            {
                if (fenceLength == 0) (fence,fenceLength) = (marker,count);
                else if (fence == marker && count >= fenceLength && count == content.Length) fenceLength = 0;
                lines[i] = "";
            }
            else if (fenceLength > 0) lines[i] = "";
        }
        return Regex.Replace(string.Join('\n',lines),@"<!--[\s\S]*?-->","",RegexOptions.NonBacktracking);
    }

    internal static string WithoutCodeSpans(string document)
    {
        var delimiters = Regex.Matches(document,@"\x60+",RegexOptions.NonBacktracking);
        var text = document.ToCharArray();
        for (int i = 0; i < delimiters.Count; i++)
        {
            var opening = delimiters[i];
            if (IsEscaped(document,opening.Index)) continue;
            int closing = i + 1;
            while (closing < delimiters.Count && delimiters[closing].Length != opening.Length) closing++;
            if (closing == delimiters.Count) continue;
            var end = delimiters[closing];
            Array.Fill(text,' ',opening.Index,end.Index + end.Length - opening.Index);
            i = closing;
        }
        return new(text);
    }

    private static bool IsEscaped(string text,int index)
    {
        int begin = index;
        while (begin > 0 && text[begin-1] == '\\') begin--;
        return (index - begin) % 2 != 0;
    }

    private static bool TryFence(string text,out char marker,out int count)
    {
        marker = text.Length == 0 ? '\0' : text[0];
        count = 0;
        if (marker is not ('\x60' or '~')) return false;
        while (count < text.Length && text[count] == marker) count++;
        return count >= 3;
    }

    private static void AddHeading(string heading,HashSet<string> headingIds,HashSet<string> anchors)
    {
        var label = Regex.Replace(heading,@"!?\[([^]]*)\]\([^)]*\)","$1",RegexOptions.NonBacktracking);
        label = Regex.Replace(WebUtility.HtmlDecode(label),@"<[^>]+>","",RegexOptions.NonBacktracking);
        var slug = Regex.Replace(label.Trim().ToLowerInvariant(),@"[^\p{L}\p{M}\p{N}_\- ]","",RegexOptions.NonBacktracking)
            .Replace(' ','-');
        var unique = slug;
        for (int suffix = 1; !headingIds.Add(unique); suffix++) unique = $"{slug}-{suffix}";
        anchors.Add(unique);
    }
}
