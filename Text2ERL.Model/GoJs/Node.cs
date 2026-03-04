using System.Text.Json.Serialization;

namespace ErlDiagram
{
    public class Node
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = default!;

        [JsonPropertyName("text")]
        public string Text { get; set; } = default!;

        [JsonPropertyName("category")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public NodeCategory Category { get; set; }
    }
}
