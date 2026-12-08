using System.Text.Json.Serialization;
using BotManager.OpenAi.Expressions;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;
using BotManager.Runtime.Converters;

namespace BotManager.OpenAi.Models;

/// <summary>
///     Defines a single chat message for the <see cref="OpenAiChat" /> expression.
/// </summary>
[Serializable]
public sealed class OpenAiChatMessage
{
    /// <summary>
    ///     Gets and sets the role of the message.
    ///     See <see cref="OpenAiChatMessageRole" />.
    /// </summary>
    [JsonConverter(typeof(EnumConverter<OpenAiChatMessageRole>))]
    public OpenAiChatMessageRole Role { get; set; } = OpenAiChatMessageRole.System;

    /// <summary>
    ///     Gets and sets the message text.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Text { get; set; }
}