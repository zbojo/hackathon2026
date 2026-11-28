using Hackathon.Application.Cases;
using Hackathon.Application.CaseAnalysis;

namespace Hackathon.Api.Endpoints;

public static class CaseEndpoints
{
    public static RouteGroupBuilder MapCaseEndpoints(this RouteGroupBuilder api)
    {
        var cases = api.MapGroup("/cases");

        cases.MapGet("/", async (string? ids, ICaseRepository repository, CancellationToken ct) =>
            (await repository.ListAsync(CustomCaseIds(ids), ct)).Select(CaseSummary.From));

        cases.MapGet("/{id}", async (string id, ICaseRepository repository, CancellationToken ct) =>
            await repository.FindAsync(id, ct) is { } patientCase
                ? Results.Ok(CaseDetail.From(patientCase))
                : CaseNotFound(id));

        cases.MapPost("/", async (CreateCaseRequest request, CustomCaseService service, CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Case is { } created
                ? Results.Created($"/api/cases/{created.Id}", created)
                : Results.ValidationProblem(result.Errors);
        });

        cases.MapDelete("/{id}", async (string id, CustomCaseService service, CancellationToken ct) =>
            await service.DeleteAsync(id, ct) switch
            {
                CaseDeletionResult.Deleted => Results.NoContent(),
                CaseDeletionResult.NotCustom => Results.Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Demo cases cannot be deleted",
                    detail: "Only scenarios created in the app can be deleted."),
                _ => CaseNotFound(id),
            });

        cases.MapPost("/{id}/analysis", async (string id, CaseAnalysisService analysis, CancellationToken ct) =>
            await analysis.AnalyzeAsync(id, ct) is { } result
                ? Results.Ok(result)
                : CaseNotFound(id));

        return api;
    }

    /// <summary>Bounds the comma-separated id list so a long query cannot turn into an expensive lookup.</summary>
    private const int MaxListedCustomCases = 100;

    private static string[] CustomCaseIds(string? ids) =>
        (ids ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Take(MaxListedCustomCases)
            .ToArray();

    private static IResult CaseNotFound(string id) =>
        Results.Problem(statusCode: StatusCodes.Status404NotFound, title: $"Case '{id}' not found");
}
