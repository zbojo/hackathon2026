namespace Hackathon.Infrastructure.Reasoning;

public sealed class ClaudeOptions
{
    public const string SectionName = "Claude";

    /// <summary>Anthropic API key; when empty the analysis runs without the LLM layer.</summary>
    public string? ApiKey { get; init; }

    public string Model { get; init; } = "claude-opus-5-5";
}
