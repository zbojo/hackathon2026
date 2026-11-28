using Hackathon.Domain.Cases;

namespace Hackathon.Application.Cases;

public sealed record CaseSummary(string Id, string Title, int Age, string Sex, string ChiefComplaint, bool IsCustom)
{
    public static CaseSummary From(PatientCase c) => new(c.Id, c.Title, c.Age, c.Sex, c.ChiefComplaint, c.IsCustom);
}
