using BotManager.Runtime;
using BotManager.Runtime.Attributes;

namespace BotManager.Altstream.Expressions;

/// <summary>
///     <para>
///         Deleted a message from an Altstream chat and returns if the deletion was successful.
///     </para>
///     <para>
///         Return type is <c>bool</c>.
///     </para>
///     <example>
///         This JSON example deletes a message from an Altstream chat and returns <c>true</c> if successful:
///         <code>
/// { "$AltstreamDelete": { "MessageId": { "$Get": "altstream.message.id" } } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class AltstreamDelete : IExpression
{
    /// <summary>
    ///     Gets and sets the message id to delete.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? MessageId { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var altstream = context.GetAltstream();
        if (altstream is null)
        {
            context.Logger.Error(AltstreamPlugin.Tag, "AltstreamInit was not called before.");
            return false;
        }

        // Read the message id.
        var messageId = await context.ExecuteAsync<string?>(MessageId);
        if (string.IsNullOrEmpty(messageId))
        {
            context.Logger.Error(AltstreamPlugin.Tag, "Cannot delete message with empty MessageId.");
            return false;
        }

        var result = await altstream.Client.DeleteMessageAsync(messageId);
        if (!result) context.Logger.Error(AltstreamPlugin.Tag, $"Failed to delete message #{messageId}!");

        return result;
    }
}