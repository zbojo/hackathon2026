namespace Hackathon.Application.CaseAnalysis.Model;

/// <summary>What a hurried clinician would conclude; shown first so it can be tested and torn down.</summary>
/// <param name="Confidence">Junior's confidence from 0 to 1; null when no LLM is configured.</param>
public sealed record ObviousHypothesis(string Title, double? Confidence, string? Reasoning);
