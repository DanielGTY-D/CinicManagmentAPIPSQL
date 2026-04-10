using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class
    UserRepository : GenericRepository<User>,
    IUserRepository // hereda lo de GeneriRepository y aplica el contrato de IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.Include(u => u.Role).ToListAsync();
    }

    public override async Task<User?> GetByIdAsync(int id)
    {
        return await _context
            .Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> FindUnassignedAsync()
    {
        return await _context.Users.Where(u => u.IsAssigned == false).ToListAsync();
    }

    public async Task<User> FindByEmailAsync(string email)
    {
        return await _context.Users.Include(u => u.Role).Where(u => u.Email == email).FirstOrDefaultAsync();
    }
}