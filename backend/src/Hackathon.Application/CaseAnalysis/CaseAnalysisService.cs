using Hackathon.Application.Cases;
using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.Cases;

namespace Hackathon.Application.CaseAnalysis;

public sealed class CaseAnalysisService(
    ICaseRepository cases,
    IKnowledgeBaseReader knowledgeBase,
    IEnumerable<IHypothesisAnalyzer> analyzers,
    IClinicalReasoner reasoner)
{
    public async Task<CaseAnalysisResult?> AnalyzeAsync(string caseId, CancellationToken cancellationToken)
    {
        var patientCase = await cases.FindAsync(caseId, cancellationToken);
        return patientCase is null ? null : await AnalyzeAsync(patientCase, cancellationToken);
    }

    public async Task<CaseAnalysisResult> AnalyzeAsync(PatientCase patientCase, CancellationToken cancellationToken)
    {
        var context = await BuildContextAsync(patientCase, cancellationToken);
        var draft = AnalyzeDeterministically(context);
        return await reasoner.ReviewAsync(context, draft, cancellationToken);
    }

    /// <summary>The analysis without the LLM layer; used by the benchmark to measure the engine on its own.</summary>
    public CaseAnalysisResult AnalyzeDeterministically(CaseContext context) =>
        HypothesisRanker.Rank(context, analyzers.SelectMany(a => a.Analyze(context)));

    public async Task<CaseContext> BuildContextAsync(PatientCase patientCase, CancellationToken cancellationToken)
    {
        var reportedDrugIds = patientCase.ReportedMedications.Select(m => m.DrugId).Distinct().ToList();
        var knowledge = await knowledgeBase.LoadAsync(reportedDrugIds, cancellationToken);
        return new CaseContext(patientCase, knowledge);
    }
}
