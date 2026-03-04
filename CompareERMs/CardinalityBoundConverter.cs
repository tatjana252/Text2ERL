using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Text2ERL.Model;

public class CardinalityBoundConverter : JsonConverter<Relation.CardinalityBound>
{
    public override Relation.CardinalityBound? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Assumes the JSON value is a string
        if (reader.TokenType == JsonTokenType.String)
        {
            string? value = reader.GetString();
            return value != null ? new Relation.CardinalityBound(value) : null;
        }
        throw new JsonException($"Unexpected token {reader.TokenType} when parsing CardinalityBound.");
    }

    public override void Write(Utf8JsonWriter writer, Relation.CardinalityBound value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}
