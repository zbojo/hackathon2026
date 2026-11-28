namespace Hackathon.Infrastructure.Reasoning;

/// <summary>How much the model should think before answering; each client maps it to its own setting.</summary>
internal enum ReasoningDepth
{
    Quick,
    Careful,
}
