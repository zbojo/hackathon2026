using Hackathon.Application.Cases;
using Hackathon.Application.KnowledgeBase;
using Hackathon.Infrastructure.Cases;
using Hackathon.Infrastructure.KnowledgeBase;
using Hackathon.Infrastructure.Persistence;
using Hackathon.Infrastructure.Persistence.Seeding;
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

        return services;
    }
}
