using System.Linq.Expressions;

namespace FirstApi.Repository
{
    public interface IRepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id); 
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<T?> GetByConditionAsync(Expression<Func<T, bool>> predicate, bool ignoreFilters = false);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, bool ignoreFilters = false);
    }
}