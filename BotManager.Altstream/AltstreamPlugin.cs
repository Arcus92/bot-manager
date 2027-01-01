using BotManager.Runtime;

namespace BotManager.Altstream;

/// <summary>
///     Static plugin class for the Altstream extension.
/// </summary>
public static class AltstreamPlugin
{
    internal const string Tag = "Altstream";

    /// <summary>
    ///     Registers all expressions from the Altstream plugin.
    /// </summary>
    public static void Register()
    {
        IExpression.RegisterExpressionsFromAssembly(typeof(AltstreamPlugin).Assembly);
    }
}