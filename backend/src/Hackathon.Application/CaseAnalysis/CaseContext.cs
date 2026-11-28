using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.Cases;

namespace Hackathon.Application.CaseAnalysis;

/// <summary>What the analysis is allowed to see about a case: only reported medications, plus the knowledge base.</summary>
public sealed class CaseContext
{
    public CaseContext(PatientCase patientCase, KnowledgeSnapshot knowledge)
    {
        Case = patientCase;
        Knowledge = knowledge;
        Medications = patientCase.ReportedMedications.OrderBy(m => m.Start).ToList();
        Findings = patientCase.Findings
            .OrderBy(f => f.Date)
            .DistinctBy(f => f.Term!.ToLowerInvariant())
            .ToList();
    }

    public PatientCase Case { get; }
    public KnowledgeSnapshot Knowledge { get; }
    public IReadOnlyList<Medication> Medications { get; }

    /// <summary>Symptoms and lab findings with a term, first occurrence of each term only.</summary>
    public IReadOnlyList<ClinicalEvent> Findings { get; }

    public DateOnly? FirstFindingDate => Findings.Count == 0 ? null : Findings[0].Date;

    /// <summary>
    /// Diagnoses made once the findings appeared, latest first: the explanations the doctors reached for.
    /// Earlier diagnoses are background conditions (the reason a drug was started), not leads to test.
    /// </summary>
    public IReadOnlyList<ClinicalEvent> WorkingDiagnoses =>
        Case.Diagnoses.Where(d => FirstFindingDate is not { } onset || d.Date >= onset).OrderByDescending(d => d.Date).ToList();

    /// <summary>Share of the case's distinct findings that <paramref name="terms"/> account for.</summary>
    public double Coverage(IEnumerable<string> terms)
    {
        if (Findings.Count == 0)
        {
            return 0;
        }

        var explained = terms.Select(t => t.ToLowerInvariant()).ToHashSet();
        return (double)Findings.Count(f => explained.Contains(f.Term!.ToLowerInvariant())) / Findings.Count;
    }

    /// <summary>
    /// Findings dated after <paramref name="since"/> that the drug's label lists as side effects.
    /// A drug started on the day of a finding is usually a response to it, not its cause.
    /// </summary>
    public IReadOnlyList<ClinicalEvent> SideEffectsObserved(string drugId, DateOnly since) =>
        Findings.Where(f => f.Date > since && Knowledge.FindSideEffect(drugId, f.Term!) is not null).ToList();

    /// <summary>Reported drugs other than <paramref name="drugId"/> whose label also lists any of the terms.</summary>
    public IReadOnlyList<string> OtherDrugsExplaining(string drugId, IEnumerable<string> terms)
    {
        var termList = terms.ToList();
        return Medications
            .Select(m => m.DrugId)
            .Where(other => other != drugId && termList.Any(t => Knowledge.FindSideEffect(other, t) is not null))
            .Distinct()
            .ToList();
    }
}
