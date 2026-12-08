using BotManager.OpenAi.Models;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;
using OpenAI.Chat;

namespace BotManager.OpenAi.Expressions;

/// <summary>
///     <para>
///         Executes a char request to the OpenAI api. The <see cref="OpenAiInit" /> must be initialized.
///     </para>
///     <para>
///         Return type is <see cref="string" />.
///     </para>
///     <example>
///         This json example sends an OpenAI chat request and returns the result:
///         <code>
/// { "$OpenAiChat": { "Messages": [
///   { "Role": "System", "Text": "Create a recipe suggestion for the following ingredient list:" },
///   { "Role": "User", "Text": "Cheesecake" }
/// ] } }
/// </code>
///     </example>
/// </summary>
[ExpressionReturnType(typeof(string))]
[Serializable]
public sealed class OpenAiChat : IExpression
{
    /// <summary>
    ///     The chat messages to respond to.
    ///     <para>
    ///         You should provide your ruleset as a separate <see cref="ChatMessageRole.System" /> message and not
    ///         concat it with user input. Use a message with <see cref="ChatMessageRole.User" /> role for user
    ///         input. This prioritizes your ruleset over the user input and protects against prompt injection.
    ///     </para>
    /// </summary>
    public OpenAiChatMessage[]? Messages { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var openAi = context.GetOpenAi();
        if (openAi is null)
            return null;

        // Builds the messages
        var messages = new List<ChatMessage>();
        if (Messages is null || Messages.Length == 0)
            return null;

        context.Logger.Info(OpenAiInit.Tag, "Sending OpenAI chat request...");

        foreach (var message in Messages)
        {
            var text = await context.ExecuteAsync<string>(message.Text);
            if (string.IsNullOrEmpty(text))
                continue;

            switch (message.Role)
            {
                case OpenAiChatMessageRole.System:
                    messages.Add(new SystemChatMessage(text));
                    break;
                case OpenAiChatMessageRole.User:
                    messages.Add(new UserChatMessage(text));
                    break;
                case OpenAiChatMessageRole.Assistant:
                    messages.Add(new AssistantChatMessage(text));
                    break;
                case OpenAiChatMessageRole.Tool:
                    messages.Add(new ToolChatMessage(text));
                    break;
                default:
                    context.Logger.Error(OpenAiInit.Tag, $"Unknown chat message role '{message.Role}'!");
                    break;
            }
        }

        // Fetches the result
        try
        {
            var response = await openAi.Service.CompleteChatAsync(messages);

            var answer = response.Value.Content.First();
            return answer.Text;
        }
        catch (Exception ex)
        {
            context.Logger.Error(OpenAiInit.Tag, "OpenAI chat request failed!");
            context.Logger.Error(OpenAiInit.Tag, $"{ex.Message}: {ex}");
            return null;
        }
    }
}