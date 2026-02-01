using Microsoft.EntityFrameworkCore;
using QuanLyCLBPick.Model.Common;
using System.Linq.Expressions;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(object id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public async Task AddAsync(T entity, string? userId = null)
    {
        if (entity is AuditEntity audit)
        {
            audit.CreatedAt = DateTime.UtcNow;
            audit.CreatedBy = userId;
            audit.IsDeleted = false;
        }

        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity, string? userId = null)
    {
        if (entity is AuditEntity audit)
        {
            audit.UpdatedAt = DateTime.UtcNow;
            audit.UpdatedBy = userId;
        }

        _dbSet.Update(entity);
    }

    public void Remove(T entity, string? userId = null)
    {
        if (entity is AuditEntity audit)
        {
            // Soft delete
            audit.IsDeleted = true;
            audit.DeletedAt = DateTime.UtcNow;
            audit.DeletedBy = userId;

            _dbSet.Update(entity);
        }
        else
        {
            _dbSet.Remove(entity);
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public IQueryable<T> GetAllQueryable(bool asNoTracking = true)
    {
        return asNoTracking ? _dbSet.AsNoTracking() : _dbSet;
    }
}
