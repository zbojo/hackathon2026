namespace Hackathon.Domain.Cases;

public sealed record LabResult
{
    public required DateOnly Date { get; init; }
    public required string Name { get; init; }
    public required decimal Value { get; init; }
    public required string Unit { get; init; }
    public decimal? ReferenceLow { get; init; }
    public decimal? ReferenceHigh { get; init; }
}
