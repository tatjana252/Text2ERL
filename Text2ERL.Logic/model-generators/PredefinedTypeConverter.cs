using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Text2ERL.Model.Types; // Adjust namespace as needed

public class PredefinedTypeConverter : JsonConverter<PredefinedType>
{
    public override PredefinedType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            string value = reader.GetString();
            if (Enum.TryParse<PredefinedTypes>(value, out var predefinedType))
            {
                return new PredefinedType(predefinedType);
            }
            throw new JsonException($"Invalid value '{value}' for PredefinedType.");
        }
        throw new JsonException($"Unexpected token {reader.TokenType} when parsing PredefinedType.");
    }


    public override void Write(Utf8JsonWriter writer, PredefinedType value, JsonSerializerOptions options)
    {
        // Adjust this logic to match your PredefinedType implementation
        writer.WriteStringValue(value.ToString());
    }
}
