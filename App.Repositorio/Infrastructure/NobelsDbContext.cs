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

        // Por defecto se supone que Id se genera solo al generar el registro
        // Pero por si acaso, lo ponemos explícitamente
        protected override void OnModelCreating (ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Nobels>(entity =>
            {
                entity.HasKey(n => n.Id); // PK
                entity.Property(n => n.Id).ValueGeneratedOnAdd(); // Auto-incremental
            });
        }

    }
}
