namespace Hackathon.Application.KnowledgeBase;

/// <summary>Look-ups for people writing case files: valid drug ids and MedDRA terms.</summary>
public interface IKnowledgeBaseSearch
{
    Task<IReadOnlyList<DrugSearchResult>> SearchDrugsAsync(string text, int limit, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> SearchTermsAsync(string text, int limit, CancellationToken cancellationToken);
}
