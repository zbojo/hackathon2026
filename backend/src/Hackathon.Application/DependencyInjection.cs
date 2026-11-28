using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.CaseAnalysis.Analyzers;
using Hackathon.Application.Cases;
using Microsoft.Extensions.DependencyInjection;

namespace Hackathon.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IHypothesisAnalyzer, AdverseEffectAnalyzer>();
        services.AddSingleton<IHypothesisAnalyzer, PrescribingCascadeAnalyzer>();
        services.AddSingleton<IHypothesisAnalyzer, InteractionAnalyzer>();
        services.AddSingleton<IHypothesisAnalyzer, AnticholinergicBurdenAnalyzer>();
        services.AddSingleton<IHypothesisAnalyzer, UnreportedSubstanceAnalyzer>();

        services.AddScoped<IClinicalReasoner, EvidenceOnlyReasoner>();
        services.AddScoped<CaseAnalysisService>();
        services.AddScoped<CustomCaseService>();

        return services;
    }
}
