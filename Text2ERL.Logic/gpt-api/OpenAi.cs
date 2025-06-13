using OpenAI.Chat;
using OpenAI;
using System.Text;

namespace Text2ERL.Logic.GptApi
{
    public class OpenAi
    {
        public OpenAi(string text, string model = "o3-mini-2025-01-31", float temp = 0.0F)
        {
            openai = new OpenAIClient(api_key);
            client = openai.GetChatClient(model);
            messageHistory = InitializeSystemPrompt(text);
        }

        private static string api_key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        private OpenAIClient openai;
        private ChatClient client;
        private readonly List<ChatMessage> messageHistory;
        private ChatCompletionOptions options;

        private List<ChatMessage> InitializeSystemPrompt(string text)
        {
            List<ChatMessage> result = new List<ChatMessage>();
            result.Add(new SystemChatMessage(
                "You are assessing entity-relationship (ER) models derived from natural language descriptions. You will receive a verbal description of a system or domain and an ER model.\nEvaluate the provided ER model considering the accuracy of entity identification, completeness and correctness of attributes, precision and correctness of relationships, appropriate representation of cardinality constraints, and overall fidelity to the verbal description.\nProvide a numeric grade for the model from 1 (poor) to 10 (excellent). Also, briefly state the model's main strengths and primary drawbacks.\nFormat your response clearly:\nGrade: <numeric value 1–10>\nStrengths:\n<brief strengths>\nDrawbacks:\n<brief drawbacks>\n"
                ));

            result.Add(new UserChatMessage(text));
            return result;
        }

        public async Task<string> SendMessageAsync()
        {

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
