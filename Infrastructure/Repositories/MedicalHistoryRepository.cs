using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class MedicalHistoryRepository : GenericRepository<MedicalHistory>, IMedicalHistoryRepository
{
    public MedicalHistoryRepository(AppDbContext context) : base(context)
    {
    }
}