using OpenRouterProvider.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ListModels.ListModelsResponseModels
{
    /// <summary>
    /// Minimal representation of a model from the List Models endpoint.
    /// Only includes the fields: Id, Architecture (input/output modalities), and ContextLength.
    /// </summary>
    public class ModelMinimal
    {
        /// <summary>
        /// Unique identifier of the model.
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Information about the model architecture (input/output modalities).
        /// </summary>
        [JsonPropertyName("architecture")]
        public Architecture Architecture { get; set; } = new Architecture();

        /// <summary>
        /// Maximum number of tokens (prompt + completion) the model can handle.
        /// </summary>
        [JsonPropertyName("context_length")]
        public int ContextLength { get; set; }

        /// <summary>
        /// Pricing details for this model.
        /// </summary>
        [JsonPropertyName("pricing")]
        public Pricing? Pricing { get; set; }
    }
}
