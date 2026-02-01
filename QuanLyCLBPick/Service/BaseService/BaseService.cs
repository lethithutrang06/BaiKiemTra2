using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Linq.Expressions;

public class BaseService<T> : IBaseService<T> where T : class
{
    protected readonly IRepository<T> _repository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BaseService(IRepository<T> repository,
                       IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _httpContextAccessor = httpContextAccessor;
    }

    protected string? GetCurrentUserId()
    {
        return _httpContextAccessor.HttpContext?.User?
            .FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public async Task<T?> GetByIdAsync(object id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _repository.FindAsync(predicate);
    }

    public async Task<T> CreateAsync(T entity)
    {
        await _repository.AddAsync(entity, GetCurrentUserId());
        await _repository.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _repository.Update(entity, GetCurrentUserId());
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(object id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            throw new Exception($"{typeof(T).Name} not found");

        _repository.Remove(entity, GetCurrentUserId());
        await _repository.SaveChangesAsync();
    }
}
