using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class InsuranceConfig : IEntityTypeConfiguration<Insurance>
{
    public void Configure(EntityTypeBuilder<Insurance> builder)
    {
        builder.ToTable("insurances");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).UseIdentityColumn();
        // Realciones
        builder.HasOne(i => i.Patient)
            .WithMany(p => p.Insurances)
            .HasForeignKey(i => i.PatientId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}