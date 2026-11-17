using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using App.Repositorio.Infrastructure;

namespace App.Repositorio.Infrastructure
{
    public class NobelsDbContextFactory
        : IDesignTimeDbContextFactory<NobelsDbContext>
    {
        // La fábrica le indica a EF Core cómo construir el contexto durante las migraciones, leyendo la misma cadena de conexión MySql
        public NobelsDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString =
                configuration.GetConnectionString("MySql")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión MySql.");

            var optionsBuilder =
                new DbContextOptionsBuilder<NobelsDbContext>();

            optionsBuilder.UseMySQL(connectionString);

            return new NobelsDbContext(optionsBuilder.Options);
        }
    }
}