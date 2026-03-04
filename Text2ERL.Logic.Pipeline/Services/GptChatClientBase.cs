using OpenAI;
using OpenAI.Chat;
using System.Text;

namespace TEXTER.Logic.Services { 
    internal abstract class GptChatClientBase
    {
        private static readonly string ApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        private static readonly string Model = Environment.GetEnvironmentVariable("MODEL") ?? "gpt-5-mini";

        private readonly ChatClient _client;
        protected readonly List<ChatMessage> MessageHistory = new();
        protected ChatCompletionOptions Options;

        protected GptChatClientBase()
        {
            var openai = new OpenAIClient(ApiKey);
            _client = openai.GetChatClient(Model);
            Options = new ChatCompletionOptions();
        }

        protected abstract IEnumerable<ChatMessage> BuildSystemMessages();

        public void Initialize()
        {
            MessageHistory.AddRange(BuildSystemMessages());
        }

        public async Task<string> SendMessageAsync(string input)
        {
            MessageHistory.Add(new UserChatMessage(input));

            ChatCompletion completion = await _client.CompleteChatAsync(MessageHistory, Options);
            string response = completion.Content[0].Text;

            MessageHistory.Add(new AssistantChatMessage(response));

            return response;
        }
    }
}