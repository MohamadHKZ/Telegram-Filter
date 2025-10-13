using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ListModels.ListModelsResponseModels
{
    public class Pricing
    {
        [JsonPropertyName("prompt")]
        public string? Prompt { get; set; }

        [JsonPropertyName("completion")]
        public string? Completion { get; set; }

        [JsonPropertyName("image")]
        public string? Image { get; set; }

        [JsonPropertyName("request")]
        public string? Request { get; set; }

        [JsonPropertyName("web_search")]
        public string? WebSearch { get; set; }

        [JsonPropertyName("internal_reasoning")]
        public string? InternalReasoning { get; set; }

        [JsonPropertyName("input_cache_read")]
        public string? InputCacheRead { get; set; }

        [JsonPropertyName("input_cache_write")]
        public string? InputCacheWrite { get; set; }

        public bool isFree()
        {
            bool isFree = false;
            foreach (var item in GetType().GetProperties())
            {
                var value = item.GetValue(this)?.ToString();
                isFree = value == null || value == "0";
                if (!isFree)
                    return false;
            }
            return true;
        }
    }
}
