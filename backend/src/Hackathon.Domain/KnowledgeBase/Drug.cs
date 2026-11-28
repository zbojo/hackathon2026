namespace Hackathon.Domain.KnowledgeBase;

public sealed class Drug
{
    public const int ClinicallyRelevantAnticholinergicBurden = 3;

    public required string Id { get; init; }
    public required string Name { get; init; }
    public string[] AtcCodes { get; init; } = [];
    public int AnticholinergicBurden { get; init; }

    public bool BelongsToAtcClass(string atcPrefix) =>
        AtcCodes.Any(code => code.StartsWith(atcPrefix, StringComparison.OrdinalIgnoreCase));
}
