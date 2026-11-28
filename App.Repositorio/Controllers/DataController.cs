using App.Repositorio.Configuration;
using App.Repositorio.Infrastructure;
using App.Repositorio.Interfaces;
using App.Models.Models;
using App.Repositorio.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MySqlConnector;
using System.Data;


namespace App.Repositorio.Controllers
{
    //Desde aqui se lanzan las petiicones contra los datos
    public class DataController
    {
        //Añadimos context
        private readonly NobelsDbContext _context;
        private readonly IOptionsMonitor<DataUseConfig> _options;
        private readonly NobelsMemoryRepository _memory;
        private readonly NobelsDataBaseRepository _database;
        private readonly string _connectionString;

        //Según la configuración activa usamos Memoria o Mysql a traves de la interfaz
        private INobelsRepository Repository => _options.CurrentValue.StorageType == "MySql" ? _database : _memory;

        public DataController (IOptionsMonitor<DataUseConfig> options,NobelsMemoryRepository memory,
            NobelsDataBaseRepository database,NobelsDbContext context,IConfiguration configuration)
        {
            _options = options;
            _memory = memory;
            _database = database;
            _context = context;
            _connectionString = configuration.GetConnectionString("MySql") ?? throw new InvalidOperationException("No se ha configurado la conexión MySql.");
        }

        public List<Nobels> GetAll()
        {
            return Repository.GetAll();
        }

        public Nobels? GetById(int id)
        {
            return Repository.GetById(id);
        }
        public void Insert(Nobels nobel)
        {
            Repository.Insert(nobel);
        }
        public void Update(Nobels nobel)
        {
            Repository.Update(nobel);
        }
        public void Delete(int id)
        {
            Repository.Delete(id);
        }

        public List<Nobels> Search(NobelsFilter filters)
        {
            return Repository.Search(filters);
        }

        // De memoria a DDBB
        public void DaoMemoryToDataBase()
        {
            var dataSet = _memory.GetDataSet();
            if (!dataSet.HasChanges())return;
            
            // Usamos using indicando el ambito, solo como ejemplo
            using (var connection = new MySqlConnection(_connectionString))
            {
                using (var adapter = new MySqlDataAdapter("SELECT * FROM Nobels", connection))
                {
                    using (var commandBuilder = new MySqlCommandBuilder(adapter))
                    {
                        connection.Open();
                        adapter.Update(dataSet, "Nobels");
                    }
                }
            }
        }

        //De DDBB a memoria
        public void DaoDataBaseToMemory()
        {
            var dataSet = _memory.GetDataSet();

            if (dataSet.HasChanges())
            {
                throw new InvalidOperationException("Hay cambios pendientes en memoria. " + "Guárdalos antes de recargar los datos.");
            }
            // Usamos using indicando el ambito, solo como ejemplo
            using (var connection = new MySqlConnection(_connectionString))
            {
                using (var adapter = new MySqlDataAdapter("SELECT * FROM Nobels", connection))
                {
                    connection.Open();
                    // Eliminamos los registros anteriores de memoria.
                    dataSet.Tables["Nobels"]!.Clear();
                    // Cargamos los registros actuales de MySQL.
                    adapter.Fill(dataSet, "Nobels");
                    //Fill() se comporta de la siguiente manera, Si la tabla no existe en el DataSet, la crea y define sus columnas.
                    //Si ya existe, utiliza su estructura para cargar los datos.
                    //Nosotros ya creamos 
                }
            }
        }

        // Metodos para sincronización Usando Context, Vamos a usar Dao para la sincronizacion con el DataSet
        
        //Metodo para pasar los cambios de la memoria a la BD
        public void MemoryToDataBase()
        {
            var datos = _memory.GetDataSet();
            if (!datos.HasChanges()) return;
            
            var tabla = datos.Tables["Nobels"]!;
            using var transaction = _context.Database.BeginTransaction();
            foreach (DataRow row in tabla.Rows)
            {
                switch (row.RowState)
                {
                    case DataRowState.Added:
                    {
                        var nobel = DataRowNobel(row);
                        _context.Nobels.Add(nobel);
                        break;
                    }
                    case DataRowState.Modified:
                    {
                        var id = (int)row["Id"];
                        var nobelBd = _context.Nobels.Find(id);
                        if (nobelBd == null) break;
                        var nobelMemoria = DataRowNobel(row);
                        foreach (var propiedad in typeof(Nobels).GetProperties())
                        {
                            if (propiedad.Name == "Id") continue;
                            var valor = propiedad.GetValue(nobelMemoria);
                            propiedad.SetValue(nobelBd, valor);
                        }

                        break;
                    }
                    case DataRowState.Deleted:
                    {
                        var id = (int)row["Id", DataRowVersion.Original];
                        var nobelBd = _context.Nobels.Find(id);
                        if (nobelBd == null) break;
                        
                        _context.Nobels.Remove(nobelBd);
                        break;
                    }
                    case DataRowState.Detached:
                    case DataRowState.Unchanged:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            _context.SaveChanges();
            transaction.Commit();
            tabla.AcceptChanges();
        }

        //Carga los datos de BD en memoria, eliminando lo que hubiera en memoria
        public void DatabaseToMemory()
        {
            List<Nobels> nobels = _database.GetAll();

            DataTable tabla = _memory.GetDataSet().Tables["Nobels"]!;

            // Limpiar los datos que hay actualmente en memoria
            tabla.Rows.Clear();

            // Cargar los datos actuales de la base de datos
            foreach (Nobels nobel in nobels)
            {
                _memory.Insert(nobel);
            }

            // Marcar la carga como estado inicial
            tabla.AcceptChanges();
        }

        private Nobels DataRowNobel(DataRow row)
        {
            var nobel = new Nobels();
            foreach (var propiedad in Nobels.ObtenerPropiedades())
            {
                var nombre = propiedad.Name;

                if (!row.Table.Columns.Contains(nombre)) continue;

                var valor = row[nombre];

                if (valor == DBNull.Value)
                    valor = null;

                if (valor != null)
                {
                    var tipo = Nullable.GetUnderlyingType(propiedad.PropertyType) ?? propiedad.PropertyType;
                    valor = Convert.ChangeType(valor, tipo);
                }

                propiedad.SetValue(nobel, valor);
            }

            return nobel;
        }

        //Conteo de filas
        public int GetDatabaseRecordCount()
        {
            return _context.Nobels.Count();
        }

        //Carga inicial
        public void InsertManyToDatabase(IEnumerable<Nobels> nobels)
        {
            _database.InsertRange(nobels);
        }
    }
}
