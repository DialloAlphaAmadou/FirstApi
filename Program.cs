using FirstApi.Data;
using FirstApi.Repository; 
using FirstApi.Services;
using FirstApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using FirstApi.Repository.Authentificate;
using FirstApi.Services.Authentificate;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using FirstApi.Configurations;

var builder = WebApplication.CreateBuilder(args);

//Configuration de la connexion � PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//Configuration CORS ET JWT
builder.Services.AddAppCors();
builder.Services.AddJwtAuthentication(builder.Configuration);

//Injection generique Auth
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

//Injection generique User
builder.Services.AddScoped<IRepository<User>, UserRepository>();
builder.Services.AddScoped<IService<User>, UserService>();

//Role
builder.Services.AddScoped<IRepository<Role>, RoleRepository>();
builder.Services.AddScoped<IService<Role>, RoleService>();

//Ajouter les services necessaires
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

//Securite et routage
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors("AllowReactApp");

app.MapControllers();
app.Run();
