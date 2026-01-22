using BotManager.Runtime;

namespace BotManager.WebServer.Services.Implementations;

public class ConfigService : IConfigService
{
    private const string ConfigPath = "../examples/chef-gpt.json";

    /// <inheritdoc />
    public async Task<IExpression> GetConfigAsync()
    {
        var expression = await IExpression.DeserializeAsync(ConfigPath);
        if (expression is null) throw new ArgumentNullException(nameof(expression));
        return expression;
    }
}