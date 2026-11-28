using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.Cases;

namespace Hackathon.Application.Cases;

/// <summary>Creates and deletes the scenarios users write in the app.</summary>
public sealed class CustomCaseService(ICaseRepository cases, IKnowledgeBaseSearch knowledgeBase)
{
    public const string IdPrefix = "custom-";

    public async Task<CaseCreationResult> CreateAsync(CreateCaseRequest request, CancellationToken cancellationToken)
    {
        var shapeErrors = CreateCaseValidator.Validate(request);
        if (shapeErrors.Count > 0)
        {
            return CaseCreationResult.Invalid(shapeErrors);
        }

        var knowledgeErrors = await FindUnknownKnowledgeAsync(request, cancellationToken);
        if (!knowledgeErrors.IsEmpty)
        {
            return CaseCreationResult.Invalid(knowledgeErrors.ToDictionary());
        }

        var patientCase = ToPatientCase(request);
        await cases.AddAsync(patientCase, cancellationToken);
        return CaseCreationResult.Created(CaseDetail.From(patientCase));
    }

    public async Task<CaseDeletionResult> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var patientCase = await cases.FindAsync(id, cancellationToken);
        if (patientCase is null)
        {
            return CaseDeletionResult.NotFound;
        }
        if (!patientCase.IsCustom)
        {
            return CaseDeletionResult.NotCustom;
        }

        await cases.DeleteAsync(id, cancellationToken);
        return CaseDeletionResult.Deleted;
    }

    private async Task<ValidationErrors> FindUnknownKnowledgeAsync(CreateCaseRequest request, CancellationToken cancellationToken)
    {
        var drugIds = request.Medications.Select(m => m.DrugId.Trim()).Distinct().ToList();
        var terms = request.Events.Where(e => e.Term is not null).Select(e => e.Term!.Trim()).Distinct().ToList();
        var knownDrugIds = await knowledgeBase.FindExistingDrugIdsAsync(drugIds, cancellationToken);
        var knownTerms = await knowledgeBase.FindExistingTermsAsync(terms, cancellationToken);

        var errors = new ValidationErrors();
        for (var i = 0; i < request.Medications.Count; i++)
        {
            var drugId = request.Medications[i].DrugId.Trim();
            errors.AddIf(!knownDrugIds.Contains(drugId), $"medications[{i}].drugId", $"Unknown drug '{drugId}'. Pick a drug from the search.");
        }
        for (var i = 0; i < request.Events.Count; i++)
        {
            var term = request.Events[i].Term?.Trim();
            errors.AddIf(term is not null && !knownTerms.Contains(term), $"events[{i}].term", $"Unknown term '{term}'. Pick a term from the search.");
        }
        return errors;
    }

    private static PatientCase ToPatientCase(CreateCaseRequest request) => new()
    {
        // A full GUID: the id is what lets its creator find the scenario again, so it must not be guessable.
        Id = IdPrefix + Guid.NewGuid().ToString("N"),
        Title = request.Title.Trim(),
        Age = request.Age,
        Sex = request.Sex,
        ChiefComplaint = request.ChiefComplaint.Trim(),
        Medications = request.Medications.Select(m => m with { Drug = m.Drug.Trim(), DrugId = m.DrugId.Trim(), Dose = m.Dose?.Trim() }).ToList(),
        Events = request.Events.Select(e => e with { Description = e.Description.Trim(), Term = e.Term?.Trim() }).ToList(),
        Labs = (request.Labs ?? []).Select(l => l with { Name = l.Name.Trim(), Unit = l.Unit.Trim() }).ToList(),
        Origin = CaseOrigin.Custom,
    };
}
