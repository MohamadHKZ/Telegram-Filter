using OpenRouterProvider.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ChatCompletions.ChatCompletionRequestModels
{
    /// <summary>
    /// Represents a request to the chat completion endpoint.
    /// </summary>
    internal class ChatCompletionRequest : IOpenRouterRequest
    {
        [JsonPropertyName("model")]
        /// <summary>
        /// The model ID to use. Required.
        /// </summary>        
        public string Model { get; set; } = null!;

        [JsonPropertyName("messages")]
        /// <summary>
        /// The list of messages for the conversation. Required.
        /// </summary>
        public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();

        public ChatCompletionRequest(string model, List<ChatMessage> messages)
        {
            Model = model;
            Messages = messages;
        }
    }
}
