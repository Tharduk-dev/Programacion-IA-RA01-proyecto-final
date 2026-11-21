using App.Repositorio.Configuration;
using App.Repositorio.Infrastructure;
using App.Repositorio.Interfaces;
using App.Repositorio.Models;
using App.Repositorio.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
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
        
        //Según la configuración activa usamos Memoria o Mysql a traves de la interfaz
        private INobelsRepository Repository => _options.CurrentValue.StorageType == "MySql" ? _database : _memory;

        public DataController (
            IOptionsMonitor<DataUseConfig> options,
            NobelsMemoryRepository memory,
            NobelsDataBaseRepository database,
            NobelsDbContext context)
        {
            _options = options;
            _memory = memory;
            _database = database;
            _context = context;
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
        
        //Metodo para pasar los cambios de la memoria a la BD
        public void SyncMemoryDb()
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

        private Nobels DataRowNobel(DataRow row)
        {
            return new Nobels
            {
                Id = Convert.ToInt32(row["Id"]),
                Anyo = Convert.ToInt32(row["Anio"]),
                Categoria = Convert.ToString(row["Categoria"]) ?? string.Empty,
                Premio = Convert.ToString(row["Premio"]) ?? string.Empty,
                Motivacion = GetNullableString(row, "Motivacion"),
                PorcentajePremio = Convert.ToString(row["PorcentajePremio"]) ?? string.Empty,
                IdGalardonado = Convert.ToInt32(row["IdGalardonado"]),
                TipoGalardonado = Convert.ToString(row["TipoGalardonado"]) ?? string.Empty,
                NombreCompleto = Convert.ToString(row["NombreCompleto"]) ?? string.Empty,
                FechaNacimiento = GetNullableDateTime(row, "FechaNacimiento"),
                CiudadNacimiento = GetNullableString(row, "CiudadNacimiento"),
                PaisNacimiento = GetNullableString(row, "PaisNacimiento"),
                Sexo = GetNullableString(row, "Sexo"),
                NombreOrganizacion = GetNullableString(row, "NombreOrganizacion"),
                CiudadOrganizacion = GetNullableString(row, "CiudadOrganizacion"),
                PaisOrganizacion = GetNullableString(row, "PaisOrganizacion"),
                FechaMuerte = GetNullableDateTime(row, "FechaMuerte"),
                CiudadMuerte = GetNullableString(row, "CiudadMuerte"),
                PaisMuerte = GetNullableString(row, "PaisMuerte")
            };
        }

        private string? GetNullableString(DataRow row, string columnName)
        {
            if (row.IsNull(columnName))
                return null;

            return Convert.ToString(row[columnName]);
        }

        private DateTime? GetNullableDateTime(DataRow row, string columnName)
        {
            if (row.IsNull(columnName))
                return null;

            return Convert.ToDateTime(row[columnName]);
        }

        //Carga los datos en BD en memoria, eliminado lo que hubiera en memoria
        public void LoadDatabaseToMemory()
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

        public void TempTableDelete()
        {
            _context.Nobels.RemoveRange(_context.Nobels);
            _context.SaveChanges();
        }
    }
}
