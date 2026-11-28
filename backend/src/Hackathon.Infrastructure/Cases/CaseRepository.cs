using Hackathon.Application.Cases;
using Hackathon.Domain.Cases;
using Hackathon.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hackathon.Infrastructure.Cases;

internal sealed class CaseRepository(AppDbContext db) : ICaseRepository
{
    public async Task<IReadOnlyList<PatientCase>> ListAsync(IReadOnlyCollection<string> customCaseIds, CancellationToken cancellationToken) =>
        await db.PatientCases.AsNoTracking()
            .Where(c => c.Origin == CaseOrigin.Demo || customCaseIds.Contains(c.Id))
            .OrderBy(c => c.Title)
            .ToListAsync(cancellationToken);

    public Task<PatientCase?> FindAsync(string id, CancellationToken cancellationToken) =>
        db.PatientCases.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(PatientCase patientCase, CancellationToken cancellationToken)
    {
        db.PatientCases.Add(patientCase);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(string id, CancellationToken cancellationToken) =>
        db.PatientCases.Where(c => c.Id == id).ExecuteDeleteAsync(cancellationToken);
}
