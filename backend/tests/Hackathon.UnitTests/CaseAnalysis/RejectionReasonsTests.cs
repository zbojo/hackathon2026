using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.UnitTests.CaseAnalysis;

public class RejectionReasonsTests
{
    private static Hypothesis Interaction(params string[] findings) => new()
    {
        Title = "Interaction: simvastatin + clarithromycin",
        Kind = HypothesisKind.Interaction,
        Score = 1,
        SuspectedDrugIds = ["simvastatin", "clarithromycin"],
        ExplainedFindings = findings,
        Evidence = [],
    };

    private static Hypothesis AdverseEffect(string drugId, params string[] findings) => new()
    {
        Title = $"Adverse effect of {drugId}",
        Kind = HypothesisKind.AdverseEffect,
        Score = 0.5,
        SuspectedDrugIds = [drugId],
        ExplainedFindings = findings,
        Evidence = [],
    };

    private static CaseContext Case() => new TestCase()
        .Takes("metformin", startDay: -900)
        .Takes("simvastatin", startDay: -1400)
        .Takes("clarithromycin", startDay: 0, endDay: 7)
        .Symptom("Myalgia", 4)
        .Symptom("Chromaturia", 5)
        .With(new TestKnowledge().Build());

    [Fact]
    public void DiseaseReason_NamesTheFindingsAndTheDaysSinceTheTriggeringDrug()
    {
        var reason = RejectionReasons.ForDisease(Case(), Interaction("Myalgia", "Chromaturia"));

        Assert.Equal("2 of 2 findings (myalgia, chromaturia) are explained by the simvastatin + clarithromycin interaction. "
                     + "They began 4 days after clarithromycin was started.", reason);
    }

    [Fact]
    public void LongStableDrug_IsRejectedBecauseOfHowLongItWasTaken()
    {
        var reason = RejectionReasons.ForDrugHypothesis(Case(), AdverseEffect("metformin", "Myalgia"), Interaction("Myalgia", "Chromaturia"));

        Assert.StartsWith("Metformin taken since", reason);
        Assert.Contains("rarely causes new symptoms", reason);
    }

    [Fact]
    public void DrugThatIsPartOfTheWinner_IsDescribedAsPartOfIt()
    {
        var reason = RejectionReasons.ForDrugHypothesis(Case(), AdverseEffect("clarithromycin", "Myalgia"), Interaction("Myalgia", "Chromaturia"));

        Assert.Equal("Clarithromycin is part of the simvastatin + clarithromycin interaction; on its own it explains 1 of 2 findings.", reason);
    }
}
