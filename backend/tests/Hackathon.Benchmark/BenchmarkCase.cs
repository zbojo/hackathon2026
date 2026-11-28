using Hackathon.Domain.Cases;

namespace Hackathon.Benchmark;

/// <param name="ExpectedCulprits">A hypothesis is correct when it blames all of these drugs.</param>
internal sealed record BenchmarkCase(PatientCase Case, CauseType Cause, IReadOnlySet<string> ExpectedCulprits);
