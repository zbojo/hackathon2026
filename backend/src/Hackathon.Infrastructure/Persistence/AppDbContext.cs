using Hackathon.Domain.Cases;
using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;

namespace Hackathon.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Drug> Drugs => Set<Drug>();
    public DbSet<AdverseEffect> AdverseEffects => Set<AdverseEffect>();
    public DbSet<DrugEffect> DrugEffects => Set<DrugEffect>();
    public DbSet<DrugIndication> DrugIndications => Set<DrugIndication>();
    public DbSet<DrugInteraction> DrugInteractions => Set<DrugInteraction>();
    public DbSet<Toxidrome> Toxidromes => Set<Toxidrome>();
    public DbSet<UnreportedSubstance> UnreportedSubstances => Set<UnreportedSubstance>();
    public DbSet<PatientCase> PatientCases => Set<PatientCase>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
