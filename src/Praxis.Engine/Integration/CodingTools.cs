using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Validates supported client selections so routing uses known integration contracts.
public static class CodingTools
{
    public const string Codex = "codex";
    public const string ClaudeCode = "claude-code";

    public static IReadOnlyList<string> Supported { get; } = Array.AsReadOnly(new[] { Codex, ClaudeCode });

    public static bool IsSupported(string? id) => id is Codex or ClaudeCode;

    public static string Name(string? id) => id switch
    {
        Codex => "Codex",
        ClaudeCode => "Claude Code",
        _ => "Unknown"
    };

    // Reject duplicates and unknown tools before ordering valid choices for reproducible receipts.
    public static string[] Normalize(IEnumerable<string> tools)
    {
        var choices = tools.ToArray();
        Require(choices.Length > 0 && choices.All(IsSupported) && choices.Distinct().Count() == choices.Length,
            "Choose one or more distinct supported coding tools.");
        return Supported.Where(choices.Contains).ToArray();
    }
}
