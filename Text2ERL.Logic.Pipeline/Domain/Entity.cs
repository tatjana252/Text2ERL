
using System.Text.Json.Serialization;

namespace TEXTER.Domain;

public class Entity
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("attributes")]
    public List<EntityAttribute> Attributes { get; set; } = new();
}
