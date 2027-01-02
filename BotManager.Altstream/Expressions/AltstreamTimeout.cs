using BotManager.Runtime;
using BotManager.Runtime.Attributes;

namespace BotManager.Altstream.Expressions;

/// <summary>
///     <para>
///         Time-outs a user from an Altstream chat and returns if the timeout was successful.
///     </para>
///     <para>
///         Return type is <c>bool</c>.
///     </para>
///     <example>
///         This JSON example time-outs a user for 5 minutes from an Altstream chat and returns <c>true</c> if successful:
///         <code>
/// { "$AltstreamTimeout": { "Username": { "$Get": "altstream.author.id" }, "Duration": 5 } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class AltstreamTimeout : IExpression
{
    /// <summary>
    ///     Gets and sets the channel name to moderate a user in.
    ///     If left empty, the current channel from the context is used.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? ChannelName { get; set; }

    /// <summary>
    ///     Gets and sets the name of the user to moderate.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? Username { get; set; }

    /// <summary>
    ///     Gets and sets the number of minutes to time out the user.
    /// </summary>
    [ExpressionType(typeof(int))]
    public IExpression? Duration { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var altstream = context.GetAltstream();
        if (altstream is null)
        {
            context.Logger.Error(AltstreamPlugin.Tag, "AltstreamInit was not called before.");
            return false;
        }

        // Read the channel name
        var channelName = await context.GetAltstreamChannelNameAsync(ChannelName);
        if (channelName is null)
            throw new ArgumentException("ChannelName is null.");

        // Read the username
        var username = await context.ExecuteAsync<string?>(Username);
        if (username is null)
            throw new ArgumentException("Username is null.");

        // Read the timeout duration
        var duration = await context.ExecuteAsync<int?>(Duration) ?? 5;

        var result = await altstream.Client.TimeoutUserAsync(channelName, duration, username);
        if (result is not null && result.Success) return true;

        context.Logger.Error(AltstreamPlugin.Tag, $"Failed to time out user {username}!");
        return false;
    }
}