using System.IO;
using Xunit;

namespace Praxis.Tests;

// Preserves the recorded Submission pilot cases for certainty after a write.
public sealed class ReviewTests
{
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
