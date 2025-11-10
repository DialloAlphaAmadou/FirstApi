using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FirstApi.Models;
using FirstApi.Repository.Authentificate;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FirstApi.Services.Authentificate
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IConfiguration _config;
        private readonly IService<User> _userService;
        private readonly IService<Role> _roleService;

        public AuthService(IAuthRepository repository, IConfiguration config, IService<User> userService, IService<Role> roleService)
        {
            _repository = repository;
            _config = config;
            _userService = userService;
            _roleService = roleService;
        }

        public async Task RegisterAsync(RegisterUserDto dto)
        {
            //Vérification doublon RoleName
            bool ExistingEmail = await ExistsAsync(u => u.Email == dto.Email, true);
            if (ExistingEmail)
                throw new InvalidOperationException("Email existe déjà.");
            
            bool ExistingUsername = await ExistsAsync(u => u.Username == dto.Username, true);
            if (ExistingEmail)
                throw new InvalidOperationException("Username existe déjà.");

            bool existing = await _userService.ExistsAsync(u => u.Email == dto.Email, true);
            if (existing)
                throw new InvalidOperationException("Cet Email existe déjà.");

            try
            {
                //Vérification de l'existence du rôle "USER"
                var defaultRole = await _roleService.GetByConditionAsync(r => r.RoleName == "USER", true);

                if (defaultRole == null)
                {
                    defaultRole = new Role { RoleName = "USER" };
                    await _roleService.AddAsync(defaultRole);
                }
        
                //Crée le compte utilisateur (User)
                var user = new User
                {
                    Email = dto.Email,
                    Name = dto.Name,
                    FirstName = dto.FirstName,
                    Phone = dto.Phone,
                };

                //Crée les informations d'authentification (Auth)
                var auth = new Auth
                {
                    Email = dto.Email,
                    Username = dto.Username,
                    PasswordHash = HashPassword(dto.Password), // pense à hasher !
                };

                //Associe le rôle par défaut
                auth.Roles.Add(defaultRole);
        
                //Enregistre les deux entités
                await _userService.AddAsync(user);
                await _repository.AddAsync(auth);
        
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Erreur base de donnees lors de l'ajout ", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de l'ajout.", ex);
            }
        }

        public async Task<Auth?> GetByUsernameAsync(string username)
        {
            try
            {
                var val = await _repository.GetByUsernameAsync(username);
                if (val == null)
                    throw new KeyNotFoundException("Username ou Password incorrect");
                return val;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la racuperation.", ex);
            }
        }

        public async Task<TokenResponseDto?> LoginAsync(LoginRequestDto dto)
        {
            try
            {
                //Recherche de l'utilisateur par username ou email
                var user = await GetByUsernameAsync(dto.Username);

                //Vérifie si l'utilisateur existe 
                if (user == null)
                    throw new KeyNotFoundException("Username ou Password incorrect.");

                //Vérifie si le compte est actif
                if (!user.IsActive)
                    throw new UnauthorizedAccessException("Ce compte est désactivé.");

                //Vérifie si le compte est bloqué suite à des échecs de connexion
                if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
                    throw new UnauthorizedAccessException("Compte temporairement bloqué. Réessayez plus tard.");

                //Vérifie le mot de passe (avec hashage)
                if (!VerifyPassword(dto.Password, user.PasswordHash))
                {
                    // Incrémente le nombre d’échecs
                    user.FailedLoginAttempts = (user.FailedLoginAttempts ?? 0) + 1;

                    // Si trop d'échecs, bloque le compte
                    if (user.FailedLoginAttempts >= 5)
                    {
                        user.LockoutEnd = DateTime.UtcNow.AddMinutes(10);
                        user.FailedLoginAttempts = 0; // on remet à zéro après le blocage
                    }

                    await _repository.UpdateAsync(user);
                    throw new KeyNotFoundException("Nom d'utilisateur ou mot de passe incorrect.");

                }
            
                //Si mot de passe correct, reset des tentatives
                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;
                user.LastLoginAt = DateTime.UtcNow;
        
                //Durée dynamique selon rememberMe
                var jwtExpiry = dto.RememberMe ? DateTime.UtcNow.AddMinutes(1) : DateTime.UtcNow.AddMinutes(1);
                var refreshExpiry = dto.RememberMe ? DateTime.UtcNow.AddMinutes(2) : DateTime.UtcNow.AddMinutes(1);

                var refreshToken = GenerateRefreshToken();
                var accessToken = GenerateJwtToken(user, jwtExpiry);

                //Sauvegarde du refresh token en base
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = refreshExpiry;
                
                await _repository.UpdateAsync(user);

                //Génère le token JWT pour l'utilisateur authentifié
                return new TokenResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };

            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la connexion.", ex);
            }
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var user = await _repository.GetByRefreshTokenAsync(refreshToken);
            if (user == null)
                throw new KeyNotFoundException("Utilisateur introuvable.");
            try
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = null;
                //user.RememberMe = false;
                await _repository.UpdateAsync(user);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la deconnexion.", ex);
            }
        }

        public async Task<TokenResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                //Recherche l'utilisateur à partir du Refresh Token
                var user = await _repository.GetByRefreshTokenAsync(refreshToken);
                if (user == null)
                    throw new KeyNotFoundException("Refresh token invalide.");

                //Vérifie que le Refresh Token n'est pas expiré
                if (user.RefreshTokenExpiryTime == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
                    throw new SecurityException("Refresh token expiré.");

                //Durées dynamiques selon le RememberMe sauvegardé
                var jwtExpiry = DateTime.UtcNow.AddMinutes(1);
                var refreshExpiry = DateTime.UtcNow.AddMinutes(2);

                //Génère un nouveau JWT + Refresh Token
                var newAccessToken = GenerateJwtToken(user, jwtExpiry);
                var newRefreshToken = GenerateRefreshToken();

                //Met à jour les infos utilisateur
                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiryTime = refreshExpiry;
                await _repository.UpdateAsync(user);

                //Retourne les nouveaux tokens
                return new TokenResponseDto
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken
                };
            }
            catch (SecurityException)
            {
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors du rafraîchissement du token.", ex);
            }
        }


        
        public async Task<bool> ExistsAsync(Expression<Func<Auth, bool>> predicate, bool ignoreFilters = false)
        {
            try
            {
                return await _repository.ExistsAsync(predicate, ignoreFilters);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la recuperation de l'utilisateur par email.", ex);
            }
        }

        //=============================================
        //private
        private bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        private string GenerateJwtToken(Auth auth, DateTime jwtExpiry)
        {
            //Vérifie la clé
            var keyValue = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(keyValue))
                throw new Exception("JWT Key manquante dans appsettings.json !");
                
            //Clé secrète pour signer le token 
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //Création des claims de base
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, auth.Username),
                new Claim(ClaimTypes.NameIdentifier, auth.Id.ToString()),
                new Claim(ClaimTypes.Email, auth.Email),
            };

            //Ajout des rôles dans les claims (un par rôle)
            foreach (var role in auth.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
            }

            //Création du token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: jwtExpiry,
                signingCredentials: creds
            );

            // Sérialisation du token pour l'envoyer au client
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }


}