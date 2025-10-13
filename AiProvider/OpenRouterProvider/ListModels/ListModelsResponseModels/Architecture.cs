using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OpenRouterProvider.ListModels.ListModelsResponseModels
{
    /// <summary>
    /// Represents the architecture details of a model.
    /// Includes supported input and output modalities.
    /// </summary>
    public class Architecture
    {
        /// <summary>
        /// Supported input types (e.g., text, image).
        /// </summary>
        [JsonPropertyName("input_modalities")]
        public List<string> InputModalities { get; set; } = new List<string>();

        /// <summary>
        /// Supported output types (e.g., text).
        /// </summary>
        [JsonPropertyName("output_modalities")]
        public List<string> OutputModalities { get; set; } = new List<string>();
    }

    public enum Modality
    {
        Text,
        Image,
    }
}
