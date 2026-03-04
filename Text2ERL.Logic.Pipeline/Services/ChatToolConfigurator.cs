using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TEXTER.Logic.Services
{
    internal static class ChatSchemaConfigurator
    {
        /// <summary>
        /// Configures the response format to enforce a JSON schema.
        /// </summary>
        public static void ApplyJsonSchema(
            ChatCompletionOptions options,
            string schemaFilePath,
            string defaultName = "DefaultSchema")
        {
            string schemaJson = File.ReadAllText(schemaFilePath);
            var schemaObject = JsonSerializer.Deserialize<JsonElement>(schemaJson);

            string schemaName = schemaObject.TryGetProperty("title", out var title)
                ? title.GetString()!
                : defaultName;

            options.ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: schemaName,
                jsonSchema: BinaryData.FromBytes(Encoding.UTF8.GetBytes(schemaJson)),
                jsonSchemaIsStrict: true);
        }
    }
}
