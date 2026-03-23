using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
{
    public record class RelationCues
    {
        [JsonPropertyName("modality")] //must, may, can, unknown
        public string Modality { get; set; }

        [JsonPropertyName("quantifierText")] //one, many, multiple, several, optional, unknown
        public string QuantifierText { get; set; }

        public RelationCues(string modality, string quantifierText)
        {
            Modality = modality;
            QuantifierText = quantifierText;
        }
    }
}
