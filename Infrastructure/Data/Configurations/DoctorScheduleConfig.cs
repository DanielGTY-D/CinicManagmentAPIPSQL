using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class DoctorScheduleConfig : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.ToTable("DoctorSchedules");
        builder.HasKey(k => k.Id);
        // Relaciones
        builder.HasOne(s => s.Doctor)
            .WithMany(d => d.DoctorSchedules)
            .HasForeignKey(f => f.DoctorId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}