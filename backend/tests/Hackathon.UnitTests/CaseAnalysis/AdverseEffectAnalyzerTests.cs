using Hackathon.Application.CaseAnalysis.Analyzers;
using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.UnitTests.CaseAnalysis;

public class AdverseEffectAnalyzerTests
{
    private readonly AdverseEffectAnalyzer _analyzer = new();

    [Fact]
    public void LabelledFindingAfterStart_BlamesTheDrug()
    {
        var knowledge = new TestKnowledge().Drug("amlodipine").SideEffect("amlodipine", "Oedema peripheral", 0.1).Build();
        var context = new TestCase().Takes("amlodipine", startDay: 0).Symptom("Oedema peripheral", day: 20).With(knowledge);

        var hypothesis = Assert.Single(_analyzer.Analyze(context));

        Assert.Equal(HypothesisKind.AdverseEffect, hypothesis.Kind);
        Assert.Equal(["amlodipine"], hypothesis.SuspectedDrugIds);
        Assert.Contains(hypothesis.Evidence, e => e.Source == EvidenceSource.Sider);
        Assert.Contains(hypothesis.Evidence, e => e.Source == EvidenceSource.Naranjo);
    }

    [Fact]
    public void FindingBeforeStart_IsNotBlamedOnTheDrug()
    {
        var knowledge = new TestKnowledge().Drug("amlodipine").SideEffect("amlodipine", "Oedema peripheral").Build();
        var context = new TestCase().Takes("amlodipine", startDay: 30).Symptom("Oedema peripheral", day: 20).With(knowledge);

        Assert.Empty(_analyzer.Analyze(context));
    }

    [Fact]
    public void UnreportedMedication_IsInvisibleToTheAnalysis()
    {
        var knowledge = new TestKnowledge().Drug("atropine").SideEffect("atropine", "Tachycardia").Build();
        var context = new TestCase().Takes("atropine", startDay: 0, reported: false).Symptom("Tachycardia", day: 2).With(knowledge);

        Assert.Empty(_analyzer.Analyze(context));
    }
}
