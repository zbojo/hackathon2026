using System.Text.Json;
using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Infrastructure.Reasoning;
using Hackathon.UnitTests.CaseAnalysis;
using Microsoft.Extensions.Logging.Abstractions;

namespace Hackathon.UnitTests.Reasoning;

public class LlmClinicalReasonerTests
{
    private const string JuniorJson = """{ "diagnosis": "Viral infection", "confidence": 0.7, "reasoning": "Fever." }""";

    private sealed class ScriptedLlm(params string[] answers) : ILlmJsonClient
    {
        private readonly Queue<string> _answers = new(answers);

        public string ProviderName => "test";

        public Task<string> AskAsync(string systemPrompt, string userJson, Dictionary<string, JsonElement> schema, ReasoningDepth depth, CancellationToken cancellationToken) =>
            _answers.Count > 0 ? Task.FromResult(_answers.Dequeue()) : throw new LlmUnavailableException("no more answers");
    }

    private static (CaseContext Context, CaseAnalysisResult Draft) ConfirmedDrugCase()
    {
        var context = new TestCase().Symptom("Tachycardia", 2).Diagnosis("Viral infection", 3).With(new TestKnowledge().Build());
        Hypothesis drug = new() { Title = "Adverse effect of X", Kind = HypothesisKind.AdverseEffect, Score = 0.9, ExplainedFindings = ["Tachycardia"], Evidence = [] };
        return (context, HypothesisRanker.Rank(context, [drug]));
    }

    private static LlmClinicalReasoner Reasoner(ILlmJsonClient llm) => new(llm, NullLogger<LlmClinicalReasoner>.Instance);

    [Fact]
    public async Task JuniorAndHouse_FillConfidenceRejectionReasonAndVerdict()
    {
        var (context, draft) = ConfirmedDrugCase();
        var house = """{ "verdict": "It's the drug.", "diseaseRejections": [ { "title": "Viral infection", "reason": "No fever source." } ] }""";

        var result = await Reasoner(new ScriptedLlm(JuniorJson, house)).ReviewAsync(context, draft, CancellationToken.None);

        Assert.Equal(0.7, result.ObviousHypothesis.Confidence);
        Assert.Equal("It's the drug.", result.Verdict);
        Assert.Equal("No fever source.", result.Hypotheses.Single(h => h.Title == "Viral infection").RejectionReason);
    }

    [Fact]
    public async Task DuplicateRejectionTitles_DoNotBreakTheAnalysis()
    {
        var (context, draft) = ConfirmedDrugCase();
        var house = """{ "verdict": "v", "diseaseRejections": [ { "title": "Viral infection", "reason": "a" }, { "title": "viral infection", "reason": "b" } ] }""";

        var result = await Reasoner(new ScriptedLlm(JuniorJson, house)).ReviewAsync(context, draft, CancellationToken.None);

        Assert.Equal("a", result.Hypotheses.Single(h => h.Title == "Viral infection").RejectionReason);
    }

    [Theory]
    [InlineData("not json at all")]
    [InlineData(null)]
    public async Task UnusableAnswer_FallsBackToTheEvidenceOnlyAnalysis(string? juniorAnswer)
    {
        var (context, draft) = ConfirmedDrugCase();
        var llm = juniorAnswer is null ? new ScriptedLlm() : new ScriptedLlm(juniorAnswer);

        var result = await Reasoner(llm).ReviewAsync(context, draft, CancellationToken.None);

        Assert.Same(draft, result);
    }
}
