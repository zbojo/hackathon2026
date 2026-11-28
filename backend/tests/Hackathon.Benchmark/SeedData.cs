using System.IO.Compression;
using Microsoft.VisualBasic.FileIO;

namespace Hackathon.Benchmark;

/// <summary>
/// The knowledge base read straight from data/seed and data/curated, so case generation does not share code with the engine it tests.
/// </summary>
internal sealed class SeedData
{
    public required Dictionary<string, int> AnticholinergicBurden { get; init; }
    public required Dictionary<string, string[]> AtcCodes { get; init; }
    public required ILookup<string, (string Term, double? Frequency)> EffectsByDrug { get; init; }
    public required ILookup<string, string> IndicationsByDrug { get; init; }
    public required HashSet<(string, string)> MajorInteractions { get; init; }
    public required List<Toxidrome> Toxidromes { get; init; }
    public required List<Substance> Substances { get; init; }

    public sealed record Toxidrome(string Id, string[] Symptoms, int MinMatches);

    public sealed record Substance(string Id, string ToxidromeId, string? RequiresDrugClass);

    public bool HasLabel(string drugId) => EffectsByDrug[drugId].Any();

    public bool IsMajorInteraction(string a, string b) =>
        MajorInteractions.Contains(string.CompareOrdinal(a, b) < 0 ? (a, b) : (b, a));

    public static SeedData Load(string dataDirectory)
    {
        string Seed(string name) => Path.Combine(dataDirectory, "seed", name);
        string Curated(string name) => Path.Combine(dataDirectory, "curated", name);

        var terms = Read(Seed("effects.csv.gz")).ToDictionary(r => r["cui"], r => r["name"]);
        var drugs = Read(Seed("drugs.csv.gz")).ToList();

        return new SeedData
        {
            AnticholinergicBurden = drugs.ToDictionary(r => r["id"], r => int.Parse(r["anticholinergic_burden"])),
            AtcCodes = drugs.ToDictionary(r => r["id"], r => r["atc_codes"].Split(';', StringSplitOptions.RemoveEmptyEntries)),
            EffectsByDrug = Read(Seed("drug_effects.csv.gz")).ToLookup(
                r => r["drug_id"],
                r => (terms[r["effect_cui"]], r["frequency"].Length == 0 ? (double?)null : double.Parse(r["frequency"], System.Globalization.CultureInfo.InvariantCulture))),
            IndicationsByDrug = Read(Seed("drug_indications.csv.gz")).ToLookup(r => r["drug_id"], r => terms[r["effect_cui"]]),
            MajorInteractions = Read(Seed("interactions.csv.gz")).Where(r => r["level"] == "Major").Select(r => (r["drug_a"], r["drug_b"])).ToHashSet(),
            Toxidromes = Read(Curated("toxidromes.csv")).Select(r => new Toxidrome(r["id"], r["symptoms"].Split('|'), int.Parse(r["min_matches"]))).ToList(),
            Substances = Read(Curated("unreported_substances.csv"))
                .Select(r => new Substance(r["substance"], r["toxidrome"], r["requires_drug_class"].Length == 0 ? null : r["requires_drug_class"]))
                .ToList(),
        };
    }

    private static IEnumerable<Dictionary<string, string>> Read(string path)
    {
        using Stream stream = path.EndsWith(".gz") ? new GZipStream(File.OpenRead(path), CompressionMode.Decompress) : File.OpenRead(path);
        using var parser = new TextFieldParser(stream) { TextFieldType = FieldType.Delimited, HasFieldsEnclosedInQuotes = true };
        parser.SetDelimiters(",");
        var header = parser.ReadFields()!;
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields()!;
            yield return header.Zip(fields).ToDictionary(p => p.First, p => p.Second);
        }
    }
}
