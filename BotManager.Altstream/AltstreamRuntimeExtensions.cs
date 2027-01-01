using BotManager.Altstream.Expressions;
using BotManager.Runtime;

namespace BotManager.Altstream;

/// <summary>
///     A helper class for the Altstream plugin.
/// </summary>
public static class AltstreamRuntimeExtensions
{
    /// <param name="context">The current runtime context.</param>
    extension(RuntimeContext context)
    {
        /// <summary>
        ///     Returns the global <see cref="AltstreamInit" /> from the current context.
        /// </summary>
        /// <returns>Returns the <see cref="AltstreamInit" />. Returns <c>null</c> if Altstream wasn't initialized.</returns>
        public AltstreamInit? GetAltstream()
        {
            return context.Get("altstream.plugin") as AltstreamInit;
        }

        /// <summary>
        ///     Returns the current Altstream channel name. Either by the given expression or by the current context.
        /// </summary>
        /// <returns>Returns the channel name, if found.</returns>
        public async Task<string?> GetAltstreamChannelNameAsync(IExpression? channelName = null)
        {
            var value = await context.ExecuteAsync<string>(channelName);
            if (value is not null) return value;

            return context.Get("altstream.channelName") as string;
        }
    }
}