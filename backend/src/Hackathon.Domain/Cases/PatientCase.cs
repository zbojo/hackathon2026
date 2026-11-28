namespace Hackathon.Domain.Cases;

public sealed class PatientCase
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required int Age { get; init; }
    public required string Sex { get; init; }
    public required string ChiefComplaint { get; init; }
    public List<Medication> Medications { get; init; } = [];
    public List<ClinicalEvent> Events { get; init; } = [];
    public List<LabResult> Labs { get; init; } = [];
    public CaseOrigin Origin { get; init; } = CaseOrigin.Demo;

    public bool IsCustom => Origin == CaseOrigin.Custom;

    public IEnumerable<Medication> ReportedMedications => Medications.Where(m => m.ReportedByPatient);

    public IEnumerable<ClinicalEvent> Findings => Events.Where(e => e.IsFinding && e.Term is not null);

    public IEnumerable<ClinicalEvent> Diagnoses => Events.Where(e => e.Type == ClinicalEventType.Diagnosis);
}
