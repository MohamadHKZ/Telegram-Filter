using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ChatCompletions.ChatCompletionRequestModels
{
    /// <summary>
    /// Represents a single message in a chat conversation.
    /// </summary>
    internal class ChatMessage
    {
        [JsonPropertyName("role")]
        /// <summary>
        /// The role of the message sender. Required.
        /// Allowed values: system, developer, user, assistant, tool
        /// </summary>
        public string Role { get; set; }

        [JsonPropertyName("content")]
        /// <summary>
        /// The text content of the message. Required.
        /// </summary>
        public ContentItem[] Content { get; set; } = null!;

        public ChatMessage(MessageRole role, ContentItem[] content)
        {
            Role = role.ToString().ToLower();
            Content = content;
        }
    }

    public enum MessageRole
    {
        System,
        Developer,
        User,
        Assistant,
        Tool
    }
}
