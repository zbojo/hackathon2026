namespace Hackathon.Domain.KnowledgeBase;

/// <summary>A MedDRA preferred term, identified by its UMLS concept id as used in SIDER.</summary>
public sealed class AdverseEffect
{
    public required string Cui { get; init; }
    public required string Name { get; init; }
}
