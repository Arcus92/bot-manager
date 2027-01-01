using BotManager.Runtime;
using BotManager.Runtime.Attributes;
using Discord;

namespace BotManager.Discord.Expressions;

/// <summary>
///     <para>
///         Returns the Discord user id of the user in the guild with the given username.
///         The <see cref="DiscordInit" /> must be initialized.
///     </para>
///     <para>
///         Return type is <c>ulong</c>.
///     </para>
///     <example>
///         This JSON example sends a Discord message to a channel and returns the user id as <c>ulong</c>:
///         <code>
/// { "$DiscordUserId": { "User": "JohnDoe_1337", "Guild": "MyServer" } }
/// </code>
///     </example>
/// </summary>
[ExpressionReturnType(typeof(ulong))]
[Serializable]
public sealed class DiscordUserId : IExpression
{
    /// <summary>
    ///     Gets and sets the user to get the id from. This can be the username of a command user-parameter.
    /// </summary>
    public IExpression? User { get; set; }

    /// <summary>
    ///     Gets and sets the target guild to find the username in. If not defined, it will use the guild from the current
    ///     runtime context.
    /// </summary>
    public IExpression? Guild { get; set; }

    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        var guild = await context.GetDiscordGuildAsync(Guild);
        if (guild is null)
        {
            context.Logger.Error(DiscordPlugin.Tag, "Could not detect Discord guild to find user.");
            return null;
        }

        // Get the user from different types.
        var user = await context.ExecuteAsync(User, typeof(ulong));
        switch (user)
        {
            case null:
                return null;
            case ulong userId:
                return userId;
            case string userName:
            {
                // Search for the user with the given name
                var guildUsers = await guild.SearchUsersAsync(userName);
                foreach (var guildUser in guildUsers)
                {
                    if (!guildUser.Username.Equals(userName)) continue;

                    return guildUser.Id;
                }

                return null;
            }
            case IGuildUser guildUser:
                return guildUser.Id;
            default:
                return null;
        }
    }
}