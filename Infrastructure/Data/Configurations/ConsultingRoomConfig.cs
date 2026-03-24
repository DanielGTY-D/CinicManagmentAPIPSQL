using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ConsultingRoomConfig : IEntityTypeConfiguration<ConsultingRoom>
{
    public void Configure(EntityTypeBuilder<ConsultingRoom> builder)
    {
        builder.ToTable("ConsultingRooms");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.RoomNumber).IsRequired().HasMaxLength(20);
    }
}