using Microsoft.Extensions.DependencyInjection;

namespace FirstApi.Configurations
{
    public static class CorsConfiguration
    {
        public static IServiceCollection AddAppCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp", policy =>
                    policy.WithOrigins("http://localhost:3000") //Autorise uniquement ton app React
                        .AllowAnyHeader() //Autorise tous les headers (Content-Type, Authorization…)
                        .AllowAnyMethod() //Autorise GET, POST, PUT, DELETE, etc.
                        .AllowCredentials() //Autorise l’envoi de cookies / tokens d’authentification
                );                 
            });

            return services;
        }
    }
}
