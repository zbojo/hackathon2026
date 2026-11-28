using Hackathon.Application.Cases;
using Hackathon.Domain.Cases;

namespace Hackathon.UnitTests.Cases;

internal static class ScenarioRequests
{
    private static readonly DateOnly Start = new(2026, 1, 10);

    public static CreateCaseRequest Valid() => new(
        Title: "  Swollen ankles in a 78-year-old woman ",
        Age: 78,
        Sex: "female",
        ChiefComplaint: "Swollen ankles",
        Medications:
        [
            new Medication { Drug = "Amlodipine", DrugId = "amlodipine", Dose = "10 mg", Start = Start },
        ],
        Events:
        [
            new ClinicalEvent { Date = Start.AddDays(30), Type = ClinicalEventType.Symptom, Description = "Ankle swelling", Term = "Oedema peripheral" },
        ],
        Labs: null);
}
