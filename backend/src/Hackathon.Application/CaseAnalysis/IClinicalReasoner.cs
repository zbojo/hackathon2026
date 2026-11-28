using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.Application.CaseAnalysis;

/// <summary>
/// The LLM layer: "Junior" names the obvious diagnosis, "House" argues over the deterministic evidence and writes the verdict.
/// It may reword and explain, but must not add facts the analyzers did not return.
/// </summary>
public interface IClinicalReasoner
{
    Task<CaseAnalysisResult> ReviewAsync(CaseContext context, CaseAnalysisResult draft, CancellationToken cancellationToken);
}
