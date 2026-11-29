
using App.Models.Models;

namespace App.consola.menus;

internal static class LoginMenu
{
    public static void Inicio(CurrentUser? currentUser)
    {
        MainMenu.Header(currentUser);
        Console.WriteLine("================================");
        Console.WriteLine("       GESTIÓN DE USUARIOS");
        Console.WriteLine("================================");
        Console.WriteLine("1. Iniciar sesión");
        Console.WriteLine("2. Registrar usuario");
        Console.WriteLine("0. Salir");
        Console.Write("\nSelecciona una opción: ");
    }

    public static void Login(CurrentUser? currentUser)
    {
        MainMenu.Header(currentUser);
        Console.WriteLine("================================");
        Console.WriteLine("             LOGIN");
        Console.WriteLine("================================");
        Console.Write("Usuario: ");
    }
}
