using System.Linq.Expressions;

namespace FirstApi.Services
{
    public interface IService<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task<T?> GetByConditionAsync(Expression<Func<T, bool>> predicate, bool ignoreFilters = false);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, bool ignoreFilters = false);
    }
}