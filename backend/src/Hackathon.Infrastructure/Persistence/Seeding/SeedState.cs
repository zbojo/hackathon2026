namespace Hackathon.Infrastructure.Persistence.Seeding;

/// <summary>Single row remembering which version of the seed files the knowledge base was loaded from.</summary>
internal sealed class SeedState
{
    public const int SingletonId = 1;

    public int Id { get; init; } = SingletonId;
    public required string Fingerprint { get; set; }
}
