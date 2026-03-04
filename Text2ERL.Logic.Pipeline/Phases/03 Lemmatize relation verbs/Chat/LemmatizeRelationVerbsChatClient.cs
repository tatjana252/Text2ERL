using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Text;
using TEXTER.Logic.Services;

namespace TEXTER.Logic.Phases._03_Lemmatize_relation_verbs.Chat
{
    internal class LemmatizeRelationVerbsChatClient : GptChatClientBase
    {
        public LemmatizeRelationVerbsChatClient()
        {
            ChatSchemaConfigurator.ApplyJsonSchema(Options, "C:\\Users\\tanja\\source\\repos\\Text2ERL\\Text2ERL.Logic.Pipeline\\Phases\\03 Lemmatize relation verbs\\Model\\relations.json", "PreprocessingResult");
        }
        protected override IEnumerable<ChatMessage> BuildSystemMessages()
        {
            return new[] { new SystemChatMessage("You are an NLP expert. You will receive an array of mappings which include verb, source and target. For each verb define lemma for it's name.") };
        }
    }
}
