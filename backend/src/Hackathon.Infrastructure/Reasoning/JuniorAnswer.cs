using System.Text.Json;

namespace Hackathon.Infrastructure.Reasoning;

internal sealed record JuniorAnswer(string Diagnosis, string Reasoning)
{
    public static Dictionary<string, JsonElement> Schema { get; } = JsonSchema.Object(new
    {
        diagnosis = new { type = "string" },
        reasoning = new { type = "string" },
    });
}
