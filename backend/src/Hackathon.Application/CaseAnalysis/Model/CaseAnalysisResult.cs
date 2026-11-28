namespace Hackathon.Application.CaseAnalysis.Model;

public sealed record CaseAnalysisResult
{
    public const string DecisionSupportDisclaimer = "Decision support on synthetic data, not a medical diagnosis.";

    public required ObviousHypothesis ObviousHypothesis { get; init; }
    public required IReadOnlyList<Hypothesis> Hypotheses { get; init; }
    public required IReadOnlyList<string> QuestionsForPatient { get; init; }
    public string? Verdict { get; init; }
    public string Disclaimer { get; init; } = DecisionSupportDisclaimer;
}
