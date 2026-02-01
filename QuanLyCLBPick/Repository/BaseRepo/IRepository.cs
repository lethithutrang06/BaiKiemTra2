using System.Linq.Expressions;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(object id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> GetAllQueryable(bool asNoTracking = true);
    Task AddAsync(T entity, string? userId = null);
    void Update(T entity, string? userId = null);
    void Remove(T entity, string? userId = null);

    Task<int> SaveChangesAsync();
}
