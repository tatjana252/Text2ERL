using OpenAI;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Text2ERL.Logic.gpt_api
{
    internal class OpenAIChat
    {
        public OpenAIChat(string systemPrompt, string schemaPath = "")
        {
            openai = new OpenAIClient(api_key);
            client = openai.GetChatClient(model);
            messageHistory = InitializeSystemPrompt(systemPrompt);
            this.schemaPath = schemaPath;
            
            // Initialize options
            options = new ChatCompletionOptions();
            
            // Load function calling schema if provided
            if (!string.IsNullOrEmpty(schemaPath) && File.Exists(schemaPath))
            {
                LoadSchemaTools();
            }
        }

        private static string api_key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        private static string model = Environment.GetEnvironmentVariable("MODEL") ?? "gpt-5-mini";
        private OpenAIClient openai;
        private ChatClient client;
        private readonly List<ChatMessage> messageHistory;
        private readonly string schemaPath;
        private ChatCompletionOptions options;

        private List<ChatMessage> InitializeSystemPrompt(string systemPrompt)
        {
            List<ChatMessage> result = new();
            result.Add(new SystemChatMessage(systemPrompt));
            return result;
        }

        private void LoadSchemaTools()
        {
            try
            {
                string schemaJson = File.ReadAllText(schemaPath);
                using JsonDocument doc = JsonDocument.Parse(schemaJson);
                
                string firstFunctionName = null;
                foreach (JsonElement functionElement in doc.RootElement.EnumerateArray())
                {
                    string functionName = functionElement.GetProperty("name").GetString();
                    string description = functionElement.GetProperty("description").GetString();
                    BinaryData parameters = BinaryData.FromString(functionElement.GetProperty("parameters").GetRawText());
                    
                    ChatTool tool = ChatTool.CreateFunctionTool(functionName, description, parameters);
                    options.Tools.Add(tool);
                    
                    if (firstFunctionName == null)
                        firstFunctionName = functionName;
                }
                
                // Force the model to call the function instead of responding in natural language
                if (firstFunctionName != null)
                {
                    options.ToolChoice = ChatToolChoice.CreateFunctionChoice(firstFunctionName);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load schema from {schemaPath}", ex);
            }
        }

        public async Task<string> SendMessageAsync(string prompt)
        {
            try
            {
                messageHistory.Add(new UserChatMessage(prompt));
                ChatCompletion completion = await client.CompleteChatAsync(messageHistory, options);
                
                // Check if the response contains tool calls (function calling)
                if (completion.ToolCalls.Count > 0)
                {
                    // Get the first tool call's arguments (the JSON response according to schema)
                    string jsonResponse = completion.ToolCalls[0].FunctionArguments.ToString();
                    messageHistory.Add(new AssistantChatMessage(completion));
                    return jsonResponse;
                }
                
                // Fallback to regular text response if no tool calls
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
