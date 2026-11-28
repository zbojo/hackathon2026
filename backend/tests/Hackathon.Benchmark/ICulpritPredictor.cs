using Hackathon.Application.CaseAnalysis;

namespace Hackathon.Benchmark;

/// <summary>A way of naming the culprit drugs for a case, best guess first.</summary>
internal interface ICulpritPredictor
{
    string Name { get; }

    Task<IReadOnlyList<IReadOnlySet<string>>> PredictAsync(CaseContext context, CancellationToken cancellationToken);
}
