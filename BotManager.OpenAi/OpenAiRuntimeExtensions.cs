using BotManager.OpenAi.Expressions;
using BotManager.Runtime;

namespace BotManager.OpenAi;

/// <summary>
///     A helper class for the OpenAI plugin.
/// </summary>
public static class OpenAiRuntimeExtensions
{
    /// <param name="context">The current runtime context.</param>
    extension(RuntimeContext context)
    {
        /// <summary>
        ///     Returns the global <see cref="OpenAiInit" /> from the current context.
        /// </summary>
        /// <returns>Returns the <see cref="OpenAiInit" />. Returns <c>null</c> if OpenAI wasn't initialized.</returns>
        public OpenAiInit? GetOpenAi()
        {
            return context.Get("openai.plugin") as OpenAiInit;
        }
    }
}