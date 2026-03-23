using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TEXTER.Logic.Phases._01_Preprocessing.Chat;
using TEXTER.Logic.Pipeline;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Phases._01_Preprocessing
{
    public class _01Preprocessing : IPipelinePhase
    {
        public async Task ExecuteAsync(PipelineContext context)
        {
            var schemaPath = @"C:\Users\tanja\source\repos\Text2ERL\Text2ERL.Logic.Pipeline\Phases\01b Preprocessing\model\PreprocessingResult.json";
            if (!File.Exists(schemaPath))
                throw new FileNotFoundException($"Preprocessing schema not found: {schemaPath}");

            var preprocessModeler = new PreprocessingChatClient(schemaPath);
            string resultJson = await preprocessModeler.SendMessageAsync("Given these sentences " + JsonSerializer.Serialize(context.PreprocessingResult.Sentences));
            var result = JsonSerializer.Deserialize<PreprocessingResult>(
                resultJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? throw new InvalidOperationException("Failed to deserialize PreprocessingResult.");

            foreach (var sentence in result.Sentences)
            {
                sentence.ResolvedText = result.Sentences.SingleOrDefault(s => s.Id == sentence.Id && s.Text == sentence.Text).ResolvedText;
                if(sentence.ResolvedText == null)
                {
                    context.Errors.Add($"Sentence {sentence.Id} doesnt have resolved text");
                }
            }
            context.PreprocessingResult.Notes = result.Notes;
            context.PreprocessingResult.EntityCandidates = result.EntityCandidates;
            context.PreprocessingResult.RelationCandidates = result.RelationCandidates;
            context.PreprocessingResult.PropertyCandidates = result.PropertyCandidates;
      //      context.PreprocessingResult.Print(context);
            
        }


     
    }
}
