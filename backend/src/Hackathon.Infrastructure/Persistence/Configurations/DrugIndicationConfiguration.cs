using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hackathon.Infrastructure.Persistence.Configurations;

internal sealed class DrugIndicationConfiguration : IEntityTypeConfiguration<DrugIndication>
{
    public void Configure(EntityTypeBuilder<DrugIndication> builder)
    {
        builder.ToTable("drug_indications");
        builder.HasKey(i => new { i.DrugId, i.EffectCui });
        builder.Property(i => i.DrugId).HasColumnName("drug_id");
        builder.Property(i => i.EffectCui).HasColumnName("effect_cui");
    }
}
