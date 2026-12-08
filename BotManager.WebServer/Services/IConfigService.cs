using BotManager.Runtime;

namespace BotManager.WebServer.Services;

public interface IConfigService
{
    /// <summary>
    ///     Gets the current config expression of the application.
    /// </summary>
    /// <returns>Returns the expression tree.</returns>
    Task<IExpression> GetConfigAsync();
}