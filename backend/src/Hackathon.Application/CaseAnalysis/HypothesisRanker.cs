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
    public static string RejectionReason(CaseContext context, Hypothesis confirmed)
    {
        var explained = confirmed.ExplainedFindings.Count;
        return $"\"{confirmed.Title}\" explains {explained} of {context.Findings.Count} findings with sourced evidence; "
               + "the working diagnosis was made without considering medication as the cause.";
    }

    public static CaseAnalysisResult Rank(CaseContext context, IEnumerable<Hypothesis> drugHypotheses)
    {
        var ranked = drugHypotheses.OrderByDescending(h => h.Score).ToList();
        var confirmed = ranked.FirstOrDefault(h => h.Score >= ConfirmationThreshold);

        var judged = ranked.Select(h => Judge(h, confirmed)).ToList();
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

    /// <summary>Analyzers add weighted bonuses that can pass 1; the score shown to people stays within 0..1.</summary>
    private static Hypothesis Judge(Hypothesis hypothesis, Hypothesis? confirmed) =>
        JudgeStatus(hypothesis, confirmed) with { Score = Math.Clamp(hypothesis.Score, 0, 1) };

    private static Hypothesis JudgeStatus(Hypothesis hypothesis, Hypothesis? confirmed)
    {
        if (confirmed is null)
        {
            return hypothesis;
        }

        if (ReferenceEquals(hypothesis, confirmed))
        {
            return hypothesis with { Status = HypothesisStatus.Confirmed };
        }

        var addsNothing = hypothesis.ExplainedFindings.All(f => confirmed.ExplainedFindings.Contains(f, StringComparer.OrdinalIgnoreCase));
        return addsNothing
            ? hypothesis with
            {
                Status = HypothesisStatus.Rejected,
                RejectionReason = $"Explains nothing that \"{confirmed.Title}\" does not already explain, with weaker evidence ({hypothesis.Score:0.00} vs {confirmed.Score:0.00}).",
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
