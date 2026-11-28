using Hackathon.Domain.Cases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hackathon.Infrastructure.Persistence.Configurations;

internal sealed class PatientCaseConfiguration : IEntityTypeConfiguration<PatientCase>
{
    public void Configure(EntityTypeBuilder<PatientCase> builder)
    {
        builder.ToTable("patient_cases");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Title).HasColumnName("title");
        builder.Property(c => c.Age).HasColumnName("age");
        builder.Property(c => c.Sex).HasColumnName("sex");
        builder.Property(c => c.ChiefComplaint).HasColumnName("chief_complaint");
        builder.Property(c => c.Origin).HasColumnName("origin").HasConversion<string>();
        builder.Ignore(c => c.IsCustom);
        builder.Ignore(c => c.ReportedMedications);
        builder.Ignore(c => c.Findings);
        builder.Ignore(c => c.Diagnoses);

        builder.OwnsMany(c => c.Medications, m => m.ToJson("medications"));
        builder.OwnsMany(c => c.Labs, l => l.ToJson("labs"));
        builder.OwnsMany(c => c.Events, e =>
        {
            e.ToJson("events");
            e.Property(x => x.Type).HasConversion<string>();
        });
    }
}
