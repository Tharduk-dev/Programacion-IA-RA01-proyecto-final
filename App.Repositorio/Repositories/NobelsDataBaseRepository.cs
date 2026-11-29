using App.Repositorio.Infrastructure;
using App.Repositorio.Interfaces;
using App.Models.Models;


namespace App.Repositorio.Repositories
{
    public class NobelsDataBaseRepository : INobelsRepository
    {
        //Aquí hay que implementar la Configura MySQL, Code First y las migraciones además de los CRUD de INobels
        private readonly NobelsDbContext _context;

        public NobelsDataBaseRepository(NobelsDbContext context)
        {
            _context = context;
        }
        
        public List<Nobels> GetAll()
        {
            return [.. _context.Nobels]; //ToList()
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
            var nobel = _context.Nobels.Find(id);
            if (nobel == null) return;
            _context.Nobels.Remove(nobel);
            _context.SaveChanges();
        }

        public Nobels? GetById(int id)
        {
            return _context.Nobels.Find(id);
        }

        public List<Nobels> Search(NobelsFilter filters)
        {
            IQueryable<Nobels> query = _context.Nobels;

            if (filters.Anyo.HasValue)
                query = query.Where(n => n.Anyo == filters.Anyo.Value);

            if (!string.IsNullOrWhiteSpace(filters.Categoria))
                query = query.Where(n => n.Categoria.Contains(filters.Categoria));

            if (!string.IsNullOrWhiteSpace(filters.PaisNacimiento))
                query = query.Where(n => n.PaisNacimiento != null && n.PaisNacimiento.Contains(filters.PaisNacimiento));

            if (!string.IsNullOrWhiteSpace(filters.Nombre))
                query = query.Where(n => n.NombreCompleto.Contains(filters.Nombre));

            if (!string.IsNullOrWhiteSpace(filters.Sexo))
                query = query.Where(n => n.Sexo == filters.Sexo);
            
            if (!string.IsNullOrWhiteSpace(filters.Premio))
                query = query.Where(n => n.Premio.Contains(filters.Premio));

            return [.. query]; //ToList()
        }

        public List<Nobels> GetPaged(NobelsFilter? filters, int page, int pageSize, out int totalRecords)
        {
            IQueryable<Nobels> query = _context.Nobels;

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;
            //Aplicar filtros si se han proporcionado
            if (filters is not null)
            {
                if (filters.Anyo.HasValue)
                    query = query.Where(n => n.Anyo == filters.Anyo.Value);

                if (!string.IsNullOrWhiteSpace(filters.Categoria))
                    query = query.Where(n => n.Categoria.Contains(filters.Categoria));

                if (!string.IsNullOrWhiteSpace(filters.PaisNacimiento))
                    query = query.Where(n =>
                        n.PaisNacimiento != null &&
                        n.PaisNacimiento.Contains(filters.PaisNacimiento));

                if (!string.IsNullOrWhiteSpace(filters.Nombre))
                    query = query.Where(n =>
                        n.NombreCompleto.Contains(filters.Nombre));

                if (!string.IsNullOrWhiteSpace(filters.Sexo))
                    query = query.Where(n => n.Sexo == filters.Sexo);

                if (!string.IsNullOrWhiteSpace(filters.Premio))
                    query = query.Where(n => n.Premio.Contains(filters.Premio));
            }

            //Contar los resultados después de aplicar los filtros
            totalRecords = query.Count();

            //Obtener únicamente los registros de la página solicitada
            return [.. query.OrderBy(n => n.Id).Skip((page - 1) * pageSize).Take(pageSize)];
        }

        //Carga inicial
        public void InsertRange(IEnumerable<Nobels> nobels)
        {
            _context.Nobels.AddRange(nobels);
            _context.SaveChanges();
        }
    }
}
