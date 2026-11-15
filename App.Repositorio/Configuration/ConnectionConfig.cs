using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace App.Repositorio.Configuration
{
    public class ConnectionConfig
    {
        //Estatica para no tener que instanciar la clase y poder acceder a la propiedad desde cualquier parte del proyecto
        public static string ConnectionString { get; set;}

        //TODO Decidir el tipo de conexion que se va a usar configurar respecto a eso en App.Config la conexion
        //Ademas se debe configurar la conexion en Nobels.cs ya sea SqliteConnection o MySqlConnection
        //Tipos de conexion {"SQLite","MySQL"} están en App.Config;

    }
}
