using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Text;
using TEXTER.Logic.Services;

namespace TEXTER.Logic.Phases._05_Resolve_errors.Chat
{
    internal class ResolveErrorsChatClient : GptChatClientBase
    {
        public ResolveErrorsChatClient()
        {
            ChatSchemaConfigurator.ApplyJsonSchema(Options, "C:\\Users\\tanja\\source\\repos\\Text2ERL\\Text2ERL.Logic.Pipeline\\Phases\\05 Resolve errors\\Model\\model.json", "PreprocessingResult");
        }
        protected override IEnumerable<ChatMessage> BuildSystemMessages()
        {
            return new[] { new SystemChatMessage("You are an EER expert. You were asked to resolve problems found during EER construction. You are given current model, requirements after preprocessing and found errors. Resolve errors and finalize the model.") };
        }
    }
}
