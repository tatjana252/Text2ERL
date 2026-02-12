using OpenAI.Chat;
using OpenAI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text2ERL.Logic.GptApi
{
    internal class GptHeuristicModeler
    {

        public GptHeuristicModeler(string text, string schema, string currentModel = "", string model = "gpt-5-mini", float temp = 1)
        {
            this.schema = schema;
            this.currentModel = currentModel;
            openai = new OpenAIClient(api_key);
            client = openai.GetChatClient(model);
            messageHistory = InitializeSystemPrompt(text);
            options = BuildChatOptions(temp);
        }

        private static string api_key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        private OpenAIClient openai;
        private ChatClient client;
        private readonly List<ChatMessage> messageHistory;
        private readonly string currentModel;
        private readonly string schema;
        private ChatCompletionOptions options;

        private List<ChatMessage> InitializeSystemPrompt(string text)
        {
            List<ChatMessage> result = new List<ChatMessage>();
            result.Add(new SystemChatMessage(
                "You are an AI assistant designed to extract entity-relationship models from natural language descriptions. You will first receive a verbal system description, followed by heuristics/guidlines how to improve model or identify concepts."
                ));
            result.Add(new SystemChatMessage(
                "You will receive a description first, then heuristics one by one. Follow each heuristic to construct the model."
                ));
            if(currentModel is not null)
            result.Add(new SystemChatMessage(
           currentModel
             ));
            result.Add(new UserChatMessage(text));
            return result;
        }

        private ChatCompletionOptions BuildChatOptions(float temp)
        {
            string schemaJson = File.ReadAllText(schema);
            var schemaObject = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(schemaJson);
            
            string schemaName = schemaObject.TryGetProperty("title", out var titleElement) 
                ? titleElement.GetString()! 
                : "PreprocessingLite";

            return new()
            {
                ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                   jsonSchemaFormatName: schemaName,
                   jsonSchema: BinaryData.FromBytes(Encoding.UTF8.GetBytes(schemaJson)),
                   jsonSchemaIsStrict: true),
                Temperature = temp
            };
        }

        public async Task<string> SendMessageAsync(string input)
        {
            messageHistory.Add(new UserChatMessage(input));

            try
            {
                ChatCompletion completion = await client.CompleteChatAsync(messageHistory, options);
                string response = completion.Content[0].Text;
                //messageHistory.Add(new AssistantChatMessage(response));
                return response;
            }
            catch (Exception)
            {

                throw;
            }


        }


    }
}
