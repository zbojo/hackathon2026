using System.Text.Json;

namespace Hackathon.Infrastructure.Reasoning;

internal sealed record HouseAnswer(string Verdict, IReadOnlyList<DiseaseRejection> DiseaseRejections)
{
    public static Dictionary<string, JsonElement> Schema { get; } = JsonSchema.Object(new
    {
        verdict = new { type = "string" },
        diseaseRejections = new
        {
            type = "array",
            items = new
            {
                type = "object",
                properties = new { title = new { type = "string" }, reason = new { type = "string" } },
                required = new[] { "title", "reason" },
                additionalProperties = false,
            },
        },
    });
}
