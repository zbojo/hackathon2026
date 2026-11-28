using System.Text.Json;
using System.Text.Json.Serialization;
using Hackathon.Domain.Cases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Hackathon.Infrastructure.Persistence.Seeding;

/// <summary>
/// Replaces the stored demo cases with the JSON files in data/demo-cases, so the files stay the single source of truth.
/// Scenarios users created in the app are kept.
/// </summary>
internal sealed class DemoCaseLoader(AppDbContext db, IOptions<DataOptions> options, ILogger<DemoCaseLoader> logger)
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var directory = Path.Combine(options.Value.Directory, "demo-cases");
        var cases = Directory.Exists(directory)
            ? Directory.EnumerateFiles(directory, "*.json").Order().Select(ReadCase).ToList()
            : [];

        await db.PatientCases.Where(c => c.Origin == CaseOrigin.Demo).ExecuteDeleteAsync(cancellationToken);
        db.PatientCases.AddRange(cases);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Loaded {Count} demo cases from {Directory}", cases.Count, directory);
    }

    private static PatientCase ReadCase(string path) =>
        JsonSerializer.Deserialize<PatientCase>(File.ReadAllText(path), JsonOptions)
        ?? throw new InvalidDataException($"Demo case file {path} is empty.");
}
