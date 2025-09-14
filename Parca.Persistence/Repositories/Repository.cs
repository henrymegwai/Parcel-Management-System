using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Parca.Persistence.Common;

namespace Parca.Persistence.Repositories;

public class Repository<T>(ApplicationDbContext dbContext) : IRepository<T>
    where T : class
{
    private readonly DbSet<T> _dbSet = dbContext.Set<T>();

    public async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken)
    {
        return await _dbSet.FindAsync(id, cancellationToken);
    }

    public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate,
        Expression<Func<T, object>>[]? includeProperties,
        CancellationToken cancellationToken)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (ShouldIncludeProperties(includeProperties))
        {
            query = ApplyIncludeProperties(query, includeProperties!);
        }
        
        return await query.FirstOrDefaultAsync(predicate, cancellationToken);
    }
    
    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate, cancellationToken);
    }
    
    public async Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate,
        Expression<Func<T, object>>[]? includeProperties,
        CancellationToken cancellationToken)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        if (ShouldIncludeProperties(includeProperties))
        {
            query = ApplyIncludeProperties(query, includeProperties!);
        }

        return await query.ToListAsync(cancellationToken);
    }

    

    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken)
    {
        var result = await _dbSet.AddAsync(entity, cancellationToken);
        return result.Entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await Task.CompletedTask;
    }

    public async Task RemoveAsync(T entity)
    {
        _dbSet.Remove(entity);
        await Task.CompletedTask;
    }
    
    private static bool ShouldIncludeProperties(Expression<Func<T, object>>[]? includeProperties)
    {
        return includeProperties != null && includeProperties.Length > 0;
    }

    private static IQueryable<T> ApplyIncludeProperties(IQueryable<T> query, Expression<Func<T, object>>[] includeProperties)
    {
        return includeProperties.Aggregate(query, (current, includeProperty) => current.Include(includeProperty));
    }
}
