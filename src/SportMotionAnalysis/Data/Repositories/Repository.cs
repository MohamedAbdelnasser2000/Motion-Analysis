using Microsoft.EntityFrameworkCore;
using SportMotionAnalysis.Data;
using System.Linq.Expressions;

namespace SportMotionAnalysis.Data.Repositories;

/// <summary>
/// Generic Repository — قاعدة لكل الـ Repositories
/// يوفر: CRUD كامل + Async + Query Filtering
/// </summary>
public class Repository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public Repository(AppDbContext db)
    {
        _db  = db;
        _set = db.Set<T>();
    }

    // ==================== Read ====================

    public virtual async Task<T?> GetByIdAsync(int id)
        => await _set.FindAsync(id);

    public virtual async Task<List<T>> GetAllAsync()
        => await _set.ToListAsync();

    public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _set.Where(predicate).ToListAsync();

    public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        => await _set.FirstOrDefaultAsync(predicate);

    public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        => predicate == null
            ? await _set.CountAsync()
            : await _set.CountAsync(predicate);

    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        => await _set.AnyAsync(predicate);

    // ==================== Write ====================

    public virtual async Task<T> AddAsync(T entity)
    {
        await _set.AddAsync(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public virtual async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _set.AddRangeAsync(entities);
        await _db.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        await _db.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        _set.Remove(entity);
        await _db.SaveChangesAsync();
    }

    public virtual async Task DeleteByIdAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null) await DeleteAsync(entity);
    }

    // ==================== Queryable (for complex queries) ====================

    public virtual IQueryable<T> Query()
        => _set.AsQueryable();

    public virtual IQueryable<T> QueryNoTracking()
        => _set.AsNoTracking();
}
