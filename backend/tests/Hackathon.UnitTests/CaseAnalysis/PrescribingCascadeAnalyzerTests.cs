using Hackathon.Application.CaseAnalysis.Analyzers;
using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.UnitTests.CaseAnalysis;

public class PrescribingCascadeAnalyzerTests
{
    private readonly PrescribingCascadeAnalyzer _analyzer = new();

    private static TestKnowledge AmlodipineFurosemideKnowledge() => new TestKnowledge()
        .Drug("amlodipine").Drug("furosemide")
        .SideEffect("amlodipine", "Oedema peripheral", 0.1)
        .Indication("furosemide", "Oedema")
        .SideEffect("furosemide", "Hypokalaemia", 0.05);

    [Fact]
    public void SideEffectTreatedWithNewDrug_IsACascade()
    {
        var context = new TestCase()
            .Takes("amlodipine", startDay: 0)
            .Symptom("Oedema peripheral", day: 20)
            .Takes("furosemide", startDay: 25)
            .Lab("Hypokalaemia", day: 60)
            .With(AmlodipineFurosemideKnowledge().Build());

        var hypothesis = Assert.Single(_analyzer.Analyze(context));

        Assert.Equal(HypothesisKind.Cascade, hypothesis.Kind);
        Assert.Equal(["amlodipine", "furosemide"], hypothesis.SuspectedDrugIds);
        Assert.Contains("Hypokalaemia", hypothesis.ExplainedFindings);
        Assert.Contains("amlodipine → Oedema peripheral → furosemide → Hypokalaemia", hypothesis.Title);
        Assert.Equal(
            [
                new CascadeNode(CascadeNodeType.Drug, "amlodipine"),
                new CascadeNode(CascadeNodeType.AdverseEffect, "Oedema peripheral"),
                new CascadeNode(CascadeNodeType.Drug, "furosemide"),
                new CascadeNode(CascadeNodeType.AdverseEffect, "Hypokalaemia"),
            ],
            hypothesis.Cascade);
    }

    [Fact]
    public void TreatmentStartedBeforeTheSideEffect_IsNotACascade()
    {
        var context = new TestCase()
            .Takes("furosemide", startDay: 0)
            .Takes("amlodipine", startDay: 5)
            .Symptom("Oedema peripheral", day: 20)
            .With(AmlodipineFurosemideKnowledge().Build());

        Assert.Empty(_analyzer.Analyze(context));
    }
}
