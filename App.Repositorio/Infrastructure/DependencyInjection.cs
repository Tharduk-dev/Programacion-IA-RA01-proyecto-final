using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace App.Repositorio.Infrastructure
{
    //Registra los servicios necesarios para trabajar con tu base de datos mediante Entity Framework Core.
    public static class DependencyInjection
    {
        public static IServiceCollection AddNobelsDatabase(
            this IServiceCollection services,
            string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException(
                    "La cadena de conexión no puede estar vacía.",
                    nameof(connectionString));
            }

            services.AddDbContext<NobelsDbContext>(options =>
                options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            ));

            return services;
        }
    }
}
