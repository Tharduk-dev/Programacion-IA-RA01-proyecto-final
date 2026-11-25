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
        // Esto le permite a Core saber como levantar NobleDbContext sin tener el AddDbContext en el programs definido
        // En terminal: dotnet ef migrations add InitialCreate //crea las migraciones
        // En terminal: dotnet ef database update //actualiza la BD

        public NobelsDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Local.json", optional: true)
                .Build();

            var connectionString = configuration.GetConnectionString("MySql");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("No se ha configurado la conexión MySql.");

            var optionsBuilder = new DbContextOptionsBuilder<NobelsDbContext>();

            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            return new NobelsDbContext(optionsBuilder.Options);
        }
    }
}