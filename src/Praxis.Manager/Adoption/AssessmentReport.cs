using System.IO;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Desktop;

// Names the evidence for an assessment claim so the maintainer can inspect it.
internal sealed record AssessmentSource(string Path,string Side,string Evidence);

// Carries an advisory finding and the recommendation that the user sees.
internal sealed record AssessmentFinding(string Requirement,string Status,AssessmentSource[] Sources,
    string Effect,string Recommendation);

// Validates the bounded exchange without using model output to authorise writes.
internal sealed record AssessmentReport(int SchemaVersion,Guid AssessmentId,string Coverage,AssessmentFinding[] Findings)
{
    internal static AssessmentReport Open(string path,Guid id,AdoptionEvidence evidence)
    {
        var full = Path.GetFullPath(path);
        var folder = Root(Path.GetDirectoryName(full)!);
        var bytes = AdoptionEvidence.ReadBounded(Resolve(folder,Path.GetFileName(full)),512 * 1024);
        var report = Decode<AssessmentReport>(bytes ?? throw new IOException("The assessment report is missing."));
        Require(report.SchemaVersion == 1,"This report format is unsupported.");
        Require(report.AssessmentId == id,"This report belongs to a different assessment.");
        Require(!string.IsNullOrWhiteSpace(report.Coverage) && report.Findings.Length <= 200,
            "The report needs a coverage summary and at most 200 findings.");
        var documents = evidence.Documents.ToDictionary(document => document.Path,StringComparer.OrdinalIgnoreCase);
        foreach (var finding in report.Findings)
        {
            Require(finding != null && Complete(finding),"A finding is missing its evidence or recommendation.");
            foreach (var source in finding!.Sources)
            {
                Require(source != null && !string.IsNullOrWhiteSpace(source.Evidence) &&
                    documents.TryGetValue(source.Path,out var document) &&
                    (source.Side == "before" && document.Before != null || source.Side == "after" && document.After != null),
                    "A report citation does not match the assessment inventory.");
            }
        }
        return report;
    }

    private static bool Complete(AssessmentFinding finding) =>
        finding.Status is "covered" or "weakened" or "missing" or "duplicated" or "conflicting" or "uncertain" &&
        !string.IsNullOrWhiteSpace(finding.Requirement) && !string.IsNullOrWhiteSpace(finding.Effect) &&
        !string.IsNullOrWhiteSpace(finding.Recommendation) && finding.Sources.Length is > 0 and <= 16;
}
