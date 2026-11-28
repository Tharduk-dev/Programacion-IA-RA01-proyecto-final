using App.Models.Endpoints;
using System;

namespace App.consola.Services
{
    public class ProtectedApiClient(HttpClient httpClient)
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<HttpResponseMessage> GetCurrentUserAsync()
        {
            return  await _httpClient.GetAsync(ApiRoutes.Auth.Me);
        }

        //Comprobación de la BBDD
        public async Task<HttpResponseMessage> GetDatabaseStatusAsync()
        {
            return await _httpClient.GetAsync(ApiRoutes.Nobel.DatabaseStatus);
        }

        //Importar CSV
        public async Task<HttpResponseMessage> ImportCsvAsync(string filePath)
        {
            await using var fileStream = File.OpenRead(filePath);

            using var content = new MultipartFormDataContent();
            using var fileContent = new StreamContent(fileStream);

            fileContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("text/csv");

            content.Add(fileContent, "file", Path.GetFileName(filePath));

            return await _httpClient.PostAsync(ApiRoutes.Nobel.ImportCsv, content);
        }
    }
}
