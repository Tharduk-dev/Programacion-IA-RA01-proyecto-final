using App.Models.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Repositorio.Infrastructure
{
    public class NobelsDbContext : DbContext
    {

        public NobelsDbContext (DbContextOptions<NobelsDbContext> options) : base(options)
        {
        }

        public DbSet<Nobels> Nobels => Set<Nobels>();
        public DbSet<Usuarios> Usuario => Set<Usuarios>();

        // si llamas a tu propiedad Id o <NombreDeLaClase>Id y es de tipo numérico
        // (int, long, short, byte), EF Core la configura automáticamente como Primary Key autoincremental
    }
}
