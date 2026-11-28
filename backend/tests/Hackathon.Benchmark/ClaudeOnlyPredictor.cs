using System.Text.Json;
using Anthropic;
using Anthropic.Models.Beta.Messages;
using Hackathon.Application.CaseAnalysis;

namespace Hackathon.Benchmark;

/// <summary>Baseline: Claude alone, with the same case data and no knowledge base.</summary>
internal sealed class ClaudeOnlyPredictor(AnthropicClient client, string model) : ICulpritPredictor
{
    private const string Prompt = """
        You are a clinician. Given a patient's reported medications and timeline, name up to three hypotheses for the cause
        of the findings, best first. Each hypothesis lists the culprit drug or substance ids (lower-case, words joined by '-',
        for example "st-john-s-wort"). A substance the patient did not report may be a culprit.
        """;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private static readonly Dictionary<string, JsonElement> Schema = new()
    {
        ["type"] = JsonSerializer.SerializeToElement("object"),
        ["properties"] = JsonSerializer.SerializeToElement(new
        {
            hypotheses = new { type = "array", items = new { type = "array", items = new { type = "string" } } },
        }),
        ["required"] = JsonSerializer.SerializeToElement(new[] { "hypotheses" }),
        ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
    };

    public string Name => $"Baseline: {model} alone";

    public async Task<IReadOnlyList<IReadOnlySet<string>>> PredictAsync(CaseContext context, CancellationToken cancellationToken)
    {
        var input = new
        {
            context.Case.Age,
            context.Case.Sex,
            medications = context.Medications.Select(m => new { id = m.DrugId, start = m.Start }),
            timeline = context.Case.Events.OrderBy(e => e.Date).Select(e => new { date = e.Date, type = e.Type.ToString(), e.Description }),
        };

        var response = await client.Beta.Messages.Create(new MessageCreateParams
        {
            Model = model,
            MaxTokens = 4000,
            Betas = ["server-side-fallback-2026-07-01"],
            Fallbacks = new Default(),
            System = Prompt,
            OutputConfig = new BetaOutputConfig { Effort = Effort.Medium, Format = new BetaJsonOutputFormat { Schema = Schema } },
            Messages = [new BetaUserMessageParam { Content = JsonSerializer.Serialize(input, Json) }],
        }, cancellationToken);

        var text = string.Concat(response.Content.Select(b => b.Value).OfType<BetaTextBlock>().Select(t => t.Text));
        var answer = JsonSerializer.Deserialize<Answer>(text, Json);
        return answer?.Hypotheses.Select(h => (IReadOnlySet<string>)h.ToHashSet()).ToList() ?? [];
    }

    private sealed record Answer(List<List<string>> Hypotheses);
}
