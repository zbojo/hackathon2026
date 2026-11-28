using Hackathon.Domain.Cases;

namespace Hackathon.Application.Cases;

public interface ICaseRepository
{
    /// <summary>
    /// All demo cases plus the custom cases named in <paramref name="customCaseIds"/>: each browser lists only the
    /// scenarios it created, so nobody else's scenario shows up on a public deployment.
    /// </summary>
    Task<IReadOnlyList<PatientCase>> ListAsync(IReadOnlyCollection<string> customCaseIds, CancellationToken cancellationToken);

    Task<PatientCase?> FindAsync(string id, CancellationToken cancellationToken);

    Task AddAsync(PatientCase patientCase, CancellationToken cancellationToken);

    Task DeleteAsync(string id, CancellationToken cancellationToken);
}
