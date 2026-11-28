using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.Application.CaseAnalysis;

/// <summary>Used when no LLM is configured: returns the deterministic analysis unchanged.</summary>
public sealed class EvidenceOnlyReasoner : IClinicalReasoner
{
    public Task<CaseAnalysisResult> ReviewAsync(CaseContext context, CaseAnalysisResult draft, CancellationToken cancellationToken) =>
        Task.FromResult(draft);
}
