using Hackathon.Application.CaseAnalysis;

namespace Hackathon.Benchmark;

/// <summary>Naive baseline a busy clinician might use: blame the most recently started reported drugs.</summary>
internal sealed class NewestDrugPredictor : ICulpritPredictor
{
    public string Name => "Baseline: blame the newest drug";

    public Task<IReadOnlyList<IReadOnlySet<string>>> PredictAsync(CaseContext context, CancellationToken cancellationToken)
    {
        IReadOnlyList<IReadOnlySet<string>> ranked = context.Medications
            .OrderByDescending(m => m.Start)
            .Select(m => (IReadOnlySet<string>)new HashSet<string> { m.DrugId })
            .ToList();
        return Task.FromResult(ranked);
    }
}
