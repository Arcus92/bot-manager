using BotManager.Runtime;
using BotManager.Runtime.Attributes;

namespace BotManager.Altstream.Expressions;

/// <summary>
///     <para>
///         Bans a user from an Altstream chat and returns if the ban was successful.
///     </para>
///     <para>
///         Return type is <c>bool</c>.
///     </para>
///     <example>
///         This JSON example bans a user from an Altstream chat and returns <c>true</c> if successful:
///         <code>
/// { "$AltstreamBan": { "Username": { "$Get": "altstream.author.id" }, "Note": "Hateful comment!" } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class AltstreamBan : IExpression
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
    ///     Gets and sets the ban note message that is sent to the user.
    /// </summary>
    [ExpressionType(typeof(int))]
    public IExpression? Note { get; set; }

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

        // Read the note
        var banNote = await context.ExecuteAsync<string?>(Note);

        var result = await altstream.Client.BanUserAsync(channelName, username, banNote);
        if (result is not null && result.Success) return true;

        context.Logger.Error(AltstreamPlugin.Tag, $"Failed to ban user {username}!");
        return false;
    }
}