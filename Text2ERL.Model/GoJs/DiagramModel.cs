using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ErlDiagram
{

    public class DiagramModel
    {
        [JsonPropertyName("nodes")]
        public List<Node> Nodes { get; set; } = new();

        [JsonPropertyName("links")]
        public List<Link> Links { get; set; } = new();
    }
}
