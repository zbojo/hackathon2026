using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.CaseAnalysis.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Hackathon.Infrastructure.Reasoning;

/// <summary>
/// Junior names the obvious diagnosis from symptoms alone; House reviews the deterministic evidence and writes
/// the rejection reasons and the verdict. Statuses and scores stay as the engine decided them.
/// If Claude is unavailable the deterministic result is returned unchanged.
/// </summary>
internal sealed class ClaudeClinicalReasoner(AnthropicClient client, IOptions<ClaudeOptions> options, ILogger<ClaudeClinicalReasoner> logger)
    : IClinicalReasoner
{
    private const int MaxOutputTokens = 4000;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<CaseAnalysisResult> ReviewAsync(CaseContext context, CaseAnalysisResult draft, CancellationToken cancellationToken)
    {
        try
        {
            var junior = await AskAsync<JuniorAnswer>(ReasonerPrompts.Junior, JuniorInput(context), JuniorAnswer.Schema, Effort.Low, cancellationToken);
            var withJunior = WithJuniorDiagnosis(context, draft, junior);
            var house = await AskAsync<HouseAnswer>(ReasonerPrompts.House, HouseInput(context, withJunior), HouseAnswer.Schema, Effort.Medium, cancellationToken);
            return WithHouseReview(withJunior, house);
        }
        catch (Exception exception) when (exception is AnthropicException or JsonException or InvalidOperationException)
        {
            logger.LogWarning(exception, "Claude review failed; returning the evidence-only analysis");
            return draft;
        }
    }

    private async Task<T> AskAsync<T>(string system, object input, Dictionary<string, JsonElement> schema, Effort effort, CancellationToken cancellationToken)
    {
        var response = await client.Beta.Messages.Create(new MessageCreateParams
        {
            Model = options.Value.Model,
            MaxTokens = MaxOutputTokens,
            Betas = ["server-side-fallback-2026-07-01"],
            Fallbacks = new Default(),
            System = system,
            OutputConfig = new BetaOutputConfig
            {
                Effort = effort,
                Format = new BetaJsonOutputFormat { Schema = schema },
            },
            Messages = [new BetaUserMessageParam { Content = JsonSerializer.Serialize(input, Json) }],
        }, cancellationToken);

        if (response.StopReason == "refusal")
        {
            throw new InvalidOperationException("Claude declined the request.");
        }

        var text = string.Concat(response.Content.Select(b => b.Value).OfType<BetaTextBlock>().Select(t => t.Text));
        return JsonSerializer.Deserialize<T>(text, Json) ?? throw new JsonException("Claude returned an empty answer.");
    }

    private static object JuniorInput(CaseContext context) => new
    {
        context.Case.Age,
        context.Case.Sex,
        context.Case.ChiefComplaint,
        findings = context.Findings.Select(f => new { date = f.Date, f.Description }),
        labs = context.Case.Labs.Select(l => new { l.Name, l.Value, l.Unit, l.ReferenceLow, l.ReferenceHigh }),
    };

    private static object HouseInput(CaseContext context, CaseAnalysisResult draft) => new
    {
        patient = new { context.Case.Age, context.Case.Sex, context.Case.ChiefComplaint },
        reportedMedications = context.Medications.Select(m => new { m.Drug, m.Dose, start = m.Start, end = m.End }),
        timeline = context.Case.Events.OrderBy(e => e.Date).Select(e => new { date = e.Date, type = e.Type.ToString(), e.Description }),
        juniorsDiagnosis = draft.ObviousHypothesis.Title,
        hypotheses = draft.Hypotheses.Select(h => new
        {
            h.Title,
            kind = h.Kind.ToString(),
            status = h.Status.ToString(),
            h.Score,
            h.ExplainedFindings,
            evidence = h.Evidence.Select(e => $"[{e.Source}] {e.Step}"),
        }),
        draft.QuestionsForPatient,
    };

    /// <summary>Junior's diagnosis becomes the obvious hypothesis and joins the board as a disease to be tested.</summary>
    private static CaseAnalysisResult WithJuniorDiagnosis(CaseContext context, CaseAnalysisResult draft, JuniorAnswer junior)
    {
        var obvious = new ObviousHypothesis(junior.Diagnosis, Math.Clamp(junior.Confidence, 0, 1), junior.Reasoning);
        if (draft.Hypotheses.Any(h => string.Equals(h.Title, junior.Diagnosis, StringComparison.OrdinalIgnoreCase)))
        {
            return draft with { ObviousHypothesis = obvious };
        }

        var confirmed = draft.Hypotheses.FirstOrDefault(h => h.Status == HypothesisStatus.Confirmed);
        var juniorHypothesis = new Hypothesis
        {
            Title = junior.Diagnosis,
            Kind = HypothesisKind.Disease,
            Status = confirmed is null ? HypothesisStatus.Open : HypothesisStatus.Rejected,
            Score = 0,
            RejectionReason = confirmed is null ? null : HypothesisRanker.RejectionReason(context, confirmed),
            Evidence = [new EvidenceStep($"Junior's call from symptoms and labs only: {junior.Reasoning}", EvidenceSource.Junior)],
        };
        return draft with { ObviousHypothesis = obvious, Hypotheses = [juniorHypothesis, .. draft.Hypotheses] };
    }

    private static CaseAnalysisResult WithHouseReview(CaseAnalysisResult draft, HouseAnswer house)
    {
        var reasons = house.DiseaseRejections.ToDictionary(r => r.Title, r => r.Reason, StringComparer.OrdinalIgnoreCase);
        Hypothesis Review(Hypothesis h) =>
            h.Kind == HypothesisKind.Disease && h.Status == HypothesisStatus.Rejected && reasons.TryGetValue(h.Title, out var reason)
                ? h with { RejectionReason = reason }
                : h;

        return draft with
        {
            Hypotheses = draft.Hypotheses.Select(Review).ToList(),
            Verdict = house.Verdict,
        };
    }
}
