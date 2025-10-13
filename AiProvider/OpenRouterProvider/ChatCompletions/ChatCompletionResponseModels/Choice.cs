using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ChatCompletions.ChatCompletionResponseModels
{
    /// <summary>
    /// Represents a single choice returned by the model.
    /// </summary>
    internal class Choice
    {
        [JsonPropertyName("message")]
        /// <summary>
        /// Represents a single choice returned by the model.
        /// </summary>
        public Message? Message { get; set; }
    }
}
