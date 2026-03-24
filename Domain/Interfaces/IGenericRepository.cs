using System.Linq.Expressions;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IGenericRepository<T> where T : SimpleBaseEntity // T puede ser cualquier clase pero solo si hereda de SimpleBaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task<T> RemoveAsync(T entity);
    Task<T> UpdateAsync(T entity);
    // IEnumerable<T> Find(Expression<Func<T, bool>> expression);
    // Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
    // Task<IEnumerable<T>> RemoveRangeAsync(IEnumerable<T> entities);
}
