using Hackathon.Domain.Cases;

namespace Hackathon.Application.Cases;

/// <summary>A scenario a user writes in the app: the same shape as <see cref="CaseDetail"/> without the id.</summary>
public sealed record CreateCaseRequest(
    string Title,
    int Age,
    string Sex,
    string ChiefComplaint,
    IReadOnlyList<Medication> Medications,
    IReadOnlyList<ClinicalEvent> Events,
    IReadOnlyList<LabResult>? Labs);
