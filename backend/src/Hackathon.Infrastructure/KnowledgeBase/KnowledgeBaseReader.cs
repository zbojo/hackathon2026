using Hackathon.Application.KnowledgeBase;
using Hackathon.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hackathon.Infrastructure.KnowledgeBase;

internal sealed class KnowledgeBaseReader(AppDbContext db) : IKnowledgeBaseReader
{
    public async Task<KnowledgeSnapshot> LoadAsync(IReadOnlyCollection<string> drugIds, CancellationToken cancellationToken)
    {
        var toxidromes = await db.Toxidromes.AsNoTracking().ToListAsync(cancellationToken);
        var substances = await db.UnreportedSubstances.AsNoTracking().ToListAsync(cancellationToken);
        var relevantDrugIds = drugIds.Concat(substances.Select(s => s.SubstanceId)).Distinct().ToList();

        var drugs = await db.Drugs.AsNoTracking().Where(d => relevantDrugIds.Contains(d.Id)).ToListAsync(cancellationToken);
        var drugEffects = await db.DrugEffects.AsNoTracking().Where(e => relevantDrugIds.Contains(e.DrugId)).ToListAsync(cancellationToken);
        var indications = await db.DrugIndications.AsNoTracking().Where(i => relevantDrugIds.Contains(i.DrugId)).ToListAsync(cancellationToken);
        var interactions = await db.DrugInteractions.AsNoTracking()
            .Where(i => relevantDrugIds.Contains(i.DrugAId) && relevantDrugIds.Contains(i.DrugBId))
            .ToListAsync(cancellationToken);
        var effects = await db.AdverseEffects.AsNoTracking().ToListAsync(cancellationToken);

        return new KnowledgeSnapshot(drugs, effects, drugEffects, indications, interactions, toxidromes, substances);
    }
}
