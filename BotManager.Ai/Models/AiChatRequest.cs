namespace BotManager.Ai.Models;

/// <summary>
///     An AI chat request. Use with <see cref="IAiProvider.ChatAsync" />.
/// </summary>
public class AiChatRequest
{
    /// <summary>
    ///     Gets and sets the name of the model to handle this message.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    ///     Gets and sets the list of messages.
    /// </summary>
    public AiChatMessage[] Messages { get; set; } = [];
}