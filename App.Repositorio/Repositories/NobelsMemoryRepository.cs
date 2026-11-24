using App.Repositorio.Interfaces;
using App.Repositorio.Models;
using System.Data;
using System.Reflection;

namespace App.Repositorio.Repositories
{
    public class NobelsMemoryRepository : INobelsRepository
    {
        private readonly DataSet _nobelsMemory;
        
        // TODO: Usar ActiveRows para no necesitar añadir la condición en todas las consultas
        private  IEnumerable<DataRow> ActiveRows => _nobelsMemory.Tables["Nobels"]!
            .AsEnumerable().Where(r => r.RowState != DataRowState.Deleted);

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
                
                // Crear una instancia de Nobels a partir de la fila
                var nobel = new Nobels();
                foreach (var propiedad in NobelsProperties)
                {
                    var tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
                    // Obtener el valor de la columna
                    var valor = row[propiedad.Name];
                    
                    propiedad.SetValue(nobel, valor == DBNull.Value ? null : Convert.ChangeType(valor, tipo));
                }
                nobelList.Add(nobel);
            }
            return nobelList;
        }

        //Insertar datos
        public void Insert(Nobels nobel)
        {
            var ultimoId = _nobelsMemory.Tables["Nobels"]!.AsEnumerable()
                .Select(row => row.Field<int>("Id")).DefaultIfEmpty(0).Max();
            
            var row = _nobelsMemory.Tables["Nobels"]!.NewRow();
            foreach (var propiedad in NobelsProperties)
            {
                if (propiedad.Name == "Id")
                    row[propiedad.Name] = ultimoId + 1;
                else
                    row[propiedad.Name] = propiedad.GetValue(nobel) ?? DBNull.Value;
            }

            _nobelsMemory.Tables["Nobels"]!.Rows.Add(row);
        }
     
        //Update
        public void Update(Nobels nobel)
        {
            //LINQ
            var row = _nobelsMemory.Tables["Nobels"]!.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .FirstOrDefault(r => r.Field<int>("Id") == nobel.Id)
                ;

            if (row == null) return;
            foreach (var propiedad in NobelsProperties)
            {
                row[propiedad.Name] = propiedad.GetValue(nobel) ?? DBNull.Value;
            }
        }

        //Eliminación por ID, ya que es el identificador único de cada galardonado
        public void Delete(int id)
        {
            var row = _nobelsMemory.Tables["Nobels"]!.Select($"Id = {id}")
                .FirstOrDefault(row => row.RowState != DataRowState.Deleted);
            if (row == null)  return;
            row.Delete();
        }

        public Nobels? GetById(int id)
        {
            var row = _nobelsMemory.Tables["Nobels"]!.Select($"Id = {id}")
                .FirstOrDefault(row => row.RowState != DataRowState.Deleted);
            if (row == null) return null;
            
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

        public List<Nobels> Search(NobelsFilter filters)
        {
            //Tomamos todos los registros y vamos filtrando
            var nobelList = GetAll();

            if (filters.Anyo.HasValue)
                nobelList = [.. nobelList.Where(n => n.Anyo == filters.Anyo.Value)];

            if (!string.IsNullOrWhiteSpace(filters.Categoria))
                nobelList = [.. nobelList.Where(n => 
                    n.Categoria.Contains(filters.Categoria, StringComparison.OrdinalIgnoreCase))
                ];

            if (!string.IsNullOrWhiteSpace(filters.PaisNacimiento))
                nobelList = [.. nobelList.Where(n =>
                        n.PaisNacimiento != null 
                        && n.PaisNacimiento.Contains(filters.PaisNacimiento, StringComparison.OrdinalIgnoreCase))
                ];

            if (!string.IsNullOrWhiteSpace(filters.Nombre))
                nobelList = [ .. nobelList.Where(n =>
                        n.NombreCompleto.Contains(filters.Nombre, StringComparison.OrdinalIgnoreCase))
                ];

            if (!string.IsNullOrWhiteSpace(filters.Sexo))
                nobelList = [.. nobelList.Where(n =>
                    string.Equals(n.Sexo, filters.Sexo, StringComparison.OrdinalIgnoreCase))
                ];

            if (!string.IsNullOrWhiteSpace(filters.Premio))
                nobelList = [.. nobelList.Where(n => 
                    string.Equals(n.Premio, filters.Premio, StringComparison.OrdinalIgnoreCase))
                ];

            return nobelList;
        }

        public DataSet GetDataSet()
        {
            return this._nobelsMemory;
        }
    }
}

