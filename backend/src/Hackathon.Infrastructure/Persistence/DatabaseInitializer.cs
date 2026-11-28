using Hackathon.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hackathon.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>Applies migrations, seeds the knowledge base when empty and reloads the demo cases.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;

        await provider.GetRequiredService<AppDbContext>().Database.MigrateAsync(cancellationToken);
        await provider.GetRequiredService<KnowledgeBaseSeeder>().SeedAsync(cancellationToken);
        await provider.GetRequiredService<DemoCaseLoader>().LoadAsync(cancellationToken);
    }
}
