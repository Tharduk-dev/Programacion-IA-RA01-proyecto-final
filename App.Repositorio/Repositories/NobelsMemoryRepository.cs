using App.Repositorio.Interfaces;
using App.Models.Models;
using System.Data;
using System.Reflection;

namespace App.Repositorio.Repositories
{
    public class NobelsMemoryRepository : INobelsRepository
    {
        private readonly DataSet _nobelsMemory;
        
        // TODO: Usar ActiveRows para no necesitar añadir la condición en todas las consultas
        
        
        //private  IEnumerable<DataRow> ActiveRows => _nobelsMemory.Tables["Nobels"]!
        //    .AsEnumerable().Where(r => r.RowState != DataRowState.Deleted);

        
        // Obtenemos las propiedades de la clase Nobels
        private PropertyInfo[] NobelsProperties = typeof(Nobels).GetProperties();
        
        public NobelsMemoryRepository()
        {
            _nobelsMemory = new DataSet();
            var table = new DataTable("Nobels");
            
            // Utilizamos las propiedades obtenidas antes para la generación automática de las columnas
            foreach (var propiedad in NobelsProperties)
            {
                // Usamos Reflection para inferir el tipo de dato
                var tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
                table.Columns.Add(propiedad.Name, tipo);
            }

            _nobelsMemory.Tables.Add(table);
        }

        public List<Nobels> GetAll()
        {
            var nobelList = new List<Nobels>();
            foreach (DataRow row in _nobelsMemory.Tables["Nobels"]!.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                nobelList.Add(RowToNobel(row));
            }
            return nobelList;
        }

        public Nobels? GetById(int id)
        {
            var row = _nobelsMemory.Tables["Nobels"]!.Select($"Id = {id}")
                .FirstOrDefault(row => row.RowState != DataRowState.Deleted);
            if (row == null) return null;

            return RowToNobel(row);
        }

        //Insertar datos
        public void Insert(Nobels nobel)
        {
            var ultimoId = _nobelsMemory.Tables["Nobels"]!.AsEnumerable()
                .Select(row => row.Field<int>("Id")).DefaultIfEmpty(0).Max();
            
            var row = _nobelsMemory.Tables["Nobels"]!.NewRow();
            foreach (var propiedad in NobelsProperties)
            {
                //Si el Nobel va con ID no se le debe generar uno nuevo, pues viene de BBDD o de la carga
                if (propiedad.Name == "Id")
                    row[propiedad.Name] = nobel.Id > 0 ? nobel.Id : ultimoId + 1;
                else
                    row[propiedad.Name] = propiedad.GetValue(nobel) ?? DBNull.Value;
            }

            _nobelsMemory.Tables["Nobels"]!.Rows.Add(row);
        }
     
        //Update
        public void Update(Nobels nobel)
        {
            //LINQ
            var row = _nobelsMemory.Tables["Nobels"]!.AsEnumerable().Where(r => r.RowState != DataRowState.Deleted)
                .FirstOrDefault(r => r.Field<int>("Id") == nobel.Id);

            if (row == null) return;
            foreach (var propiedad in NobelsProperties)
            {
                if (propiedad.Name == "Id") continue;
                row[propiedad.Name] = propiedad.GetValue(nobel) ?? DBNull.Value;
            }
        }

        //Eliminación por ID, ya que es el identificador único de cada galardonado
        public void Delete(int id)
        {
            var row = _nobelsMemory.Tables["Nobels"]!.Select($"Id = {id}").FirstOrDefault(row => row.RowState != DataRowState.Deleted);
            if (row == null)  return;
            row.Delete();
        }

        public List<Nobels> Search(NobelsFilter filters)
        {
            //Tomamos todos los registros y vamos filtrando
            var nobelList = GetAll();

            if (filters.Anyo.HasValue)
                nobelList = [.. nobelList.Where(n => n.Anyo == filters.Anyo.Value)];

            if (!string.IsNullOrWhiteSpace(filters.Categoria))
                nobelList = [.. nobelList.Where(n => n.Categoria.Contains(filters.Categoria, StringComparison.OrdinalIgnoreCase))];

            if (!string.IsNullOrWhiteSpace(filters.PaisNacimiento))
                nobelList = [.. nobelList.Where(n =>n.PaisNacimiento != null && n.PaisNacimiento.Contains(filters.PaisNacimiento, 
                    StringComparison.OrdinalIgnoreCase))];

            if (!string.IsNullOrWhiteSpace(filters.Nombre))
                nobelList = [ .. nobelList.Where(n =>n.NombreCompleto.Contains(filters.Nombre, StringComparison.OrdinalIgnoreCase))];

            if (!string.IsNullOrWhiteSpace(filters.Sexo))
                nobelList = [.. nobelList.Where(n =>string.Equals(n.Sexo, filters.Sexo, StringComparison.OrdinalIgnoreCase))];

            if (!string.IsNullOrWhiteSpace(filters.Premio))
                nobelList = [.. nobelList.Where(n => string.Equals(n.Premio, filters.Premio, StringComparison.OrdinalIgnoreCase))];

            return nobelList;
        }

        public List<Nobels> GetPaged(NobelsFilter? filters,int page,int pageSize,out int totalRecords)
        {
            if (page < 1)page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;
            // Obtener los registros activos
            var query = GetAll().AsQueryable();

            // Aplicar filtros si existen
            if (filters is not null)
            {
                if (filters.Anyo.HasValue)
                    query = query.Where(n => n.Anyo == filters.Anyo.Value);

                if (!string.IsNullOrWhiteSpace(filters.Categoria))
                    query = query.Where(n =>n.Categoria.Contains(filters.Categoria, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(filters.PaisNacimiento))
                    query = query.Where(n =>n.PaisNacimiento != null &&
                        n.PaisNacimiento.Contains(filters.PaisNacimiento, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(filters.Nombre))
                    query = query.Where(n =>n.NombreCompleto.Contains(filters.Nombre, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(filters.Sexo))
                    query = query.Where(n =>string.Equals(n.Sexo, filters.Sexo, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(filters.Premio))
                    query = query.Where(n =>n.Premio.Contains(filters.Premio, StringComparison.OrdinalIgnoreCase));
            }

            // Contar los resultados después de filtrar
            totalRecords = query.Count();

            // Ordenar y obtener la página solicitada
            return [.. query.OrderBy(n => n.Id).Skip((page - 1) * pageSize).Take(pageSize)];
        }

        /// <summary>
        /// Convierte un tipo ROW en un tipe Nobels
        /// </summary>
        /// <returns>Nobels object</returns>
        private Nobels RowToNobel(DataRow row)
        {
            var nobel = new Nobels();
            foreach (var propiedad in NobelsProperties)
            {
                //Definimos tipo nullable para los parametros que así lo sean.
                var tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
                var valor = row[propiedad.Name];
                propiedad.SetValue(nobel, valor == DBNull.Value ? null : Convert.ChangeType(valor, tipo));
            }
            return nobel;
        }

        public DataSet GetDataSet()
        {
            return this._nobelsMemory;
        }
    }
}

