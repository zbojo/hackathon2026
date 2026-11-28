using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using Microsoft.Extensions.Options;

namespace Hackathon.Infrastructure.Reasoning;

internal sealed class ClaudeJsonClient(AnthropicClient client, IOptions<ClaudeOptions> options) : ILlmJsonClient
{
    private const int MaxOutputTokens = 4000;

    public string ProviderName => $"Claude ({options.Value.Model})";

    public async Task<string> AskAsync(string systemPrompt, string userJson, Dictionary<string, JsonElement> schema, ReasoningDepth depth, CancellationToken cancellationToken)
    {
        BetaMessage response;
        try
        {
            response = await client.Beta.Messages.Create(new MessageCreateParams
            {
                Model = options.Value.Model,
                MaxTokens = MaxOutputTokens,
                Betas = ["server-side-fallback-2026-07-01"],
                Fallbacks = new Default(),
                System = systemPrompt,
                OutputConfig = new BetaOutputConfig
                {
                    Effort = depth == ReasoningDepth.Quick ? Effort.Low : Effort.Medium,
                    Format = new BetaJsonOutputFormat { Schema = schema },
                },
                Messages = [new BetaUserMessageParam { Content = userJson }],
            }, cancellationToken);
        }
        catch (AnthropicException exception)
        {
            throw new LlmUnavailableException("Claude request failed.", exception);
        }

        if (response.StopReason == "refusal")
        {
            throw new LlmUnavailableException("Claude declined the request.");
        }

        return string.Concat(response.Content.Select(b => b.Value).OfType<BetaTextBlock>().Select(t => t.Text));
    }
}
