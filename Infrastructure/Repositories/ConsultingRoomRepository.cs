using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class ConsultingRoomRepository : GenericRepository<ConsultingRoom>, IConsultingRoomRepository
{
    public ConsultingRoomRepository(AppDbContext context) : base(context)
    {
    }
}