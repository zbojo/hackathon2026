using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.Cases;

namespace Hackathon.Application.CaseAnalysis.Analyzers;

/// <summary>
/// Drug A causes a side effect, the side effect is read as a new condition and treated with drug B
/// (B is indicated for it), and B causes the next problem.
/// </summary>
public sealed class PrescribingCascadeAnalyzer : IHypothesisAnalyzer
{
    private const double CascadeBaseScore = 0.3;
    private const double ExtraLinkBonus = 0.1;
    private const int MaxRewardedLinks = 3;
    private const double CoverageWeight = 0.5;
    private const double DownstreamHarmBonus = 0.1;
    private const double RecencyWeight = 0.2;

    private sealed record CascadeLink(Medication Cause, ClinicalEvent Trigger, Medication Treatment);

    public IEnumerable<Hypothesis> Analyze(CaseContext context)
    {
        var links = FindLinks(context);
        var treatments = links.Select(l => l.Treatment.DrugId).ToHashSet();
        var roots = links.Where(l => !treatments.Contains(l.Cause.DrugId));

        return roots
            .SelectMany(root => ExtendChains([root], links))
            .Select(chain => ToHypothesis(chain, context));
    }

    private static List<CascadeLink> FindLinks(CaseContext context)
    {
        var triggers = context.Case.Events.Where(e => e.Term is not null && e.Type != ClinicalEventType.Prescription).ToList();

        return (
            from cause in context.Medications
            from treatment in context.Medications
            where cause.Start < treatment.Start
            from trigger in triggers
            where trigger.Date >= cause.Start && trigger.Date <= treatment.Start
                  && context.Knowledge.FindSideEffect(cause.DrugId, trigger.Term!) is not null
                  && context.Knowledge.IndicationTerms(treatment.DrugId).Any(i => ClinicalTerms.Match(i, trigger.Term!))
            select new CascadeLink(cause, trigger, treatment))
            .DistinctBy(l => (l.Cause.DrugId, l.Treatment.DrugId))
            .ToList();
    }

    private static IEnumerable<List<CascadeLink>> ExtendChains(List<CascadeLink> chain, List<CascadeLink> links)
    {
        var last = chain[^1].Treatment.DrugId;
        var visited = chain.Select(l => l.Cause.DrugId).Append(last).ToHashSet();
        var next = links.Where(l => l.Cause.DrugId == last && !visited.Contains(l.Treatment.DrugId)).ToList();

        if (next.Count == 0)
        {
            yield return chain;
            yield break;
        }

        foreach (var chainLonger in next.SelectMany(link => ExtendChains([.. chain, link], links)))
        {
            yield return chainLonger;
        }
    }

    private static Hypothesis ToHypothesis(List<CascadeLink> chain, CaseContext context)
    {
        var knowledge = context.Knowledge;
        var lastTreatment = chain[^1].Treatment;
        var downstream = context.SideEffectsObserved(lastTreatment.DrugId, lastTreatment.Start)
            .Where(f => chain.All(l => !ClinicalTerms.Match(l.Trigger.Term!, f.Term!)))
            .ToList();
        var explained = chain.Select(l => l.Trigger.Term!).Concat(downstream.Select(f => f.Term!)).Distinct().ToList();

        var evidence = new List<EvidenceStep>();
        foreach (var link in chain)
        {
            evidence.Add(new($"{link.Cause.Drug} started {link.Cause.Start:yyyy-MM-dd}", EvidenceSource.Timeline, $"medication:{link.Cause.DrugId}"));
            evidence.Add(EvidenceFormatting.LabelledSideEffect(knowledge, link.Cause.DrugId, link.Trigger.Term!));
            evidence.Add(new($"{link.Trigger.Description} recorded {link.Trigger.Date:yyyy-MM-dd}", EvidenceSource.Timeline, $"event:{link.Trigger.Type}:{link.Trigger.Date:yyyy-MM-dd}"));
            evidence.Add(new($"{link.Treatment.Drug} is indicated for {link.Trigger.Term} and was started {link.Treatment.Start:yyyy-MM-dd} to treat it",
                EvidenceSource.Sider, knowledge.FindCui(link.Trigger.Term!)));
        }

        evidence.AddRange(downstream.Select(f => EvidenceFormatting.LabelledSideEffect(knowledge, lastTreatment.DrugId, f.Term!)));

        var path = string.Join(" → ", chain.Select(l => $"{l.Cause.Drug} → {l.Trigger.Term}").Append(lastTreatment.Drug));
        if (downstream.Count > 0)
        {
            path += $" → {string.Join(", ", downstream.Select(f => f.Term))}";
        }

        var rewardedLinks = Math.Min(chain.Count, MaxRewardedLinks) - 1;
        return new Hypothesis
        {
            Title = $"Prescribing cascade: {path}",
            Kind = HypothesisKind.Cascade,
            Score = CascadeBaseScore + ExtraLinkBonus * rewardedLinks + CoverageWeight * context.Coverage(explained)
                    + (downstream.Count > 0 ? DownstreamHarmBonus : 0)
                    + RecencyWeight * EvidenceFormatting.Recency(chain[0].Cause.Start, chain[0].Trigger.Date),
            SuspectedDrugIds = chain.Select(l => l.Cause.DrugId).Append(lastTreatment.DrugId).ToList(),
            ExplainedFindings = explained,
            Evidence = evidence,
            Cascade = CascadeNodes(chain, lastTreatment, downstream),
        };
    }

    private static List<CascadeNode> CascadeNodes(List<CascadeLink> chain, Medication lastTreatment, List<ClinicalEvent> downstream) =>
    [
        .. chain.SelectMany(l => new[] { new CascadeNode(CascadeNodeType.Drug, l.Cause.Drug), new CascadeNode(CascadeNodeType.AdverseEffect, l.Trigger.Term!) }),
        new CascadeNode(CascadeNodeType.Drug, lastTreatment.Drug),
        .. downstream.Select(f => new CascadeNode(CascadeNodeType.AdverseEffect, f.Term!)),
    ];
}
