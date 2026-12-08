using System.Text.Json;
using System.Text.Json.Serialization;
using BotManager.Runtime.Expressions;

namespace BotManager.Runtime.Converters;

/// <summary>
///     The <see cref="JsonConverter" /> for <see cref="Expressions.Null" />.
/// </summary>
public sealed class NullConverter : JsonConverter<Null>
{
    /// <inheritdoc />
    public override Null Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.Null)
            throw new JsonException($"Unexpected token '{reader.TokenType}'. Expected 'Null'.");
        return new Null();
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Null value, JsonSerializerOptions options)
    {
        writer.WriteNullValue();
    }
}