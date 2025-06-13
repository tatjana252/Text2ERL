public class VerbalModelExtractionResult
{
    public List<PotentialSynonymGroup> PotentialSynonyms { get; set; } = new();
    public List<ConfusingSentence> ConfusingSentences { get; set; } = new();
    public List<MissingRelationshipMapping> MissingRelationshipMappings { get; set; } = new();
    public List<IrrelevantFragment> IrrelevantFragments { get; set; } = new();
}
