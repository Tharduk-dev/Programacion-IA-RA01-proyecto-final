using App.Repositorio.Interfaces;
using App.Repositorio.Models;
using MySql.Data.MySqlClient;

namespace App.Repositorio.Respositories
{
    public class NobelsDataBaseRepository : INobelsRepository
    {
        //Aqui hay que implementar la Configura MySQL, Code First y las migraciones además de Los CRUD de INobels
        // TODO Implementar las operaciones de Nobels que ya están hechas, Aquí.
        public List<Nobels> GetAll()
        {
            throw new NotImplementedException();
        }
        public void Insert(Nobels nobel)
        {
            //_context.Nobels.Add(nobel);
            //_context.SaveChanges();
            /*
            using (var connection = new MySqlConnection(ConnectionConfig.ConnectionString))
            {
                connection.Open();
                string query = @"INSERT INTO nobels (anio, categoria, premio, motivacion, porcentaje_premio, id_galardonado, type_galardonado, nombre_completo, fecha_nacimiento, ciudad_nacimiento, pais_nacimiento, sexo, nombre_organizacion, ciudad_organizacion, pais_organizacion, fecha_muerte, ciudad_muerte, pais_muerte) 
                                 VALUES (@anio, @categoria, @premio, @motivacion, @porcentaje_premio, @id_galardonado, @type_galardonado, @nombre_completo, @fecha_nacimiento, @ciudad_nacimiento, @pais_nacimiento, @sexo, @nombre_organizacion, @ciudad_organizacion, @pais_organizacion, @fecha_muerte, @ciudad_muerte, @pais_muerte)";
                using (var cmd = new MySqlConnection(query, connection))
                {
                    cmd.Parameters.AddWithValue("@anio", nobel.Anio);
                    cmd.Parameters.AddWithValue("@categoria", nobel.Categoria);
                    cmd.Parameters.AddWithValue("@premio", nobel.Premio);
                    cmd.Parameters.AddWithValue("@motivacion", nobel.Motivacion);
                    cmd.Parameters.AddWithValue("@porcentaje_premio", nobel.PorcentajePremio);
                    cmd.Parameters.AddWithValue("@id_galardonado", nobel.IdGalardonado);
                    cmd.Parameters.AddWithValue("@type_galardonado", nobel.TypeGalardonado);
                    cmd.Parameters.AddWithValue("@nombre_completo", nobel.NombreCompleto);
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", nobel.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@ciudad_nacimiento", nobel.CiudadNacimiento);
                    cmd.Parameters.AddWithValue("@pais_nacimiento", nobel.PaisNacimiento);
                    cmd.Parameters.AddWithValue("@sexo", nobel.Sexo);
                    cmd.Parameters.AddWithValue("@nombre_organizacion", nobel.NombreOrganizacion);
                    cmd.Parameters.AddWithValue("@ciudad_organizacion", nobel.CiudadOrganizacion);
                    cmd.Parameters.AddWithValue("@pais_organizacion", nobel.PaisOrganizacion);
                    cmd.Parameters.AddWithValue("@fecha_muerte", nobel.FechaMuerte);
                    cmd.Parameters.AddWithValue("@ciudad_muerte", nobel.CiudadMuerte);
                    cmd.Parameters.AddWithValue("@pais_muerte", nobel.PaisMuerte);
                    cmd.ExecuteNonQuery();
                }
            }*/
        }
        public void Update(Nobels nobel)
        {
            /*
            using (var connection = new MySqlConnection(ConnectionConfig.ConnectionString))
            {
                connection.Open();
                string query = @"UPDATE nobels SET anio = @anio, categoria = @categoria, premio = @premio, motivacion = @motivacion, porcentaje_premio = @porcentaje_premio, type_galardonado = @type_galardonado, nombre_completo = @nombre_completo, fecha_nacimiento = @fecha_nacimiento, ciudad_nacimiento = @ciudad_nacimiento, pais_nacimiento = @pais_nacimiento, sexo = @sexo, nombre_organizacion = @nombre_organizacion, ciudad_organizacion = @ciudad_organizacion, pais_organizacion = @pais_organizacion, fecha_muerte = @fecha_muerte, ciudad_muerte = @ciudad_muerte, pais_muerte = @pais_muerte WHERE id_galardonado = @id_galardonado";
                using (var cmd = new MySqlConnection(query, connection))
                {
                    cmd.Parameters.AddWithValue("@anio", nobel.Anio);
                    cmd.Parameters.AddWithValue("@categoria", nobel.Categoria);
                    cmd.Parameters.AddWithValue("@premio", nobel.Premio);
                    cmd.Parameters.AddWithValue("@motivacion", nobel.Motivacion);
                    cmd.Parameters.AddWithValue("@porcentaje_premio", nobel.PorcentajePremio);
                    cmd.Parameters.AddWithValue("@id_galardonado", nobel.IdGalardonado);
                    cmd.Parameters.AddWithValue("@type_galardonado", nobel.TypeGalardonado);
                    cmd.Parameters.AddWithValue("@nombre_completo", nobel.NombreCompleto);
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", nobel.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@ciudad_nacimiento", nobel.CiudadNacimiento);
                    cmd.Parameters.AddWithValue("@pais_nacimiento", nobel.PaisNacimiento);
                    cmd.Parameters.AddWithValue("@sexo", nobel.Sexo);
                    cmd.Parameters.AddWithValue("@nombre_organizacion", nobel.NombreOrganizacion);
                    cmd.Parameters.AddWithValue("@ciudad_organizacion", nobel.CiudadOrganizacion);
                    cmd.Parameters.AddWithValue("@pais_organizacion", nobel.PaisOrganizacion);
                    cmd.Parameters.AddWithValue("@fecha_muerte", nobel.FechaMuerte);
                    cmd.Parameters.AddWithValue("@ciudad_muerte", nobel.CiudadMuerte);
                    cmd.Parameters.AddWithValue("@pais_muerte", nobel.PaisMuerte);
                }
            }*/
        }
        public void Delete(int id)
        {
            /*
            using (var connection = new MySqlConnection(ConnectionConfig.ConnectionString))
            {
                connection.Open();
                string query = "DELETE FROM nobels WHERE id = @id";
                using (var cmd = new MySqlConnection(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                }
            }*/
        }

