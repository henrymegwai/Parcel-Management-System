using System.Linq.Expressions;

namespace Parca.Persistence.Repositories;

public interface IRepository<T> where T : class
{
    
    Task<T> AddAsync(T entity, CancellationToken cancellationToken);
    Task UpdateAsync(T entity);
    Task RemoveAsync(T entity);
    
    // Query operations
    Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken);
    Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate, 
        Expression<Func<T, object>>[]? includeProperties,
        CancellationToken cancellationToken);
    Task<T?> GetAsync(Expression<Func<T, bool>> predicate, 
        Expression<Func<T, object>>[]? includeProperties,
        CancellationToken cancellationToken);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken);
}
