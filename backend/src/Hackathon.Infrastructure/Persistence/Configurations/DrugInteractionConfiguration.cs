using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hackathon.Infrastructure.Persistence.Configurations;

internal sealed class DrugInteractionConfiguration : IEntityTypeConfiguration<DrugInteraction>
{
    public void Configure(EntityTypeBuilder<DrugInteraction> builder)
    {
        builder.ToTable("drug_interactions");
        builder.HasKey(i => new { i.DrugAId, i.DrugBId });
        builder.Property(i => i.DrugAId).HasColumnName("drug_a");
        builder.Property(i => i.DrugBId).HasColumnName("drug_b");
        builder.Property(i => i.Level).HasColumnName("level");
        builder.HasIndex(i => i.DrugBId);
    }
}
