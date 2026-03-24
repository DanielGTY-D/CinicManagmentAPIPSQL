using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class PrescriptionConfig : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("Prescriptions");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Medicament).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Dosage).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Duration).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Frequency).IsRequired().HasMaxLength(100);
        // Relaciones
        builder.HasOne(p => p.Diagnostic)
            .WithMany(d => d.Prescriptions)
            .HasForeignKey(d => d.DiagnosticId);
    }
}