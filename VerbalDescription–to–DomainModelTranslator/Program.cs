// implement a C# script that communicates with OpenAPI to translate verbal descriptions into a domain model representation.

//read api key from settings.json
using OpenAI.Chat;
using OpenAI;
using System.Text;
using System.Text.Json;

// Read API key from settings.json
var settingsJson = await File.ReadAllTextAsync("settings.json");
var settings = JsonSerializer.Deserialize<Settings>(settingsJson);

var client = new OpenAIClient(settings.ApiKey);
var chatClient = client.GetChatClient("gpt-5-nano");

//read text from .txt files in folder
var inputFolder = "C:\\Users\\tanja\\OneDrive - Fakultet organizacionih nauka\\!Докторске студије\\Pristupni rad - work in progress\\Txt-Format";
if (!Directory.Exists(inputFolder))
{
    Console.WriteLine($"Folder '{inputFolder}' not found.");
    return;
}

var txtFiles = Directory.GetFiles(inputFolder, "*.txt");
for (int i = 0; i < 200; i++)
{
    var file = txtFiles[i];
    var verbalDescription = await File.ReadAllTextAsync(file);
    Console.WriteLine($"Processing: {Path.GetFileName(file)}");

    var schemaJson = """
    {
      "type": "object",
      "properties": {
        "EngDescription": {
          "type": "string",
          "description": "English description of the domain model"
        },
        "SerbianDescription": {
          "type": "string",
          "description": "Serbian description of the domain model"
        }
      },
      "required": ["EngDescription", "SerbianDescription"],
      "additionalProperties": false
    }
    """;



    var messages = new List<ChatMessage>
    {
        new SystemChatMessage("Rewrite the following verbal domain description into one continuous written narrative paragraph. Do not use bullet lists, headings, or explicit enumeration. Instead, integrate all information smoothly into a descriptive paragraph like a textbook domain overview. Clarify any implicit connections but do not invent new concepts. After producing the English paragraph, translate it and to Serbian."),
        new UserChatMessage(verbalDescription)
    };
    
    var response = await chatClient.CompleteChatAsync(messages, new ChatCompletionOptions
    {
        ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
            jsonSchemaFormatName: "VerbalDescriptions",
            jsonSchema: BinaryData.FromBytes(Encoding.UTF8.GetBytes(
                schemaJson)))
    });

    var result = JsonSerializer.Deserialize<VerbalDescriptions>(response.Value.Content[0].Text);
    var domainModelEnglish = result.EngDescription;
    var domainModelSerbian = result.SerbianDescription;

    // Save English version
    var outputFileEnglish = Path.Combine("DomainModels", $"{Path.GetFileNameWithoutExtension(file)}_model_eng.txt");
    Directory.CreateDirectory("DomainModels");
    await File.WriteAllTextAsync(outputFileEnglish, domainModelEnglish);
    Console.WriteLine($"English domain model saved to: {outputFileEnglish}");

    // Save Serbian version
    var outputFileSerbian = Path.Combine("DomainModels", $"{Path.GetFileNameWithoutExtension(file)}_model_srb.txt");
    await File.WriteAllTextAsync(outputFileSerbian, domainModelSerbian);
    Console.WriteLine($"Serbian domain model saved to: {outputFileSerbian}");
}

public record Settings (string ApiKey);

public record VerbalDescriptions(string EngDescription, string SerbianDescription);