        public Nobels? GetById(int id)
        {
            /*
            using (var connection = new MySqlConnection(ConnectionConfig.ConnectionString))
            {
                connection.Open();
                string query = "SELECT * FROM nobels WHERE id = @id";
                using (var cmd = new MySqlConnection(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Nobels nobel = new Nobels();
                            Parse(reader, nobel);
                            return nobel;
                        }
                    }
                }
            }*/
            return null;
        }

        public static void Parse(MySqlConnection reader, Nobels nobel)
        {
            /*
            nobel.Anio = reader.GetInt32(0);
            nobel.Categoria = reader.GetString(1);
            nobel.Premio = reader.GetString(2);
            nobel.Motivacion = reader.GetString(3);
            nobel.PorcentajePremio = reader.GetString(4);
            nobel.IdGalardonado = reader.GetInt32(5);
            nobel.TypeGalardonado = reader.GetString(6);
            nobel.NombreCompleto = reader.GetString(7);
            nobel.FechaNacimiento = reader.GetDateTime(8);
            nobel.CiudadNacimiento = reader.GetString(9);
            nobel.PaisNacimiento = reader.GetString(10);
            nobel.Sexo = reader.GetString(11);
            nobel.NombreOrganizacion = reader.GetString(12);
            nobel.CiudadOrganizacion = reader.GetString(13);
            nobel.PaisOrganizacion = reader.GetString(14);
            nobel.FechaMuerte = reader.IsDBNull(15) ? (DateTime?)null :  reader.GetDateTime(15);
            nobel.CiudadMuerte = reader.IsDBNull(16) ? null : reader.GetString(16);
            nobel.PaisMuerte = reader.IsDBNull(17) ? null : reader.GetString(17);
            */
        }
    }
}
