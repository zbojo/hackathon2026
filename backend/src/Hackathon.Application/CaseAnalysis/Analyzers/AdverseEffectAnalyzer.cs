using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.Application.CaseAnalysis.Analyzers;

/// <summary>A single reported drug whose label explains findings that appeared after it was started.</summary>
public sealed class AdverseEffectAnalyzer : IHypothesisAnalyzer
{
    private const double CoverageWeight = 0.6;
    private const double NaranjoWeight = 0.3;
    private const double CommonEffectBonus = 0.1;
    private const double CommonEffectFrequency = 0.05;
    private const double RecencyWeight = 0.2;

    public IEnumerable<Hypothesis> Analyze(CaseContext context)
    {
        foreach (var medication in context.Medications)
        {
            var explained = context.SideEffectsObserved(medication.DrugId, medication.Start);
            if (explained.Count == 0)
            {
                continue;
            }

            var terms = explained.Select(f => f.Term!).ToList();
            var naranjo = NaranjoAssessment.Assess(
                reactionIsLabelled: true,
                EvidenceFormatting.Timing(medication, explained),
                otherDrugsExplainIt: context.OtherDrugsExplaining(medication.DrugId, terms).Count > 0,
                EvidenceFormatting.HasLabFinding(explained));
            var isCommon = terms.Any(t => context.Knowledge.FindSideEffect(medication.DrugId, t)?.Frequency >= CommonEffectFrequency);

            var evidence = new List<EvidenceStep> { EvidenceFormatting.MedicationStarted(medication, explained[0].Date) };
            evidence.AddRange(terms.Select(t => EvidenceFormatting.LabelledSideEffect(context.Knowledge, medication.DrugId, t)));
            evidence.Add(naranjo.ToEvidence());

            yield return new Hypothesis
            {
                Title = $"Adverse effect of {medication.DisplayName}",
                Kind = HypothesisKind.AdverseEffect,
                Score = CoverageWeight * context.Coverage(terms) + NaranjoWeight * naranjo.Normalized + (isCommon ? CommonEffectBonus : 0)
                        + RecencyWeight * EvidenceFormatting.Recency(medication.Start, explained[0].Date),
                SuspectedDrugIds = [medication.DrugId],
                ExplainedFindings = terms,
                Evidence = evidence,
            };
        }
    }
}
