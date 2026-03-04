using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TEXTER.Logic.Pipeline;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Phases._01a_Sentence_IDs
{
    public class _01aSetSentenceIDs : IPipelinePhase
    {
        private static readonly char[] Separators = {'.', '\n', ';', '!', '?'};

        public async Task ExecuteAsync(PipelineContext context)
        {
            var inputText = context.TextualDescription;

            if (string.IsNullOrWhiteSpace(inputText))
            {
                context.PreprocessingResult.Sentences = [];
                return;
            }

            var rawSentences = inputText
                .Split(Separators, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            var sentences = new List<Sentence>(rawSentences.Count);
            for (int i = 0; i < rawSentences.Count; i++)
            {
                sentences.Add(new Sentence(i + 1.ToString(), rawSentences[i]));
            }

            context.PreprocessingResult.Sentences = sentences;
        }
    }
}
