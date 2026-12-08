using System.Text.Json.Serialization;
using BotManager.Runtime.Expressions;

namespace BotManager.Runtime.Converters;

/// <summary>
///     The <see cref="JsonConverter" /> for <see cref="Info" />.
/// </summary>
public sealed class InfoConverter : ExpressionConverterBase<Info>
{
    /// <inheritdoc />
    protected override Info From(IExpression? value)
    {
        return new Info(value);
    }

    /// <inheritdoc />
    protected override IExpression? To(Info value)
    {
        return value.Message;
    }
}