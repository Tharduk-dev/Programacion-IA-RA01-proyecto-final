using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using App.consola.Models;
using App.consola.Services;

namespace App.consola
{
    internal class Test
    {
        private static readonly HttpClient client = new HttpClient();
        private LoginResponse _loginResponse;

        public Test(LoginResponse loginResponse)
        {
            _loginResponse = loginResponse;
        }

        public static async Task EjecutarPeticionAsync()
        {
            var urlApi = "https://localhost:7018/";
            var authEndpoint = "auth";
            var meEndpoint = "me";
            var username = String.Empty;
            var password = String.Empty;
            
            Console.WriteLine("================================");
            Console.WriteLine("        INICIO DE SESIÓN");
            Console.WriteLine("================================");
            Console.Write("Usuario: ");
            
            try
            {
                username = Console.ReadLine();
                Console.Write("Password: ");
                password = Console.ReadLine();
                Console.WriteLine("Autenticando...");
                
                var jResponse = new
                {
                    username = username,
                    password = password
                };

                var authService = new AuthService(username, password);
                var autenticatedSession = await authService.LoginAsync(username, password);


                var response = await client.PostAsJsonAsync(urlApi + authEndpoint, jResponse);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Autenticación correcta");
                    var json = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    if (json != null)
                    {
                        var session = new Session(json.Token, json.Expires);
                        if (session.IsAuthenticated)
                            Console.WriteLine("Autenticado hasta " + json.Expires);
                        else
                            Console.WriteLine("Error de autenticacion");
                    }
                    else
                    {
                        Console.WriteLine("No se pudo establecer la consulta");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
    }
}