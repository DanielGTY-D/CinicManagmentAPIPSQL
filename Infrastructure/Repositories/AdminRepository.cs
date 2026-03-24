using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AdminRepository : GenericRepository<Admin>, IAdminRepository
{
    public AdminRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Admin>> GetAllAsync()
    {
        return await _context.Admins.Include(a => a.User).ToListAsync();
    }

    public override async Task<Admin?> GetByIdAsync(int id)
    {
        return await _context.Admins.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
    }
}