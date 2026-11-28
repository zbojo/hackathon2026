using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.Cases;

namespace Hackathon.UnitTests.CaseAnalysis;

internal sealed class TestCase
{
    private static readonly DateOnly Day0 = new(2026, 1, 1);
    private readonly List<Medication> _medications = [];
    private readonly List<ClinicalEvent> _events = [];

    public TestCase Takes(string drugId, int startDay, int? endDay = null, bool reported = true)
    {
        _medications.Add(new Medication
        {
            DrugId = drugId,
            DisplayName = drugId,
            Start = Day0.AddDays(startDay),
            End = endDay is null ? null : Day0.AddDays(endDay.Value),
            ReportedByPatient = reported,
        });
        return this;
    }

    public TestCase Symptom(string term, int day) => Event(ClinicalEventType.Symptom, term, day, term);

    public TestCase Lab(string term, int day) => Event(ClinicalEventType.Lab, term, day, term);

    public TestCase Diagnosis(string description, int day) => Event(ClinicalEventType.Diagnosis, description, day, null);

    public CaseContext With(KnowledgeSnapshot knowledge) => new(
        new PatientCase
        {
            Id = "test",
            Title = "test",
            Age = 70,
            Sex = "female",
            ChiefComplaint = "complaint",
            Medications = _medications,
            Events = _events,
        },
        knowledge);

    private TestCase Event(ClinicalEventType type, string description, int day, string? term)
    {
        _events.Add(new ClinicalEvent { Date = Day0.AddDays(day), Type = type, Description = description, Term = term });
        return this;
    }
}
