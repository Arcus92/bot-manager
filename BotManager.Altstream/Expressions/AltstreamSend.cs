using BotManager.Runtime;
using BotManager.Runtime.Attributes;

namespace BotManager.Altstream.Expressions;

/// <summary>
///     <para>
///         Sends a message to an Altstream channel.
///     </para>
///     <para>
///         Return type is <c>null</c>.
///     </para>
///     <example>
///         This JSON example sends a message to an Altstream channel and returns <c>null</c>:
///         <code>
/// { "$AltstreamSend": { "ChannelName": { "$Env": "ALTSTREAM_CHANNEL_NAME" }, "Text": "Hello!" } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class AltstreamSend : IExpression
{
    /// <summary>
    ///     Gets and sets the channel name to send a message to.
    ///     If left empty, the current channel from the context is used.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? ChannelName { get; set; }

    /// <summary>
    ///     Gets and sets the message text to send.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Text { get; set; }

    /// <summary>
    ///     Gets and sets the message id to reply to.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? ReplyToId { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var altstream = context.GetAltstream();
        if (altstream is null)
        {
            context.Logger.Error(AltstreamPlugin.Tag, "AltstreamInit was not called before.");
            return null;
        }

        // Read the channel name
        var channelName = await context.GetAltstreamChannelNameAsync(ChannelName);
        if (channelName is null)
            throw new ArgumentException("ChannelName is null.");

        // Read the text        
        var text = await context.ExecuteAsync<string>(Text);
        if (string.IsNullOrEmpty(text))
        {
            context.Logger.Error(AltstreamPlugin.Tag, "Ignore empty Altstream message.");
            return null;
        }

        // Reads the 'ReplyTo' message id
        var replyToId = await context.ExecuteAsync<string?>(ReplyToId);

        await altstream.Client.SendChatMessageAsync(channelName, text, replyToId!);
        // TODO: Wait for library response to include the chat message id and return it.

        return null;
    }
}