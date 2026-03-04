using System.Text.Json.Serialization;

namespace UtilClasses.preprocessing
{
    public record class PreprocessingResult
    {
        [JsonPropertyName("sentences")]
        public List<Sentence> Sentences { get; set; }

        [JsonPropertyName("entityCandidates")]
        public List<EntityCandidate> EntityCandidates { get; set; }

        [JsonPropertyName("relationCandidates")]
        public List<RelationCandidate> RelationCandidates { get; set; }

        [JsonPropertyName("propertyCandidates")]
        public List<PropertyCandidate> PropertyCandidates { get; set; }

        [JsonPropertyName("notes")]
        public List<string> Notes { get; set; }

        public PreprocessingResult(
            List<Sentence> sentences,
            List<EntityCandidate> entityCandidates,
            List<RelationCandidate> relationCandidates,
            List<PropertyCandidate> propertyCandidates,
            List<string> notes)
        {
            Sentences = sentences;
            EntityCandidates = entityCandidates;
            RelationCandidates = relationCandidates;
            PropertyCandidates = propertyCandidates;
            Notes = notes;
        }
    }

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

    public record class EntityCandidate
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("sentenceIds")]
        public List<string> SentenceIds { get; set; }

        [JsonPropertyName("aliases")]
        public List<string> Aliases { get; set; }

        public EntityCandidate(string name, List<string> sentenceIds, List<string> aliases)
        {
            Name = name;
            SentenceIds = sentenceIds;
            Aliases = aliases;
        }
    }

    public record class RelationCandidate
    {
        [JsonPropertyName("sentenceId")]
        public string SentenceId { get; set; }

        [JsonPropertyName("source")]
        public string Source { get; set; }

        [JsonPropertyName("verb")]
        public string Verb { get; set; }

        [JsonPropertyName("verbLemma")]
        public string VerbLemma { get; set; }

        [JsonPropertyName("target")]
        public string Target { get; set; }

        [JsonPropertyName("cues")]
        public RelationCues Cues { get; set; }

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

    public record class RelationCues
    {
        [JsonPropertyName("modality")]
        public string Modality { get; set; }

        [JsonPropertyName("quantifierText")]
        public string QuantifierText { get; set; }

        public RelationCues(string modality, string quantifierText)
        {
            Modality = modality;
            QuantifierText = quantifierText;
        }
    }

    public record class PropertyCandidate
    {
        [JsonPropertyName("sentenceId")]
        public string SentenceId { get; set; }

        [JsonPropertyName("owner")]
        public string Owner { get; set; }

        [JsonPropertyName("cue")]
        public string Cue { get; set; }

        [JsonPropertyName("properties")]
        public List<string> Properties { get; set; }

        public PropertyCandidate(string sentenceId, string owner, string cue, List<string> properties)
        {
            SentenceId = sentenceId;
            Owner = owner;
            Cue = cue;
            Properties = properties;
        }
    }
}
