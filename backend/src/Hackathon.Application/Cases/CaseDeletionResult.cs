namespace Hackathon.Application.Cases;

public enum CaseDeletionResult
{
    Deleted,
    NotFound,

    /// <summary>Demo cases come from data/demo-cases and cannot be deleted from the app.</summary>
    NotCustom,
}
