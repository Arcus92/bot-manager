using BotManager.Runtime;

namespace BotManager.Ollama;

/// <summary>
///     Static plugin class for the Ollama extension.
/// </summary>
public static class OllamaPlugin
{
    /// <summary>
    ///     Registers all expressions from the Ollama plugin.
    /// </summary>
    public static void Register()
    {
        IExpression.RegisterExpressionsFromAssembly(typeof(OllamaPlugin).Assembly);
    }
}