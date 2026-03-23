using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
{
    public record class RelationGroup
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("relations")]
        public List<RelationCandidate> Relations { get; set; } = new();
    }
}
