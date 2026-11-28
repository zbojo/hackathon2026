namespace Hackathon.Domain.KnowledgeBase;

public sealed class DrugEffect
{
    public required string DrugId { get; init; }
    public required string EffectCui { get; init; }

    /// <summary>Share of patients affected according to the drug label; null when the label gives no number.</summary>
    public double? Frequency { get; init; }
}
