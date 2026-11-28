
using App.Repositorio.Infrastructure;
using App.Models.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Repositorio.Repositories;

public class UsuariosDataBaseRepository
{
    private readonly NobelsDbContext _context;

    public UsuariosDataBaseRepository(NobelsDbContext context)
    {
        _context = context;
    }

    public Usuarios? GetByName(string name)
    {
        return _context.Usuario
            .FirstOrDefault(u => u.Name == name);
    }

    public bool Exists(string name)
    {
        return _context.Usuario
            .Any(u => u.Name == name);
    }

    public void Insert(Usuarios usuario)
    {
        _context.Usuario.Add(usuario);
        _context.SaveChanges();
    }
}
