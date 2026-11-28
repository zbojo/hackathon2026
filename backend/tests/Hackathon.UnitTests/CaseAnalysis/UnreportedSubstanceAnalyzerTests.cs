using Hackathon.Application.CaseAnalysis.Analyzers;
using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Domain.KnowledgeBase;

namespace Hackathon.UnitTests.CaseAnalysis;

public class UnreportedSubstanceAnalyzerTests
{
    private readonly UnreportedSubstanceAnalyzer _analyzer = new();

    private static TestKnowledge SerotoninKnowledge() => new TestKnowledge()
        .Drug("sertraline", 0, "N06AB06").Drug("st-john-s-wort")
        .Toxidrome("serotonin", 3, "Agitation", "Tremor", "Hyperreflexia", "Hyperhidrosis")
        .UnreportedSubstance("st-john-s-wort", "serotonin", requiresDrugClass: "N06A")
        .Interaction("sertraline", "st-john-s-wort", InteractionLevel.Major);

    [Fact]
    public void UnexplainedToxidrome_InfersTheUnreportedSubstanceAndAsksAboutIt()
    {
        var context = new TestCase()
            .Takes("sertraline", startDay: 0)
            .Symptom("Agitation", 40).Symptom("Tremor", 40).Symptom("Hyperreflexia", 41)
            .With(SerotoninKnowledge().Build());

        var hypothesis = Assert.Single(_analyzer.Analyze(context));

        Assert.Equal(HypothesisKind.UnreportedSubstance, hypothesis.Kind);
        Assert.Equal(["st-john-s-wort"], hypothesis.SuspectedDrugIds);
        Assert.Equal(["Do you take st-john-s-wort?"], hypothesis.QuestionsForPatient);
        Assert.Contains(hypothesis.Evidence, e => e.Source == EvidenceSource.DdInter);
    }

    [Fact]
    public void SubstanceNeedingAPartnerDrug_IsNotSuggestedWithoutIt()
    {
        var context = new TestCase()
            .Symptom("Agitation", 40).Symptom("Tremor", 40).Symptom("Hyperreflexia", 41)
            .With(SerotoninKnowledge().Build());

        Assert.Empty(_analyzer.Analyze(context));
    }

    [Fact]
    public void ToxidromeFullyExplainedByRecentDrugs_OnlySuggestsAContributorToAskAbout()
    {
        var knowledge = SerotoninKnowledge()
            .SideEffect("sertraline", "Agitation").SideEffect("sertraline", "Tremor").SideEffect("sertraline", "Hyperreflexia")
            .Build();
        var context = new TestCase()
            .Takes("sertraline", startDay: 0)
            .Symptom("Agitation", 40).Symptom("Tremor", 40).Symptom("Hyperreflexia", 41)
            .With(knowledge);

        var contributor = Assert.Single(_analyzer.Analyze(context));

        Assert.True(contributor.IsContributingFactor);
        Assert.StartsWith("Possible contributor", contributor.Title);
        Assert.Equal(["Do you take st-john-s-wort?"], contributor.QuestionsForPatient);
    }

    [Fact]
    public void LabelledButLongStableDrug_DoesNotExplainANewToxidrome()
    {
        var knowledge = SerotoninKnowledge()
            .SideEffect("sertraline", "Agitation").SideEffect("sertraline", "Tremor").SideEffect("sertraline", "Hyperreflexia")
            .Build();
        var context = new TestCase()
            .Takes("sertraline", startDay: -400)
            .Symptom("Agitation", 40).Symptom("Tremor", 40).Symptom("Hyperreflexia", 41)
            .With(knowledge);

        var hypothesis = Assert.Single(_analyzer.Analyze(context));

        Assert.Contains(hypothesis.Evidence, e => e.Step.Contains("something new is missing from the list"));
    }
}
