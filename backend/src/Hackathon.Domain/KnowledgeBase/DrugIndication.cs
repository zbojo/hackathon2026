namespace Hackathon.Domain.KnowledgeBase;

public sealed class DrugIndication
{
    public required string DrugId { get; init; }
    public required string EffectCui { get; init; }
}
