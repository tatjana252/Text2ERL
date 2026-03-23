using TEXTER.Domain;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Pipeline
{
    public class PipelineContext
    {

        public PipelineContext(string description)
        {
            TextualDescription = description;
        }

        public ErlModel CurrentModel { get; set; } = new();

        public string TextualDescription { get; set; }
        public PreprocessingResult PreprocessingResult { get; internal set; } = new();
        public List<string> Errors { get; set; } = [];
        public RelationResult Relations { get; internal set; }
    }
}
