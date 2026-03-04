using OpenAI;
using OpenAI.Chat;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

using System.Collections.Generic;
using System.Text.Json;


namespace VerbalDescriptionValidation
{


    public class VerbalDescriptionAssessmentAgent
    {

        public VerbalDescriptionAssessmentAgent(IPrompt prompt, string model = "gpt-4.1-mini-2025-04-14", float temp = 0.0F)
        {
            this.prompt = prompt;
            openai = new OpenAIClient(api_key);
            client = openai.GetChatClient(model);
            messageHistory = InitializeSystemPrompt();
            options = BuildChatOptions(temp);
        }


        private ChatCompletionOptions BuildChatOptions(float temp)
        {
            string schemaJson = File.ReadAllText("schema.json");

            return new()
            {
                ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                   jsonSchemaFormatName: "Classes",
                     jsonSchema: BinaryData.FromBytes(Encoding.UTF8.GetBytes(schemaJson)))
            };
        }

        private static string api_key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        private OpenAIClient openai;
        private ChatClient client;
        private readonly List<ChatMessage> messageHistory;
        private readonly IPrompt prompt;
        private ChatCompletionOptions options;

        private List<ChatMessage> InitializeSystemPrompt()
        {
            List<ChatMessage> result = new List<ChatMessage>();
            result.Add(new SystemChatMessage(
               prompt.GetPrompt()
                ));
            return result;
        }

        public async Task<VerbalModelExtractionResult> SendMessageAsync(string text)
        {
            messageHistory.Add(new UserChatMessage(text));
            ChatCompletion completion = await client.CompleteChatAsync(messageHistory, options);
            string response = completion.Content[0].Text;
            messageHistory.Add(new AssistantChatMessage(response));
            var res =  JsonSerializer.Deserialize<VerbalModelExtractionResult>(response, new JsonSerializerOptions() {  PropertyNameCaseInsensitive = true });
            res.MissingRelationshipMappings = res.MissingRelationshipMappings.Where(m => m.IsMissing).ToList();
            return res;
        }
    }
}
