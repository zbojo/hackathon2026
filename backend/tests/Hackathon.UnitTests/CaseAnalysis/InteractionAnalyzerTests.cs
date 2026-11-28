using Hackathon.Application.CaseAnalysis.Analyzers;
using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Domain.KnowledgeBase;

namespace Hackathon.UnitTests.CaseAnalysis;

public class InteractionAnalyzerTests
{
    private readonly InteractionAnalyzer _analyzer = new();

    private static TestKnowledge StatinMacrolide(InteractionLevel level) => new TestKnowledge()
        .Drug("simvastatin").Drug("clarithromycin")
        .SideEffect("simvastatin", "Myalgia", 0.03)
        .Interaction("simvastatin", "clarithromycin", level);

    [Fact]
    public void MajorInteractionWithMatchingFinding_IsReported()
    {
        var context = new TestCase()
            .Takes("simvastatin", startDay: 0)
            .Takes("clarithromycin", startDay: 100, endDay: 110)
            .Symptom("Myalgia", day: 104)
            .With(StatinMacrolide(InteractionLevel.Major).Build());

        var hypothesis = Assert.Single(_analyzer.Analyze(context));

        Assert.Equal(HypothesisKind.Interaction, hypothesis.Kind);
        Assert.Contains(hypothesis.Evidence, e => e.Source == EvidenceSource.DdInter);
    }

    [Fact]
    public void MinorInteraction_IsIgnored()
    {
        var context = new TestCase()
            .Takes("simvastatin", startDay: 0)
            .Takes("clarithromycin", startDay: 100)
            .Symptom("Myalgia", day: 104)
            .With(StatinMacrolide(InteractionLevel.Minor).Build());

        Assert.Empty(_analyzer.Analyze(context));
    }

    [Fact]
    public void FindingAfterOneDrugWasStopped_IsNotBlamedOnTheInteraction()
    {
        var context = new TestCase()
            .Takes("simvastatin", startDay: 0)
            .Takes("clarithromycin", startDay: 100, endDay: 105)
            .Symptom("Myalgia", day: 120)
            .With(StatinMacrolide(InteractionLevel.Major).Build());

        Assert.Empty(_analyzer.Analyze(context));
    }
}
