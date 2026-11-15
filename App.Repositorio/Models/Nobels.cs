using App.Repositorio.Configuration;
using Microsoft.Data.Sqlite;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositorio.Models
{
    // TODO Pensar en obtener menos datos de los que trae el csv
    public class Nobels : ConnectionConfig
    {
        public int Anio { get; set; } // year
        public string Categoria { get; set; } // category
        public string Premio { get; set; } // prize
        public string Motivacion { get; set; } // motivation
        public string PorcentajePremio { get; set; } // prize_share
        public int IdGalardonado { get; set; } // laureate_id
        public string TypeGalardonado { get; set; } // laureate_type
        public string NombreCompleto { get; set; } // full_name
        public DateTime FechaNacimiento { get; set; } // birth_date
        public string CiudadNacimiento { get; set; } // birth_city
        public string PaisNacimiento { get; set; } // birth_country
        public string Sexo { get; set; } // sex
        public string NombreOrganizacion { get; set; } // organization_name
        public string CiudadOrganizacion { get; set; } // organization_city
        public string PaisOrganizacion { get; set; } // organization_country
        public DateTime? FechaMuerte { get; set; } // death_date
        public string CiudadMuerte { get; set; } // death_city
        public string PaisMuerte { get; set; } // death_country

        public Nobels(int anio, string categoria, string premio, string motivacion, string porcentaje_premio, int id_galardonado, string type_galardonado, string nombre_completo, DateTime fecha_nacimiento, string ciudad_nacimiento, string pais_nacimiento, string sexo, string nombre_organizacion, string ciudad_organizacion, string pais_organizacion, DateTime fecha_muerte, string ciudad_muerte, string pais_muerte)
        {
            Anio = anio;
            Categoria = categoria;
            Premio = premio;
            Motivacion = motivacion;
            PorcentajePremio = porcentaje_premio;
            IdGalardonado = id_galardonado;
            TypeGalardonado = type_galardonado;
            NombreCompleto = nombre_completo;
            FechaNacimiento = fecha_nacimiento;
            CiudadNacimiento = ciudad_nacimiento;
            PaisNacimiento = pais_nacimiento;
            Sexo = sexo;
            NombreOrganizacion = nombre_organizacion;
            CiudadOrganizacion = ciudad_organizacion;
            PaisOrganizacion = pais_organizacion;
            FechaMuerte = fecha_muerte;
            CiudadMuerte = ciudad_muerte;
            PaisMuerte = pais_muerte;
        }

        public Nobels()
        {
            // Constructor vacío
        }

        public void DisplayNobelInfo()
        {
            Console.WriteLine($"Año: {Anio}");
            Console.WriteLine($"Categoría: {Categoria}");
            Console.WriteLine($"Premio: {Premio}");
            Console.WriteLine($"Motivación: {Motivacion}");
            Console.WriteLine($"Porcentaje del premio: {PorcentajePremio}");
            Console.WriteLine($"ID del galardonado: {IdGalardonado}");
            Console.WriteLine($"Tipo de galardonado: {TypeGalardonado}");
            Console.WriteLine($"Nombre completo: {NombreCompleto}");
            Console.WriteLine($"Fecha de nacimiento: {FechaNacimiento.ToShortDateString()}");
            Console.WriteLine($"Ciudad de nacimiento: {CiudadNacimiento}");
            Console.WriteLine($"País de nacimiento: {PaisNacimiento}");
            Console.WriteLine($"Sexo: {Sexo}");
            Console.WriteLine($"Nombre de la organización: {NombreOrganizacion}");
            Console.WriteLine($"Ciudad de la organización: {CiudadOrganizacion}");
            Console.WriteLine($"País de la organización: {PaisOrganizacion}");
            Console.WriteLine($"Fecha de muerte: {FechaMuerte?.ToShortDateString()}");
            Console.WriteLine($"Ciudad de muerte: {CiudadMuerte}");
            Console.WriteLine($"País de muerte: {PaisMuerte}");
        }

        //=============================================
        // Usaremos LINQ SOLO PARA CONSULTAS; ORDENACIONES; FILTRADOS; ETC. NO PARA INSERTAR; ACTUALIZAR O ELIMINAR
        //=============================================

        //RECORDATORIO usar using para que siempre se cierre la conexion a la base de datos

        // Insert
        public void Insert()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string query = @"INSERT INTO nobels (anio, categoria, premio, motivacion, porcentaje_premio, id_galardonado, type_galardonado, nombre_completo, fecha_nacimiento, ciudad_nacimiento, pais_nacimiento, sexo, nombre_organizacion, ciudad_organizacion, pais_organizacion, fecha_muerte, ciudad_muerte, pais_muerte) 
                                 VALUES (@anio, @categoria, @premio, @motivacion, @porcentaje_premio, @id_galardonado, @type_galardonado, @nombre_completo, @fecha_nacimiento, @ciudad_nacimiento, @pais_nacimiento, @sexo, @nombre_organizacion, @ciudad_organizacion, @pais_organizacion, @fecha_muerte, @ciudad_muerte, @pais_muerte)";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@anio", Anio);
                    cmd.Parameters.AddWithValue("@categoria", Categoria);
                    cmd.Parameters.AddWithValue("@premio", Premio);
                    cmd.Parameters.AddWithValue("@motivacion", Motivacion);
                    cmd.Parameters.AddWithValue("@porcentaje_premio", PorcentajePremio);
                    cmd.Parameters.AddWithValue("@id_galardonado", IdGalardonado);
                    cmd.Parameters.AddWithValue("@type_galardonado", TypeGalardonado);
                    cmd.Parameters.AddWithValue("@nombre_completo", NombreCompleto);
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", FechaNacimiento);
                    cmd.Parameters.AddWithValue("@ciudad_nacimiento", CiudadNacimiento);
                    cmd.Parameters.AddWithValue("@pais_nacimiento", PaisNacimiento);
                    cmd.Parameters.AddWithValue("@sexo", Sexo);
                    cmd.Parameters.AddWithValue("@nombre_organizacion", NombreOrganizacion);
                    cmd.Parameters.AddWithValue("@ciudad_organizacion", CiudadOrganizacion);
                    cmd.Parameters.AddWithValue("@pais_organizacion", PaisOrganizacion);
                    cmd.Parameters.AddWithValue("@fecha_muerte", FechaMuerte);
                    cmd.Parameters.AddWithValue("@ciudad_muerte", CiudadMuerte);
                    cmd.Parameters.AddWithValue("@pais_muerte", PaisMuerte);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Update
        public void Update()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string query = @"UPDATE nobels SET anio = @anio, categoria = @categoria, premio = @premio, motivacion = @motivacion, porcentaje_premio = @porcentaje_premio, type_galardonado = @type_galardonado, nombre_completo = @nombre_completo, fecha_nacimiento = @fecha_nacimiento, ciudad_nacimiento = @ciudad_nacimiento, pais_nacimiento = @pais_nacimiento, sexo = @sexo, nombre_organizacion = @nombre_organizacion, ciudad_organizacion = @ciudad_organizacion, pais_organizacion = @pais_organizacion, fecha_muerte = @fecha_muerte, ciudad_muerte = @ciudad_muerte, pais_muerte = @pais_muerte WHERE id_galardonado = @id_galardonado";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@anio", Anio);
                    cmd.Parameters.AddWithValue("@categoria", Categoria);
                    cmd.Parameters.AddWithValue("@premio", Premio);
                    cmd.Parameters.AddWithValue("@motivacion", Motivacion);
                    cmd.Parameters.AddWithValue("@porcentaje_premio", PorcentajePremio);
                    cmd.Parameters.AddWithValue("@id_galardonado", IdGalardonado);
                    cmd.Parameters.AddWithValue("@type_galardonado", TypeGalardonado);
                    cmd.Parameters.AddWithValue("@nombre_completo", NombreCompleto);
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", FechaNacimiento);
                    cmd.Parameters.AddWithValue("@ciudad_nacimiento", CiudadNacimiento);
                    cmd.Parameters.AddWithValue("@pais_nacimiento", PaisNacimiento);
                    cmd.Parameters.AddWithValue("@sexo", Sexo);
                    cmd.Parameters.AddWithValue("@nombre_organizacion", NombreOrganizacion);
                    cmd.Parameters.AddWithValue("@ciudad_organizacion", CiudadOrganizacion);
                    cmd.Parameters.AddWithValue("@pais_organizacion", PaisOrganizacion);
                    cmd.Parameters.AddWithValue("@fecha_muerte", FechaMuerte);
                    cmd.Parameters.AddWithValue("@ciudad_muerte", CiudadMuerte);
                    cmd.Parameters.AddWithValue("@pais_muerte", PaisMuerte);
                }
            }
        }

        //Delete
        public void Delete()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string query = "DELETE FROM nobels WHERE id_galardonado = @id_galardonado";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id_galardonado", IdGalardonado);
                }
            }
        }

        //Obtener por id_galardonado
        public static Nobels? GetById(int id_galardonado)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT * FROM nobels WHERE id_galardonado = @id_galardonado";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id_galardonado", id_galardonado);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Nobels nobel = new Nobels();
                            nobel.Parse(reader);
                            return nobel;
                        }
                    }
                }
            }
            return null;
        }

        public void Parse(SqliteDataReader reader)
        {
            this.Anio = reader.GetInt32(0);
            this.Categoria = reader.GetString(1);
            this.Premio = reader.GetString(2);
            this.Motivacion = reader.GetString(3);
            this.PorcentajePremio = reader.GetString(4);
            this.IdGalardonado = reader.GetInt32(5);
            this.TypeGalardonado = reader.GetString(6);
            this.NombreCompleto = reader.GetString(7);
            this.FechaNacimiento = reader.GetDateTime(8);
            this.CiudadNacimiento = reader.GetString(9);
            this.PaisNacimiento = reader.GetString(10);
            this.Sexo = reader.GetString(11);
            this.NombreOrganizacion = reader.GetString(12);
            this.CiudadOrganizacion = reader.GetString(13);
            this.PaisOrganizacion = reader.GetString(14);
            this.FechaMuerte = reader.GetDateTime(15);
            this.CiudadMuerte = reader.GetString(16);
        }
    }
}