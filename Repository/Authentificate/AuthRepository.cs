using System.Linq.Expressions;
using FirstApi.Data;
using FirstApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstApi.Repository.Authentificate
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;
        //private readonly RoleRepository _roleRepo;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Auth?> GetByUsernameAsync(string username)
        {
            return await _context.Auths
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Username == username || u.Email == username);
        }

        public async Task<Auth?> GetByIdAsync(int id)
        {
            return await _context.Auths
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Auth?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Auths
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        public async Task AddAsync(Auth auth)
        {
            _context.Auths.Add(auth);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Auth auth)
        {
            //_context.Auths.Update(auth);
            await _context.SaveChangesAsync();
        }
        public async Task<Auth?> GetByConditionAsync(Expression<Func<Auth, bool>> predicate)
        {
            return await _context.Auths.FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> ExistsAsync(Expression<Func<Auth, bool>> predicate, bool ignoreFilters = false)
        {
            if (ignoreFilters)
                return await _context.Auths.IgnoreQueryFilters().AnyAsync(predicate);
            else
                return await _context.Auths.AnyAsync(predicate);
        }
    }

}
