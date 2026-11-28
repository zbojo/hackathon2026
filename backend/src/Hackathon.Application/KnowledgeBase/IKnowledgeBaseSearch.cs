namespace Hackathon.Application.KnowledgeBase;

/// <summary>Look-ups for people writing case files: valid drug ids and MedDRA terms.</summary>
public interface IKnowledgeBaseSearch
{
    Task<IReadOnlyList<DrugSearchResult>> SearchDrugsAsync(string text, int limit, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> SearchTermsAsync(string text, int limit, CancellationToken cancellationToken);

    /// <summary>Returns the subset of <paramref name="drugIds"/> that exist in the knowledge base.</summary>
    Task<IReadOnlySet<string>> FindExistingDrugIdsAsync(IReadOnlyCollection<string> drugIds, CancellationToken cancellationToken);

    /// <summary>Returns the subset of <paramref name="terms"/> that exist, compared case-insensitively like the analysis does.</summary>
    Task<IReadOnlySet<string>> FindExistingTermsAsync(IReadOnlyCollection<string> terms, CancellationToken cancellationToken);
}
