using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace Hackathon.Infrastructure.Reasoning;

/// <summary>Chat completions on an OpenAI-compatible endpoint (here PERUN) with a strict JSON schema response format.</summary>
internal sealed class OpenAiCompatibleJsonClient(HttpClient http, IOptions<PerunOptions> options) : ILlmJsonClient
{
    private const int MaxOutputTokens = 4000;

    public string ProviderName => $"PERUN ({options.Value.Model})";

    public async Task<string> AskAsync(string systemPrompt, string userJson, Dictionary<string, JsonElement> schema, ReasoningDepth depth, CancellationToken cancellationToken)
    {
        var request = new ChatRequest(
            options.Value.Model,
            [new ChatMessage("system", systemPrompt), new ChatMessage("user", userJson)],
            new ResponseFormat("json_schema", new JsonSchemaFormat("answer", Strict: true, schema)),
            MaxOutputTokens,
            depth == ReasoningDepth.Quick ? "low" : "medium");

        try
        {
            using var response = await http.PostAsJsonAsync("chat/completions", request, cancellationToken);
            response.EnsureSuccessStatusCode();
            var completion = await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken);
            return completion?.Choices.FirstOrDefault()?.Message.Content
                   ?? throw new LlmUnavailableException("PERUN returned no answer.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            throw new LlmUnavailableException("PERUN request failed.", exception);
        }
    }

    private sealed record ChatRequest(
        string Model,
        IReadOnlyList<ChatMessage> Messages,
        [property: JsonPropertyName("response_format")] ResponseFormat ResponseFormat,
        [property: JsonPropertyName("max_tokens")] int MaxTokens,
        [property: JsonPropertyName("reasoning_effort")] string ReasoningEffort);

    private sealed record ChatMessage(string Role, string Content);

    private sealed record ResponseFormat(string Type, [property: JsonPropertyName("json_schema")] JsonSchemaFormat JsonSchema);

    private sealed record JsonSchemaFormat(string Name, bool Strict, Dictionary<string, JsonElement> Schema);

    private sealed record ChatResponse(IReadOnlyList<ChatChoice> Choices);

    private sealed record ChatChoice(ChatMessage Message);
}
