using App.Repositorio.Models;
using Microsoft.EntityFrameworkCore;


namespace App.Repositorio.Infrastructure
{
    public class NobelsDbContext : DbContext
    {

        public NobelsDbContext(
            DbContextOptions<NobelsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Nobels> Nobels => Set<Nobels>();

        // Por defecto se supone que Id se genera solo al generar el regsistro
        // Pero por si acaso, lo ponemos explícitamente.
        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Nobels>(entity =>
            {
                // Clave primaria
                entity.HasKey(n => n.Id);

                // Identificador autoincremental
                entity.Property(n => n.Id)
                      .ValueGeneratedOnAdd();
            });
        }

    }
}
