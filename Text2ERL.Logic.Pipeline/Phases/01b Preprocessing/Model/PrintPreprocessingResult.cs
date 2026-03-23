using System.Text.Json;
using TEXTER.Logic.Pipeline;

namespace TEXTER.Preprocessing.Domain
{
    public static class PrintPreprocessingResult
    {
        extension(PreprocessingResult result)
        {
            public void Print(PipelineContext context)
            {
                // Print preprocessing result nicely
                var formattedJson = JsonSerializer.Serialize(
                    context.PreprocessingResult,
                    new JsonSerializerOptions { WriteIndented = true }
                );
                Console.WriteLine("=== Preprocessing Result ===");
                Console.WriteLine("ENTITIES");
                foreach (var e in context.PreprocessingResult.EntityCandidates)
                {
                    Console.WriteLine($"Name {e.Name} Lemma {e.Lemma} Aliases {string.Join("|", e.Aliases)}");
                    var properties = context.PreprocessingResult.PropertyCandidates.Where(c => c.Owner == e.Name).FirstOrDefault();
                    Console.WriteLine("Attributes");
                    if (properties != null)
                    {

                        Console.Write("\n\t");
                        Console.WriteLine(string.Join("\n\t", properties.Properties));
                    }

                }
                Console.WriteLine("MAPPINGS (Relation Candidates)");
                foreach (var v in context.PreprocessingResult.RelationCandidates)
                {
                    Console.WriteLine($"{v.Source} ({v.Cues.Modality}) - {v.Verb} - ({v.Cues.QuantifierText}) {v.Target}");
                }

            }
        }
    }
}
