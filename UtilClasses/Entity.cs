
using System.Text.Json.Serialization;

namespace UtilClasses;

public class Entity
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("attributes")]
    public List<EntityAttribute> Attributes { get; set; } = new();
}

public enum EntityType
{
    Normal,
    Aggregation,
    Weak,
    Subtype,
    Supertype
}