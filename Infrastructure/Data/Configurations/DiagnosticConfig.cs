using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class DiagnosticConfig : IEntityTypeConfiguration<Diagnostic>
{
    public void Configure(EntityTypeBuilder<Diagnostic> builder)
    {
        builder.ToTable("Diagnostics");
        builder.HasKey(d => d.Id);
        // Relaciones
        builder.HasOne(d => d.Appointment)
            .WithOne(a => a.Diagnostic)
            .HasForeignKey<Diagnostic>(d => d.AppointmentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}