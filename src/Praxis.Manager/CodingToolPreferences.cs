using System.IO;
using Praxis.Engine;

namespace Praxis.Desktop;

// Validates the default against enabled tools to keep new project selections usable.
internal sealed record CodingToolPreferences(string Default,string[] Enabled)
{
    public string[] ManualTools { get; init; } = [];

    internal static CodingToolPreferences Initial => new(CodingTools.Codex,[..CodingTools.Supported]);

    internal string? LocalDefault(IReadOnlyCollection<string> available) =>
        available.Contains(Default) ? Default : Enabled.FirstOrDefault(available.Contains);

    internal void Validate()
    {
        if (Enabled == null || !CodingTools.IsSupported(Default) || (Enabled.Length > 0 && !Enabled.Contains(Default)) ||
            Enabled.Any(id => !CodingTools.IsSupported(id)) ||
            Enabled.Distinct(StringComparer.Ordinal).Count() != Enabled.Length)
            throw new InvalidDataException("Choose a default from the enabled coding tools.");
        if (ManualTools == null || ManualTools.Any(id => !Enabled.Contains(id)) ||
            ManualTools.Distinct(StringComparer.Ordinal).Count() != ManualTools.Length)
            throw new InvalidDataException("Manually added coding tools must be enabled.");
    }
}
