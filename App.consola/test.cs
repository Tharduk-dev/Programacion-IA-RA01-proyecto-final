using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace App.consola
{
    internal class test
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task EjecutarPeticionAsync()
        {
            string urlApi = "http://localhost:5125/auth";

            var datosPrueba = new
            {
                username = "pepe",
                password = "123456"
            };

            try
            {
                Console.WriteLine("Enviando petición POST...");

                HttpResponseMessage respuesta = await client.PostAsJsonAsync(urlApi, datosPrueba);
                string resultado = await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    Console.WriteLine("¡Petición exitosa!");
                    Console.WriteLine("Respuesta de la API: " + resultado);
                }
                else
                {
                    Console.WriteLine($"Error de la API (Código {(int)respuesta.StatusCode}): " + resultado);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error de conexión: " + ex.Message);
            }
        }
    }
}