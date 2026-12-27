using Praxis.Trials;
using Praxis.Engine;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace Praxis.Tests;

// Checks evidence and scope decisions to prevent incomplete reviews from being accepted.
public sealed class ReviewTests
{
    [Fact]
    public void PilotScopeCasesRemainIndependentOfTestSelection()
    {
        using var pilot = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Cases.json")));
        var cases = pilot.RootElement.GetProperty("scopeCases");
        Assert.Equal(16,cases.GetArrayLength());
        foreach (var scenario in cases.EnumerateArray())
        {
            var decision = ReviewChecks.Select(scenario.GetProperty("purpose").GetString()!,scenario.GetProperty("conditions"));
            Assert.Equal(scenario.GetProperty("expected").Deserialize<ReviewChecks.Route>(JsonSerializerOptions.Web),decision);
        }
    }

    [Theory]
    [InlineData("missing-history")]
    [InlineData("run")]
    [InlineData("plan")]
    [InlineData("origin")]
    [InlineData("tests")]
    [InlineData("blocker")]
    [InlineData("stale")]
    [InlineData("coverage")]
    [InlineData("rejected")]
    [InlineData("scope")]
    public void ExchangeRequiresIdentityVerificationHistoryAndCoverage(string change)
    {
        string proposal = new string('a',40)+"-"+new string('b',40);
        var context = new { schemaVersion=2,frameworkVersion=Bundle.BuiltIn.Version,policyVersion=1,
            planId="test",policyId="test",runId="run2",proposalId=proposal,evidenceId="test",purpose="Correction",
            reviewScope="Focused",reason="change",testScope="Full",testReason="all",fullRequirementOutstanding=false };
        var fixture = new
        {
            request=context,
            verification=new { context.proposalId,context.policyId,context.evidenceId,context.testScope,
                suites=new[] { new { id="unit",status="passed",evidence="fixture" } } },
            history=new { rejected=Array.Empty<string>(),open=new[] {"A"},coverage=new[] { new { runId="run1",context.planId,
                proposalId=proposal.Replace('b','c'),context.frameworkVersion,context.policyId,evidenceId="before",
                context.reviewScope,context.testScope,guarantee="restore",coverage="restore",limitations="offline",impact="affected" } } },
            result=new { context,verdict="pass",coverage=new[] { new { guarantee="restore",coverage="retested" } },
                limitations="fixture only",blockers=Array.Empty<object>(),
                dispositions=new[] { new { id="A",status="resolved",evidence="fixture" } },
                assessments=new[] { new { runId="run1",guarantee="restore",action="rechecked",evidence="tests" } } }
        };
        var sample = JsonSerializer.SerializeToNode(fixture)!;
        ReviewChecks.Validate(JsonSerializer.SerializeToUtf8Bytes(sample),proposal,"unit");
        Assert.Throws<InvalidDataException>(() => ReviewChecks.Validate(JsonSerializer.SerializeToUtf8Bytes(sample),proposal,"unit","extra"));
        var unresolved = sample.DeepClone();
        unresolved["result"]!["verdict"]="block";
        unresolved["result"]!["dispositions"]![0]!["status"]="unresolved";
        ReviewChecks.Validate(JsonSerializer.SerializeToUtf8Bytes(unresolved),proposal,"unit");
        var prior = sample["history"]!["coverage"]![0]!;
        switch (change)
        {
            case "missing-history": sample["history"]!["rejected"]!.AsArray().Add(proposal.Replace('b','d')); break;
            case "plan": prior["planId"]="different"; break;
            case "run":
                prior["runId"]="run2";
                sample["result"]!["assessments"]![0]!["runId"]="run2";
                break;
            case "origin":
                var another = prior.DeepClone();
                another["guarantee"]="install";
                another["policyId"]="different";
                sample["history"]!["coverage"]!.AsArray().Add(another);
                var otherAssessment = sample["result"]!["assessments"]![0]!.DeepClone();
                otherAssessment["guarantee"]="install";
                sample["result"]!["assessments"]!.AsArray().Add(otherAssessment);
                sample["result"]!["coverage"]!.AsArray().Add(new JsonObject { ["guarantee"]="install",["coverage"]="observed" });
                break;
            case "tests": sample["verification"]!["suites"]![0]!["status"]="skipped"; break;
            case "blocker": sample["result"]!["dispositions"]=new JsonArray(); break;
            case "stale": sample["result"]!["context"]!["policyId"]="different"; break;
            case "coverage": sample["result"]!["assessments"]![0]!["action"]="retained"; break;
            case "rejected": sample["history"]!["rejected"]!.AsArray().Add(proposal); break;
            case "scope":
                sample["request"]!["fullRequirementOutstanding"]=true;
                sample["result"]!["context"]!["fullRequirementOutstanding"]=true;
                break;
        }
        Assert.Throws<InvalidDataException>(() => ReviewChecks.Validate(JsonSerializer.SerializeToUtf8Bytes(sample),proposal,"unit"));
    }

    // Recorded Submission pilot. A refusal before a write is distinguishable
    // from an uncertain outcome after a possibly successful write.
    [Theory]
    [InlineData(true,true,true,false,"Continue",0)]
    [InlineData(false,true,false,false,"Retry",0)]
    [InlineData(false,false,true,false,"Retry",0)]
    [InlineData(false,false,false,true,"Reconcile",1)]
    [InlineData(false,false,false,false,"Continue",1)]
    public void ReceiptAndCapacityDriveTheNextClientAction(bool receipt,bool closed,bool busy,bool lostAck,string expected,int attempts)
    {
        int writes = 0;
        string Submit(bool original)
        {
            if (receipt) return "Committed";
            if (closed) return "NotWritten";
            if (busy) return original ? "Unknown" : "NotWritten";
            writes++;
            return lostAck ? "Unknown" : "Submitted";
        }
        static string Client(string outcome) => outcome switch
        {
            "Committed" or "Submitted" => "Continue",
            "NotWritten" => "Retry",
            "Unknown" => "Reconcile",
            _ => throw new InvalidDataException()
        };
        if (busy && !receipt && !closed) Assert.NotEqual(expected,Client(Submit(true)));
        Assert.Equal(expected,Client(Submit(false)));
        Assert.Equal(attempts,writes);
    }
}
