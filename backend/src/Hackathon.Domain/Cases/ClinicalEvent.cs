namespace Hackathon.Domain.Cases;

public sealed record ClinicalEvent
{
    public required DateOnly Date { get; init; }
    public required ClinicalEventType Type { get; init; }
    public required string Description { get; init; }

    /// <summary>MedDRA preferred term (as in SIDER) the event maps to, for example "Tachycardia"; null when it maps to none.</summary>
    public string? Term { get; init; }

    public bool IsFinding => Type is ClinicalEventType.Symptom or ClinicalEventType.Lab;
}
