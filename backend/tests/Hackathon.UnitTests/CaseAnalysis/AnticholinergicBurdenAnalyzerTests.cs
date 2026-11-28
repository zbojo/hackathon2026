using Hackathon.Application.CaseAnalysis.Analyzers;
using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.UnitTests.CaseAnalysis;

public class AnticholinergicBurdenAnalyzerTests
{
    private readonly AnticholinergicBurdenAnalyzer _analyzer = new();

    [Fact]
    public void BurdenOfThreeOrMore_IsReportedWithEveryContributor()
    {
        var knowledge = new TestKnowledge()
            .Drug("oxybutynin", anticholinergicBurden: 3).Drug("furosemide", anticholinergicBurden: 1)
            .Toxidrome("anticholinergic", 3, "Confusional state", "Tachycardia", "Constipation")
            .Build();
        var context = new TestCase()
            .Takes("oxybutynin", startDay: 0).Takes("furosemide", startDay: 0)
            .Symptom("Confusional state", day: 10)
            .With(knowledge);

        var hypothesis = Assert.Single(_analyzer.Analyze(context));

        Assert.Equal(HypothesisKind.Burden, hypothesis.Kind);
        Assert.Equal(["oxybutynin", "furosemide"], hypothesis.SuspectedDrugIds);
        Assert.Contains("(4)", hypothesis.Title);
    }

    [Fact]
    public void BurdenBelowThree_IsNotReported()
    {
        var knowledge = new TestKnowledge().Drug("furosemide", anticholinergicBurden: 1).Drug("warfarin", anticholinergicBurden: 1).Build();
        var context = new TestCase().Takes("furosemide", 0).Takes("warfarin", 0).Symptom("Confusional state", 10).With(knowledge);

        Assert.Empty(_analyzer.Analyze(context));
    }
}
