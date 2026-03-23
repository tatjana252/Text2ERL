using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
{
    public record class Sentence
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("resolvedText")]
        public string? ResolvedText { get; set; }

        public Sentence(string id, string text, string? resolvedText = null)
        {
            Id = id;
            Text = text;
            ResolvedText = resolvedText;
        }
    }
}
