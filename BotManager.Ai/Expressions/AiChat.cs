using BotManager.Ai.Models;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;

namespace BotManager.Ai.Expressions;

/// <summary>
///     <para>
///         Executes a chat request to the AI provider. The <see cref="AiProvider" /> must be registered.
///     </para>
///     <para>
///         Return type is <see cref="string" />.
///     </para>
///     <example>
///         This JSON example sends an AI chat request and returns the result:
///         <code>
/// { "$AiChat": { "Messages": [
///   { "Role": "System", "Text": "Create a recipe suggestion for the following ingredient list:" },
///   { "Role": "User", "Text": "Cheesecake" }
/// ] } }
/// </code>
///     </example>
/// </summary>
[ExpressionReturnType(typeof(string))]
[Serializable]
public sealed class AiChat : IExpression
{
    /// <summary>
    ///     Gets the name of the model to use for this chat message. Leave empty to use the model of the default
    ///     provider.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Model { get; set; }

    /// <summary>
    ///     The chat messages to respond to.
    ///     <para>
    ///         You should provide your ruleset as a separate <see cref="AiChatMessageRole.System" /> message and not
    ///         concat it with user input. Use a message with <see cref="AiChatMessageRole.User" /> role for user
    ///         input. This prioritizes your ruleset over the user input and protects against prompt injection.
    ///     </para>
    /// </summary>
    public AiChatMessage[]? Messages { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        if (Messages is null)
            return null;

        var model = await context.ExecuteAsync<string>(Model);

        // Builds the chat request.
        var request = new AiChatRequest
        {
            Model = model,
            Messages = Messages
        };

        // Sends the chat request.
        return await AiProvider.ChatAsync(context, request);
    }
}