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
    private const string InlineLink = @"\]\(([^)]*)\)";

    // Rehearse the links visible with just the owning skill selected. Shared guidance
    // must also work with zero skills. Engine uses the same projection for live layouts.
    internal static void CheckClientLayouts(int schema,IReadOnlyDictionary<string,byte[]> files)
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
            if (path.EndsWith("/SKILL.md",StringComparison.Ordinal)) CheckSkillMapping(schema,projected);
        }
    }

    private static string? SkillFolder(string path) => path.StartsWith(CodexPrefix,StringComparison.Ordinal)
        ? path[CodexPrefix.Length..].Split('/')[0] : null;

    internal static string ClaudePath(string path) => path.StartsWith(CodexPrefix,StringComparison.Ordinal)
        ? ClaudePrefix + path[CodexPrefix.Length..] : path;

    internal static void CheckSkillMapping(int schema,string text)
    {
        if (!LinkProse(text).Contains($"](../../../{KitInventory.StartPath(schema)})",StringComparison.Ordinal) ||
            !text.Contains(Companion,StringComparison.Ordinal))
            throw new InvalidDataException("The skill needs a reviewed Claude Code mapping.");
    }

    // Project local inline links using only inventory paths. Layout callers supply the actual selection.
    internal static string ProjectLinks(string text,string path,string dest,Func<string,bool> selected,
        Func<string,bool> inKit,bool projectToClaude = true,bool allowOptionalWorkflow = true)
    {
        string unsupported = projectToClaude ? "The skill needs a reviewed Claude Code link mapping."
            : $"The selected kit lacks a local link target from {path}.";
        var prose = LinkProse(text);
        if (projectToClaude && prose.Contains("]:",StringComparison.Ordinal)) throw new InvalidDataException(unsupported);
        var projected = new StringBuilder(text.Length);
        int copied = 0;
        // The masked view shares the original offsets. Copy untouched code and prose
        // from the original text so projection only replaces live destinations.
        foreach (Match match in Regex.Matches(prose,InlineLink,RegexOptions.NonBacktracking))
        {
            projected.Append(text,copied,match.Index - copied).Append(ProjectLink(match));
            copied = match.Index + match.Length;
        }
        return projected.Append(text,copied,text.Length - copied).ToString();

        string ProjectLink(Match match)
        {
            var original = text.Substring(match.Index,match.Length);
            var link = match.Groups[1].Value;
            if (link.StartsWith("https://",StringComparison.OrdinalIgnoreCase) || link.StartsWith('#')) return original;
            var (resolved,anchor) = ResolveLink(path,link);
            var key = resolved ?? throw new InvalidDataException(unsupported);
            bool optional = allowOptionalWorkflow && SkillFolder(path) != null && SkillFolder(key) != null &&
                key.EndsWith("/SKILL.md",StringComparison.Ordinal) && key.Split('/').Length == 4 && inKit(key);
            if (!selected(key) && !optional)
                throw new InvalidDataException(projectToClaude ? unsupported : $"{unsupported} Link: {link}");
            if (!projectToClaude) return original;
            var mapped = ClaudePath(key);
            if (path == dest)
            {
                if (mapped != key)
                    throw new InvalidDataException("A shared document links to a skill that would be retired. Choose a compatible kit.");
                return original;
            }
            var target = mapped.Split('/');
            var folder = dest.Split('/')[..^1];
            int common = 0;
            while (common < folder.Length && common < target.Length && folder[common] == target[common]) common++;
            return "](" + string.Concat(Enumerable.Repeat("../",folder.Length-common)) +
                string.Join('/',target[common..]) + anchor + ")";
        }
    }

    // Validate all installed Markdown targets without consulting a checkout or client.
    internal static void CheckTargets(IReadOnlyDictionary<string,byte[]> files)
    {
        var documents = files.Where(pair => pair.Key.EndsWith(".md",StringComparison.OrdinalIgnoreCase))
            .ToDictionary(pair => pair.Key,pair => Encoding.UTF8.GetString(pair.Value),StringComparer.Ordinal);
        var anchors = documents.ToDictionary(pair => pair.Key,pair => Read(LinkProse(pair.Value,keepCodeSpans:true)),StringComparer.Ordinal);
        foreach (var (path,text) in documents)
        foreach (Match match in Regex.Matches(LinkProse(text),InlineLink,RegexOptions.NonBacktracking))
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

    internal static string LinkProse(string document,bool keepCodeSpans = false)
    {
        var prose = document.ToCharArray();
        var blocks = new CodeBlocks();
        int offset = 0;
        int literalEnd = 0;
        foreach (var line in document.Split('\n'))
        {
            int end = offset + line.Length;
            if (offset >= literalEnd && blocks.IsCode(line)) Mask(prose,offset,end);
            else literalEnd = MaskInline(document,prose,offset,Math.Max(offset,literalEnd),end,keepCodeSpans,blocks.AtRoot);
            offset = end + 1;
        }
        return new(prose);
    }

    private static int MaskInline(string document,char[] prose,int lineStart,int start,int end,bool keepCodeSpans,bool atRoot)
    {
        if (start >= end || document.AsSpan(start,end-start).IndexOfAny('`','<') < 0) return start;
        int covered = start;
        // Consume comments and spans in source order. A comment marker inside
        // an already recognised code span cannot hide the following paragraph.
        foreach (Match token in Regex.Matches(document[start..end],@"\x60+|<!--",RegexOptions.NonBacktracking))
        {
            int index = start + token.Index;
            if (index < covered || IsEscaped(document,index)) continue;
            bool comment = document[index] == '<';
            int after = index + token.Length;
            int closing = comment ? document.IndexOf("-->",after,StringComparison.Ordinal)
                : FindInlineClosing(document,after,end,token.Length);
            if (closing < 0) continue;
            if (closing >= end && (!atRoot || !StartsCommentBlock(document.AsSpan(lineStart,index - lineStart)))) continue;
            covered = closing + (comment ? 3 : token.Length);
            if (comment || !keepCodeSpans) Mask(prose,index,covered);
        }
        return covered;
    }

    // Only a root block comment can search for its closing marker across lines.
    // A quote or list can end before a marker in a later paragraph.
    private static bool StartsCommentBlock(ReadOnlySpan<char> prefix) =>
        Indent(prefix) < 4 && prefix.Trim(" \t").IsEmpty;

    // Inline delimiters only consume a span with a matching run on this line.
    // Uncertain cross-line spans stay visible to validation.
    private static int FindInlineClosing(string document,int after,int lineEnd,int width)
    {
        int closing = document.IndexOf('`',after,lineEnd-after);
        while (closing >= 0)
        {
            int endOfRun = closing + FenceRun(document.AsSpan(closing),'`');
            if (endOfRun - closing == width) return closing;
            closing = document.IndexOf('`',endOfRun,lineEnd-endOfRun);
        }
        return -1;
    }

    private static void Mask(char[] text,int start,int end)
    {
        for (int i = start; i < end; i++)
            if (text[i] is not ('\r' or '\n')) text[i] = ' ';
    }

    private static bool IsEscaped(string text,int index)
    {
        int begin = index;
        while (begin > 0 && text[begin-1] == '\\') begin--;
        return (index - begin) % 2 != 0;
    }

    private static readonly Regex ListMarker = new(@"^(?:[-+*]|[0-9]{1,9}[.)])([ \t]+|$)",RegexOptions.NonBacktracking);

    private static int Indent(ReadOnlySpan<char> line,int startColumn = 0)
    {
        int column = startColumn;
        foreach (var c in line)
        {
            if (c is not (' ' or '\t')) break;
            column += c == ' ' ? 1 : 4 - column % 4;
        }
        return column - startColumn;
    }

    // Recognises Markdown code blocks within their quote and list boundaries.
    // Ambiguous indentation stays visible to link validation.
    private sealed class CodeBlocks
    {
        private readonly Stack<int> listContent = new();
        private int quotes, fenceIndent, fenceLength;
        private char fence;
        private bool startsBlock = true, indentedCode;
        internal bool AtRoot => quotes == 0 && listContent.Count == 0;

        internal bool IsCode(string line)
        {
            var (depth,prefix) = QuotePrefix(line.AsSpan());
            var body = line.AsSpan(prefix);
            var content = body.Trim(" \t\r");
            if (content.IsEmpty)
            {
                startsBlock = true;
                return fenceLength > 0 && depth == quotes;
            }

            if (depth != quotes)
            {
                startsBlock |= depth > quotes || fenceLength > 0;
                quotes = depth;
                listContent.Clear();
                fenceLength = 0;
                indentedCode = false;
            }

            int indent = Indent(body);
            if (fenceLength > 0 && indent >= fenceIndent)
            {
                if (indent - fenceIndent < 4 && FenceRun(content,fence) == content.Length && content.Length >= fenceLength)
                    fenceLength = 0;
                return true;
            }
            fenceLength = 0;

            int relative = ListItemIndent(ref content,indent);
            indentedCode = relative >= 4 && (startsBlock || indentedCode);
            startsBlock = false;
            if (indentedCode) return true;
            if (relative is < 0 or >= 4 || !TryFence(content,out var marker,out var count)) return false;
            fence = marker;
            fenceLength = count;
            fenceIndent = listContent.TryPeek(out var enclosing) ? enclosing : 0;
            return true;
        }

        private int ListItemIndent(ref ReadOnlySpan<char> content,int indent)
        {
            var marker = ListMarker.Match(content.ToString());
            // A lazy continuation can omit indentation until a blank line.
            if (startsBlock || marker.Success)
                while (listContent.TryPeek(out var inner) && indent < inner) listContent.Pop();
            int relative = indent - (listContent.TryPeek(out var enclosing) ? enclosing : 0);
            if (!marker.Success || relative is < 0 or >= 4) return relative;
            var whitespace = marker.Groups[1];
            int afterMarker = indent + whitespace.Index;
            int padding = Indent(whitespace.ValueSpan,afterMarker);
            listContent.Push(afterMarker + (padding is > 0 and <= 4 ? padding : 1));
            if (padding > 4) return relative;
            content = content[marker.Length..];
            return 0;
        }

        private static (int Depth,int Length) QuotePrefix(ReadOnlySpan<char> original)
        {
            int depth = 0;
            var body = original;
            while (Indent(body) < 4 && body.TrimStart(" \t").StartsWith(">"))
            {
                depth++;
                body = body.TrimStart(" \t")[1..];
                if (!body.IsEmpty && body[0] is ' ' or '\t') body = body[1..];
            }
            return (depth,original.Length - body.Length);
        }
    }

    private static bool TryFence(ReadOnlySpan<char> text,out char marker,out int count)
    {
        marker = text.Length == 0 ? '\0' : text[0];
        count = 0;
        if (marker is not ('\x60' or '~')) return false;
        count = FenceRun(text,marker);
        return count >= 3 && (marker != '`' || !text[count..].Contains('`'));
    }

    private static int FenceRun(ReadOnlySpan<char> text,char marker)
    {
        int count = 0;
        while (count < text.Length && text[count] == marker) count++;
        return count;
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
