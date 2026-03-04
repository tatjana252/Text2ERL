using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Text;
using TEXTER.Logic.Services;

namespace TEXTER.Logic.Phases._02_Resolve_entities.Chat
{
    internal class ResolveEntitiesChatClient : GptChatClientBase
    {

        public ResolveEntitiesChatClient()
        {
            ChatSchemaConfigurator.ApplyJsonSchema(Options, "C:\\Users\\tanja\\source\\repos\\Text2ERL\\Text2ERL.Logic.Pipeline\\Phases\\02 Resolve entities\\Model\\entities.json", "PreprocessingResult");
        }

        protected override IEnumerable<ChatMessage> BuildSystemMessages()
        {
            return new[] { new SystemChatMessage("You are an EER modeler. Review entity and attributes selection. Drop entities which can be attributes."), new SystemChatMessage(File.ReadAllText("entities_attributes_heuristics.md")) };
        }
    }
}
