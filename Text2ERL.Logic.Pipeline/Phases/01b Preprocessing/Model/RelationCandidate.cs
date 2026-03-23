using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
{
    public enum RelationType
    {
        [JsonPropertyName("has-a")]
       HasA,
        [JsonPropertyName("is-a")]
       IsA,
        [JsonPropertyName("verbal")]
       Verbal

    }
    public record class RelationCandidate
    {
        [JsonPropertyName("sentenceId")]
        public string SentenceId { get; set; }

        [JsonPropertyName("source")]
        public string Source { get; set; }

        [JsonPropertyName("relationType")]
        public string RelationType { get; set; }

        [JsonPropertyName("verb")]
        public string Verb { get; set; }

        [JsonPropertyName("verbLemma")]
        public string VerbLemma { get; set; }

        [JsonPropertyName("target")]
        public string Target { get; set; }

        [JsonPropertyName("cues")]
        public RelationCues Cues { get; set; }

        [JsonPropertyName("properties")]
        public List<string> Properties { get; set; }

        public RelationCandidate(
            string sentenceId,
            string source,
            string verb,
            string verbLemma,
            string target,
            RelationCues cues)
        {
            SentenceId = sentenceId;
            Source = source;
            Verb = verb;
            VerbLemma = verbLemma;
            Target = target;
            Cues = cues;
        }
    }
}
