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
            LemmatizeRelationVerbsChatClient chatClient = new LemmatizeRelationVerbsChatClient();
            var rels = context.PreprocessingResult.RelationCandidates.Select(r => new { r.Verb, r.VerbLemma });
            string relPrompt = $"For these relations: {JsonSerializer.Serialize(rels)}, define a lemma for each verb.";
            string relResult = await chatClient.SendMessageAsync(relPrompt);
            using var doc = JsonDocument.Parse(relResult);
            var arr = doc.RootElement.GetProperty("relationCandidates").GetRawText();
            var lemmas = JsonSerializer.Deserialize<List<RelationCandidate>>(
                arr,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<RelationCandidate>();

            foreach (var candidate in context.PreprocessingResult.RelationCandidates)
                candidate.VerbLemma = lemmas.FirstOrDefault(l => l.Verb == candidate.Verb)?.VerbLemma;

            context.PreprocessingResult.Print(context);

        }
    }
}
