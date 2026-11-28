namespace Hackathon.Application.Cases;

/// <summary>Either the stored case or the reasons it was refused, keyed by field.</summary>
public sealed record CaseCreationResult(CaseDetail? Case, IReadOnlyDictionary<string, string[]> Errors)
{
    public static CaseCreationResult Created(CaseDetail detail) => new(detail, new Dictionary<string, string[]>());

    public static CaseCreationResult Invalid(IReadOnlyDictionary<string, string[]> errors) => new(null, errors);
}
