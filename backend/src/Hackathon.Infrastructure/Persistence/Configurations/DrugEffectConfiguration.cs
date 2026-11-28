using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hackathon.Infrastructure.Persistence.Configurations;

internal sealed class DrugEffectConfiguration : IEntityTypeConfiguration<DrugEffect>
{
    public void Configure(EntityTypeBuilder<DrugEffect> builder)
    {
        builder.ToTable("drug_effects");
        builder.HasKey(e => new { e.DrugId, e.EffectCui });
        builder.Property(e => e.DrugId).HasColumnName("drug_id");
        builder.Property(e => e.EffectCui).HasColumnName("effect_cui");
        builder.Property(e => e.Frequency).HasColumnName("frequency");
        builder.HasIndex(e => e.EffectCui);
    }
}
