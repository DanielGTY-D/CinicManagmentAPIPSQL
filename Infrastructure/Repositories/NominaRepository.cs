using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class NominaRepository : GenericRepository<Nomina>, INominaRepository
{
    public NominaRepository(AppDbContext context) : base(context)
    {
    }
}