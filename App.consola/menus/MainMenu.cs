using App.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.consola.menus
{
    public class MainMenu
    {
        //Para dejar siempre marcado el usuario que está usando el programa
        public static void Identity(CurrentUser? currentUser) 
        {
            if(currentUser == null) return;
            Console.Write("Usuario Activo: ");
            Console.Write(currentUser.Name);
            Console.Write("  -  ");
            Console.Write("Sistema de memoria en uso: ");
            Console.Write(currentUser.StorageType);
            Console.WriteLine();
        }

        public static void Header(CurrentUser? currentUser)
        {
            if (currentUser == null) 
                { Console.Clear(); }
            else 
            {
                Console.Clear();
                Identity(currentUser);
                Console.WriteLine("---------------------------------------------------------");
            }
        }

        public static void Authenticated(CurrentUser? currentUser)
        {
            Header(currentUser);

            Console.WriteLine("================================");
            Console.WriteLine("          MENÚ PRINCIPAL");
            Console.WriteLine("================================");
            Console.WriteLine("1. Gestión de premios Nobel (CRUD)");
            Console.WriteLine("2. Cambiar tipo de almacenamiento");
            Console.WriteLine("3. Importar dataset CSV");
            Console.WriteLine("4. Consultas en lenguaje natural (MCP)");
            Console.WriteLine("5. Mi cuenta");
            Console.WriteLine("0. Cerrar sesión");

            Console.Write("\nSelecciona una opción: ");
        }

    }
}
