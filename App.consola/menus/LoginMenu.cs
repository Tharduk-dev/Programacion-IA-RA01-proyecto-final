
namespace App.consola.menus;

internal static class LoginMenu
{
    public static void Inicio()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("       GESTIÓN DE USUARIOS");
        Console.WriteLine("================================");
        Console.WriteLine("1. Iniciar sesión");
        Console.WriteLine("2. Registrarse");
        Console.WriteLine("0. Salir");
        Console.Write("\nSelecciona una opción: ");
    }

    public static void Login()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("             LOGIN");
        Console.WriteLine("================================");
        Console.Write("Usuario: ");
    }
}
