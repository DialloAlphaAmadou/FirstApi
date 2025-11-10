using System.Linq.Expressions;
using FirstApi.Models;

namespace FirstApi.Repository.Authentificate
{
    public interface IAuthRepository
    {
        Task<Auth?> GetByUsernameAsync(string username);
        Task<Auth?> GetByIdAsync(int id);
        Task<Auth?> GetByRefreshTokenAsync(string refreshToken);
        Task AddAsync(Auth auth);
        Task UpdateAsync(Auth auth);
        Task<Auth?> GetByConditionAsync(Expression<Func<Auth, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<Auth, bool>> predicate, bool ignoreFilters = false);
    }

}
