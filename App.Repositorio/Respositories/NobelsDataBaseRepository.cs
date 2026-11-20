using App.Repositorio.Infrastructure;
using App.Repositorio.Interfaces;
using App.Repositorio.Models;


namespace App.Repositorio.Respositories
{
    public class NobelsDataBaseRepository : INobelsRepository
    {
        //Aqui hay que implementar la Configura MySQL, Code First y las migraciones además de Los CRUD de INobels
        private readonly NobelsDbContext _context;

        public NobelsDataBaseRepository(NobelsDbContext context)
        {
            _context = context;
        }
        public List<Nobels> GetAll()
        {
            return _context.Nobels.ToList();
        }
        public void Insert(Nobels nobel)
        {

            _context.Nobels.Add(nobel);
            _context.SaveChanges();
        }
        public void Update(Nobels nobel)
        {
            _context.Nobels.Update(nobel);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            Nobels? nobel = _context.Nobels.Find(id);

            if (nobel != null)
            {
                _context.Nobels.Remove(nobel);
                _context.SaveChanges();
            }
        }

        public Nobels? GetById(int id)
        {
            return _context.Nobels.Find(id);
        }

        public List<Nobels> Search(NobelsFilter filters)
        {
            IQueryable<Nobels> query = _context.Nobels;

            if (filters.Anio.HasValue)
                query = query.Where(n =>
                    n.Anio == filters.Anio.Value);

            if (!string.IsNullOrWhiteSpace(filters.Categoria))
                query = query.Where(n =>
                    n.Categoria.Contains(filters.Categoria));

            if (!string.IsNullOrWhiteSpace(filters.Pais))
                query = query.Where(n =>
                    n.PaisNacimiento.Contains(filters.Pais));

            if (!string.IsNullOrWhiteSpace(filters.Nombre))
                query = query.Where(n =>
                    n.NombreCompleto.Contains(filters.Nombre));

            if (!string.IsNullOrWhiteSpace(filters.Sexo))
                query = query.Where(n =>
                    n.Sexo == filters.Sexo);

            return query.ToList();
        }
    }
}
