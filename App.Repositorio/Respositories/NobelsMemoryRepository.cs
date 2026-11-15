using App.Repositorio.Interfaces;
using App.Repositorio.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;

namespace App.Repositorio.Respositories
{
    public class NobelsMemoryRepository : INobelsRepository
    {
        // TODO Implementar todas las operacioens de INobels
        private readonly DataSet _nobelsMemory;

        public NobelsMemoryRepository(DataSet nobelsMemory)
        {
            _nobelsMemory = nobelsMemory;
        }

        // Obtener las propiedades de la clase Nobels
        //Asi creamos las columnas de la tabla de memoria a partir de las propiedades de la clase Nobels
        // Nos ahorramos andar cambiando manualmente las columnas
        private PropertyInfo[] NobelsProperties = typeof(Nobels).GetProperties();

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
            foreach (DataRow row in _nobelsMemory.Tables["Nobels"].Rows)
            {
                nobels.Add(new Nobels
                {
                    Anio = Convert.ToInt32(row["Anio"]),
                    Categoria = Convert.ToString(row["Categoria"]),
                    Premio = Convert.ToString(row["Premio"]),
                    Motivacion = Convert.ToString(row["Motivacion"]),
                    PorcentajePremio = Convert.ToDouble(row["PorcentajePremio"]),
                    IdGalardonado = Convert.ToInt32(row["IdGalardonado"]),
                    TypeGalardonado = Convert.ToString(row["TypeGalardonado"]),
                    NombreCompleto = Convert.ToString(row["NombreCompleto"]),
                    FechaNacimiento = Convert.ToDateTime(row["FechaNacimiento"]),
                    CiudadNacimiento = Convert.ToString(row["CiudadNacimiento"]),
                    PaisNacimiento = Convert.ToString(row["PaisNacimiento"]),
                    Sexo = Convert.ToString(row["Sexo"]),
                    FechaMuerte = Convert.ToDateTime(row["FechaMuerte"] ?? null),
                    CiudadMuerte = Convert.ToString(row["CiudadMuerte"]),
                    PaisMuerte = Convert.ToString(row["PaisMuerte"])
                });
            }
            return nobels;
        }
        public Nobels? GetById(int id)
        {
            return _nobelsMemory.GetById(id);
        }

        //Inssrtar datos
        public void Insert(Nobels nobel)
        {
            DataRow row = _nobelsMemory.Tables["Nobels"].NewRow();

            foreach (PropertyInfo propiedad in NobelsProperties)
            {
                row[propiedad.Name] = propiedad.GetValue(nobel);
            }
        }
            row["TypeGalardonado"] = nobel.TypeGalardonado;
            row["NombreCompleto"] = nobel.NombreCompleto;
            row["FechaNacimiento"] = nobel.FechaNacimiento;
            row["CiudadNacimiento"] = nobel.CiudadNacimiento;
            row["PaisNacimiento"] = nobel.PaisNacimiento;
            row["Sexo"] = nobel.Sexo;
            row["FechaMuerte"] = nobel.FechaMuerte;
            row["CiudadMuerte"] = nobel.CiudadMuerte;
            row["PaisMuerte"] = nobel.PaisMuerte;

            _nobelsMemory.Tables["Nobels"].Rows.Add(row);
        }
        public void Update(Nobels nobel)
        {
            
        }

        //Eliminacion por id_galardonado, ya que es el identificador unico de cada galardonado
        public void Delete(int id_galardonado)
        {
            DataRow row = _nobelsMemory.Tables["Nobels"].Select($"IdGalardonado = {id_galardonado}").FirstOrDefault();
            if (row != null)
            {
                _nobelsMemory.Tables["Nobels"].Rows.Remove(row);
            }
        }
    }
}
