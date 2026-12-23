using System.Text.Json.Serialization;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;
using BotManager.Runtime.Converters;

namespace BotManager.Ai.Models;

/// <summary>
///     Defines a single chat message for an AI chat expression.
/// </summary>
[Serializable]
public sealed class AiChatMessage
{
    /// <summary>
    ///     Gets and sets the role of the message.
    ///     See <see cref="AiChatMessageRole" />.
    /// </summary>
    [JsonConverter(typeof(EnumConverter<AiChatMessageRole>))]
    public AiChatMessageRole Role { get; set; } = AiChatMessageRole.System;

    /// <summary>
    ///     Gets and sets the message text.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Text { get; set; }
}