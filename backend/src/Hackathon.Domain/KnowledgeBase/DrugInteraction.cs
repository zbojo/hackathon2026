namespace Hackathon.Domain.KnowledgeBase;

/// <summary>An unordered drug pair; <see cref="DrugAId"/> is always the alphabetically smaller id.</summary>
public sealed class DrugInteraction
{
    public required string DrugAId { get; init; }
    public required string DrugBId { get; init; }
    public required InteractionLevel Level { get; init; }

    public bool Involves(string drugId) => DrugAId == drugId || DrugBId == drugId;

    public string PartnerOf(string drugId) => DrugAId == drugId ? DrugBId : DrugAId;
}
