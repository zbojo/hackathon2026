using Hackathon.Application.KnowledgeBase;

namespace Hackathon.Api.Endpoints;

public static class KnowledgeBaseEndpoints
{
    private const int SearchLimit = 20;

    public static RouteGroupBuilder MapKnowledgeBaseEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/drugs", (string search, IKnowledgeBaseSearch knowledgeBase, CancellationToken ct) =>
            knowledgeBase.SearchDrugsAsync(search, SearchLimit, ct));

        api.MapGet("/terms", (string search, IKnowledgeBaseSearch knowledgeBase, CancellationToken ct) =>
            knowledgeBase.SearchTermsAsync(search, SearchLimit, ct));

        return api;
    }
}
