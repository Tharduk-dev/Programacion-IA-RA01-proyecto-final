using App.Models.Endpoints;
using App.Models.Models;
using System.Net.Http.Json;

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

        //Obtener todos los Nobels -- Deprecated
        public async Task<List<Nobels>?> GetAllNobelsAsync()
        {
            using var response = await _httpClient.GetAsync(ApiRoutes.Nobel.GetAll);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<Nobels>>();
        }

        //Obtener los nobels por pagina y filtrados si hubieran filtros
        public async Task<NobelsPagedResult?> GetNobelsPagedAsync(int page = 1, int pageSize = 20, NobelsFilter? filters = null)
        {
            var queryParams = new List<string>
            {
                $"page={page}",
                $"pageSize={pageSize}"
            };

            //Disposicion de filtros definidos
            if (filters is not null)
            {
                if (filters.Anyo.HasValue)
                    queryParams.Add($"Anyo={filters.Anyo.Value}");

                if (!string.IsNullOrWhiteSpace(filters.Categoria))
                    queryParams.Add($"Categoria={Uri.EscapeDataString(filters.Categoria)}");

                if (!string.IsNullOrWhiteSpace(filters.PaisNacimiento))
                    queryParams.Add($"PaisNacimiento={Uri.EscapeDataString(filters.PaisNacimiento)}");

                if (!string.IsNullOrWhiteSpace(filters.Nombre))
                    queryParams.Add($"Nombre={Uri.EscapeDataString(filters.Nombre)}");

                if (!string.IsNullOrWhiteSpace(filters.Sexo))
                    queryParams.Add($"Sexo={Uri.EscapeDataString(filters.Sexo)}");

                if (!string.IsNullOrWhiteSpace(filters.Premio))
                    queryParams.Add($"Premio={Uri.EscapeDataString(filters.Premio)}");
            }

            var url = $"{ApiRoutes.Nobel.GetPaged}?{string.Join("&", queryParams)}";

            using var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<NobelsPagedResult>();
        }

        //Eliminar nobel
        public async Task<HttpResponseMessage> DeleteNobelAsync(int id)
        {
            var url = ApiRoutes.Nobel.DeleteEndpoint.Replace("{id:int}", id.ToString());

            return await _httpClient.DeleteAsync($"{ApiRoutes.Nobel.Prefix}/{url}");
        }

        //Obtener por ID
        public async Task<Nobels?> GetNobelByIdAsync(int id)
        {
            var url = ApiRoutes.Nobel.GetByIdEndpoint.Replace("{id:int}", id.ToString());

            using var response = await _httpClient.GetAsync($"{ApiRoutes.Nobel.Prefix}/{url}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Nobels>();
        }

        //Actualizar un nobel
        public async Task<HttpResponseMessage> UpdateNobelAsync(int id, object cambios)
        {
            var url = ApiRoutes.Nobel.UpdateEndpoint.Replace("{id:int}", id.ToString());

            var request = new HttpRequestMessage(HttpMethod.Patch, $"{ApiRoutes.Nobel.Prefix}/{url}")
            {
                Content = JsonContent.Create(cambios)
            };

            return await _httpClient.SendAsync(request);
        }


    }
}
