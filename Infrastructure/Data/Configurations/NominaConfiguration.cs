using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class NominaConfiguration : IEntityTypeConfiguration<Nomina>
{
    public void Configure(EntityTypeBuilder<Nomina> builder)
    {
        builder.ToTable("Nomina");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).IsRequired();
        builder.Property(p => p.PaymentDate).IsRequired();
        // Realciones
        builder.HasOne(n => n.Employee)
            .WithMany(e => e.Nominas)
            .HasForeignKey(n => n.EmployeeId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}