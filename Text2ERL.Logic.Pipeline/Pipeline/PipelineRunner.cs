using System;
using System.Collections.Generic;
using System.Text;
using TEXTER.Domain;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Pipeline
{
    public class PipelineRunner
    {
        private readonly IEnumerable<IPipelinePhase> phases;

        public PipelineRunner(IEnumerable<IPipelinePhase> phases)
        {
            this.phases = phases;
        }

        public async Task Run(PipelineContext context)
        {
            foreach (var phase in phases)
            {
                Console.WriteLine($"Executing phase: {phase.GetType().Name}");
                await phase.ExecuteAsync(context);
                Console.WriteLine($"Completed phase: {phase.GetType().Name}");

                context.CurrentModel.Print(context);

                // Preprocessing result
                if (context.PreprocessingResult != null)
                    context.PreprocessingResult.Print(context);

                // Relation groups
                if (context.Relations?.RelationGroups != null)
                {
                    Console.WriteLine("\n=== Relation Groups ===");
                    foreach (var group in context.Relations.RelationGroups)
                    {
                        Console.WriteLine($"  Verb: {group.Name}");
                        foreach (var r in group.Relations)
                            Console.WriteLine($"    {r.Source} ({r.Cues.Modality}) --{r.Verb}--> ({r.Cues.QuantifierText}) {r.Target}");
                    }
                }

                // Errors
                if (context.Errors?.Count > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n=== Errors ===");
                    foreach (var error in context.Errors)
                        Console.WriteLine($"  - {error}");
                    Console.ResetColor();
                }

            }
        }
    }
}
