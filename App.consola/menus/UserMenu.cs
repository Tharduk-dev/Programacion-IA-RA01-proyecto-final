
using App.Models.Models;

namespace App.consola.menus;

public static class UserMenu
{
    public static void Reg(CurrentUser? currentUser)
    {
        MainMenu.Header(currentUser);
        Console.WriteLine("================================");
        Console.WriteLine("           REGISTRO");
        Console.WriteLine("================================");
        Console.Write("Nombre de usuario: ");
    }
}
