using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hackathon.Infrastructure.Persistence.Configurations;

internal sealed class AdverseEffectConfiguration : IEntityTypeConfiguration<AdverseEffect>
{
    public void Configure(EntityTypeBuilder<AdverseEffect> builder)
    {
        builder.ToTable("effects");
        builder.HasKey(e => e.Cui);
        builder.Property(e => e.Cui).HasColumnName("cui");
        builder.Property(e => e.Name).HasColumnName("name").IsRequired();
        builder.HasIndex(e => e.Name);
    }
}
