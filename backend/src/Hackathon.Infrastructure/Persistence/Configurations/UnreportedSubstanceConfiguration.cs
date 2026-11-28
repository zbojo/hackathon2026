using Hackathon.Domain.KnowledgeBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hackathon.Infrastructure.Persistence.Configurations;

internal sealed class UnreportedSubstanceConfiguration : IEntityTypeConfiguration<UnreportedSubstance>
{
    public void Configure(EntityTypeBuilder<UnreportedSubstance> builder)
    {
        builder.ToTable("unreported_substances");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.SubstanceId).HasColumnName("substance_id");
        builder.Property(s => s.DisplayName).HasColumnName("display_name");
        builder.Property(s => s.ToxidromeId).HasColumnName("toxidrome_id");
        builder.Property(s => s.RequiresDrugClass).HasColumnName("requires_drug_class");
        builder.Property(s => s.Mechanism).HasColumnName("mechanism");
        builder.Property(s => s.Question).HasColumnName("question");
        builder.Property(s => s.Reference).HasColumnName("reference");
    }
}
