namespace Hackathon.Infrastructure.Reasoning;

/// <summary>The OpenAI-compatible API of the PERUN supercomputer (TU Košice), provided for Hackathon 2026.</summary>
public sealed class PerunOptions
{
    public const string SectionName = "Perun";

    /// <summary>Personal or team key; when empty PERUN is not used.</summary>
    public string? ApiKey { get; init; }

    public string BaseUrl { get; init; } = "https://api.telit-hackathon2026.com/v1/";

    /// <summary>gpt-oss-120b answered fastest in our tests and counts half against the token budget.</summary>
    public string Model { get; init; } = "gpt-oss-120b";
}
