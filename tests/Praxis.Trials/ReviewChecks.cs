using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Praxis.Engine;

namespace Praxis.Trials;

// Development verification only. The client receives instructions and the
// schema. No reviewer or verifier executable is installed in its project.
public static class ReviewChecks
{
    // Keeps review and test scopes separate while preserving outstanding full-review obligations.
    public record Route(string ReviewScope,string TestScope,bool FullRequirementOutstanding);

    public static Route Select(string purpose,JsonElement conditions)
    {
        if (purpose is not ("Diagnostic" or "Implementation" or "Correction" or "Final"))
            throw new InvalidDataException("Unknown review purpose.");
        foreach (var item in conditions.EnumerateObject())
        {
            if (item.Name == "request" && item.Value.GetString() is "Focused" or "Full") continue;
            if (item.Name is not ("stageRequiresFull" or "finalRequiresFull" or "generalRequest" or "unboundedImpact"
                or "allTestsNeeded" or "uncertainTestSelection" or "previousFullRejected" or "touchesMultipleProjects"
                or "retainedEvidenceValidated") || item.Value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                throw new InvalidDataException("Unknown review input " + item.Name);
        }
        bool Flag(string key) => conditions.TryGetProperty(key,out var value) && value.GetBoolean();
        var requested = conditions.TryGetProperty("request",out var scope) ? scope.GetString() : null;
        bool required = Flag("stageRequiresFull") || Flag("unboundedImpact") || (purpose == "Final" && Flag("finalRequiresFull"));
        bool full = required || requested == "Full" || purpose == "Diagnostic" && Flag("generalRequest");
        return new(full && requested != "Focused" ? "Full" : "Focused",
            Flag("allTestsNeeded") || Flag("uncertainTestSelection") ? "Full" : "Focused",required && requested == "Focused");
    }

    private static void Check(bool valid,string reason)
    {
        if (!valid) throw new InvalidDataException(reason);
    }

    // Only the keywords used in the reviewed exchange schema are supported.
    private static void Shape(JsonElement schema,JsonElement rule,JsonElement value)
    {
        if (rule.TryGetProperty("$ref",out var reference))
            rule = schema.GetProperty("$defs").GetProperty(reference.GetString()!.Split('/')[^1]);
        if (rule.TryGetProperty("const",out var constant)) Check(JsonElement.DeepEquals(constant,value),"Unexpected constant.");
        if (rule.TryGetProperty("enum",out var choices))
            Check(choices.EnumerateArray().Any(v => JsonElement.DeepEquals(v,value)),"Unknown value.");
        if (!rule.TryGetProperty("type",out var type)) return;
        switch (type.GetString())
        {
            case "object":
                var properties = rule.GetProperty("properties");
                foreach (var item in rule.GetProperty("required").EnumerateArray())
                    Check(value.TryGetProperty(item.GetString()!,out _),"Missing " + item);
                foreach (var item in value.EnumerateObject())
                {
                    Check(properties.TryGetProperty(item.Name,out var child),"Unexpected " + item.Name);
                    Shape(schema,child,item.Value);
                }
                break;
            case "array":
                Check(value.GetArrayLength() >= rule.GetProperty("minItems").GetInt32(),"Missing review evidence.");
                var seen = new List<JsonElement>();
                foreach (var item in value.EnumerateArray())
                {
                    Check(!seen.Any(v => JsonElement.DeepEquals(v,item)),"Repeated evidence.");
                    seen.Add(item);
                    Shape(schema,rule.GetProperty("items"),item);
                }
                break;
            case "string":
                Check(value.ValueKind == JsonValueKind.String && Regex.IsMatch(value.GetString()!,
                    rule.GetProperty("pattern").GetString()!,RegexOptions.NonBacktracking),"Invalid text or identity.");
                break;
            case "boolean": _ = value.GetBoolean(); break;
            default: throw new InvalidDataException("Unsupported review contract.");
        }
    }

    public static void Validate(byte[] bytes,string proposal,params string[] requiredSuites)
    {
        var doc = Storage.Decode<JsonElement>(bytes);
        var schema = Storage.Decode<JsonElement>(Bundle.Resource("guidance/review.schema.json"));
        Shape(schema,schema,doc);
        var request = doc.GetProperty("request");
        var tests = doc.GetProperty("verification");
        var history = doc.GetProperty("history");
        var result = doc.GetProperty("result");
        Check(JsonElement.DeepEquals(request,result.GetProperty("context")) && request.GetProperty("proposalId").GetString() == proposal
            && request.GetProperty("frameworkVersion").GetString() == Bundle.BuiltIn.Version,"Wrong proposal or context.");
        foreach (var key in new[] {"proposalId","policyId","evidenceId","testScope"})
            Check(JsonElement.DeepEquals(request.GetProperty(key),tests.GetProperty(key)),"Stale verification " + key);
        Check(!history.GetProperty("rejected").EnumerateArray().Any(v => v.GetString() == proposal),"Rejected proposal reused.");
        var suites = ById(tests,"suites");
        Check(requiredSuites.Length != 0 && requiredSuites.Length == suites.Count &&
            suites.Keys.ToHashSet().SetEquals(requiredSuites) &&
            suites.Values.All(s => s.GetProperty("status").GetString() == "passed"),"Incomplete verification.");
        var open = history.GetProperty("open").EnumerateArray().Select(e => e.GetString()!).ToHashSet();
        var dispositions = ById(result,"dispositions");
        Check(open.SetEquals(dispositions.Keys),"Incomplete blocker history.");
        var blockers = ById(result,"blockers");
        bool passed = result.GetProperty("verdict").GetString() == "pass";
        Check(!open.Overlaps(blockers.Keys),"A new blocker repeats a prior ID.");
        var unresolved = dispositions.Values.Any(d =>
            d.GetProperty("status").GetString() is "unresolved" or "partially resolved");
        Check(passed == (blockers.Count == 0 && !unresolved),"Inconsistent verdict.");
        if (passed) Check(!request.GetProperty("fullRequirementOutstanding").GetBoolean(),"Pending Full review.");
        foreach (var (id,item) in dispositions)
        {
            var status = item.GetProperty("status").GetString();
            if (status == "superseded")
                Check(item.TryGetProperty("replacement",out var replacement) && replacement.GetString() != id &&
                    blockers.ContainsKey(replacement.GetString()!),"Missing replacement.");
            else Check(!item.TryGetProperty("replacement",out _),"Unexpected replacement.");
        }
        Coverage(history,result,request);
    }

    private static Dictionary<string,JsonElement> ById(JsonElement parent,string key) =>
        parent.GetProperty(key).EnumerateArray().ToDictionary(item => item.GetProperty("id").GetString()!);

    private static void CheckOrigins(JsonElement history,JsonElement request)
    {
        var outstanding = history.GetProperty("rejected").EnumerateArray().Select(p => p.GetString()!).ToHashSet();
        var origins = new Dictionary<string,JsonElement>(StringComparer.Ordinal);
        string[] fields = ["proposalId","policyId","frameworkVersion","evidenceId","reviewScope","testScope"];
        foreach (var prior in history.GetProperty("coverage").EnumerateArray())
        {
            var run = prior.GetProperty("runId").GetString()!;
            Check(run != request.GetProperty("runId").GetString(),"Reused review run.");
            Check(JsonElement.DeepEquals(request.GetProperty("planId"),prior.GetProperty("planId")),"Wrong plan.");
            if (!origins.TryAdd(run,prior))
                Check(fields.All(k => JsonElement.DeepEquals(prior.GetProperty(k),origins[run].GetProperty(k))),
                    "Conflicting metadata for the same prior review.");
            outstanding.Remove(prior.GetProperty("proposalId").GetString()!);
        }
        Check(outstanding.Count == 0,"Missing prior coverage for a rejected proposal.");
    }

    private static void Coverage(JsonElement history,JsonElement result,JsonElement request)
    {
        CheckOrigins(history,request);
        static string Key(JsonElement item) => item.GetProperty("runId")+"/"+item.GetProperty("guarantee");
        var assessments = result.GetProperty("assessments").EnumerateArray().ToDictionary(Key);
        var covered = result.GetProperty("coverage").EnumerateArray().ToDictionary(v => v.GetProperty("guarantee").GetString()!);
        foreach (var prior in history.GetProperty("coverage").EnumerateArray())
        {
            Check(assessments.Remove(Key(prior),out var decision),"Missing assessment.");
            if (decision.GetProperty("action").GetString() == "retained")
                Check(request.GetProperty("reviewScope").GetString() == "Focused" && prior.GetProperty("impact").GetString() == "unchanged"
                    && new[] {"frameworkVersion","planId","policyId"}.All(k => JsonElement.DeepEquals(prior.GetProperty(k),request.GetProperty(k))),
                    "Cannot retain affected or unrelated evidence.");
            else Check(covered.ContainsKey(prior.GetProperty("guarantee").GetString()!),"Missing recheck.");
        }
        Check(assessments.Count == 0,"Unknown prior evidence.");
    }
}
