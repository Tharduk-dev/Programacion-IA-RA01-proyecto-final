using App.consola.Services;
using App.consola.Configuration;
using App.consola.Handlers;
using App.consola.State;

namespace App.consola.menus
{
    internal class Menus
    {
        public class LoginMenu()
        {
            public static void Inicio()
            {
                Console.Clear();

                Console.WriteLine("Iniciando aplicación de consola...");
                Console.WriteLine("================================");
                Console.WriteLine("        INICIO DE SESIÓN");
                Console.WriteLine("================================");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Registro");
            }

            public static void Login()
            {
                Console.Clear();

                Console.WriteLine("Iniciando aplicación de consola...");
                Console.WriteLine("================================");
                Console.WriteLine("        LOGIN");
                Console.WriteLine("================================");
                Console.WriteLine("Usuario: ");
                Console.WriteLine("Contraseña: ");
            }
        }
    }
}
