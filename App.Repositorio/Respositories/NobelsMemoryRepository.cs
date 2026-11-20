using App.Repositorio.Interfaces;
using App.Repositorio.Models;
using System.Data;
using System.Reflection;

namespace App.Repositorio.Respositories
{
    public class NobelsMemoryRepository : INobelsRepository
    {
        // TODO Implementar todas las operacioens de INobels
        private readonly DataSet _nobelsMemory;

        // Obtener las propiedades de la clase Nobels
        // Asi creamos las columnas de la tabla de memoria a partir de las propiedades de la clase Nobels
        // Nos ahorramos andar cambiando manualmente las columnas
        // TODO Si se decide poner de forma manual borrar este bloque.
        private PropertyInfo[] NobelsProperties = typeof(Nobels).GetProperties();

        //Constructor
        public NobelsMemoryRepository()
        {
            //Vamos a usar reflection para crear la tabla de memoria a partir de la clase Nobels
            _nobelsMemory = new DataSet();

            DataTable table = new DataTable("Nobels");

            // Crear las columnas de la tabla a partir de las propiedades
            foreach (PropertyInfo propiedad in NobelsProperties)
            {
                // Obtener el tipo de dato
                Type tipo = Nullable.GetUnderlyingType(propiedad.PropertyType)
                            ?? propiedad.PropertyType;

                // Crear la columna
                table.Columns.Add(propiedad.Name, tipo);
            }

            _nobelsMemory.Tables.Add(table);
        }

        public List<Nobels> GetAll()
        {
            List<Nobels> nobels = new List<Nobels>();
            foreach (DataRow row in _nobelsMemory.Tables["Nobels"]!.Rows)
            {
                // Crear una instancia de Nobels a partir de la fila
                Nobels nobel = new Nobels();
                foreach (PropertyInfo propiedad in NobelsProperties)
                    {
                    Type tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
                    // Obtener el valor de la columna
                    object valor = row[propiedad.Name];
                    if (valor == DBNull.Value)
                    {
                        propiedad.SetValue(nobel, null);
                    }
                    else
                    {
                        propiedad.SetValue(nobel, Convert.ChangeType(valor, tipo));
                    }
                }
                nobels.Add(nobel);
            }
            return nobels;
        }

        //Insertar datos
        public void Insert(Nobels nobel)
        {
            DataRow row = _nobelsMemory.Tables["Nobels"]!.NewRow();

            foreach (PropertyInfo propiedad in NobelsProperties)
            {
                row[propiedad.Name] = propiedad.GetValue(nobel) ?? DBNull.Value;
            }
            _nobelsMemory.Tables["Nobels"]!.Rows.Add(row);
        }
     
        //Update
        public void Update(Nobels nobel)
        {
            //LINQ
            DataRow row = _nobelsMemory.Tables["Nobels"]!
                .AsEnumerable()
                .FirstOrDefault(r => r.Field<int>("Id") == nobel.Id)!;

            if (row != null)
            {
                foreach (PropertyInfo propiedad in NobelsProperties)
                {
                    row[propiedad.Name] = propiedad.GetValue(nobel) ?? DBNull.Value;
                }
            }
        }

        //Eliminacion por id, ya que es el identificador unico de cada galardonado
        public void Delete(int id)
        {
            DataRow row = _nobelsMemory.Tables["Nobels"]!.Select($"Id = {id}").FirstOrDefault()!;
            if (row != null)
            {
                _nobelsMemory.Tables["Nobels"]!.Rows.Remove(row);
            }
        }

        public Nobels? GetById(int id)
        {
            DataRow row = _nobelsMemory.Tables["Nobels"]!.Select($"Id = {id}").FirstOrDefault()!;
            if (row != null)
            {
                Nobels nobel = new Nobels();
                foreach (PropertyInfo propiedad in NobelsProperties)
                {
                    //Definimos tipo nullable para los parametros que así lo sean.
                    Type tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
                    object valor = row[propiedad.Name];
                    if (valor == DBNull.Value)
                    {
                        propiedad.SetValue(nobel, null);
                    }
                    else
                    {
                        propiedad.SetValue(nobel, Convert.ChangeType(valor, tipo));
                    }
                }
                return nobel;
            }
            return null;
        }

        public List<Nobels> Search(NobelsFilter filters)
        {
            //Tomamos todos los registros y vamos filtrando
            var nobels = GetAll();

            if (filters.Anio.HasValue)
                nobels = nobels.Where(n =>
                    n.Anio == filters.Anio.Value).ToList();

            if (!string.IsNullOrWhiteSpace(filters.Categoria))
                nobels = nobels.Where(n =>
                    n.Categoria.Contains(filters.Categoria,
                        StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(filters.Pais))
                nobels = nobels.Where(n =>
                    n.PaisNacimiento.Contains(filters.Pais,
                        StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(filters.Nombre))
                nobels = nobels.Where(n =>
                    n.NombreCompleto.Contains(filters.Nombre,
                        StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(filters.Sexo))
                nobels = nobels.Where(n =>
                    n.Sexo.Equals(filters.Sexo,
                        StringComparison.OrdinalIgnoreCase)).ToList();

            return nobels;
        }

        public DataSet GetDataSet()
        {
            return this._nobelsMemory;
        }
    }
}

