namespace Hackathon.Domain.Cases;

public enum CaseOrigin
{
    /// <summary>Loaded from data/demo-cases; replaced on every start.</summary>
    Demo,

    /// <summary>Created by a user in the app; kept across restarts.</summary>
    Custom,
}
