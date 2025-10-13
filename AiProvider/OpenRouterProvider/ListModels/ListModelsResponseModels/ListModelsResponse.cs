using OpenRouterProvider.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ListModels.ListModelsResponseModels
{
    internal class ListModelsResponse : IOpenRouterResponse
    {
        [JsonPropertyName("data")]
        public List<ModelMinimal> Models { get; set; } = new List<ModelMinimal>();
    }
}
