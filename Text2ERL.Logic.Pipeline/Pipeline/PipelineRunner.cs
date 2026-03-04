using System;
using System.Collections.Generic;
using System.Text;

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
            }
        }
    }
}
