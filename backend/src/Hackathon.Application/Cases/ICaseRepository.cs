using Hackathon.Domain.Cases;

namespace Hackathon.Application.Cases;

public interface ICaseRepository
{
    Task<IReadOnlyList<PatientCase>> ListAsync(CancellationToken cancellationToken);

    Task<PatientCase?> FindAsync(string id, CancellationToken cancellationToken);

    Task AddAsync(PatientCase patientCase, CancellationToken cancellationToken);

    Task DeleteAsync(string id, CancellationToken cancellationToken);
}
