using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.Cases;
using Hackathon.Domain.KnowledgeBase;

namespace Hackathon.Application.CaseAnalysis.Analyzers;

/// <summary>
/// "Everybody lies": the findings form a known toxidrome that the reported medications do not explain,
/// so the cause is probably something the patient takes but did not mention.
/// </summary>
public sealed class UnreportedSubstanceAnalyzer : IHypothesisAnalyzer
{
    private const double PatternWeight = 0.35;
    private const double UnexplainedWeight = 0.2;
    private const double LabelSupportWeight = 0.25;
    private const double InteractionPartnerBonus = 0.15;
    private const double StableRegimenBonus = 0.15;

    /// <summary>Label support for a substance with no label data at all: missing data is neither for nor against it.</summary>
    private const double NeutralLabelSupport = 0.5;

    /// <summary>Low on purpose: a contributor is something to ask about, never the confirmed cause.</summary>
    private const double ContributorScore = 0.3;

    public IEnumerable<Hypothesis> Analyze(CaseContext context)
    {
        var reportedDrugIds = context.Medications.Select(m => m.DrugId).ToHashSet();
        var unlistedPrescriptions = UnlistedPrescriptions(context);

        foreach (var toxidrome in context.Knowledge.Toxidromes)
        {
            var matched = context.Findings
                .Where(f => toxidrome.SymptomNames.Contains(f.Term!, StringComparer.OrdinalIgnoreCase))
                .Select(f => f.Term!)
                .ToList();
            if (matched.Count < toxidrome.MinMatches)
            {
                continue;
            }

            var unexplained = matched.Where(t => !PlausiblyExplainedByRecord(context, t)).ToList();
            var candidates = context.Knowledge.UnreportedSubstances
                .Where(s => s.ToxidromeId == toxidrome.Id && !reportedDrugIds.Contains(s.SubstanceId))
                .Where(s => s.RequiresDrugClass is null || RequiredDrug(context, s) is not null);

            foreach (var substance in candidates)
            {
                yield return unexplained.Count == 0
                    ? ToContributor(toxidrome, substance, matched)
                    : ToHypothesis(context, toxidrome, substance, matched, unexplained, unlistedPrescriptions);
            }
        }
    }

    /// <summary>
    /// The recorded drugs already explain the pattern, but a hidden substance could be adding to it,
    /// so the doctor should still ask. Never confirmed, never ruled out.
    /// </summary>
    private static Hypothesis ToContributor(Toxidrome toxidrome, UnreportedSubstance substance, List<string> matched) => new()
    {
        Title = $"Possible contributor: unreported {substance.DisplayName}",
        Kind = HypothesisKind.UnreportedSubstance,
        Score = ContributorScore,
        IsContributingFactor = true,
        SuspectedDrugIds = [substance.SubstanceId],
        ExplainedFindings = matched,
        Evidence =
        [
            new($"{matched.Count} findings match the {toxidrome.Name.ToLowerInvariant()}: {string.Join(", ", matched)}", EvidenceSource.Toxidrome, toxidrome.Reference),
            new("The recorded medications already explain these findings; this substance would add to them", EvidenceSource.Sider),
            new(substance.Mechanism, EvidenceSource.Toxidrome, substance.Reference),
        ],
        QuestionsForPatient = [substance.Question],
    };

