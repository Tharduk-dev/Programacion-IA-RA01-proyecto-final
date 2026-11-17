using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace App.Repositorio.Infrastructure
{
    //Clase para centralizar la inyeccion de dependencias de la base de datos NobelsDbContext
    // ya que va a ser usada por App.Api y  McpServer
    // Se puede eliminar y configurar appConfig en los 2 proyectos.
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
