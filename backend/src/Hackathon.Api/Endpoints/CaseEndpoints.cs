using Hackathon.Application.Cases;
using Hackathon.Application.CaseAnalysis;

namespace Hackathon.Api.Endpoints;

public static class CaseEndpoints
{
    public static RouteGroupBuilder MapCaseEndpoints(this RouteGroupBuilder api)
    {
        var cases = api.MapGroup("/cases");

        cases.MapGet("/", async (ICaseRepository repository, CancellationToken ct) =>
            (await repository.ListAsync(ct)).Select(CaseSummary.From));

        cases.MapGet("/{id}", async (string id, ICaseRepository repository, CancellationToken ct) =>
            await repository.FindAsync(id, ct) is { } patientCase
                ? Results.Ok(CaseDetail.From(patientCase))
                : Results.Problem(statusCode: StatusCodes.Status404NotFound, title: $"Case '{id}' not found"));

        cases.MapPost("/{id}/analysis", async (string id, CaseAnalysisService analysis, CancellationToken ct) =>
            await analysis.AnalyzeAsync(id, ct) is { } result
                ? Results.Ok(result)
                : Results.Problem(statusCode: StatusCodes.Status404NotFound, title: $"Case '{id}' not found"));

        return api;
    }
}
