using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PatientRepository : GenericRepository<Patient>, IPatientRepository
{
    public PatientRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Patient>> GetAllAsync()
    {
        return await _context.Patients.Include(p => p.User).ToListAsync();
    }

    public override async Task<Patient?> GetByIdAsync(int id)
    {
        return await _context.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);
    }
}