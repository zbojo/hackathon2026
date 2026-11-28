using Anthropic;
using Hackathon.Application;
using Hackathon.Application.CaseAnalysis;
using Hackathon.Benchmark;
using Hackathon.Infrastructure;
using Hackathon.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Usage: dotnet run --project tests/Hackathon.Benchmark [-- --with-claude-baseline]
// Needs ConnectionStrings__Database and Data__Directory; Claude__ApiKey only for the Claude baseline.
const int RandomSeed = 2026;
const int CasesPerCause = 25;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
using var host = builder.Build();

var cancellationToken = CancellationToken.None;
var verbose = args.Contains("--verbose");
await host.Services.InitializeDatabaseAsync(cancellationToken);

var dataDirectory = builder.Configuration["Data:Directory"] ?? throw new InvalidOperationException("Data:Directory is not configured.");
var cases = new CaseGenerator(SeedData.Load(dataDirectory), new Random(RandomSeed)).Generate(CasesPerCause).ToList();

await using var scope = host.Services.CreateAsyncScope();
var analysis = scope.ServiceProvider.GetRequiredService<CaseAnalysisService>();

var predictors = new List<ICulpritPredictor> { new EnginePredictor(analysis), new NewestDrugPredictor() };
if (args.Contains("--with-claude-baseline"))
{
    var apiKey = builder.Configuration["Claude:ApiKey"] ?? throw new InvalidOperationException("Claude:ApiKey is needed for the Claude baseline.");
    predictors.Add(new ClaudeOnlyPredictor(new AnthropicClient { ApiKey = apiKey }, builder.Configuration["Claude:Model"] ?? "claude-opus-5-5"));
}

var contexts = new List<(BenchmarkCase Case, CaseContext Context)>();
foreach (var benchmarkCase in cases)
{
    contexts.Add((benchmarkCase, await analysis.BuildContextAsync(benchmarkCase.Case, cancellationToken)));
}

var scores = new List<PredictorScore>();
foreach (var predictor in predictors)
{
    var outcomes = new List<(CauseType Cause, bool Top1, bool Top3)>();
    foreach (var (benchmarkCase, context) in contexts)
    {
        var guesses = await predictor.PredictAsync(context, cancellationToken);
        bool Correct(IReadOnlySet<string> guess) => benchmarkCase.ExpectedCulprits.IsSubsetOf(guess);
        outcomes.Add((benchmarkCase.Cause, guesses.Take(1).Any(Correct), guesses.Take(3).Any(Correct)));
        if (verbose && predictor is EnginePredictor && !guesses.Take(1).Any(Correct))
        {
            PrintMiss(benchmarkCase, analysis.AnalyzeDeterministically(context));
        }
    }

    Accuracy Score(IEnumerable<(CauseType Cause, bool Top1, bool Top3)> subset)
    {
        var list = subset.ToList();
        return new Accuracy(list.Count, list.Count(o => o.Top1), list.Count(o => o.Top3));
    }

    scores.Add(new PredictorScore(
        predictor.Name,
        Score(outcomes),
        Enum.GetValues<CauseType>().ToDictionary(c => c, c => Score(outcomes.Where(o => o.Cause == c)))));
}

var report = new BenchmarkReport(RandomSeed, cases.Count, scores);
var outputDirectory = Path.Combine(dataDirectory, "..", "benchmark");
Directory.CreateDirectory(outputDirectory);
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "results.md"), report.ToMarkdown(), cancellationToken);
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "results.json"), report.ToJson(), cancellationToken);
Console.WriteLine(report.ToMarkdown());

static void PrintMiss(BenchmarkCase benchmarkCase, Hackathon.Application.CaseAnalysis.Model.CaseAnalysisResult result)
{
    Console.WriteLine($"MISS {benchmarkCase.Case.Id}: expected {string.Join("+", benchmarkCase.ExpectedCulprits)}");
    foreach (var h in result.Hypotheses.Where(h => h.Kind != Hackathon.Application.CaseAnalysis.Model.HypothesisKind.Disease).OrderByDescending(h => h.Score).Take(4))
    {
        Console.WriteLine($"    {h.Score:0.00} {h.Status,-9} {h.Title}");
    }
}
