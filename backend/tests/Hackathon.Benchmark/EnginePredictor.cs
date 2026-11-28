using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.Benchmark;

/// <summary>Read Between The Pills without the LLM layer: the deterministic analyzers and ranker.</summary>
internal sealed class EnginePredictor(CaseAnalysisService analysis) : ICulpritPredictor
{
    public string Name => "Read Between The Pills (evidence engine)";

    public Task<IReadOnlyList<IReadOnlySet<string>>> PredictAsync(CaseContext context, CancellationToken cancellationToken)
    {
        var result = analysis.AnalyzeDeterministically(context);
        IReadOnlyList<IReadOnlySet<string>> ranked = result.Hypotheses
            .Where(h => h.Kind != HypothesisKind.Disease)
            .OrderByDescending(h => h.Status == HypothesisStatus.Confirmed)
            .ThenByDescending(h => h.Score)
            .Select(h => (IReadOnlySet<string>)h.SuspectedDrugIds.ToHashSet())
            .ToList();
        return Task.FromResult(ranked);
    }
}
