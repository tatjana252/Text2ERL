using System.Text.Json.Serialization;

namespace ErlDiagram
{
    public class Link
    {
        [JsonPropertyName("from")]
        public string From { get; set; } = default!;

        [JsonPropertyName("to")]
        public string To { get; set; } = default!;

        [JsonPropertyName("fromCard")]
        public string? FromCard { get; set; }   // npr. "(1,N)"  — opcionalno

        [JsonPropertyName("toCard")]
        public string? ToCard { get; set; }   // npr. "1"      — opcionalno

        [JsonPropertyName("category")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public LinkCategory Category { get; set; } = LinkCategory.Normal;
    }
}
