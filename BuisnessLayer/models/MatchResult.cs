using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BuisnessLayer.models
{
    public class MatchResult
    {
        [Range(0, 100, ErrorMessage = "value should be between {0} and {1} , its a percentage")]
        [JsonPropertyName("match_percentage")]
        public byte MatchPercentage { get; set; }
        [JsonPropertyName("matched_skills")]
        public List<string> MatchedSkills { get; set; } = new List<string>();
        [JsonPropertyName("missing_skills")]
        public List<string> MissingSkills { get; set; } = new List<string>();
        [JsonPropertyName("recommendation")]
        public string? Recommendation { get; set; }
    }
    public static class Recommendation
    {
        public const string strong = "Strong match";
        public const string partial = "Partial match";
        public const string notRelevant = "Not relevant";
    }
}
