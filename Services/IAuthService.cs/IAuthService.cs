using System.Linq.Expressions;
using FirstApi.Models;

namespace FirstApi.Services.Authentificate
{
    public interface IAuthService
    {
        Task<Auth?> GetByUsernameAsync(string username);
        Task RegisterAsync(RegisterUserDto dto);
        Task<TokenResponseDto?> LoginAsync(LoginRequestDto dto);
        Task LogoutAsync(string refreshToken);
        Task<TokenResponseDto?> RefreshTokenAsync(string refreshToken);

        //Task<TokenResponseDto?> ResetPasswordAsync(LoginRequestDto dto);
        //Task<Auth?> GetByConditionAsync(Expression<Func<Auth, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<Auth, bool>> predicate, bool ignoreFilters = false);
    }

}