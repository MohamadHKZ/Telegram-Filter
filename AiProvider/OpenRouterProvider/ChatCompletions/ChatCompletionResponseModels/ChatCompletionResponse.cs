using OpenRouterProvider.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ChatCompletions.ChatCompletionResponseModels
{
    /// <summary>
    /// Represents the response from a chat completion request.
    /// </summary>
    internal class ChatCompletionResponse : IOpenRouterResponse
    {

        [JsonPropertyName("id")]
        /// <summary>
        /// Unique identifier for the response. Can be null.
        /// </summary>
        public string? Id { get; set; }

        [JsonPropertyName("choices")]
        /// <summary>
        /// List of choices returned by the model. Can be null.
        /// </summary>
        public List<Choice>? Choices { get; set; }
    }
}
