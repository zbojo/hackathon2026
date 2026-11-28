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
        Assert.Equal(HypothesisStatus.Rejected, result.Hypotheses.Single(h => h.Title == "Viral infection").Status);
        Assert.Equal(HypothesisStatus.Confirmed, result.Hypotheses.Single(h => h.Title == "strong").Status);
        Assert.Equal(HypothesisStatus.Rejected, result.Hypotheses.Single(h => h.Title == "weak").Status);
    }

    [Fact]
    public void DiagnosisMadeBeforeTheFindings_IsBackgroundNotALead()
    {
        var context = new TestCase()
            .Diagnosis("Hypertension", 0)
            .Symptom("Tachycardia", 20)
            .Diagnosis("Heart failure", 21)
            .With(new TestKnowledge().Build());

        var result = HypothesisRanker.Rank(context, [DrugHypothesis("strong", 0.8, "Tachycardia")]);

        Assert.Equal("Heart failure", result.ObviousHypothesis.Title);
        Assert.DoesNotContain(result.Hypotheses, h => h.Title == "Hypertension");
    }

    [Fact]
    public void ContributingFactor_StaysOpenAndKeepsItsQuestion()
    {
        var context = new TestCase().Symptom("Hypokalaemia", 2).With(new TestKnowledge().Build());
        var contributor = DrugHypothesis("liquorice", 0.3, "Hypokalaemia") with { IsContributingFactor = true, QuestionsForPatient = ["Liquorice?"] };

        var result = HypothesisRanker.Rank(context, [DrugHypothesis("furosemide", 0.8, "Hypokalaemia"), contributor]);

        Assert.Equal(HypothesisStatus.Open, result.Hypotheses.Single(h => h.Title == "liquorice").Status);
        Assert.Contains("Liquorice?", result.QuestionsForPatient);
    }

    [Fact]
    public void NothingAboveThreshold_LeavesEverythingOpen()
    {
        var context = new TestCase().Symptom("Tachycardia", 2).Diagnosis("Viral infection", 3).With(new TestKnowledge().Build());

        var result = HypothesisRanker.Rank(context, [DrugHypothesis("weak", 0.2, "Tachycardia")]);

        Assert.All(result.Hypotheses, h => Assert.Equal(HypothesisStatus.Open, h.Status));
    }
}
