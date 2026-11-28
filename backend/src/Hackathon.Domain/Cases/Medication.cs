namespace Hackathon.Domain.Cases;

public sealed record Medication
{
    public required string DrugId { get; init; }

    /// <summary>The drug as written in the record, for example "Atropine 1% eye drops".</summary>
    public required string Drug { get; init; }
    public string? Dose { get; init; }
    public required DateOnly Start { get; init; }
    public DateOnly? End { get; init; }

    /// <summary>
    /// False for something the patient takes but did not tell the doctor about.
    /// The analysis never sees these; they are the hidden truth the system has to infer.
    /// </summary>
    public bool ReportedByPatient { get; init; } = true;

    public bool IsActiveOn(DateOnly date) => Start <= date && (End is null || date <= End);
}
