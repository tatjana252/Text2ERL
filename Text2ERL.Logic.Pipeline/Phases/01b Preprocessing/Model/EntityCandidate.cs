using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
{
    public record class EntityCandidate
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("lemma")]
        public string Lemma { get; set; }

        [JsonPropertyName("sentenceIds")]
        public List<string> SentenceIds { get; set; }

        [JsonPropertyName("aliases")]
        public List<string> Aliases { get; set; }

        public EntityCandidate(string name, string lemma, List<string> sentenceIds, List<string> aliases)
        {
            Name = name;
            Lemma = lemma;
            SentenceIds = sentenceIds;
            Aliases = aliases;
        }
    }
}
