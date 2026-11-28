using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hackathon.Infrastructure.Persistence.Configurations;

internal sealed class ToxidromeConfiguration : IEntityTypeConfiguration<Toxidrome>
{
    public void Configure(EntityTypeBuilder<Toxidrome> builder)
    {
        builder.ToTable("toxidromes");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.Name).HasColumnName("name");
        builder.Property(t => t.SymptomNames).HasColumnName("symptoms");
        builder.Property(t => t.MinMatches).HasColumnName("min_matches");
        builder.Property(t => t.Reference).HasColumnName("reference");
    }
}
