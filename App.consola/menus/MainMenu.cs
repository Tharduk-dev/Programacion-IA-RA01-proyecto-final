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


    }
}
