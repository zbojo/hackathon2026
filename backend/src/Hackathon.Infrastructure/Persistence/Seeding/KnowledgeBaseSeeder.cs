using System.Security.Cryptography;
using System.Text;
using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using NpgsqlTypes;

namespace Hackathon.Infrastructure.Persistence.Seeding;

/// <summary>
/// Loads the drug knowledge base from data/seed and data/curated using PostgreSQL COPY.
/// Reloads everything when the files change and does nothing otherwise, so restarts stay fast.
/// </summary>
internal sealed class KnowledgeBaseSeeder(AppDbContext db, IOptions<DataOptions> options, ILogger<KnowledgeBaseSeeder> logger)
{
    private string SeedFile(string name) => Path.Combine(options.Value.Directory, "seed", name);
    private string CuratedFile(string name) => Path.Combine(options.Value.Directory, "curated", name);

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var fingerprint = await SeedFingerprintAsync(cancellationToken);
        var state = await db.Set<SeedState>().FindAsync([SeedState.SingletonId], cancellationToken);
        if (state?.Fingerprint == fingerprint)
        {
            return;
        }

        logger.LogInformation("Seeding the drug knowledge base from {Directory}", options.Value.Directory);
        var connection = (NpgsqlConnection)db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            "TRUNCATE drugs, effects, drug_effects, drug_indications, drug_interactions, toxidromes, unreported_substances RESTART IDENTITY",
            cancellationToken);

        await CopyAsync(connection, "drugs (id, name, atc_codes, anticholinergic_burden)", SeedFile("drugs.csv.gz"), cancellationToken,
            r => [
                Text(r["id"]), Text(r["name"]),
                (r["atc_codes"].Split(';', StringSplitOptions.RemoveEmptyEntries), NpgsqlDbType.Array | NpgsqlDbType.Text),
                (int.Parse(r["anticholinergic_burden"]), NpgsqlDbType.Integer),
            ]);
        await CopyAsync(connection, "effects (cui, name)", SeedFile("effects.csv.gz"), cancellationToken,
            r => [Text(r["cui"]), Text(r["name"])]);
        await CopyAsync(connection, "drug_effects (drug_id, effect_cui, frequency)", SeedFile("drug_effects.csv.gz"), cancellationToken,
            r => [
                Text(r["drug_id"]), Text(r["effect_cui"]),
                (r["frequency"].Length == 0 ? DBNull.Value : double.Parse(r["frequency"], System.Globalization.CultureInfo.InvariantCulture), NpgsqlDbType.Double),
            ]);
        await CopyAsync(connection, "drug_indications (drug_id, effect_cui)", SeedFile("drug_indications.csv.gz"), cancellationToken,
            r => [Text(r["drug_id"]), Text(r["effect_cui"])]);
        await CopyAsync(connection, "drug_interactions (drug_a, drug_b, level)", SeedFile("interactions.csv.gz"), cancellationToken,
            r => [Text(r["drug_a"]), Text(r["drug_b"]), ((int)Enum.Parse<InteractionLevel>(r["level"]), NpgsqlDbType.Integer)]);
        await CopyAsync(connection, "toxidromes (id, name, symptoms, min_matches, reference)", CuratedFile("toxidromes.csv"), cancellationToken,
            r => [
                Text(r["id"]), Text(r["name"]),
                (r["symptoms"].Split('|'), NpgsqlDbType.Array | NpgsqlDbType.Text),
                (int.Parse(r["min_matches"]), NpgsqlDbType.Integer), Text(r["reference"]),
            ]);
        await CopyAsync(connection,
            "unreported_substances (substance_id, display_name, toxidrome_id, requires_drug_class, mechanism, question, reference)",
            CuratedFile("unreported_substances.csv"), cancellationToken,
            r => [
                Text(r["substance"]), Text(r["display_name"]), Text(r["toxidrome"]),
                (r["requires_drug_class"].Length == 0 ? DBNull.Value : r["requires_drug_class"], NpgsqlDbType.Text),
                Text(r["mechanism"]), Text(r["question"]), Text(r["reference"]),
            ]);

        if (state is null)
        {
            db.Add(new SeedState { Fingerprint = fingerprint });
        }
        else
        {
            state.Fingerprint = fingerprint;
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<string> SeedFingerprintAsync(CancellationToken cancellationToken)
    {
        var files = Directory.EnumerateFiles(Path.Combine(options.Value.Directory, "seed"))
            .Concat(Directory.EnumerateFiles(Path.Combine(options.Value.Directory, "curated"), "*.csv"))
            .Order(StringComparer.Ordinal);

        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var file in files)
        {
            hash.AppendData(Encoding.UTF8.GetBytes(Path.GetFileName(file)));
            hash.AppendData(await File.ReadAllBytesAsync(file, cancellationToken));
        }

        return Convert.ToHexString(hash.GetHashAndReset());
    }

    private static (object Value, NpgsqlDbType Type) Text(string value) => (value, NpgsqlDbType.Text);

    private async Task CopyAsync(
        NpgsqlConnection connection,
        string target,
        string path,
        CancellationToken cancellationToken,
        Func<IReadOnlyDictionary<string, string>, (object Value, NpgsqlDbType Type)[]> toColumns)
    {
        await using var writer = await connection.BeginBinaryImportAsync($"COPY {target} FROM STDIN (FORMAT BINARY)", cancellationToken);
        var rows = 0;
        foreach (var record in CsvFile.ReadRecords(path))
        {
            await writer.StartRowAsync(cancellationToken);
            foreach (var (value, type) in toColumns(record))
            {
                await writer.WriteAsync(value, type, cancellationToken);
            }

            rows++;
        }

        await writer.CompleteAsync(cancellationToken);
        logger.LogInformation("Seeded {Rows} rows into {Table}", rows, target[..target.IndexOf(' ')]);
    }
}
