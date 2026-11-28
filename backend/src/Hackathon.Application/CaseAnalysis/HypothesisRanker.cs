using Hackathon.Application.CaseAnalysis.Model;
using Hackathon.Domain.Cases;

namespace Hackathon.Application.CaseAnalysis;

/// <summary>
/// Turns the analyzers' hypotheses into a verdict: the strongest drug-related hypothesis is confirmed,
/// weaker ones that explain nothing more are rejected, and the doctors' working diagnoses are tested against it.
/// </summary>
public static class HypothesisRanker
{
    public const double ConfirmationThreshold = 0.45;

    /// <summary>The rejection reason for a disease hypothesis when a drug cause is confirmed; also used for Junior's diagnosis.</summary>
    public static string RejectionReason(CaseContext context, Hypothesis confirmed) => RejectionReasons.ForDisease(context, confirmed);

    public static CaseAnalysisResult Rank(CaseContext context, IEnumerable<Hypothesis> drugHypotheses)
    {
        var ranked = Normalize(drugHypotheses.OrderByDescending(h => h.Score).ToList());
        var confirmed = ranked.FirstOrDefault(h => h.Score >= ConfirmationThreshold && !h.IsContributingFactor);

        var judged = ranked.Select(h => Judge(context, h, confirmed)).ToList();
        var diseases = context.WorkingDiagnoses.Select(d => DiseaseHypothesis(context, d, confirmed)).ToList();
        var obvious = new ObviousHypothesis(context.WorkingDiagnoses.FirstOrDefault()?.Description ?? context.Case.ChiefComplaint, Confidence: null, Reasoning: null);

        var questions = (confirmed?.QuestionsForPatient ?? [])
            .Concat(judged.Where(h => h.Status == HypothesisStatus.Open).SelectMany(h => h.QuestionsForPatient))
            .Distinct()
            .ToList();

        return new CaseAnalysisResult
        {
            ObviousHypothesis = obvious,
            Hypotheses = [.. diseases, .. judged],
            QuestionsForPatient = questions,
        };
    }

    /// <summary>
    /// Analyzers add weighted bonuses that can pass 1. Dividing by the top score when it does keeps every score
    /// within 0..1 and keeps the order, so a weaker hypothesis never shows the same 100 % as the winner.
    /// </summary>
    private static List<Hypothesis> Normalize(List<Hypothesis> ranked)
    {
        var top = ranked.Count == 0 ? 1 : Math.Max(1, ranked[0].Score);
        return ranked.Select(h => h with { Score = Math.Max(0, h.Score / top) }).ToList();
    }

    private static Hypothesis Judge(CaseContext context, Hypothesis hypothesis, Hypothesis? confirmed)
    {
        if (confirmed is null)
        {
            return hypothesis;
        }

        if (ReferenceEquals(hypothesis, confirmed))
        {
            return hypothesis with { Status = HypothesisStatus.Confirmed };
        }

        if (hypothesis.IsContributingFactor)
        {
            return hypothesis;
        }

        var addsNothing = hypothesis.ExplainedFindings.All(f => confirmed.ExplainedFindings.Contains(f, StringComparer.OrdinalIgnoreCase));
        return addsNothing
            ? hypothesis with
            {
                Status = HypothesisStatus.Rejected,
                RejectionReason = RejectionReasons.ForDrugHypothesis(context, hypothesis, confirmed),
            }
            : hypothesis;
    }

    private static Hypothesis DiseaseHypothesis(CaseContext context, ClinicalEvent diagnosis, Hypothesis? confirmed)
    {
        var hypothesis = new Hypothesis
        {
            Title = diagnosis.Description,
            Kind = HypothesisKind.Disease,
            Score = 0,
            Evidence = [new($"Working diagnosis recorded {diagnosis.Date:yyyy-MM-dd}", EvidenceSource.Timeline, $"event:diagnosis:{diagnosis.Date:yyyy-MM-dd}")],
        };

        return confirmed is null
            ? hypothesis
            : hypothesis with { Status = HypothesisStatus.Rejected, RejectionReason = RejectionReason(context, confirmed) };
    }
}
