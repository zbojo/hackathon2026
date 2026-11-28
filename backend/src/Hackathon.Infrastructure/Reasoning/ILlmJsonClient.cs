using System.Text.Json;

namespace Hackathon.Infrastructure.Reasoning;

/// <summary>One LLM provider that answers a system prompt plus JSON input with JSON matching a schema.</summary>
internal interface ILlmJsonClient
{
    string ProviderName { get; }

    /// <returns>The raw JSON text of the answer.</returns>
    /// <exception cref="LlmUnavailableException">The provider failed, refused or returned no answer.</exception>
    Task<string> AskAsync(string systemPrompt, string userJson, Dictionary<string, JsonElement> schema, ReasoningDepth depth, CancellationToken cancellationToken);
}
