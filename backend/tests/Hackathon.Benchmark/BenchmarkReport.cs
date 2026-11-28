using System.Text;
using System.Text.Json;

namespace Hackathon.Benchmark;

internal sealed record BenchmarkReport(int Seed, int Cases, IReadOnlyList<PredictorScore> Predictors)
{
    public string ToMarkdown()
    {
        var causes = Enum.GetValues<CauseType>();
        var text = new StringBuilder();
        text.AppendLine("# Benchmark results").AppendLine();
        text.AppendLine($"{Cases} synthetic patients, {Cases / causes.Length} per hidden-cause type, random seed {Seed}. ");
        text.AppendLine("A guess is correct when it blames every culprit drug of the injected cause. Cells show top-1 / top-3 accuracy.").AppendLine();
        text.AppendLine($"| Method | Overall | {string.Join(" | ", causes)} |");
        text.AppendLine($"|---|---|{string.Concat(causes.Select(_ => "---|"))}");
        foreach (var predictor in Predictors)
        {
            var cells = causes.Select(c => predictor.ByCause[c].Format());
            text.AppendLine($"| {predictor.Name} | {predictor.Overall.Format()} | {string.Join(" | ", cells)} |");
        }

        return text.ToString();
    }

    public string ToJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
}

internal sealed record PredictorScore(string Name, Accuracy Overall, IReadOnlyDictionary<CauseType, Accuracy> ByCause);

internal sealed record Accuracy(int Cases, int Top1, int Top3)
{
    public string Format() => Cases == 0 ? "–" : $"{(double)Top1 / Cases:P0} / {(double)Top3 / Cases:P0}";
}
