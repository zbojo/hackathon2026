namespace Hackathon.Infrastructure.Reasoning;

/// <summary>The LLM could not produce an answer; the analysis falls back to evidence only.</summary>
internal sealed class LlmUnavailableException(string message, Exception? inner = null) : Exception(message, inner);
