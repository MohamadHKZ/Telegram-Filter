using Microsoft.Extensions.Options;
using OpenRouterProvider.ChatCompletions.ChatCompletionRequestModels;
using OpenRouterProvider.ChatCompletions.ChatCompletionResponseModels;
using OpenRouterProvider.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace OpenRouterProvider.ChatCompletions
{
    internal class ChatCompletionEndpoint : IOpenRouterEndpoint
    {
        private readonly string _url = "https://openrouter.ai/api/v1/chat/completions";
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly OpenRouterOptions _openRouterOptions;

        public ChatCompletionEndpoint(IOptions<OpenRouterOptions> openRouterOptions)
        {
            _openRouterOptions = openRouterOptions.Value ?? throw new ArgumentNullException(nameof(OpenRouterOptions));
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_openRouterOptions.ApiKey}");
        }
        public async Task<IOpenRouterResponse?> SendAsync(IOpenRouterRequest request)
        {
            string jsonString = JsonSerializer.Serialize<ChatCompletionRequest?>(request as ChatCompletionRequest);
            StringContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(_url, content);

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception($"Request failed with status code: {response.StatusCode}, Reason: {response.ReasonPhrase}");
            }

            string responseString = await response.Content.ReadAsStringAsync();

            ChatCompletionResponse? responseObject = JsonSerializer.Deserialize<ChatCompletionResponse>(responseString);

            return responseObject;
        }
    }
}
