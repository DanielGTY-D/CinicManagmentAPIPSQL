using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class DoctorConfig : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.LicenseNumber).IsRequired().HasMaxLength(100);
        // Relaciones
        builder.HasOne(d => d.Employee)
            .WithOne(e => e.Doctor)
            .HasForeignKey<Doctor>(d => d.EmployeeId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(d => d.Speciality)
            .WithMany(s => s.Doctors)
            .HasForeignKey(d => d.SpecialityId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(d => d.ConsultingRoom)
            .WithMany(cr => cr.Doctors)
            .HasForeignKey(d => d.ConsultingRoomId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}