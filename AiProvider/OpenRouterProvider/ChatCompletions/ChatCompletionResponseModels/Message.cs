using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ChatCompletions.ChatCompletionResponseModels
{
    /// <summary>
    /// Represents a message returned by the model in a chat completion.
    /// </summary>
    internal class Message
    {
        [JsonPropertyName("role")]
        /// <summary>
        /// Role of the message sender (e.g., "user", "assistant"). Can be null.
        /// </summary>
        public string? Role { get; set; }

        [JsonPropertyName("content")]
        /// <summary>
        /// Content of the message. Can be null.
        /// </summary>
        public string? Content { get; set; }
    }
}
