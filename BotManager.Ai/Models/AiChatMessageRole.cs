namespace BotManager.Ai.Models;

/// <summary>
///     Defines the role of the chat message for an AI chat expression.
/// </summary>
[Serializable]
public enum AiChatMessageRole
{
    /// <summary>
    ///     The message role for the system prompt.
    /// </summary>
    System,

    /// <summary>
    ///     The message role for the AI assistant itself.
    /// </summary>
    Assistant,

    /// <summary>
    ///     The message role for the user's input.
    /// </summary>
    User,

    /// <summary>
    ///     The message role for input from a third-party tool.
    /// </summary>
    Tool
}