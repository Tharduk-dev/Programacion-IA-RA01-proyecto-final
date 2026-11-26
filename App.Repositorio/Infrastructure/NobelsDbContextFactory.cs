using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;


namespace App.Repositorio.Infrastructure
{
    public class NobelsDbContextFactory
        : IDesignTimeDbContextFactory<NobelsDbContext>
    {
        // La fábrica le indica a EF Core cómo construir el contexto durante las migraciones, leyendo la misma cadena de conexión MySql
        // Esto le permite a Core saber como levantar NobleDbContext sin tener el AddDbContext en el programs definido

        // En terminal: dotnet ef migrations add InitialCreate // CEACION INICIAL
        // En terminal: dotnet ef database update //actualiza la BD

        // dotnet ef migrations add {Nombre de la migración} //  Crear una migración
        // dotnet ef database update // Aplicar cambios en la BD

        // Lista de migraciones: dotnet ef migrations list
        // dotnet ef database update {nombre de la migracion} // Para volver la BD al estado de la migración en la que se quiere estar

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