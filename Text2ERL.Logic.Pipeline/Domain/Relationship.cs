using System.Text.Json.Serialization;

namespace TEXTER.Domain;
public class Relationship
{
    public string? ID { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("sourceEntity")]
    public string SourceEntity { get; set; } = string.Empty;

    [JsonPropertyName("destinationEntity")]
    public string DestinationEntity { get; set; } = string.Empty;

    [JsonPropertyName("cardinality")]
    public Cardinality Cardinality { get; set; } = new();

    [JsonPropertyName("inverseCardinality")]
    public Cardinality InverseCardinality { get; set; } = new();
}

public class RelationshipModel
{
    [JsonPropertyName("relationships")]
    public List<Relationship> Relationships { get; set; } = new();
}
