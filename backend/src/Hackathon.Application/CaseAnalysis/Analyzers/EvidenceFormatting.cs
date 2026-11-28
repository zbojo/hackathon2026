using Hackathon.Application.KnowledgeBase;
using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Domain.Cases;

namespace Hackathon.Application.CaseAnalysis.Analyzers;

internal static class EvidenceFormatting
{
    public static EvidenceStep LabelledSideEffect(KnowledgeSnapshot knowledge, string drugId, string term)
    {
        var effect = knowledge.FindSideEffect(drugId, term);
        var frequency = effect?.Frequency is { } f ? $" in {f:P1} of patients" : string.Empty;
        return new EvidenceStep($"{term} is a labelled side effect of {knowledge.DrugName(drugId)}{frequency}", EvidenceSource.Sider, effect?.EffectCui);
    }

    public static EvidenceStep MedicationStarted(Medication medication, DateOnly firstFinding) =>
        new($"{medication.DisplayName} started {medication.Start:yyyy-MM-dd}, {DaysBetween(medication.Start, firstFinding)} days before the first related finding",
            EvidenceSource.Timeline, $"medication:{medication.DrugId}:{medication.Start:yyyy-MM-dd}");

    public static int DaysBetween(DateOnly from, DateOnly to) => to.DayNumber - from.DayNumber;

    /// <summary>Most adverse drug reactions appear within weeks of starting a drug; after this many days a new symptom is rarely blamed on it.</summary>
    public const int RecentStartWindowDays = 180;

    /// <summary>1 when the drug was started just before the finding, falling to 0 for drugs taken longer than the window.</summary>
    public static double Recency(DateOnly start, DateOnly finding)
    {
        var days = DaysBetween(start, finding);
        return days < 0 ? 0 : Math.Max(0, 1 - (double)days / RecentStartWindowDays);
    }

    public static OnsetTiming Timing(Medication medication, IEnumerable<ClinicalEvent> findings) =>
        findings.Any() && findings.All(f => f.Date >= medication.Start) ? OnsetTiming.AfterStart
        : findings.Any(f => f.Date < medication.Start) ? OnsetTiming.BeforeStart
        : OnsetTiming.Unknown;

    public static bool HasLabFinding(IEnumerable<ClinicalEvent> findings) =>
        findings.Any(f => f.Type == ClinicalEventType.Lab);
}
