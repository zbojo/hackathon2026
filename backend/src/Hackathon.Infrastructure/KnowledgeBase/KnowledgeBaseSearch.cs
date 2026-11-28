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
}
