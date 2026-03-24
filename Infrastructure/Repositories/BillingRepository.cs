using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BillingRepository : GenericRepository<Billing>, IBillingRepository
{
    public BillingRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Billing>> GetAllAsync()
    {
        return await _context.Billings
        .Include(b => b.Patient)
        .ToListAsync();
    }

    public override async Task<Billing?> GetByIdAsync(int id)
    {
        return await _context.Billings
        .Include(b => b.Patient)
        .FirstOrDefaultAsync(b => b.Id == id);
    }
}