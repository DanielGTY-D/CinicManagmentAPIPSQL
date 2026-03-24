using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Doctor>> GetAllAsync()
    {
        return await _context.Doctors
        .Include(d => d.Speciality)
        .ToListAsync();
    }

    public override async Task<Doctor?> GetByIdAsync(int id)
    {
        return await _context.Doctors
        .Include(d => d.Speciality)
        .FirstOrDefaultAsync(d => d.Id == id);
    }
}