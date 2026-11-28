namespace Hackathon.Application.CaseAnalysis.Model;

public sealed record Hypothesis
{
    public required string Title { get; init; }
    public required HypothesisKind Kind { get; init; }
    public HypothesisStatus Status { get; init; } = HypothesisStatus.Open;

    /// <summary>0 to 1; how strongly the evidence supports this hypothesis.</summary>
    public required double Score { get; init; }

    /// <summary>Drug or substance ids this hypothesis blames; empty for a disease.</summary>
    public IReadOnlyList<string> SuspectedDrugIds { get; init; } = [];

    /// <summary>Finding terms this hypothesis explains.</summary>
    public IReadOnlyList<string> ExplainedFindings { get; init; } = [];

    public required IReadOnlyList<EvidenceStep> Evidence { get; init; }
    public string? RejectionReason { get; init; }
    public IReadOnlyList<string> QuestionsForPatient { get; init; } = [];

    /// <summary>Something that may add to the confirmed cause rather than replace it; stays open so the doctor asks about it.</summary>
    public bool IsContributingFactor { get; init; }

    /// <summary>The chain in order for prescribing cascades; null for every other kind.</summary>
    public IReadOnlyList<CascadeNode>? Cascade { get; init; }
}
