using System;
using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
{

    public record class PropertyCandidate
    {
        [JsonPropertyName("sentenceId")]
        public string SentenceId { get; set; } = "";

        [JsonPropertyName("owner")]
        public string Owner { get; set; } = "";

        [JsonPropertyName("cue")]
        public string Cue { get; set; } = "";

        [JsonPropertyName("properties")]
        public List<string> Properties { get; set; } = new();

        public PropertyCandidate(string sentenceId, string owner, string cue, List<string> properties)
        {
            SentenceId = sentenceId;
            Owner = owner;
            Cue = cue;
            Properties = properties;
        }
    }
}
