using System;
using System.Collections.Generic;
using System.Text;

namespace App.consola.menus
{
    public class MainMenu
    {
        //Para dejar siempre marcado el usuario que está usando el programa
        public static void Identity(string UserName) 
        {
            Console.Write("Usuario Activo: ");
            Console.WriteLine(UserName);
        }


    }
}
