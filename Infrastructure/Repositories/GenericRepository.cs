using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
public class GenericRepository<T> : IGenericRepository<T> where T : SimpleBaseEntity
{
    protected readonly AppDbContext _context;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
    }

    // Los hijos sobreescriben SOLO esto para agregar includes
    // protected virtual IQueryable<T> BuildQuery()
    // {
    //     return _context.Set<T>();
    // }

    // GetAllAsync y GetByIdAsync usan BuildQuery automáticamente
    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        return entity;
    }

    public Task<T> RemoveAsync(T entity)
    {
        _context.Remove(entity);
        return Task.FromResult(entity);
    }

    public Task<T> UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        return Task.FromResult(entity);
    }
}
