using BotManager.OpenAi.Expressions;
using BotManager.Runtime;
using OpenAI.Chat;

namespace BotManager.OpenAi.Models;

/// <summary>
/// Defines a single chat message for the <see cref="OpenAiChat"/> expression.
/// </summary>
[Serializable]
public sealed class OpenAiChatMessage
{
    /// <summary>
    /// Gets and sets the role of the message.
    /// See <see cref="ChatMessageRole"/>.
    /// </summary>
    public ChatMessageRole Role { get; set; } = ChatMessageRole.System;
    
    /// <summary>
    /// Gets and sets the message text.
    /// </summary>
    public IExpression? Text { get; set; }
}