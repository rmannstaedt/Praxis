using System.Net;
using System.Text.RegularExpressions;

namespace Praxis.Engine;

// Reads explicit anchors and conventional Markdown heading IDs for the framework link check.
internal static class MarkdownAnchors
{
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
