using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
{
    public record class RelationResult
    {
        [JsonPropertyName("relationGroups")]
        public List<RelationGroup> RelationGroups { get; set; }
    }
}
