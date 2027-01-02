using System.Text;
using System.Text.RegularExpressions;

namespace Praxis.Engine;

// Checks the kit's reading routes independently of technology names and user selections.
internal static class TopicIndex
{
    private const string Root = KitInventory.TopicRoot;
    private const string Index = Root + "index.md";
    private const string Start = Root + "start.md";
    private const string Link = @"\[[^\[\]]+\]\(([^()\s#]+)\)";
    private static readonly Regex Declaration = new(
        @"^- Read " + Link + @" — [^|\s][^|]*(?: \| " + Link + @")*$",RegexOptions.NonBacktracking);
    private static readonly Regex Links = new(Link,RegexOptions.NonBacktracking);

    // Every topic has one route from the index. Ordinary Markdown links are navigation only.
    internal static void Validate(IReadOnlyDictionary<string,byte[]> files)
    {
        if (!files.TryGetValue(Start,out var startup) || !files.ContainsKey(Index) ||
            !Links.Matches(MarkdownAnchors.LinkProse(Encoding.UTF8.GetString(startup)))
                .Any(link => MarkdownAnchors.ResolveLink(Start,link.Groups[1].Value).Item1 == Index))
            throw new InvalidDataException("Link start.md to the framework index.md.");
        var topics = files.Keys.Where(path => path.StartsWith(Root,StringComparison.Ordinal) &&
            path.EndsWith(".md",StringComparison.Ordinal) && path != Start).ToHashSet(StringComparer.Ordinal);
        var pending = new Queue<string>();
        var graph = new Dictionary<string,string[]>(StringComparer.Ordinal) { [Index] = [] };
        pending.Enqueue(Index);
        while (pending.TryDequeue(out var page))
        {
            foreach (var line in MarkdownAnchors.LinkProse(Encoding.UTF8.GetString(files[page])).Split('\n'))
            {
                if (!line.StartsWith("- Read [",StringComparison.Ordinal)) continue;
                if (!Declaration.IsMatch(line)) throw new InvalidDataException($"Malformed topic route in {page}. Check the trigger and prerequisites.");
                var links = line.Split(" | ").Select(part => Target(page,part,topics)).ToArray();
                if (!graph.TryAdd(links[0],links[1..])) throw new InvalidDataException($"Duplicate topic route to {links[0]}.");
                pending.Enqueue(links[0]);
            }
        }
        foreach (var path in topics)
            if (!graph.ContainsKey(path)) throw new InvalidDataException($"Declare a reading route to {path} from index.md or a reachable guide.");
        CheckPrerequisites(graph);
    }

    private static string Target(string page,string part,HashSet<string> topics)
    {
        var link = Links.Match(part).Groups[1].Value;
        var (target,_) = MarkdownAnchors.ResolveLink(page,link);
        if (target == null || !topics.Contains(target))
            throw new InvalidDataException($"Missing topic or prerequisite {link} in {page}.");
        return target;
    }

    // Peel completed prerequisites iteratively so a long valid chain needs no recursion.
    private static void CheckPrerequisites(Dictionary<string,string[]> graph)
    {
        var remaining = graph.ToDictionary(item => item.Key,item => item.Value.Length,StringComparer.Ordinal);
        var waiting = graph.SelectMany(item => item.Value.Select(required => (required,item.Key)))
            .ToLookup(item => item.required,item => item.Key,StringComparer.Ordinal);
        var ready = new Queue<string>(remaining.Keys.Where(key => remaining[key] == 0));
        while (ready.TryDequeue(out var current))
            foreach (var child in waiting[current])
                if (--remaining[child] == 0) ready.Enqueue(child);
        var cycle = remaining.FirstOrDefault(item => item.Value > 0).Key;
        if (cycle != null) throw new InvalidDataException($"Resolve the prerequisite cycle affecting {cycle}.");
    }
}
