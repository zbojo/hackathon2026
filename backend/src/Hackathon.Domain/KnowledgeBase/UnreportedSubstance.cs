namespace Hackathon.Domain.KnowledgeBase;

/// <summary>A substance patients often take without mentioning it, and the toxidrome it can cause.</summary>
public sealed class UnreportedSubstance
{
    public int Id { get; init; }
    public required string SubstanceId { get; init; }
    public required string DisplayName { get; init; }
    public required string ToxidromeId { get; init; }

    /// <summary>ATC prefix of a drug the patient must already take for this substance to matter; null when it acts alone.</summary>
    public string? RequiresDrugClass { get; init; }

    public required string Mechanism { get; init; }
    public required string Question { get; init; }
    public required string Reference { get; init; }
}
