using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.UnitTests.CaseAnalysis;

public class HypothesisRankerTests
{
    private static Hypothesis DrugHypothesis(string title, double score, params string[] findings) => new()
    {
        Title = title,
        Kind = HypothesisKind.AdverseEffect,
        Score = score,
        ExplainedFindings = findings,
        Evidence = [],
    };

    [Fact]
    public void StrongestHypothesis_IsConfirmedAndTheWorkingDiagnosisRejected()
    {
        var context = new TestCase().Symptom("Tachycardia", 2).Diagnosis("Viral infection", 3).With(new TestKnowledge().Build());

        var result = HypothesisRanker.Rank(context, [DrugHypothesis("weak", 0.5, "Tachycardia"), DrugHypothesis("strong", 0.8, "Tachycardia")]);

        Assert.Equal("Viral infection", result.ObviousHypothesis.Title);
        Assert.Equal(HypothesisStatus.Rejected, result.ObviousHypothesis.Status);
        Assert.Equal(HypothesisStatus.Confirmed, result.Hypotheses.Single(h => h.Title == "strong").Status);
        Assert.Equal(HypothesisStatus.Rejected, result.Hypotheses.Single(h => h.Title == "weak").Status);
    }

    [Fact]
    public void NothingAboveThreshold_LeavesEverythingOpen()
    {
        var context = new TestCase().Symptom("Tachycardia", 2).Diagnosis("Viral infection", 3).With(new TestKnowledge().Build());

        var result = HypothesisRanker.Rank(context, [DrugHypothesis("weak", 0.2, "Tachycardia")]);

        Assert.All(result.Hypotheses, h => Assert.Equal(HypothesisStatus.Open, h.Status));
    }
}
