using App.Contracts.Endpoints;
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
    }
}
