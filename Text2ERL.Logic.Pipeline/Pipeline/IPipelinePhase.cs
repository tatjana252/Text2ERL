using System;
using System.Collections.Generic;
using System.Text;

namespace TEXTER.Logic.Pipeline
{
    public interface IPipelinePhase
    {
        public abstract Task ExecuteAsync(PipelineContext context);
    }
}
