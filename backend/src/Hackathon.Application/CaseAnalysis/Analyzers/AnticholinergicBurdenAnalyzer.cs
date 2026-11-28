using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Domain.KnowledgeBase;

namespace Hackathon.Application.CaseAnalysis.Analyzers;

/// <summary>Several reported drugs whose anticholinergic effects add up to a clinically relevant burden.</summary>
public sealed class AnticholinergicBurdenAnalyzer : IHypothesisAnalyzer
{
    private const string AnticholinergicToxidromeId = "anticholinergic";
    private const double BaseScore = 0.3;
    private const double ExtraPointBonus = 0.05;
    private const int MaxRewardedExtraPoints = 4;
    private const double CoverageWeight = 0.5;
    private const double RecencyWeight = 0.2;

    public IEnumerable<Hypothesis> Analyze(CaseContext context)
    {
        if (context.FirstFindingDate is not { } onset)
        {
            yield break;
        }

        var contributors = context.Medications
            .Where(m => m.IsActiveOn(onset))
            .Select(m => (Medication: m, Burden: context.Knowledge.FindDrug(m.DrugId)?.AnticholinergicBurden ?? 0))
            .Where(c => c.Burden > 0)
            .ToList();
        var total = contributors.Sum(c => c.Burden);
        if (total < Drug.ClinicallyRelevantAnticholinergicBurden)
        {
            yield break;
        }

        var toxidrome = context.Knowledge.Toxidromes.FirstOrDefault(t => t.Id == AnticholinergicToxidromeId);
        var typicalFindings = toxidrome is null
            ? []
            : context.Findings.Where(f => toxidrome.SymptomNames.Contains(f.Term!, StringComparer.OrdinalIgnoreCase)).Select(f => f.Term!).ToList();

        var evidence = contributors
            .Select(c => new EvidenceStep($"{c.Medication.DisplayName}: anticholinergic burden {c.Burden}", EvidenceSource.AnticholinergicBurdenScale, c.Medication.DrugId))
            .ToList();
        evidence.Add(new($"Total anticholinergic burden {total} at symptom onset; {Drug.ClinicallyRelevantAnticholinergicBurden} or more is linked to confusion, falls and higher mortality",
            EvidenceSource.AnticholinergicBurdenScale, "Boustani M et al. Aging Health 2008;4:311-20"));
        if (typicalFindings.Count > 0 && toxidrome is not null)
        {
            evidence.Add(new($"Findings typical of the {toxidrome.Name.ToLowerInvariant()}: {string.Join(", ", typicalFindings)}", EvidenceSource.Toxidrome, toxidrome.Reference));
        }

        yield return new Hypothesis
        {
            Title = $"Cumulative anticholinergic burden ({total}) from {string.Join(", ", contributors.Select(c => c.Medication.DisplayName))}",
            Kind = HypothesisKind.Burden,
            Score = BaseScore + ExtraPointBonus * Math.Min(total - Drug.ClinicallyRelevantAnticholinergicBurden, MaxRewardedExtraPoints)
                    + CoverageWeight * context.Coverage(typicalFindings)
                    + RecencyWeight * EvidenceFormatting.Recency(contributors.Max(c => c.Medication.Start), onset),
            SuspectedDrugIds = contributors.Select(c => c.Medication.DrugId).ToList(),
            ExplainedFindings = typicalFindings,
            Evidence = evidence,
        };
    }
}
