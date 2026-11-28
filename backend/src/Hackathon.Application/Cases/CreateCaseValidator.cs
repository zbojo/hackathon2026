using Hackathon.Domain.Cases;

namespace Hackathon.Application.Cases;

/// <summary>Checks the shape of a new scenario. Whether drug ids and terms exist is checked against the knowledge base separately.</summary>
public static class CreateCaseValidator
{
    public const int MaxTitleLength = 120;
    public const int MaxTextLength = 300;
    public const int MaxAge = 120;
    public const int MaxItemsPerList = 50;

    public static readonly IReadOnlySet<string> AllowedSexes = new HashSet<string> { "female", "male" };

    public static IReadOnlyDictionary<string, string[]> Validate(CreateCaseRequest request)
    {
        var errors = new ValidationErrors();
        ValidatePatient(request, errors);
        ValidateMedications(request.Medications ?? [], errors);
        ValidateEvents(request.Events ?? [], errors);
        ValidateLabs(request.Labs ?? [], errors);
        return errors.ToDictionary();
    }

    private static void ValidatePatient(CreateCaseRequest request, ValidationErrors errors)
    {
        errors.RequireText("title", request.Title, MaxTitleLength);
        errors.RequireText("chiefComplaint", request.ChiefComplaint, MaxTextLength);
        errors.AddIf(request.Age is < 0 or > MaxAge, "age", $"Age must be between 0 and {MaxAge}.");
        errors.AddIf(!AllowedSexes.Contains(request.Sex ?? string.Empty), "sex", "Sex must be 'female' or 'male'.");
    }

    private static void ValidateMedications(IReadOnlyList<Medication> medications, ValidationErrors errors)
    {
        errors.RequireCount("medications", medications.Count, minimum: 1);
        for (var i = 0; i < medications.Count; i++)
        {
            var medication = medications[i];
            var key = $"medications[{i}]";
            errors.RequireText($"{key}.drug", medication.Drug, MaxTextLength);
            errors.RequireText($"{key}.drugId", medication.DrugId, MaxTextLength);
            errors.AddIf(medication.Dose?.Length > MaxTextLength, $"{key}.dose", $"Use at most {MaxTextLength} characters.");
            errors.AddIf(medication.End < medication.Start, $"{key}.end", "The end date cannot be before the start date.");
        }
    }

    private static void ValidateEvents(IReadOnlyList<ClinicalEvent> events, ValidationErrors errors)
    {
        errors.RequireCount("events", events.Count, minimum: 1);
        errors.AddIf(
            events.Count > 0 && !events.Any(e => e.IsFinding && !string.IsNullOrWhiteSpace(e.Term)),
            "events",
            "Add at least one symptom or lab finding with a term; the analysis only reads findings that have one.");

        for (var i = 0; i < events.Count; i++)
        {
            var clinicalEvent = events[i];
            var key = $"events[{i}]";
            errors.RequireText($"{key}.description", clinicalEvent.Description, MaxTextLength);
            errors.AddIf(clinicalEvent.Term is { } term && string.IsNullOrWhiteSpace(term), $"{key}.term", "Leave the term empty or pick one.");
        }
    }

    private static void ValidateLabs(IReadOnlyList<LabResult> labs, ValidationErrors errors)
    {
        errors.RequireCount("labs", labs.Count, minimum: 0);
        for (var i = 0; i < labs.Count; i++)
        {
            var lab = labs[i];
            var key = $"labs[{i}]";
            errors.RequireText($"{key}.name", lab.Name, MaxTextLength);
            errors.RequireText($"{key}.unit", lab.Unit, MaxTextLength);
            errors.AddIf(lab.ReferenceLow > lab.ReferenceHigh, $"{key}.referenceLow", "The lower limit cannot be above the upper limit.");
        }
    }
}
