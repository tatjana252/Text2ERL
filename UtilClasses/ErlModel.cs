using System.Text.Json.Serialization;

namespace UtilClasses;

public class ErlModel
{
    [JsonPropertyName("entities")]
    public List<Entity> Entities { get; set; } = new();

    [JsonPropertyName("relationships")]
    public List<Relationship> Relationships { get; set; } = new();
}
