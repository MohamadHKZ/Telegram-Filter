using Microsoft.Extensions.Options;
using OpenRouterProvider.ChatCompletions;
using OpenRouterProvider.ChatCompletions.ChatCompletionRequestModels;
using OpenRouterProvider.ChatCompletions.ChatCompletionResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRouterProvider.Services
{
    public class ChatCompletionService
    {
        private readonly ChatCompletionEndpoint _chatCompletionEndpoint;
        public ChatCompletionService(IOptions<OpenRouterOptions> options)
        {
            _chatCompletionEndpoint = new ChatCompletionEndpoint(options);
        }

        internal async Task<ChatCompletionResponse?> SendChatCompletionRequest(ChatCompletionRequest request)
        {
            try
            {
                var res = await _chatCompletionEndpoint.SendAsync(request);
                return res as ChatCompletionResponse;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use any logging framework you prefer)
                Console.WriteLine($"Error with model {"deepseek/deepseek-chat-v3.1:free"}: {ex.Message}");
                return null;
            }
        }
    }
}
