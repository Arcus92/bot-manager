using BotManager.Runtime;

namespace BotManager.Discord;

/// <summary>
///     Static plugin class for the Discord extension.
/// </summary>
public static class DiscordPlugin
{
    internal const string Tag = "Discord";

    /// <summary>
    ///     Registers all expressions from the Discord plugin.
    /// </summary>
    public static void Register()
    {
        IExpression.RegisterExpressionsFromAssembly(typeof(DiscordPlugin).Assembly);
    }
}