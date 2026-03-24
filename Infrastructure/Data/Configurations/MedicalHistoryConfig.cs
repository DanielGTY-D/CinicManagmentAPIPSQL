using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class MedicalHistoryConfig : IEntityTypeConfiguration<MedicalHistory>
{
    public void Configure(EntityTypeBuilder<MedicalHistory> builder)
    {
        builder.ToTable("MedicalHistory");
        builder.HasKey(m => m.Id);
        // Relaciones
        builder.HasOne(m => m.Patient)
            .WithMany(p => p.MedicalHistories)
            .HasForeignKey(m => m.PatientId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(m => m.Doctor)
            .WithMany(d => d.MedicalHistories)
            .HasForeignKey(m => m.DoctorId)
            .OnDelete(DeleteBehavior.NoAction);;
    }
}