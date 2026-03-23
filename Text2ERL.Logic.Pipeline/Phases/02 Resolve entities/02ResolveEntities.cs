using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;
using TEXTER.Domain;
using TEXTER.Logic.Phases._01_Preprocessing;
using TEXTER.Logic.Phases._02_Resolve_entities.Chat;
using TEXTER.Logic.Pipeline;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Phases._02_Resolve_entities
{
    public class _02ResolveEntities : IPipelinePhase
    {
        public async Task ExecuteAsync(PipelineContext context)
        {
            var chat = new ResolveEntitiesChatClient();
            string relResult = await chat.SendMessageAsync(JsonSerializer.Serialize(context.PreprocessingResult));

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var response = JsonSerializer.Deserialize<PreprocessingResult>(relResult, options);
            //  response.Print(context);

            var ent = string.Join(',', response.EntityCandidates.Where(e => !context.PreprocessingResult.PropertyCandidates.Any(p => p.Owner == e.Name)).Select(e => e.Name));

            context.Errors.Add("Reason whether these should be entities " + ent);

            context.CurrentModel.Entities = response.EntityCandidates.Select(ec => new Entity
            {
                Name = ec.Name,
                Attributes = response.PropertyCandidates
                    .Where(p => p.Owner.Equals(ec.Name, StringComparison.OrdinalIgnoreCase))
                    .SelectMany(p => p.Properties)
                    .Select(p => new EntityAttribute { Name = p })
                    .ToList()
            }).ToList();
        }
    }
}
