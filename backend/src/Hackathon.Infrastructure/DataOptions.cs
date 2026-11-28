namespace Hackathon.Infrastructure;

public sealed class DataOptions
{
    public const string SectionName = "Data";

    /// <summary>Folder holding seed/, curated/ and demo-cases/; the repository's data/ folder.</summary>
    public required string Directory { get; init; }
}
