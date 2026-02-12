using OpenAI.Chat;
using OpenAI;
using System.Text;

namespace Text2ERL.Logic.GptApi
{
    internal class GptModeler
    {
        public GptModeler(string text, float temp = 0.0F)
        {
            openai = new OpenAIClient(api_key);
            client = openai.GetChatClient(model);
            messageHistory = InitializeSystemPrompt(text);
            options = BuildChatOptions(temp);
        }

        private static string api_key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        private static string model = Environment.GetEnvironmentVariable("MODEL") ?? "gpt-5-mini";
        private OpenAIClient openai;
        private ChatClient client;
        private readonly List<ChatMessage> messageHistory;
        private ChatCompletionOptions options;

        private List<ChatMessage> InitializeSystemPrompt(string text)
        {
            List<ChatMessage> result = new List<ChatMessage>();
            result.Add(new SystemChatMessage(
                "You are an AI assistant designed to extract entity-relationship models from natural language descriptions. You will receive a verbal system description."
                ));
            result.Add(new UserChatMessage(text));
            return result;
        }

        private ChatCompletionOptions BuildChatOptions(float temp)
        {
            string schemaJson = File.ReadAllText("C:\\Users\\tanja\\source\\repos\\Text2ERL\\UtilClasses\\model.json");
            var schemaWrapper = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(schemaJson);

            var schemaRoot = schemaWrapper.ValueKind == System.Text.Json.JsonValueKind.Array
                ? schemaWrapper[0]
                : schemaWrapper;

            string schemaName = schemaRoot.GetProperty("name").GetString()!;
            var schemaObject = schemaRoot.TryGetProperty("schema", out var schemaElement)
                ? schemaElement
                : schemaRoot.GetProperty("parameters");
            bool isStrict = schemaRoot.TryGetProperty("strict", out var strictElement) && strictElement.GetBoolean();

            return new()
            {
                ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                   jsonSchemaFormatName: schemaName,
                   jsonSchema: BinaryData.FromBytes(Encoding.UTF8.GetBytes(schemaObject.GetRawText())),
                   jsonSchemaIsStrict: isStrict)
            };
        }

        public async Task<string> SendMessageAsync(string input)
        {
            messageHistory.Add(new UserChatMessage(input));

            try
            {
                ChatCompletion completion = await client.CompleteChatAsync(messageHistory, options);
                string response = completion.Content[0].Text;
                messageHistory.Add(new AssistantChatMessage(response));
                return response;
            }
            catch (Exception)
            {

                throw;
            }


        }
    }
}
