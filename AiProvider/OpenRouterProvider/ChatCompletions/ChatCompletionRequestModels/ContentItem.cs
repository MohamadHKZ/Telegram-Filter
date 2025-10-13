using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ChatCompletions.ChatCompletionRequestModels
{
    [JsonConverter(typeof(ContentItemConverter))]
    internal class ContentItem
    {
        public ContentType Type { get; set; }

        public string Value { get; set; }
        public ContentItem(ContentType type, string value)
        {
            Type = type;
            Value = value;
        }
    }

    internal class ContentItemConverter : JsonConverter<ContentItem>
    {
        public override ContentItem Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotImplementedException("Deserialization not needed in this case.");
        }

        public override void Write(Utf8JsonWriter writer, ContentItem value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("type", value.Type.ToString().ToLower());

            writer.WriteString(value.Type.ToString().ToLower(), value.Value);

            writer.WriteEndObject();
        }
    }

    public enum ContentType
    {
        Text,
        Image_url
    }
}
