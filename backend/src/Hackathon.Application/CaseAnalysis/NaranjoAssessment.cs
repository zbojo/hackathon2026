using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.Application.CaseAnalysis;

/// <summary>
/// Naranjo adverse drug reaction probability scale (Naranjo CA et al., Clin Pharmacol Ther 1981;30:239-45),
/// answering only the questions our data can answer; the rest count as "do not know" (0 points).
/// </summary>
public sealed record NaranjoAssessment(int Score, IReadOnlyList<string> Answers)
{
    public const int MaximumAnswerableScore = 6;

    public string Category => Score switch
    {
        >= 9 => "definite",
        >= 5 => "probable",
        >= 1 => "possible",
        _ => "doubtful",
    };

    /// <summary>Score scaled to 0..1 against what our data can reach.</summary>
    public double Normalized => Math.Clamp((double)Score / MaximumAnswerableScore, 0, 1);

    public EvidenceStep ToEvidence() =>
        new($"Naranjo score {Score} ({Category}): {string.Join(", ", Answers)}", EvidenceSource.Naranjo);

    public static NaranjoAssessment Assess(bool reactionIsLabelled, OnsetTiming timing, bool otherDrugsExplainIt, bool objectiveLabEvidence)
    {
        var answers = new List<string>();
        var score = 0;

        if (reactionIsLabelled)
        {
            score += 1;
            answers.Add("known reaction +1");
        }

        switch (timing)
        {
            case OnsetTiming.AfterStart:
                score += 2;
                answers.Add("onset after start +2");
                break;
            case OnsetTiming.BeforeStart:
                score -= 1;
                answers.Add("onset before start -1");
                break;
        }

        score += otherDrugsExplainIt ? -1 : 2;
        answers.Add(otherDrugsExplainIt ? "other reported drugs could explain it -1" : "no other reported drug explains it +2");

        if (objectiveLabEvidence)
        {
            score += 1;
            answers.Add("objective lab evidence +1");
        }

        return new NaranjoAssessment(score, answers);
    }
}
