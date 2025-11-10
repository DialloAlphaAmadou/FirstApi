using FirstApi.Data;
using FirstApi.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FirstApi.Repository
{
    public class RoleRepository : IRepository<Role> 
    {
        private readonly AppDbContext _context;
        

        public RoleRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            return await _context.Roles.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Role val)
        {
            _context.Roles.Add(val);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Role val)
        {
            //_context.Roles.Update(val);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Role val)
        {
            //_context.Roles.Remove(val);
            await _context.SaveChangesAsync();
        }

        public async Task<Role?> GetByConditionAsync(Expression<Func<Role, bool>> predicate, bool ignoreFilters = false)
        {
            if (ignoreFilters)
                return await _context.Roles.IgnoreQueryFilters().FirstOrDefaultAsync(predicate);
            else
                return await _context.Roles.FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Role, bool>> predicate, bool ignoreFilters = false)
        {
            if (ignoreFilters)
                return await _context.Roles.IgnoreQueryFilters().AnyAsync(predicate);
            else
                return await _context.Roles.AnyAsync(predicate);
        }
    }
}