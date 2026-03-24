using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class BillingConfig : IEntityTypeConfiguration<Billing>
{
    public void Configure(EntityTypeBuilder<Billing> builder)
    {
        builder.ToTable("Billings");
        builder.HasKey(c => c.Id);
        // Relaciones
        builder.HasOne(b => b.Appointment)
            .WithOne(a => a.Billing)
            .HasForeignKey<Billing>(b => b.AppointmentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}