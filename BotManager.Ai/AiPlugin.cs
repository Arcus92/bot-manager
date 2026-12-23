using BotManager.Runtime;

namespace BotManager.Ai;

/// <summary>
///     Static plugin class for the AI extension.
/// </summary>
public static class AiPlugin
{
    /// <summary>
    ///     Registers all expressions from the AI plugin.
    /// </summary>
    public static void Register()
    {
        IExpression.RegisterExpressionsFromAssembly(typeof(AiPlugin).Assembly);
    }
}