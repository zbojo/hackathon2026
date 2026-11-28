namespace Hackathon.Domain.KnowledgeBase;

/// <summary>A recognisable symptom pattern caused by a class of substances.</summary>
public sealed class Toxidrome
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string[] SymptomNames { get; init; }
    public required int MinMatches { get; init; }
    public required string Reference { get; init; }
}
