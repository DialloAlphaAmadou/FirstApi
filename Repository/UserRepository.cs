using FirstApi.Data;
using FirstApi.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FirstApi.Repository
{
    public class UserRepository : IRepository<User>
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        
        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByConditionAsync(Expression<Func<User, bool>> predicate, bool ignoreFilters = false)
        {
            if (ignoreFilters)
                return await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(predicate);
            else
                return await _context.Users.FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> ExistsAsync(Expression<Func<User, bool>> predicate, bool ignoreFilters = false)
        {
            if (ignoreFilters)
                return await _context.Users.IgnoreQueryFilters().AnyAsync(predicate);
            else
                return await _context.Users.AnyAsync(predicate);
        }
    }
}