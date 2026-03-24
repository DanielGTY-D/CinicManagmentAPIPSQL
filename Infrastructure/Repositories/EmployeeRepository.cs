using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees
        .Include(e => e.Nominas)
        .Include(e => e.User)
        .Include(e => e.Doctor)
        .ToListAsync();
    }

    public override async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
        .Include(e => e.Nominas)
        .Include(e => e.User)
        .Include(e => e.Doctor)
        .FirstOrDefaultAsync(e => e.Id == id);
    }
}