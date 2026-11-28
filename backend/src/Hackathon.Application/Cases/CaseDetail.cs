using Hackathon.Domain.Cases;

namespace Hackathon.Application.Cases;

/// <summary>A case as the UI shows it; the benchmark's expected answer is left out.</summary>
public sealed record CaseDetail(
    string Id,
    string Title,
    int Age,
    string Sex,
    string ChiefComplaint,
    IReadOnlyList<Medication> Medications,
    IReadOnlyList<ClinicalEvent> Events,
    IReadOnlyList<LabResult> Labs,
    bool IsCustom)
{
    public static CaseDetail From(PatientCase c) => new(
        c.Id, c.Title, c.Age, c.Sex, c.ChiefComplaint,
        c.Medications.OrderBy(m => m.Start).ToList(),
        c.Events.OrderBy(e => e.Date).ToList(),
        c.Labs.OrderBy(l => l.Date).ToList(),
        c.IsCustom);
}
