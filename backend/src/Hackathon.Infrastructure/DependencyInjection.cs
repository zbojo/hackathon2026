using Anthropic;
using Hackathon.Application.CaseAnalysis;
using Hackathon.Application.Cases;
using Hackathon.Application.KnowledgeBase;
using Hackathon.Infrastructure.Cases;
using Hackathon.Infrastructure.KnowledgeBase;
using Hackathon.Infrastructure.Persistence;
using Hackathon.Infrastructure.Persistence.Seeding;
using Hackathon.Infrastructure.Reasoning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hackathon.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Connection string 'Database' is not configured.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddHealthChecks().AddDbContextCheck<AppDbContext>("database");

        services.AddOptions<DataOptions>().Bind(configuration.GetSection(DataOptions.SectionName)).ValidateOnStart();
        services.AddScoped<KnowledgeBaseSeeder>();
        services.AddScoped<DemoCaseLoader>();

        services.AddScoped<IKnowledgeBaseReader, KnowledgeBaseReader>();
        services.AddScoped<IKnowledgeBaseSearch, KnowledgeBaseSearch>();
        services.AddScoped<ICaseRepository, CaseRepository>();

        AddLlmReasoner(services, configuration);

        return services;
    }

    /// <summary>
    /// Replaces the evidence-only reasoner with an LLM when a key is configured: Claude if it has a key, otherwise PERUN.
    /// </summary>
    private static void AddLlmReasoner(IServiceCollection services, IConfiguration configuration)
    {
        var claude = configuration.GetSection(ClaudeOptions.SectionName);
        var perun = configuration.GetSection(PerunOptions.SectionName);

        if (claude[nameof(ClaudeOptions.ApiKey)] is { Length: > 0 } claudeKey)
        {
            services.Configure<ClaudeOptions>(claude);
            services.AddSingleton(new AnthropicClient { ApiKey = claudeKey });
            services.AddSingleton<ILlmJsonClient, ClaudeJsonClient>();
        }
        else if (perun[nameof(PerunOptions.ApiKey)] is { Length: > 0 } perunKey)
        {
            services.Configure<PerunOptions>(perun);
            var options = perun.Get<PerunOptions>() ?? new PerunOptions();
            services.AddHttpClient<ILlmJsonClient, OpenAiCompatibleJsonClient>(http =>
            {
                http.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
                http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", perunKey);
                http.Timeout = TimeSpan.FromSeconds(60);
            });
        }
        else
        {
            return;
        }

        services.AddScoped<IClinicalReasoner, LlmClinicalReasoner>();
    }
}
