using App.Repositorio.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositorio.Infrastructure
{
    public class NobelsDbContext
    {
        public NobelsDbContext(
            DbContextOptions<NobelsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Nobels> Nobels => Set<Nobels>();
    }
}
