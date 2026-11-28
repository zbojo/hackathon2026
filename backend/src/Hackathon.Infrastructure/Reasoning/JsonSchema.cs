using System.Text.Json;

namespace Hackathon.Infrastructure.Reasoning;

internal static class JsonSchema
{
    /// <summary>A strict object schema where every listed property is required.</summary>
    public static Dictionary<string, JsonElement> Object(object properties)
    {
        var propertyElement = JsonSerializer.SerializeToElement(properties);
        return new Dictionary<string, JsonElement>
        {
            ["type"] = JsonSerializer.SerializeToElement("object"),
            ["properties"] = propertyElement,
            ["required"] = JsonSerializer.SerializeToElement(propertyElement.EnumerateObject().Select(p => p.Name)),
            ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
        };
    }
}
