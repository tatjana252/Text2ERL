using System.Text.Json.Serialization;

namespace TEXTER.Preprocessing.Domain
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
        public PreprocessingResult()
        {
            
        }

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
}
