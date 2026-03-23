using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TEXTER.Logic.Phases._02_Resolve_entities.Chat;
using TEXTER.Logic.Phases._03_Lemmatize_relation_verbs.Chat;
using TEXTER.Logic.Pipeline;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Phases._03_Lemmatize_relation_verbs
{
    public class _03LemmatizeRelationVerbs : IPipelinePhase
    {
        public async Task ExecuteAsync(PipelineContext context)
        {
            LemmatizeRelationVerbsChatClient chatClient = new LemmatizeRelationVerbsChatClient(context.CurrentModel.Entities.Select(e => e.Name).ToList());
            var rels = context.PreprocessingResult.RelationCandidates.Select(r => new { r.Verb, r.VerbLemma });
            string relPrompt = $"Textual description: {context.TextualDescription}, Model: {JsonSerializer.Serialize(context.PreprocessingResult)}.";
            string relResult = await chatClient.SendMessageAsync(relPrompt);
            var relations = JsonSerializer.Deserialize<RelationResult>(
                relResult,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new RelationResult();

            ValidateRelations(relations, context);

            context.Relations = relations;
        }

        private void ValidateRelations(RelationResult relations, PipelineContext context)
        {
            //ovde treba proveriti da li sve sto se odnosi na relaciju spada u istu grupu, odnosno povezuje iste ...

            //mada mozemo imati i sa vise od dva
        }
    }
}
