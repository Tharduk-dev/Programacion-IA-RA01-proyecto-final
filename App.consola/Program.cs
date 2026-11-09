using System;
using System.Threading.Tasks;
using App.consola; // Asegúrate de incluir el using si es necesario

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Iniciando aplicación de consola...");

        // lanzamos Test
        await test.EjecutarPeticionAsync();

        Console.WriteLine("Proceso finalizado.");
        Console.ReadKey();
    }
}