    private static Hypothesis ToHypothesis(
        CaseContext context,
        Toxidrome toxidrome,
        UnreportedSubstance substance,
        List<string> matched,
        List<string> unexplained,
        List<ClinicalEvent> unlistedPrescriptions)
    {
        var knowledge = context.Knowledge;
        var labelled = matched.Where(t => knowledge.FindSideEffect(substance.SubstanceId, t) is not null).ToList();
        var interactingDrugs = context.Medications
            .Select(m => (Medication: m, Level: knowledge.FindInteraction(m.DrugId, substance.SubstanceId)))
            .Where(p => p.Level is InteractionLevel.Major or InteractionLevel.Moderate)
            .ToList();

        var evidence = new List<EvidenceStep>
        {
            new($"{matched.Count} findings match the {toxidrome.Name.ToLowerInvariant()}: {string.Join(", ", matched)}", EvidenceSource.Toxidrome, toxidrome.Reference),
            new($"No recently started medication explains {string.Join(", ", unexplained)}", EvidenceSource.Sider),
        };
        var stableRegimen = IsStableRegimen(context);
        if (stableRegimen)
        {
            evidence.Add(new($"Every reported medication was started more than {EvidenceFormatting.RecentStartWindowDays} days before the symptoms: something new is missing from the list",
                EvidenceSource.Timeline));
        }
        if (RequiredDrug(context, substance) is { } partner)
        {
            evidence.Add(new($"The patient takes {partner.Drug}, which this substance acts together with", EvidenceSource.Timeline, $"medication:{partner.DrugId}"));
        }

        evidence.AddRange(interactingDrugs.Select(p =>
            new EvidenceStep($"{p.Level} interaction between {substance.DisplayName} and {p.Medication.Drug}", EvidenceSource.DdInter, $"{substance.SubstanceId}+{p.Medication.DrugId}")));
        evidence.AddRange(labelled.Select(t => EvidenceFormatting.LabelledSideEffect(knowledge, substance.SubstanceId, t)));
        evidence.AddRange(unlistedPrescriptions.Select(p =>
            new EvidenceStep($"A prescription on {p.Date:yyyy-MM-dd} is missing from the medication list: {p.Description}", EvidenceSource.Timeline, $"event:prescription:{p.Date:yyyy-MM-dd}")));
        evidence.Add(new(substance.Mechanism, EvidenceSource.Toxidrome, substance.Reference));

        return new Hypothesis
        {
            Title = $"Unreported {substance.DisplayName} causing {toxidrome.Name.ToLowerInvariant()}",
            Kind = HypothesisKind.UnreportedSubstance,
            Score = PatternWeight * context.Coverage(matched)
                    + UnexplainedWeight * unexplained.Count / matched.Count
                    + LabelSupportWeight * LabelSupport(knowledge, substance, labelled.Count, matched.Count)
                    + (interactingDrugs.Count > 0 ? InteractionPartnerBonus : 0)
                    + (stableRegimen ? StableRegimenBonus : 0),
            SuspectedDrugIds = [substance.SubstanceId],
            ExplainedFindings = matched,
            Evidence = evidence,
            QuestionsForPatient = [substance.Question],
        };
    }

    private static double LabelSupport(KnowledgeSnapshot knowledge, UnreportedSubstance substance, int labelled, int matched) =>
        knowledge.HasLabelData(substance.SubstanceId) ? (double)labelled / matched : NeutralLabelSupport;

    /// <summary>A label match only explains a new finding when the drug was started recently; long-stable drugs rarely cause new reactions.</summary>
    private static bool PlausiblyExplainedByRecord(CaseContext context, string term)
    {
        var finding = context.Findings.First(f => string.Equals(f.Term, term, StringComparison.OrdinalIgnoreCase));
        return context.Medications.Any(m =>
            context.Knowledge.FindSideEffect(m.DrugId, term) is not null && EvidenceFormatting.Recency(m.Start, finding.Date) > 0);
    }

    private static bool IsStableRegimen(CaseContext context) =>
        context.FirstFindingDate is { } onset && context.Medications.All(m => EvidenceFormatting.Recency(m.Start, onset) == 0);

    private static Medication? RequiredDrug(CaseContext context, UnreportedSubstance substance) =>
        substance.RequiresDrugClass is null
            ? null
            : context.Medications.FirstOrDefault(m => context.Knowledge.FindDrug(m.DrugId)?.BelongsToAtcClass(substance.RequiresDrugClass) == true);

    /// <summary>Prescription events in the timeline with no matching medication: a sign the medication list is incomplete.</summary>
    private static List<ClinicalEvent> UnlistedPrescriptions(CaseContext context) =>
        context.Case.Events
            .Where(e => e.Type == ClinicalEventType.Prescription)
            .Where(e => !context.Medications.Any(m => m.Start == e.Date))
            .ToList();
}
