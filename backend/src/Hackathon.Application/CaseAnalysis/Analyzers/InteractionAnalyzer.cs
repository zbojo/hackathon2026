using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Domain.Cases;
using Hackathon.Domain.KnowledgeBase;

namespace Hackathon.Application.CaseAnalysis.Analyzers;

/// <summary>Two reported drugs taken together with a known interaction, followed by findings either drug's label lists.</summary>
public sealed class InteractionAnalyzer : IHypothesisAnalyzer
{
    private const double CoverageWeight = 0.5;
    private const double MajorInteractionScore = 0.35;
    private const double ModerateInteractionScore = 0.2;
    private const double RecencyWeight = 0.2;

    public IEnumerable<Hypothesis> Analyze(CaseContext context)
    {
        var medications = context.Medications;
        for (var i = 0; i < medications.Count; i++)
        {
            for (var j = i + 1; j < medications.Count; j++)
            {
                if (Analyze(context, medications[i], medications[j]) is { } hypothesis)
                {
                    yield return hypothesis;
                }
            }
        }
    }

    private static Hypothesis? Analyze(CaseContext context, Medication first, Medication second)
    {
        var level = context.Knowledge.FindInteraction(first.DrugId, second.DrugId);
        if (level is null or InteractionLevel.Minor)
        {
            return null;
        }

        var together = first.Start > second.Start ? first.Start : second.Start;
        var findings = context.Findings
            .Where(f => f.Date >= together && first.IsActiveOn(f.Date) && second.IsActiveOn(f.Date))
            .Where(f => context.Knowledge.FindSideEffect(first.DrugId, f.Term!) is not null
                        || context.Knowledge.FindSideEffect(second.DrugId, f.Term!) is not null)
            .ToList();
        if (findings.Count == 0)
        {
            return null;
        }

        var evidence = new List<EvidenceStep>
        {
            new($"{first.DisplayName} and {second.DisplayName} taken together since {together:yyyy-MM-dd}", EvidenceSource.Timeline),
            new($"{level} interaction between {first.DisplayName} and {second.DisplayName}", EvidenceSource.DdInter, $"{first.DrugId}+{second.DrugId}"),
        };
        foreach (var finding in findings)
        {
            var drugId = context.Knowledge.FindSideEffect(first.DrugId, finding.Term!) is not null ? first.DrugId : second.DrugId;
            evidence.Add(EvidenceFormatting.LabelledSideEffect(context.Knowledge, drugId, finding.Term!));
        }

        var terms = findings.Select(f => f.Term!).ToList();
        return new Hypothesis
        {
            Title = $"Interaction: {first.DisplayName} + {second.DisplayName}",
            Kind = HypothesisKind.Interaction,
            Score = (level == InteractionLevel.Major ? MajorInteractionScore : ModerateInteractionScore) + CoverageWeight * context.Coverage(terms)
                    + RecencyWeight * EvidenceFormatting.Recency(together, findings[0].Date),
            SuspectedDrugIds = [first.DrugId, second.DrugId],
            ExplainedFindings = terms,
            Evidence = evidence,
        };
    }
}
