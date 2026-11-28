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

    /// <summary>The toxidrome the findings after <paramref name="since"/> add up to, which names what the interaction caused.</summary>
    private static Toxidrome? MatchingToxidrome(CaseContext context, DateOnly since)
    {
        var terms = context.Findings.Where(f => f.Date > since).Select(f => f.Term!).ToList();
        return context.Knowledge.Toxidromes
            .Select(t => (Toxidrome: t, Matches: terms.Count(term => t.SymptomNames.Contains(term, StringComparer.OrdinalIgnoreCase))))
            .Where(m => m.Matches >= m.Toxidrome.MinMatches)
            .OrderByDescending(m => m.Matches)
            .Select(m => m.Toxidrome)
            .FirstOrDefault();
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
            .Where(f => f.Date > together && first.IsActiveOn(f.Date) && second.IsActiveOn(f.Date))
            .Where(f => context.Knowledge.FindSideEffect(first.DrugId, f.Term!) is not null
                        || context.Knowledge.FindSideEffect(second.DrugId, f.Term!) is not null)
            .ToList();
        if (findings.Count == 0)
        {
            return null;
        }

        var evidence = new List<EvidenceStep>
        {
            new($"{first.Drug} and {second.Drug} taken together since {together:yyyy-MM-dd}", EvidenceSource.Timeline),
            new($"{level} interaction between {first.Drug} and {second.Drug}", EvidenceSource.DdInter, $"{first.DrugId}+{second.DrugId}"),
        };
        foreach (var finding in findings)
        {
            var drugId = context.Knowledge.FindSideEffect(first.DrugId, finding.Term!) is not null ? first.DrugId : second.DrugId;
            evidence.Add(EvidenceFormatting.LabelledSideEffect(context.Knowledge, drugId, finding.Term!));
        }

        var pattern = level == InteractionLevel.Major ? MatchingToxidrome(context, together) : null;
        if (pattern is not null)
        {
            evidence.Add(new($"The findings match the {pattern.Name.ToLowerInvariant()} pattern", EvidenceSource.Toxidrome, pattern.Reference));
        }

        var terms = findings.Select(f => f.Term!).ToList();
        var outcome = pattern is null ? string.Empty : $" → {pattern.Name.ToLowerInvariant()}";
        return new Hypothesis
        {
            Title = $"Interaction: {first.Drug} + {second.Drug}{outcome}",
            Kind = HypothesisKind.Interaction,
            Score = (level == InteractionLevel.Major ? MajorInteractionScore : ModerateInteractionScore) + CoverageWeight * context.Coverage(terms)
                    + RecencyWeight * EvidenceFormatting.Recency(together, findings[0].Date),
            SuspectedDrugIds = [first.DrugId, second.DrugId],
            ExplainedFindings = terms,
            Evidence = evidence,
        };
    }
}
