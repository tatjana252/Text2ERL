using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Text;
using TEXTER.Logic.Services;

namespace TEXTER.Logic.Phases._01_Preprocessing.Chat
{
    internal class PreprocessingChatClient : GptChatClientBase
    {
        private readonly string schemaPath;

        public PreprocessingChatClient(string schemaPath)
        {
            this.schemaPath = schemaPath;
            ChatSchemaConfigurator.ApplyJsonSchema(Options, schemaPath, "PreprocessingResult");
        }

        protected override IEnumerable<ChatMessage> BuildSystemMessages()
        {
            Console.WriteLine("read" + File.ReadAllText("preprocessing_heuristics.md"));
            return new[] { new SystemChatMessage("You are an AI assistant performing the preprocessing phase for entity–relationship model extraction. Analyze a natural-language description to identify candidate entities, relationships, attributes, and relevant linguistic cues, without constructing the final model. You will receive the description first, followed by heuristics or guidelines applied to refine or annotate the candidates. Focus on detection, normalization, and classification only."), new SystemChatMessage(File.ReadAllText("preprocessing_heuristics.md")) };
        }
    }
}
