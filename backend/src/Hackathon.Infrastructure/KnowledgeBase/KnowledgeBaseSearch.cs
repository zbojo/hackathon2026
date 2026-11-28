using Hackathon.Application.KnowledgeBase;
using Hackathon.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hackathon.Infrastructure.KnowledgeBase;

internal sealed class KnowledgeBaseSearch(AppDbContext db) : IKnowledgeBaseSearch
{
    public async Task<IReadOnlyList<DrugSearchResult>> SearchDrugsAsync(string text, int limit, CancellationToken cancellationToken) =>
        await db.Drugs.AsNoTracking()
            .Where(d => EF.Functions.ILike(d.Name, $"%{text}%"))
            .OrderBy(d => d.Name.Length)
            .Take(limit)
            .Select(d => new DrugSearchResult(d.Id, d.Name, d.AnticholinergicBurden))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> SearchTermsAsync(string text, int limit, CancellationToken cancellationToken) =>
        await db.AdverseEffects.AsNoTracking()
            .Where(e => EF.Functions.ILike(e.Name, $"%{text}%"))
            .OrderBy(e => e.Name.Length)
            .Take(limit)
            .Select(e => e.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlySet<string>> FindExistingDrugIdsAsync(IReadOnlyCollection<string> drugIds, CancellationToken cancellationToken) =>
        (await db.Drugs.AsNoTracking()
            .Where(d => drugIds.Contains(d.Id))
            .Select(d => d.Id)
            .ToListAsync(cancellationToken))
        .ToHashSet();

    public async Task<IReadOnlySet<string>> FindExistingTermsAsync(IReadOnlyCollection<string> terms, CancellationToken cancellationToken)
    {
        var lowerTerms = terms.Select(t => t.ToLowerInvariant()).ToList();
        var existing = await db.AdverseEffects.AsNoTracking()
            .Where(e => lowerTerms.Contains(e.Name.ToLower()))
            .Select(e => e.Name)
            .ToListAsync(cancellationToken);
        return existing.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
}
