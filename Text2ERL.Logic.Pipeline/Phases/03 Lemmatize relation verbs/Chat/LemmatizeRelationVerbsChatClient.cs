using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using TEXTER.Logic.Services;

namespace TEXTER.Logic.Phases._03_Lemmatize_relation_verbs.Chat
{
    internal class LemmatizeRelationVerbsChatClient : GptChatClientBase
    {
        public LemmatizeRelationVerbsChatClient(List<string> entities)
        {
            string schemaFilePath = "C:\\Users\\tanja\\source\\repos\\Text2ERL\\Text2ERL.Logic.Pipeline\\Phases\\03 Lemmatize relation verbs\\Model\\relations.json";
            string schemaJson = File.ReadAllText(schemaFilePath);

            var schemaNode = JsonNode.Parse(schemaJson)!.AsObject();

            var enumArray = new JsonArray(entities.Select(e => JsonValue.Create(e)).ToArray());
            var enumArrayTarget = new JsonArray(entities.Select(e => JsonValue.Create(e)).ToArray());

            var defs = schemaNode["$defs"]!.AsObject();
            var relationCandidate = defs["relationCandidate"]!.AsObject();
            var properties = relationCandidate["properties"]!.AsObject();

            properties["source"]!["enum"] = enumArray;
            properties["target"]!["enum"] = enumArrayTarget;

            string modifiedSchema = schemaNode.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = true
            });


            Options.ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                           jsonSchemaFormatName: "PreprocessingResult",
                jsonSchema: BinaryData.FromString(modifiedSchema),
                jsonSchemaIsStrict: true);
        }
        protected override IEnumerable<ChatMessage> BuildSystemMessages()
        {
            return new[]
{
    new SystemChatMessage("You are an NLP expert for semantic relation analysis. Input: 1. A textual domain description 2. A domain model containing entities 3. An array of relation mappings (source, verb, target) Tasks: 1. Determine the lemma of each verb. 2. Group mappings that describe the same conceptual relationship into a relationGroup. Rules: - Two mappings belong to the same relationGroup if they represent the same relationship between the same entities. - Treat inverse phrasing as the same relationship (e.g., \"Student enrolls in Course\" and \"Course includes Student\"). - Ignore direction when deciding the relationship. - Only group mappings if their meanings are equivalent. - Do not duplicate identical mappings.  Name the relationGroup using the most appropriate verb lemma.  Return the result following the provided JSON schema. Only include relations that connect two different domain entities.Ignore mappings that describe attributes or properties of the same entity.")
};
        }
    }
}
