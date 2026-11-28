using Hackathon.Application.CaseAnalysis.Analyzers;
using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Domain.Cases;

namespace Hackathon.Application.CaseAnalysis;

/// <summary>Plain-language reasons why a hypothesis loses to the confirmed one, built from the timeline and the evidence.</summary>
public static class RejectionReasons
{
    private const int MaxListedFindings = 4;

    public static string ForDisease(CaseContext context, Hypothesis confirmed)
    {
        var explained = $"{confirmed.ExplainedFindings.Count} of {context.Findings.Count} findings ({ListFindings(confirmed.ExplainedFindings)})";
        var trigger = Trigger(context, confirmed);
        var timing = trigger is not null && context.FirstFindingDate is { } onset
            ? $" They began {EvidenceFormatting.DaysBetween(trigger.Start, onset)} days after {trigger.Drug} was started."
            : string.Empty;
        return $"{Capitalize(explained)} are explained by {ShortName(context, confirmed)}.{timing}";
    }

    public static string ForDrugHypothesis(CaseContext context, Hypothesis rejected, Hypothesis confirmed)
    {
        var confirmedName = ShortName(context, confirmed);

        if (rejected.SuspectedDrugIds.Count > 0 && rejected.SuspectedDrugIds.All(confirmed.SuspectedDrugIds.Contains))
        {
            return $"{Capitalize(Names(context, rejected.SuspectedDrugIds))} is part of {confirmedName}; on its own it explains "
                   + $"{rejected.ExplainedFindings.Count} of {context.Findings.Count} findings.";
        }

        if (LongStableMedications(context, rejected, confirmed) is { Count: > 0 } stable)
        {
            var oldest = stable.MinBy(m => m.Start)!;
            return $"{Capitalize(Names(context, stable.Select(m => m.DrugId)))} taken since {oldest.Start:yyyy-MM-dd}, long before the findings began; "
                   + "a drug taken that long rarely causes new symptoms.";
        }

        if (rejected.Kind == HypothesisKind.UnreportedSubstance)
        {
            return $"Fits the same pattern, but {confirmedName} is better supported by the record.";
        }

        if (rejected.ExplainedFindings.Count >= confirmed.ExplainedFindings.Count
            && Trigger(context, rejected) is { } rejectedStart && Trigger(context, confirmed) is { } confirmedStart
            && context.FirstFindingDate is { } onset)
        {
            return $"Explains the same findings, but {rejectedStart.Drug} was started {EvidenceFormatting.DaysBetween(rejectedStart.Start, onset)} days "
                   + $"before them and {confirmedStart.Drug} only {EvidenceFormatting.DaysBetween(confirmedStart.Start, onset)}; the closer start is the likelier cause.";
        }

        return $"Explains {rejected.ExplainedFindings.Count} of {context.Findings.Count} findings; {confirmedName} explains "
               + $"{confirmed.ExplainedFindings.Count} with stronger evidence.";
    }

    /// <summary>A short name for a hypothesis to use inside a sentence, for example "the Simvastatin + Clarithromycin interaction".</summary>
    public static string ShortName(CaseContext context, Hypothesis hypothesis) => hypothesis.Kind switch
    {
        HypothesisKind.Cascade => $"the prescribing cascade starting with {Names(context, hypothesis.SuspectedDrugIds.Take(1))}",
        HypothesisKind.Interaction => $"the {Names(context, hypothesis.SuspectedDrugIds, " + ")} interaction",
        HypothesisKind.Burden => "the combined anticholinergic burden",
        HypothesisKind.UnreportedSubstance => $"the unreported {Names(context, hypothesis.SuspectedDrugIds)}",
        HypothesisKind.AdverseEffect => $"an adverse effect of {Names(context, hypothesis.SuspectedDrugIds)}",
        _ => hypothesis.Title,
    };

    /// <summary>The rejected hypothesis's own drugs (those not shared with the winner) when all of them were started long before the findings.</summary>
    private static List<Medication> LongStableMedications(CaseContext context, Hypothesis rejected, Hypothesis confirmed)
    {
        if (context.FirstFindingDate is not { } onset)
        {
            return [];
        }

        var medications = context.Medications
            .Where(m => rejected.SuspectedDrugIds.Contains(m.DrugId) && !confirmed.SuspectedDrugIds.Contains(m.DrugId))
            .ToList();
        return medications.Count > 0 && medications.All(m => EvidenceFormatting.Recency(m.Start, onset) == 0) ? medications : [];
    }

    /// <summary>
    /// The drug whose start set the findings off: the most recently started culprit before the first finding.
    /// Drugs started on the day of the first finding were given because of it, not the other way round.
    /// </summary>
    private static Medication? Trigger(CaseContext context, Hypothesis hypothesis) =>
        context.Medications
            .Where(m => hypothesis.SuspectedDrugIds.Contains(m.DrugId) && (context.FirstFindingDate is not { } onset || m.Start < onset))
            .MaxBy(m => m.Start);

    private static string Names(CaseContext context, IEnumerable<string> drugIds, string separator = " and ") =>
        string.Join(separator, drugIds.Select(id =>
            context.Medications.FirstOrDefault(m => m.DrugId == id)?.Drug
            ?? context.Knowledge.UnreportedSubstances.FirstOrDefault(s => s.SubstanceId == id)?.DisplayName
            ?? context.Knowledge.DrugName(id)));

    private static string ListFindings(IReadOnlyList<string> findings)
    {
        var listed = string.Join(", ", findings.Take(MaxListedFindings)).ToLowerInvariant();
        return findings.Count > MaxListedFindings ? $"{listed}, …" : listed;
    }

    private static string Capitalize(string text) => text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];
}
