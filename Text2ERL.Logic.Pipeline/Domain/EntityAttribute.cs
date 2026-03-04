using System.Text.Json.Serialization;
namespace TEXTER.Domain;
public class EntityAttribute
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
}

public class Root
{
    public List<Entity> Entities { get; set; }
}
