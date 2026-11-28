using System.Text.Json;

namespace Hackathon.Infrastructure.Reasoning;

internal sealed record JuniorAnswer(string Diagnosis, double Confidence, string Reasoning)
{
    public static Dictionary<string, JsonElement> Schema { get; } = JsonSchema.Object(new
    {
        diagnosis = new { type = "string" },
        confidence = new { type = "number", description = "0 to 1" },
        reasoning = new { type = "string" },
    });
}
