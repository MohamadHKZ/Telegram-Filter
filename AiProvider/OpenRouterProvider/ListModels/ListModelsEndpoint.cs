using OpenRouterProvider.interfaces;
using OpenRouterProvider.ListModels.ListModelsResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OpenRouterProvider.ListModels
{
    internal class ListModelsEndpoint : IOpenRouterEndpoint
    {
        private readonly string _url = "https://openrouter.ai/api/v1/models";
        private readonly HttpClient _httpClient = new HttpClient();
        public async Task<IOpenRouterResponse?> SendAsync(IOpenRouterRequest? request = null)
        {
            HttpResponseMessage response = await _httpClient.GetAsync(_url);
            string responseString = await response.Content.ReadAsStringAsync();
            ListModelsResponse? responseObject = System.Text.Json.JsonSerializer.Deserialize<ListModelsResponse>(responseString);
            return responseObject;
        }
    }
}
